from pathlib import Path
import json
import re
app = Path(__file__).resolve().parents[2] / '.private-edition/import'
rules=json.loads((app/'Assets/Resources/CityRules.json').read_text())
plans={p['key']:p for p in json.loads((app/'Assets/Resources/MonumentPlans.json').read_text())['items']}
values=[]
def value(name,group,v,unit='',source=None):
    item=dict(name=name,group=group,value=v)
    if unit:item['unit']=unit
    if source:item['source']=source
    else:item['estimated']=True
    values.append(item)
buildcols={'cost':'drachmas','jobs':'people','appeal':'desirability','step':'tiles','change':'desirability','reach':'tiles','fire':'risk/month','damage':'risk/month'}
for r in rules['buildings']:
    src='data1.cab/Executable/Model/Zeus_Model_'+r['difficulty']+'.txt, BUILD_'+r['token']+'; loader 0x568d40'
    for k,u in buildcols.items():value(r['label']+' '+k,r['difficulty']+' buildings',r[k],u if k not in ('fire','damage') else 'risk increment',src)
    if r['difficulty']=='Normal':
        value(r['label']+' footprint','construction',str(r['w'])+' × '+str(r['h']),'tiles',('Model/'+plans[r['key']]['source']+' tile coordinates') if r['key'] in plans else None)
for r in rules['houses']:
    for k in ['capacity','low','high','culture','water','food','fleece','oil','wine','armor','horses','education','soldiers','tax']:
        value(r['label']+' '+k,r['difficulty']+' housing',r[k],source='Model/Zeus_Model_'+r['difficulty']+'.txt, ALL HOUSES / '+r['label']+'; loader 0x568d40')
value('Speed adjustment','controls',10,'percent','ReadMe.txt, Additional Hotkeys')
value('Decrease game speed','controls','[',source='ReadMe.txt, Additional Hotkeys')
value('Increase game speed','controls',']',source='ReadMe.txt, Additional Hotkeys')
value('Panel navigation','controls','Mouse wheel over sidebar',source='ReadMe.txt, III')
value('Culture destination','walkers','College to podium via connected roads, including roadblocks',source='ReadMe.txt, Using Culture Venues')
value('Service roadblocks','walkers','Roaming service workers turn back',source='ReadMe.txt, Lay out roads carefully')
for f in rules['figures']:
    for k in ('hp','attack','armor','missileArmor','missile','range','rate','speed'):
        if f['label'] in ('Rabble','Hoplite','Horseman','Non Player Greek Hoplite') or k=='speed':
            value(f['label']+' '+k,f['difficulty']+' units',f[k],'model rating','Model/Figure_model_'+f['difficulty'].lower()+'.txt, '+f['label']+'; loader 0x568f80')
for d,charge in zip(['VeryEasy','Easy','Normal','Hard','Impossible'],[10,16,20,24,30]):
    value('Vendor installation',d+' market',charge,'drachmas','Model/Zeus_Model_'+d+'.txt, BUILD_FOOD_VENDOR')
value('Vendor staffing','markets',4,'people','Model/Zeus_Model_Normal.txt, BUILD_FOOD_VENDOR')
for i,rate in enumerate([0,3,7,9,11,15,20]):value('Tax bracket '+str(i+1),'treasury',rate,'percent','Model/Tax_Sentiment_Model.txt')
for k,v in [('Company group binding','Ctrl + 1–5'),('Select company group','Alt + 1–5'),('Multi-company selection','Shift + click')]:value(k,'controls',v,source='ReadMe.txt, Additional Hotkeys and company selection')
for name,group,v,unit in [
 ('Camera tilt','camera',34,'degrees'),('Camera pan','camera',1.2,'orthographic half-heights/s'),('Minimum zoom','camera',5,'tiles'),('Maximum zoom','camera',28,'tiles'),('Walker speed','walkers',1.12,'tiles/s'),('Walker updates','walkers',30,'Hz'),('Walk cycle','walkers',9,'frames/s'),('Walk limit','walkers',48,'steps'),('Spawn attempt interval','walkers',12,'walker updates'),('Month duration at 100%','time',8,'seconds'),('Game speed minimum','time',10,'percent'),('Game speed maximum','time',100,'percent'),('Available workers at standard wages','economy',45,'percent of population'),('Base monthly immigration','housing',4,'people/house'),('Immigration sensitivity','housing','maximum of 1 and 4 + difficulty-specific tax sentiment','people/house/month'),('Starter port treasury','economy',4250,'drachmas'),('Sandbox grant','economy',100000,'drachmas'),('Starting year in starter port','time',700,'BC'),('Wheat harvest','production',12,'loads in July'),('Onion harvest','production',9,'loads in April'),('Carrot harvest','production',9,'loads in October'),('Fishing production','production',2,'loads/month'),('Grove collection radius','production',8,'Manhattan tiles'),('Storage capacity per good','production',32,'loads/connected storage building'),('Fleece and olives','production',2,'loads/month'),('Oil and armor conversion','production',1,'input per output'),('Monthly wage divisor at standard wages','economy',8,'staff/drachma'),('Tax calculation','economy','population × tax percent × housing multiplier / 100','monthly'),('Water and food coverage','walkers',12,'months'),('Fleece and oil coverage','walkers',16,'months'),('Civic risk failure threshold','city hazards',500,'risk points'),('Prayer cooldown','faith',12,'months'),('Raid period','defense',24,'months'),('Goal 1','settlement',320,'residents'),('Goal 2','settlement',32,'food loads'),('Goal 3','settlement',6000,'drachmas'),('Display target','graphics',120,'frames/s')]:
    value(name,group,v,unit)
