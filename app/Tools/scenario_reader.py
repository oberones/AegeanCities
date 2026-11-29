"""Interpret public version-five adventure record layouts. Only titles and numeric fields are exported."""
import struct
def u16(b,i):return struct.unpack_from('<H',b,i)[0]
def i32(b,i):return struct.unpack_from('<i',b,i)[0]
def strings(eng,g):
    off,n=struct.unpack_from('<II',eng,28+8*g)
    return [s.decode('cp1252','replace') for s in eng[8028+off:].split(b'\0')[:n]]
# An event selects the first opponent god's creature, the second opponent's, or the
# independent monster named in the adventure header. The same slots identify quest heroes.
def encounter_cast(b, at):
    minions = ('cyclops','kraken','medusa','scylla','calydonian-boar','dragon',
               'hector','minotaur','hydra','talos','maenad','cerberus')
    independent = ('hydra','kraken','cerberus','cyclops','minotaur','medusa',
                   'calydonian-boar','dragon','talos','hector','scylla','maenad')
    slayers = dict(zip(minions, ('odysseus','perseus','perseus','odysseus','theseus','jason',
                                 'achilles','theseus','heracles','jason','achilles','heracles')))
    ids = [b[35736], b[35740], b[35832]]
    slots = [minions[i] if i<len(minions) else None for i in ids[:2]]
    slots.append(independent[ids[2]] if ids[2]<len(independent) else None)
    if b[at]==4:
        slot=u16(b,at+52)
        return [slayers[slots[slot]]] if slot<3 and slots[slot] else []
    if b[at]==26:
        return list(dict.fromkeys(slots[i] for i in struct.unpack_from('<3H',b,at+4) if i<3 and slots[i]))
    return []

def extract(p,pak,first,cab):
    b=pak.data;mm=(cab/'Zeus_MM.eng').read_bytes();eng=(cab/'Zeus_Text.eng').read_bytes();cities=strings(eng,21)
    def title(r):
        if 0<r<1000:
            off=i32(mm,24+80*r+68)
            if off:return mm[80024+off:].split(b'\0')[0].decode('cp1252','replace').strip()
        return ''
    base=pak.maps[0];positions=base.chunks[17].data;towns=base.chunks[25].data;neighbors=[]
    for i in range(min(len(positions)//40,len(towns)//476)):
        pos=i*40; town=i*476
        if positions[pos]==0:break
        if positions[pos]!=1:continue
        name=towns[town+3];neighbor=dict(name=cities[name] if name<len(cities) and cities[name] else 'Coastal city '+str(i+1),kind=towns[town+2],x=u16(positions,pos+4),y=u16(positions,pos+6),buys=list(towns[town+188:town+192]),sells=list(towns[town+196:town+200]),favor=towns[town+340],strength=towns[town+220])
        neighbors.append(neighbor)
    result=[]
    allowedIndex=['mint','hunt','press',None,None,None,'granary','market','store','trade','stadium','theatre','gym','wine','sculpture','podium','college','well','ranch','drama','maintenance','healer','tax','guard','palace','hall','block','bridge',None,'garden','avenue',None,'wall','tower',None,None,None,None,None,None,'armor','wharf','elite']
    resourceKeys={1:['urchin'],2:['fish'],3:['hunt'],4:['goat','dairy'],5:['carrot'],6:['onion'],7:['wheat'],8:['timber'],9:['bronze'],10:['quarry'],11:['grape','grower'],12:['olive','grower'],13:['sheep','pasture']}
    for colony in range(len(pak.maps)):
        eps=[]
        for j in range(b[8] if colony==0 else 1):
            ix=j if colony==0 else colony-1
            off=(837303 if not colony else 835439)+ix*456
            count=b[(837263 if not colony else 835423)+ix*4]
            goals=[]
            for k in range(count):
                at=off+k*76;t,a,bb,c=struct.unpack_from('<iiii',b,at)
                # Each value is a short plus padding. A few editor records carry stale high bytes.
                a=a&0xffff;bb=bb&0xffff;c=c&0xffff
                goals.append(dict(type=t,a=a,b=bb,c=c))
            epBase=(0 if not colony else 20320)+ix*2032
            epTitle=title(u16(b,8752+epBase))
            allowed=['road','clear','house']
            for k,key in enumerate(allowedIndex):
                if key and b[8174+epBase+k*2]==1:allowed.append(key)
            for r in b[9100+epBase:9110+epBase]:allowed.extend(resourceKeys.get(r,[]))
            extra=(35736 if not colony else 37976)+ix*224
            gods=[b[35784+n*4] for n in range(6) if b[extra+208+n] and b[35784+n*4]<12]
            if gods:allowed.append('temple')
            evCount=b[(799297 if not colony else 799337)+ix*4]
            evBase=(38874 if not colony else 224874)+ix*18600
            events=[]
            for k in range(evCount):
                at=evBase+k*124;kind=b[at]
                if not kind:continue
                y=u16(b,at+20);amt=u16(b,at+12);resource=u16(b,at+4);nid=u16(b,at+28)
                events.append(dict(id=k,kind=kind,cast=encounter_cast(b,at),month=b[at+1],year=y if y!=65535 else u16(b,at+22),amount=amt if amt!=65535 else u16(b,at+14),resource=resource if resource!=65535 else u16(b,at+6),city=nid if nid!=65535 else u16(b,at+30),trigger=u16(b,at+38),onComplete=u16(b,at+40)==2))
            briefing = i32(b,28)
            voice = 1 + (briefing-290)//28 if briefing in range(290,459,28) else 0
            episode_voice = f'C{voice}_E{(11+ix if colony else 1+ix)}' if voice else ''
            eps.append(dict(voice=episode_voice,title=epTitle or 'Episode '+str(j+1),goals=goals,allowed=list(dict.fromkeys(allowed)),gods=gods,events=events,nextColony=(not colony and b[104+j*356]==1)))
        result.append(dict(map=first+colony,parent=first,year=abs(struct.unpack_from('<h',b,7140)[0]),funds=u16(b,7172),episodes=eps,neighbors=neighbors,prices=list(struct.unpack_from('<19I',base.chunks[21].data))))
    return result
