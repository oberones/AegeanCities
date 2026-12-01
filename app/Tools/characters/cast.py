"""Costume, equipment and movement direction for the Aegean cast.

Each row specifies a figure, silhouette, hand prop, dyed cloth and trim, signature
action, and the site(s) where this figure works. Names also form stable asset IDs.
"""
from dataclasses import dataclass
from hashlib import sha256
import re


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


groups = {
    'Citizens': """
Immigrant | travel | bundle | 548e82 f1bb6b | Set down bundle | house
Moving household | travel | handcart | 4d8880 d7a35e | Set down cart
Emigrant | shawl | staff | 9f704d bfd285 | Shoulder pack
Homeless wanderer | ragged | bowl | 8a8177 dca362 | Ask for alms
New arrival | shawl | jar | ad695f f7e3ad | Steady jar
Elite immigrant | noble | chest | 737ca2 ebcd79 | Offer tribute
Cart pusher | short | cart | b9783b bfd6af | Push cart | granary
Ox driver | travel | switch | ac7648 8aafa5 | Guide team
Grower | hat | basket | 879148 ecbd69 | Gather olives | grower olive
Clerk | robe | tablet | 578197 d8b06b | Record tally | tax
Superintendent | mantle | plumb | a96140 ded8ae | Inspect masonry | maintenance
Storehouse keeper | apron | keys | 688576 e6bd65 | Check keys | store
Competitor | sash | javelin | de9b70 86b9ba | Throw javelin
Philosopher | robe | scroll | 68879d f4dbb6 | Unroll scroll | college
Athlete | sash | discus | 5e9e9c f3bf6b | Throw discus | gym
Actor | mantle | mask | a05980 f5c887 | Present mask | drama
Caravan merchant | travel | scales | b36843 ecc675 | Weigh goods | trade
Disgruntled citizen | short | fist | 98714d e9bf80 | Protest
Thief | hood | pouch | 4a6964 d0af7a | Conceal pouch
Peddler | hat | tray | b35540 dfb366 | Offer wares | market
Mugger | hood | cudgel | 705859 9baa91 | Brandish club
Vandal | ragged | rock | 967b52 d78b70 | Hurl stone
Outlaw | travel | knife | 696e65 d29764 | Draw knife
Shepherd | fleece | crook | 909f71 e4d5a0 | Call flock | sheep
Goatherd | short | pipes | a76f41 c9bc75 | Play pipes | dairy
Healer | shawl | mortar | d6d7bd 5a9c91 | Grind herbs | healer
Worker | short | mallet | 9f7844 93afbd | Drive peg
Porter | cap | sack | 58736f d5ad64 | Shift load
Firefighter | short | bucket | 916445 c4d6bb | Douse flames
Delivery carrier | travel | crate | b97e51 84b2a7 | Lift crate
Nobleman | noble | cup | 705c8a e6bb62 | Raise cup | elite
Urchin collector | sash | net | 54918a edae62 | Sift catch | urchin
Vendor assistant | short | basket | d98f5b 97b2b4 | Pass basket
Hunter | fleece | bow | 76885a d2a369 | Draw bow | hunt
Woodcutter | apron | axe | 688570 c38450 | Chop timber | timber
Contestant | sash | wreath | bc7355 f4d983 | Salute crowd | stadium
Artisan | apron | chisel | 608ba0 e1b478 | Carve detail | sculpture
Water bearer | shawl | jar | 5299aa f3c76e | Pour water | well
Watchman | helmet | lantern | 59797d e1a55f | Raise lantern | guard
Copper miner | cap | pick | 976044 dca269 | Hew copper | bronze
Silver miner | cap | pan | 6d8794 d1d8d7 | Wash ore | mint
Priest | robe | censer | e5d5ad b78e47 | Swing censer | temple
Plagued walker | ragged | cloth | 8a9474 baae84 | Cough
Entranced citizen | shawl | flower | b68eaa dcc69a | Reach upward
Petrified citizen | stone | fist | 969f97 b9beb1 | Turn to stone
Horse trainer | travel | reins | a36944 e2bd77 | Gather reins | ranch
Fleece vendor | fleece | wool | be9780 faf1d8 | Sort fleece
Arms vendor | apron | helmet | 886756 c6a055 | Polish bronze
Food vendor | hat | loaf | b28344 d4c983 | Offer bread
Oil vendor | hat | flask | 929353 e3b46d | Measure oil | press
Wine vendor | robe | cup | a35768 cab991 | Pour wine | wine
Horse vendor | cap | reins | 9d754f 98afa0 | Show bridle
Stonecutter | apron | hammer | 728682 caa976 | Dress stone | quarry
Fisher | hat | fish | 748eaa e8b987 | Land fish | fish
Wheat reaper | hat | sickle | c49648 d8cc8a | Reap wheat | wheat
Onion farmer | short | onions | 9c7773 cad890 | Braid onions | onion
Carrot farmer | cap | roots | 729664 f5aa63 | Pull roots | carrot
Vintner | shawl | grapes | 896590 cad397 | Pick grapes | grape
Shipwright | apron | adze | 637f86 d79163 | Shape hull | wharf
Dock loader | sash | sack | 9b7c58 f3ca84 | Hoist sack
Dock lookout | hat | staff | 6e8f89 d6a365 | Scan horizon
Pier clerk | cap | tablet | 7a95a5 ecc885 | Mark arrivals
Warehouse clerk | shawl | scroll | 667b61 e3bd8c | Check inventory
Trade clerk | noble | seal | 916e82 d8b887 | Stamp seal
Palace steward | noble | keys | 567784 dfb468 | Announce visitor | palace
Wrestler | sash | fist | b2785c 77aaa2 | Grapple
Worshipper | robe | bowl | cba481 f0cf86 | Offer libation
Theater chorus | robe | mask | 5c8190 db8e6b | Sing chorus | theatre
Orator | mantle | scroll | af7960 d4d9aa | Address crowd | podium
Bronzesmith | apron | hammer | 705956 d9a452 | Beat bronze | armor
Hall attendant | mantle | torch | 946d58 e3b36b | Light brazier | hall
    """,
    'Soldiers': """
Rabble | short | sling | 947e56 b6d1c5 | Cast sling
Hoplite | cuirass | spear | 477e84 e7b563 | Thrust spear
Horseman | rider | lance | 547b98 e6c783 | Couch lance
Standard bearer | helmet | banner | 6e7f99 e1b45d | Rally
Wall sentry | helmet | javelin | 708f8d cab47f | Throw javelin
Tower sentry | cuirass | bow | 61738a dbad6c | Draw bow | tower
Greek hoplite | crest | spear | a34e41 d9a05f | Shield thrust
Greek skirmisher | short | sling | ab6b4e d3b584 | Sling volley
Greek horseman | rider | lance | 935858 e8b57a | Mounted charge
Trojan swordsman | crest | sword | 985970 d9be72 | Slash
Trojan javelineer | helmet | javelin | c17a58 e4b76d | Overarm cast
Trojan horseman | rider | sword | 956e8a e2ae72 | Mounted slash
Persian infantry | scale | axe | 518582 debf76 | Hook strike
Persian archer | cap | bow | 796b9a ccb578 | Loose arrow
Persian cavalry | rider | bow | 9c7795 e2ca89 | Mounted shot
Centaur swordsman | centaur | sword | 93704d a5baac | Galloping cut
Centaur archer | centaur | bow | 6b8362 dca371 | Turning shot
Amazon warrior | scale | spear | 947047 ebc687 | Overhand thrust
Amazon archer | mantle | bow | 6f8e64 e3b36c | Kneeling shot
Warrior of Ares | crest | sword | 9b523f e5a653 | Shield bash
    """,
    'Gods': """
Zeus | crown | thunder | 6f82a0 edc05e | Call lightning
Poseidon | crown | trident | 3b8689 a0d6ba | Raise tide
Demeter | shawl | sheaf | 95a15f e3bb56 | Scatter grain
Apollo | noble | lyre | e7b35c ab6b57 | Pluck lyre
Artemis | fleece | moonbow | 638384 c7d9cf | Moonshot
Ares | crest | sword | a54e44 e1ae5d | Brandish blade
Aphrodite | noble | flower | c98d99 f3dca4 | Scatter petals
Hermes | wingcap | wand | 619598 e8bd76 | Swift salute
Athena | cuirass | spear | 627894 dbb15e | Aegis guard
Hephaestus | apron | hammer | a8533c d59754 | Strike anvil
Dionysus | wreath | grapes | 836184 b6c773 | Lift grapes
Hades | crown | bident | 5d657b b59679 | Summon shades
    """,
    'Heroes': """
Achilles | crest | spear | 5d8898 e9c276 | Lunging strike
Hector | cuirass | sword | 944e55 ddab68 | Brace shield
Heracles | fleece | cudgel | b5854d e9ce8b | Club sweep
Jason | mantle | sword | 758b6a e8bc61 | Rally crew
Odysseus | cap | bow | 637e90 d3ac71 | Aim and loose
Perseus | wingcap | sickle | 608e88 dbb77a | Leaping cut
Theseus | noble | sword | 9c6652 e3c688 | Wide slash
    """,
    'Creatures': """
Calydonian boar | greatboar | tusks | 764e41 cd9d70 | Gore
Cerberus | hound | jaws | 4c5360 d1875d | Triple bite
Cyclops | giant | cudgel | 98835b c0a274 | Ground smash
Dragon | dragon | flame | 427d6d d99057 | Wing buffet
Hydra | hydra | fangs | 587e72 c2a46b | Serpent strike
Kraken | kraken | tentacles | 4d7885 c49d8e | Sweep arms
Maenad | wreath | thyrsus | 9e697d b8b26b | Frenzied dance
Medusa | serpent | snakes | 699080 d3aa70 | Petrifying gaze
Minotaur | bull | axe | 845c46 bba06c | Horn rush
Satyr | satyr | pipes | a17b4d adc680 | Pipe dance
Scylla | scylla | jaws | 4b8081 c59479 | Snap jaws
Talos | bronze | fist | a77b48 76a596 | Bronze stomp
    """,
    'Animals': """
Sheep | sheep | wool | d6cab0 63564c | Graze | pasture
Shorn sheep | shorn | wool | c2ad97 6c5a54 | Browse
Goat | goat | horns | a68764 504c45 | Butt horns | goat
Horse | horse | mane | 996a4e 513f39 | Rear
Donkey | donkey | pack | 928c7d 836647 | Shake packs
Ox | ox | horns | a17c57 e4d5b8 | Pull yoke
Boar | boar | tusks | 775e51 b5997f | Root in soil
Wolf | wolf | jaws | 798483 d6c5a2 | Howl
Leaping fish | fish | fins | 629a9d c4d1b2 | Leap
Sacrificial cow | cow | horns | c4a07e 725a4d | Low
    """
}

def roster():
    for group, rows in groups.items():
        for row in rows.strip().splitlines():
            name, form, prop, colors, act, *sites = [s.strip() for s in row.split('|')]
            key = re.sub(r'[^a-z0-9]+', '-', name.lower())
            yield Figure(name, group, form, prop, *colors.split(), act,
                         sites[0] if sites else '', key, sha256(key.encode()).digest())