value('Household unloading time','housing',1400,'simulation milliseconds')
maps=json.loads((app/'Assets/Resources/Maps/index.json').read_text())['maps']
scenarios=json.loads((app/'Assets/Resources/Scenarios.json').read_text())['items']
# The importer records the exact archive filenames alongside the converted resources.
archives = re.findall(r'`data1.cab / Executable/Adventures/([^`]+\.pak)`', (app / 'CREDITS.md').read_text())
archive_by_adventure = {Path(name).stem.lstrip('[#&@]^{}'): name for name in archives}
for m,scenario in zip(maps,scenarios):
    group=m['adventure']+((' colony '+str(m['colony'])) if m['colony'] else '')
    src='data1.cab/Executable/Adventures/'+archive_by_adventure[m['adventure']]
    if m['kind']!=2:
        value('Starting treasury',group,scenario['funds'],'drachmas',src+' offset 7172')
        value('Starting year',group,scenario['year'],'BC',src+' offset 7140')
        for ep in scenario['episodes']:
            for j,g in enumerate(ep['goals']):
                count=g['a'] if g['type'] in (0,1,8,10) else g['b'] if g['type'] in (3,6,9,14) else (g['c'] if g['a']==65535 else 1) if g['type']==2 else 1
                value(ep['title']+' goal '+str(j+1),group,count,'goal units',src+' V5 episode goal record '+str(j+1))
    if m['kind']==2:
        for ep in scenario['episodes']:
            for j,g in enumerate(ep['goals']):
                count=g['a'] if g['type'] in (0,1,8,10) else g['b'] if g['type'] in (3,6,9,14) else 1
                value(ep['title']+' goal '+str(j+1),group,count,'goal units',src+' V5 tutorial episode goal record '+str(j+1))
    for name,code in zip(['Wheat','Fleece','Olives','Olive oil','Timber','Marble','Bronze','Armor','Grapes','Wine','Sculpture','Fish','Cheese','Onions','Carrots','Meat','Sea urchins'],[7,13,12,17,8,10,9,15,11,18,16,2,4,6,5,3,1]):
        if m['kind']!=2 and not m['colony']:value(name+' price',group,scenario['prices'][code],'dr/load',src+' parent MAPS block 21, index '+str(code))
for k,v,u in [('Soldiers per tactical group',8,'units'),('Monthly risk cap',500,'risk'),('Defense tower range',7,'tiles'),('Hero petition population',160,'people'),('Hero petition cost',200,'dr'),('Hero provisions',4,'food loads'),('Gift and request amount cap',5000,'units'),('Melee reach',1.4,'tiles'),('Company combat interval',1,'second'),('Economic storage radius for materials',5,'tiles'),('Healthy home recovery',2,'health/month'),('Unsupplied home decline',3,'health/month'),('Ambience sampling interval',3,'seconds')]:value(k,'simulation',v,u)
for i,speed in enumerate([0,1/4,1/3,1/2,2/3,3/4,1,1.25,4/3,1.5,5/3,1.75,2,2.25,7/3,2.5,8/3,2.75,3]):
    value('Speed rating '+str(i),'movement',speed,'normal walking speed','Model/Figure_model_normal.txt, section 5')
