import struct, collections
import mapfile

# Inventory order used by CitySimulation.Codes.
GOODS = [7,13,12,17,8,10,9,15,11,18,16,14,2,4,6,5,3,1]

def read(path,rules,episodes):
    save=mapfile.MapFile(path)
    grid=save.chunks[16].data;terrain=save.chunks[17].data;records=save.chunks[35].data
    plots=collections.defaultdict(list)
    for index,(n,) in enumerate(struct.iter_unpack('<H',grid)):
        if n:plots[n].append(index)
    tokenIds={}
    for line in (path.parents[1]/'Model/Zeus_Model_Normal.txt').read_text(encoding='cp1252').splitlines():
        parts=line.split(',')
        if len(parts)>2 and parts[0].isdigit():tokenIds[parts[1]]=int(parts[0])
    byType={tokenIds['BUILD_'+row[2]]:row[0] for row in rules if 'BUILD_'+row[2] in tokenIds}
    byType.update({i:'house' for i in range(2,9)});byType.update({i:'elite' for i in range(9,15)})
    byType.update({id:'garden' for id in [15,16,17,18,19,20,21,22,23,119,127,129]})
    byType[64]='market';byType[126]='avenue';byType[120]='bridge'
    def u16(offset): return struct.unpack_from('<H',records,offset)[0]
    def parts(n):
        seen={n}
        while True:
            n=u16(n*280+58)
            if n==0 or n in seen or n*280>=len(records):return
            seen.add(n)
            yield n

    items=[];used=set(); roads=[];palace=[];sanct=[]
    for n,tiles in plots.items():
        o=n*280
        if o+280>len(records) or records[o] not in (1,3):continue
        t=struct.unpack_from('<H',records,o+16)[0];key=byType.get(t)
        if not key:continue
        if key=='palace':palace+=tiles;continue
        if key=='temple' or key.startswith('god'):sanct.extend((idx,key) for idx in tiles);continue
        extra={}
        if key=='market':
            # The main building owns the through-road. Its linked plots are stalls.
            stalls=[p for p in parts(n) if p in plots and 66<=u16(p*280+16)<=73]
            vendors={u16(p*280+16) for p in stalls}
            extra['vendors']=sum(1<<(v-68) for v in vendors if 68<=v<=70)
            if stalls:
                # Large agoras have a second row across the road. Keep the road
                # passable and represent the market on the side of its first stall.
                first=plots[stalls[0]][0]
                horizontal=len({i%228 for i in tiles})>len({i//228 for i in tiles})
                def side(i): return i//228 if horizontal else i%228
                axis=side(tiles[0])
                tiles=[i for p in stalls for i in plots[p] if (side(i)-axis)*(side(first)-axis)>0]
        elif key in ('store','granary'):
            loads=[0]*len(GOODS)
            if key=='granary':
                loads=[u16(o+86+2*g)//100 for g in GOODS]
            else:
                tiles=list(tiles)
                for bay in parts(n):
                    record=bay*280
                    if u16(record+16)!=59:continue
                    tiles.extend(plots.get(bay,[]))
                    good=records[record+18]
                    if good in GOODS:loads[GOODS.index(good)]+=u16(record+60)//100
            extra['stored']=loads
        xs=[idx%228 for idx in tiles];zs=[idx//228 for idx in tiles]
        x,z=min(xs),min(zs);w,h=max(xs)-x+1,max(zs)-z+1
        if w>12 or h>12:continue
        level=t-2 if key=='house' else max(0,t-10) if key=='elite' else 0
        item=dict(x=x,z=z,key=key,width=w,depth=h,level=level,people=struct.unpack_from('<H',records,o+28)[0] if key in ('house','elite') else 0)
        if key in ('house','elite'):
            # Convert household supplies to the remake's service durations.
            item.update(food=12 if any(u16(o+k) for k in range(86,100,2)) else 0,
                        oil=16 if u16(o+102) else 0, fleece=16 if u16(o+104) else 0,
                        water=12 if records[o+119] else 0,
                        philosophy=12 if records[o+109] else 0, athletics=12 if records[o+111] else 0,
                        theater=12 if records[o+113] else 0)
            item['culture']=min(80, sum(20 for field in ('philosophy','athletics','theater') if item[field]))
        item.update(extra);items.append(item);used.update(tiles)
    def footprint(tiles,key):
        if not tiles:return
        xs=[idx%228 for idx in tiles];zs=[idx//228 for idx in tiles]
        items.append(dict(x=min(xs),z=min(zs),width=max(xs)-min(xs)+1,depth=max(zs)-min(zs)+1,key=key))
        used.update(tiles)
    footprint(palace,'palace')
    for key in set(k for _,k in sanct):footprint([i for i,k in sanct if k==key],key)
    for i,(flag,) in enumerate(struct.iter_unpack('<I',terrain)):
        if flag&64 and not flag&0x80000 and i not in used:roads.append(i)
    used.update(roads)
    figures=save.chunks[28].data
    for pos in range(0,len(figures),388):
        species=figures[pos+10]
        if figures[pos+14]!=1 or species not in (49,50):continue
        cell=struct.unpack_from('<I',figures,pos+32)[0]
        if cell>=228*228 or cell in used:continue
        items.append(dict(key='pasture' if species==49 else 'goat',x=cell%228,z=cell//228,width=1,depth=1))
        used.add(cell)
    # Several tutorial towns were saved after a setup episode. Match the
    # actual saved objectives to the adventure, including goal-free episodes.
    count=struct.unpack('<I',save.chunks[129].data)[0]
    saved=[]
    for j in range(count):
        kind,a,b,c=struct.unpack_from('<4i',save.chunks[128].data,j*76)
        saved.append(dict(type=kind,a=a&65535,b=b&65535,c=c&65535))
    matches=[i for i,ep in enumerate(episodes) if ep['goals']==saved]
    if len(matches)!=1:raise ValueError(f'{path.name}: expected one matching episode, found {matches}')
    cities=save.chunks[7]
    markets={}
    for o in range(0,len(cities.data),cities.element_size):
        row=cities.data[o:o+cities.element_size]
        if any(row):
            markets[row[3]]=dict(buys=list(row[188:192]),sells=list(row[196:200]),favor=row[340])
    town=dict(episode=matches[0],funds=struct.unpack_from('<i',save.chunks[4].data,12)[0],year=abs(struct.unpack_from('<i',save.chunks[5].data)[0]),month=struct.unpack_from('<i',save.chunks[6].data)[0]%12,plots=items,roads=roads)
    return town,markets
