"""Art direction for the standalone settlements.

Every craft role serves a site in the city simulation. The remaining figures
move households, represent the adventure companies, staff shrines or graze on
the two buildable pastures. Stable IDs also identify exported glTF files.
"""
from dataclasses import dataclass
from hashlib import sha256


@dataclass
class Figure:
    name: str
    group: str
    form: str
    prop: str
    cloth: str
    trim: str
    act: str
    sites: str
    id: str
    seed: bytes


# id | display name | silhouette and prop | garment and trim | working motion | workplace keys
COSTUMES = {
    'Citizens': """
moving-household | Arriving household | travel handcart | 4d8880 d7a35e | Set down cart |
immigrant | Port resident | travel bundle | 779690 d8b37c | Set down bundle | house
water-bearer | Fountain keeper | shawl jar | 5c8793 dfb06b | Pour water | well
worker | Town craftsperson | short mallet | a1664d e0b977 | Drive peg |
priest | Shrine attendant | robe censer | d6c5a5 ab7548 | Swing censer | temple
watchman | Street warden | helmet lantern | 697a72 d0a36e | Raise lantern | guard tower
superintendent | Building inspector | mantle plumb | b17a56 809c92 | Inspect masonry | maintenance
peddler | Agora vendor | hat tray | b78748 e1bd7d | Offer wares | market
clerk | Palace scribe | robe tablet | 688a88 d7bb8a | Record tally | tax palace
storehouse-keeper | Warehouse keeper | apron keys | 6e827f d5a45c | Check keys | store granary
caravan-merchant | Harbor factor | travel scales | b87854 e4b877 | Weigh goods | trade
nobleman | Courtyard resident | noble cup | 817d87 d4b069 | Raise cup | elite
grower | Grove tender | hat basket | 81915c e1b871 | Gather olives | grower olive grape
oil-vendor | Press hand | hat flask | a06e46 d6b682 | Measure oil | press
fisher | Harbor fisher | hat fish | 718f95 d7bd83 | Land fish | fish urchin
wheat-reaper | Field hand | hat sickle | a48b52 d9bc7a | Reap wheat | wheat onion carrot
bronzesmith | Foundry smith | apron hammer | 786953 c49b62 | Beat bronze | bronze armor sculpture mint
stonecutter | Quarry mason | apron hammer | 858079 c9b58e | Dress stone | quarry
woodcutter | Timber cutter | apron axe | 71856e d8b67f | Hew timber | timber
shepherd | Flock tender | fleece crook | a49466 d7c79a | Guide flock | sheep dairy
vintner | Cellar keeper | shawl grapes | 826e84 d5ad85 | Pick grapes | wine
healer | Town healer | shawl mortar | 7f9991 dbc48e | Grind herbs | healer
shipwright | Quayside carpenter | apron adze | 64818a d09a67 | Shape hull | wharf
hunter | Woodland hunter | fleece bow | 828569 c99b67 | Draw bow | hunt
horse-trainer | Stable keeper | travel reins | 986f53 cda577 | Gather reins | ranch
philosopher | Council tutor | robe scroll | 768595 d9c18b | Unroll scroll | college podium
athlete | Games steward | sash discus | 918360 d8b480 | Throw discus | stadium gym
actor | Festival performer | mantle mask | a36d66 e0bb8a | Present mask | drama theatre
hall-attendant | Hall attendant | mantle torch | a17b57 d8b484 | Light brazier | hall
""",
    'Soldiers': """
rabble | Mycenaean levy | short sling | 947e56 b6d1c5 | Cast sling |
hoplite | Arcadian relief | cuirass spear | 477e84 e7b563 | Thrust spear |
greek-hoplite | Sea Peoples raider | crest spear | a34e41 d9a05f | Shield thrust |
horseman | Mounted guard | rider lance | 547b98 e6c783 | Couch lance |
""",
    'Gods': """
demeter | Demeter | shawl sheaf | 91925f ddb45f | Scatter grain |
hermes | Hermes | wingcap wand | 66908b dcb065 | Swift salute |
athena | Athena | cuirass spear | 697e86 d9b77b | Aegis guard |
poseidon | Poseidon | crown trident | 457e83 9ec4af | Raise tide |
artemis | Artemis | fleece moonbow | 708471 d1bd83 | Moonshot |
apollo | Apollo | noble lyre | d5ab65 a97459 | Pluck lyre |
aphrodite | Aphrodite | noble flower | b79488 d3bd93 | Scatter petals |
ares | Ares | crest sword | a46952 d3ad78 | Brandish blade |
dionysus | Dionysus | wreath grapes | 8a7986 b0ae7a | Lift grapes |
hephaestus | Hephaestus | apron hammer | aa7959 caa36b | Strike anvil |
hades | Hades | crown bident | 686c77 b59778 | Summon shades |
zeus | Zeus | crown thunder | 778598 d2b36a | Call lightning |
""",
    'Animals': """
sheep | Pasture sheep | sheep wool | d6cab0 63564c | Graze | pasture
goat | Pasture goat | goat horns | a68764 504c45 | Butt horns | goat
"""
}


def roster():
    for group, rows in COSTUMES.items():
        for row in rows.strip().splitlines():
            key, name, shape, colors, action, sites = (part.strip() for part in row.split('|'))
            yield Figure(name, group, *shape.split(), *colors.split(), action, sites, key,
                         sha256(key.encode()).digest())