blessings=['Repel an invading army','Seafood','A granary of grain','Heal the city','Meat','Join a military expedition','Fill empty housing','Fulfill a supply request','Olives and olive oil','Defend the city with Talos','Wine','Drachmas']
for i,label in enumerate(blessings):value(label,'patron prayer',True,source='Zeus_Text.eng, group 132 entry '+str(22+i))
for label,v in [('Patron cooldown',12),('Hades treasury gift',500),('Craft or wine gift',12),('Military expedition bonus',240),('Temple food capacity',32)]:value(label,'patron prayer',v)
value('Staffing sectors','workforce',8,'sectors','Zeus_Text.eng, group 50 entries 1–8')
value('Sector priority settings','workforce','None, very low, low, moderate, high, very high',source='Zeus_Text.eng, group 50 entries 23–28')
value('Wage effect','workforce','Higher wages attract more workers from the existing population',source='ReadMe.txt, Shift labor')
value('Crew release','workforce',100,'jobs per trireme wharf','ReadMe.txt, Send your Trireme Workers Home')
value('Participation by wage level','workforce','35, 40, 45, 50, 55','percent of population')
value('Payroll by wage level','workforce','50, 75, 100, 125, 150','percent of standard payroll')
value('Staffing during shortages','workforce','Fill connected jobs in priority order and share workers proportionally within each priority')
value('Storage orders','storage','Refuse all incoming goods or adjust each good individually',source='ReadMe.txt, General Game Issues')
value('Preferred gifts','diplomacy','Goods the recipient needs or buys have more effect',source='ReadMe.txt, Hints and Tips')
value('Gift types','diplomacy','Goods or drachmas',source='ReadMe.txt, Hints and Tips')
value('Supply request types','diplomacy','Drachmas, troops and food have resource codes 19, 20 and 21',source='Zeus_Text.eng, group 23 entries 19–21')
value('Goods gift favor','diplomacy','One favor per load or two for a preferred good, up to ten loads')
value('Money gift favor','diplomacy','One favor per 25 drachmas, with a minimum of one and a maximum of twenty')
value('Aid threshold','diplomacy',65,'favor')
value('Aid shipment','diplomacy','Up to four loads, spending two favor per load received')
value('Fulfilled request','diplomacy',8,'favor')
value('Relief expedition duration','diplomacy',3,'months')
# Campaign quantities are authored design estimates. The original difficulty tables
# still supply the workers, soldiers and production mechanics used to earn them.
campaign_path = 'Assets/Resources/Campaigns/Mycenaean.json'
campaigns = json.loads((app / campaign_path).read_text())['adventures'] if (app / campaign_path).exists() else []
observed_group = 'Mycenaean campaign observations'

def campaign_value(name, group, number, unit):
    value(name, group, number, unit, 'Authored estimate in ' + campaign_path)
    values[-1]['estimated'] = True

for adventure in campaigns:
    group = adventure['title']
    campaign_value('Founding treasury', group, adventure['funds'], 'drachmas')
    campaign_value('Founding year', group, adventure['year'], 'BC')
    for stock in adventure['layout']['stock']:
        campaign_value('Starting ' + stock['good'], group, stock['loads'], 'loads')
    for partner in adventure['partners']:
        for offer in partner['offers']:
            for episode, price in enumerate(offer['prices']):
                if price:
                    campaign_value(f"{partner['name']} {offer['good']} · episode {episode + 1}", group, price, 'drachmas/load')
                    if offer['good'] == 'Bronze':
                        key = ['Opening bronze', 'Shortage bronze', 'Replacement bronze'][episode]
                        campaign_value(key, observed_group, price, 'drachmas/load')
    for episode in adventure['episodes']:
        for goal in episode['goals']:
            campaign_value(episode['title'] + ' · ' + goal['label'], group, goal['target'], goal['unit'])
            if goal['kind'] == 'shipment':
                campaign_value('Armor shipment', observed_group, goal['target'], 'loads')
            if episode['id'] == 'more-mouths' and goal['kind'] == 'food':
                campaign_value('Provisions sent', observed_group, goal['target'], 'loads')
    if adventure['id'] == 'coastal-watch':
        for field, name, unit in [('arrivals','Displaced wave','residents'), ('warningMonths','Lookout warning','city months'),
                                  ('raiders','Sea Peoples landing','soldiers'), ('reliefSize','Inland relief','soldiers'),
                                  ('integrity','Harbor integrity','points')]:
            campaign_value(name, observed_group, adventure[field], unit)
(app/'mechanics.json').write_text(json.dumps({'version':1,'values':values},indent=2)+'\n')
md=['# Aegean Cities mechanics','','This is a city governor simulation. Movement means moving the map camera and dispatching road walkers. Combat is simulated at company level. There is no avatar, first-person aiming, magazine, jump, or respawn.','','## Executable evidence','','The unmodified disc program selects the building table at 0x568d40 and the figure table at 0x568f80 using the chosen difficulty. Its sanctuary dispatcher at 0x5178d0 associates twelve plans with structure IDs 84–95. Its diagnostics at 0x5578c0 and 0x558c40 inspect buildings, immigration and road networks. The static lifter recovered these accesses, but the indexed references did not establish the complete movement, injury or production algorithms. No decompiled implementation is included.','','## Implemented values','','Sourced entries describe original data. Estimated entries describe the game built here, including design choices made for this version. Fire and damage increments are sourced; their monthly application is estimated. Prices, jobs and desirability use the selected difficulty. The company simulation reads the figure ratings for the selected difficulty. Armor, melee and missile attack, defense and movement ratings feed an estimated company combat model. Scenario fields are read from original version-five adventure records. Tutorial snapshots supply original positions and roads for supported structures. Tiles are orthographic world units.','','New common housing reserves beds at dispatch. The first cart leaves when a plot gains a reachable road. Each household enters from the closest map side that can reach its home, preferring a road entrance on that side. Subsequent households use the monthly immigration allowance. Occupancy takes effect after the cart arrives and unloads. Boundary approaches, travel timing and the waiting plot are project design choices.', '', '| Group | Mechanic | Value | Evidence |','|---|---|---|---|']
md.extend(f"| {s['group']} | {s['name']} | {s['value']} {s.get('unit','')} | {s.get('source','estimated')} |" for s in values)
(app/'MECHANICS.md').write_text('\n'.join(md)+'\n')
