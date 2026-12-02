"""Render the original harbor score, incidental instruments and weather to mono PCM."""
import json
import math
import random
import sys
import wave
from array import array
from pathlib import Path

RES = Path(__file__).resolve().parents[1] / 'Assets/Resources'
RATE = 22050
TAU = math.tau


def write_clip(name, samples):
    folder = RES / 'HarborAudio'
    folder.mkdir(exist_ok=True)
    pcm = array('h', (round(max(-1, min(1, value)) * 28670) for value in samples))
    if sys.byteorder != 'little':
        pcm.byteswap()
    with wave.open(str(folder / (name + '.wav')), 'wb') as stream:
        stream.setparams((1, 2, RATE, 0, 'NONE', 'not compressed'))
        stream.writeframes(pcm.tobytes())


def mix(samples, start, duration, voice):
    offset = round(start*RATE)
    size = min(round(duration*RATE), len(samples)-offset)
    for i in range(size):
        t = i / RATE
        edge = min(1., i / 66, (size-i-1) / 110)
        samples[offset+i] += voice(t) * edge


def string(samples, start, pitch, length, level, decay=3.8):
    hz = 440 * 2 ** ((pitch-69)/12)
    def pluck(t):
        phase = TAU*hz*t
        harmonics = math.sin(phase) + .30*math.sin(2*phase+.14) + .13*math.sin(3*phase)
        return level * harmonics * (1-math.exp(-110*t)) * math.exp(-decay*t)
    mix(samples,start,length,pluck)


def drum(samples, start, level):
    def strike(t):
        return level * math.sin(TAU*(63*t+1.4*(1-math.exp(-18*t)))) * math.exp(-9*t)
    mix(samples,start,.7,strike)


def score(name, beat, bars, melody, urgent=False):
    # Each tuple is a phrase written against four bars of an alternating bass and fifth.
    samples = [0.] * round((len(bars)*4*beat+1.8)*RATE)
    for bar, bass in enumerate(bars):
        origin = bar*4*beat
        string(samples, origin, bass, 2.7, .28, 1.55)
        string(samples, origin+2.5*beat, bass+7, 1.7, .17, 2.0)
        for pos, pitch in melody[bar % len(melody)]:
            string(samples, origin+pos*beat, pitch, 1.75, .24, 2.8)
        if urgent:
            for pos,level in [(0,.26),(.75,.11),(2,.18),(3.5,.09)]:
                drum(samples, origin+pos*beat,level)
    write_clip(name,samples)


def notes(name, pitches, rate=.16, level=.24):
    samples = [0.] * round((len(pitches)*rate+.8)*RATE)
    for i,pitch in enumerate(pitches):
        string(samples,i*rate,pitch,.82,level,5.5)
    write_clip(name,samples)


def ambience(name, seconds, seed, kind):
    rng = random.Random(seed)
    smooth = 0
    samples = []
    for i in range(round(seconds*RATE)):
        t = i/RATE
        smooth = .976*smooth + .024*rng.uniform(-1,1)
        motion = .55-.42*math.cos(TAU*t/(seconds*.85))
        val = smooth*motion*(1.8 if kind=='shore' else 1.)
        fade = min(1., t*3., (seconds-t)*3.)
        samples.append(val*fade)
    if kind == 'yard':
        for t,pitch in [(0.45,74),(0.53,78),(2.1,69),(2.21,74)]:
            string(samples,t,pitch,.15,.12,21)
    if kind == 'boat':
        for t,freq in [(.6,155),(1.7,131),(1.9,148)]:
            mix(samples,t,.22,lambda s: .17*math.sin(TAU*(freq*s+15*s*s))*math.exp(-13*s))
    write_clip(name,samples)


def main():
    score('lines-of-sail', .83, [50,46,53,48,50,55,46,50],
          [[(.5,69),(1.5,65),(3.,67)],[(0,65),(1.5,62),(3.5,60)],
           [(.5,65),(2,69),(3,72)],[(0,67),(1.5,64),(3,62)]])
    score('evening-kilns', .90, [45,48,43,50,45,41,43,45],
          [[(0,64),(2,67),(3.5,64)],[(.5,60),(1.5,64),(3,62)],
           [(0,59),(1.5,62),(2.5,67)],[(.5,65),(2,62),(3,57)]])
    score('clay-standards', .52, [38,41,36,38,38,43,41,38],
          [[(0,62),(.75,65),(2.5,64)],[(0,65),(2,67),(3.25,65)],
           [(.5,60),(1.75,63),(3,67)],[(0,65),(1.5,62),(2.75,57)]],True)
    notes('reed-tap',[80],.05,.1)
    notes('pegs-seated',[52,59],.055)
    notes('stones-fall',[52,45,39],.09)
    notes('ledger-open',[67,69,74],.13)
    notes('chapter-seal',[62,69,72,74],.15)
    notes('harbor-home',[62,67,69,74,77,74],.19)
    notes('oil-lamp',[74,81,86],.18,.16)
    ambience('inlet',3.8,137,'shore')
    ambience('outer-water',4.3,151,'shore')
    ambience('boat-timbers',3.4,163,'boat')
    ambience('courtyard',3.5,181,'yard')
    ambience('field-wind',3.1,191,'wind')
    groups = {
        'score': ['lines-of-sail','evening-kilns'], 'alarm': ['clay-standards'],
        'inspect': ['reed-tap'], 'build': ['pegs-seated'], 'clear': ['stones-fall'],
        'briefing': ['ledger-open'], 'chapter': ['chapter-seal'], 'ending': ['harbor-home'],
        'blessing': ['oil-lamp'], 'surf': ['inlet','outer-water'],
        'port': ['boat-timbers'], 'town': ['courtyard'], 'field': ['field-wind']
    }
    cues = [dict(key=key, clips=clips) for key,clips in groups.items()]
    (RES/'AmbientGroups.json').write_text(json.dumps(dict(cues=cues),indent=2)+'\n')


if __name__ == '__main__':
    main()
