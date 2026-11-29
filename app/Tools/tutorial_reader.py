import struct, collections
import mapfile

def read(path,rules):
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
    items=[];used=set(); roads=[];palace=[];sanct=[]
    for n,tiles in plots.items():
        o=n*280
        if o+280>len(records) or records[o] not in (1,3):continue
        t=struct.unpack_from('<H',records,o+16)[0];key=byType.get(t)
        if not key:continue
        if key=='palace':palace+=tiles;continue
        if key=='temple' or key.startswith('god'):sanct.extend((idx,key) for idx in tiles);continue
        xs=[idx%228 for idx in tiles];zs=[idx//228 for idx in tiles]
        x,z=min(xs),min(zs);w,h=max(xs)-x+1,max(zs)-z+1
        if w>12 or h>12:continue
        level=t-2 if key=='house' else max(0,t-10) if key=='elite' else 0
        item=dict(x=x,z=z,key=key,width=w,depth=h,level=level,people=struct.unpack_from('<H',records,o+28)[0] if key in ('house','elite') else 0)
        items.append(item);used.update(tiles)
    def footprint(tiles,key):
        if not tiles:return
        xs=[idx%228 for idx in tiles];zs=[idx//228 for idx in tiles]
        items.append(dict(x=min(xs),z=min(zs),width=max(xs)-min(xs)+1,depth=max(zs)-min(zs)+1,key=key))
        used.update(tiles)
    footprint(palace,'palace')
    for key in set(k for _,k in sanct):footprint([i for i,k in sanct if k==key],key)
    for i,(flag,) in enumerate(struct.iter_unpack('<I',terrain)):
        if flag&64 and not flag&0x80000 and i not in used:roads.append(i)
    return dict(funds=struct.unpack_from('<i',save.chunks[4].data,12)[0],year=abs(struct.unpack_from('<i',save.chunks[5].data)[0]),month=struct.unpack_from('<i',save.chunks[6].data)[0]%12,plots=items,roads=roads)
