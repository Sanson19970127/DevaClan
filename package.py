from pathlib import Path

import json,hashlib,shutil,zipfile,argparse

from datetime import datetime



R=Path(__file__).resolve().parent

parser=argparse.ArgumentParser(description='Package the verified DevaClan build without installing it.')

parser.add_argument('--output',type=Path,default=R.parent)

args=parser.parse_args();out=args.output.resolve();out.mkdir(parents=True,exist_ok=True)

report=json.loads((R/'VALIDATION-REPORT.json').read_text('utf-8'))

version=json.loads((R/'manifest.json').read_text('utf-8'))['version_number']

assert report['version']==version



# Cover convention: 概念图/封面/<version>封面.png (or cover<version>/<version>)

cover_dir=R.parents[1]/'概念图'/'封面'

if cover_dir.is_dir():

    covers=[p for p in cover_dir.iterdir() if p.is_file() and p.suffix.lower() in ('.png','.webp','.jpg','.jpeg') and (version in p.stem) and ('封面' in p.stem or 'cover' in p.stem.lower())]

    if covers:

        cover=max(covers,key=lambda p:p.stat().st_mtime)

        from PIL import Image

        image=Image.open(cover).convert('RGB').resize((256,256),Image.LANCZOS)

        image.save(R/'icon.png','PNG',optimize=True)

        print(f'Cover: {cover}')



for key in ['build','combat_managed','content_runtime','localization','patch_metadata']:

 assert report[key]['passed'],f'{key} failed'

assert report['schema_and_content']['passed']

for path,digest in report['fingerprints'].items():

 assert hashlib.sha256((R/path).read_bytes()).hexdigest()==digest,f'Changed since validation: {path}'

data={p.stem:json.loads(p.read_text('utf-8'))[p.stem] for p in (R/'json').glob('*.json')}



# The master art directory is maintained by the artist between releases.

# Use it for every packaged texture; fall back to the project copy only for

# files that have not been added to the master directory yet.

master_candidates=[out/'textures',R.parents[1]/'发布母版'/'textures']

master_textures=next((p for p in master_candidates if p.is_dir()),None)

texture_root=master_textures if master_textures is not None else (R/'textures')

print(f'Textures: {texture_root}')



def texture_source(path):

    if path.startswith('textures/'):

        candidate=texture_root/path[len('textures/'):]

        if candidate.is_file():

            return candidate

    candidate=R/path

    return candidate if candidate.is_file() else None



entries={}

entries['DevaClan.dll']=R/'bin/Release/netstandard2.1/DevaClan.dll'

for p in (R/'json').glob('*.json'):

    entries[p.relative_to(R).as_posix()]=p



# Every sprite path must resolve, preferably from the master texture folder.

for s in data['sprites']:

    src=texture_source(s['path'])

    assert src is not None,s['path']

    entries[s['path']]=src



# Preserve any other non-texture resources referenced by content.

def paths(x):

 if isinstance(x,dict):

  for k,v in x.items():

   if k=='path' and isinstance(v,str):yield v

   else:yield from paths(v)

 elif isinstance(x,list):

  for v in x:yield from paths(v)

for p in paths(data):

    if p in entries:

        continue

    src=texture_source(p) if p.startswith('textures/') else (R/p if (R/p).is_file() else None)

    if src is not None:

        entries[p]=src



# Include already-prepared master textures even if they are not referenced yet

# (for example future alternate art or shared atlases).

texture_entries=[]

for p in sorted(texture_root.rglob('*')):

    if not p.is_file():

        continue

    rel=p.relative_to(texture_root).as_posix()

    arc='textures/'+rel

    if arc not in entries:

        entries[arc]=p

    texture_entries.append((entries[arc],arc))



payload=[(src,arc) for arc,src in entries.items()]

assert all(src.is_file() for src,_ in payload)



docs=['README.md','简介.txt','PATCH-0.5.1.md','BUILD.md','CONTENT-CATALOG.csv','美术素材替换清单.md','美术素材替换清单.csv','THIRD-PARTY-NOTICES.txt','LICENSE','VALIDATION-REPORT.json']

def archive(name,entries):
 p=out/name
 text_suffixes={'.md','.txt','.json','.py','.ps1','.cs','.csv','.cmd'}
 with zipfile.ZipFile(p,'w',zipfile.ZIP_DEFLATED,compresslevel=9) as z:
  for src,arc in sorted(entries,key=lambda x:x[1]):
   if src.suffix.lower() in text_suffixes:
    # Thunderstore rejects UTF-8 BOM in README; normalize every text file.
    z.writestr(arc,src.read_text('utf-8-sig').encode('utf-8'))
   else:
    z.write(src,arc)
 with zipfile.ZipFile(p) as z:assert z.testzip() is None
 print(str(p))
 return p

thunder=[(p,'plugins/DevaClan/'+arc) for p,arc in payload]+[(R/p,p) for p in docs+['manifest.json','icon.png']]

windows=[(p,'BepInEx/plugins/DevaClan/'+arc) for p,arc in payload]+[(R/p,p) for p in docs+['Install.cmd','InstallDevaClan.ps1']]

archives=[archive(f'DevaClan-{version}-Thunderstore.zip',thunder),archive(f'DevaClan-{version}-Windows.zip',windows)]

source=[]

for p in R.rglob('*'):

 if not p.is_file():continue

 rel=p.relative_to(R)

 if any(x in rel.parts for x in ['bin','obj','.git','__pycache__']):continue

 if rel.parts and rel.parts[0]=='textures':continue

 source.append((p,rel.as_posix()))

source += [(src,arc) for src,arc in payload if arc.startswith('textures/')]

archives.append(archive(f'DevaClan-{version}-source.zip',source))

ready=out/f'DevaClan-{version}-Thunderstore-ready'

assert ready.parent==out and ready!=R

if ready.exists():

 backup=out/f'DevaClan-{version}-Thunderstore-ready-before-{datetime.now():%Y%m%d-%H%M%S}'

 assert not backup.exists();ready.rename(backup)

ready.mkdir()

for src,arc in thunder:

 dst=ready/arc;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,dst)

(out/f'DevaClan-{version}-SHA256SUMS.txt').write_text(''.join(hashlib.sha256(p.read_bytes()).hexdigest()+'  '+p.name+'\n' for p in archives),'ascii')

print('Verified archives and ready directory. Game installation was not modified.')



