from pathlib import Path
import json, sys, re
import jsonschema
from content_io import load_content, section_identity
R=Path(__file__).resolve().parent
data=load_content(R/'json')
schema=json.loads((R/'schema-0.8.2.json').read_text('utf-8-sig'))
resolver=jsonschema.RefResolver(base_uri='',referrer=schema,store={})
errors=[]
for e in jsonschema.Draft7Validator(schema,resolver=resolver).iter_errors({k:v for k,v in data.items() if k!='huds'}):
    errors.append(f'{list(e.absolute_path)}: {e.message[:350]}')
allids={o['id'] for arr in data.values() for o in arr if 'id' in o}
code='\n'.join(p.read_text('utf-8') for p in (R/'src').glob('*.cs'))
classes=set(re.findall(r'class\s+(\w+)',code))
def scan(o,path=''):
    if isinstance(o,dict):
        if 'mod_reference' in o:return
        for k,v in o.items():
            if k=='path' and isinstance(v,str) and not (R/v).is_file():errors.append('Missing art '+v)
            if k in ('names','descriptions','titles','tooltip_texts','tooltip_titles','card_tooltips','character_tooltips','texts') and isinstance(v,dict) and ('english' not in v or 'chinese' not in v):errors.append('Missing translation '+path+'.'+k)
            scan(v,path+'.'+k)
    elif isinstance(o,list):
        for i,v in enumerate(o):scan(v,f'{path}[{i}]')
    elif isinstance(o,str) and o.startswith('@') and o[1:] not in allids|classes:errors.append('Unresolved '+path+': '+o)
scan(data)
for kind,items in data.items():
    ids=[section_identity(kind,i) for i in items]
    if len(ids)!=len(set(ids)):errors.append('Duplicate IDs in '+kind)
for e in data['effects']:
    if e['name'] in ('@CardEffectDeva','@CardEffectDevaExorcise'):errors.append('Retired universal effect '+e['id'])
    if e['name'] in ('CardEffectAddStatusEffect','@CardEffectOtherAllyStatus'):
        assert e.get('param_int',0)==0, e['id']+' must always apply (native param_int is chance)'
for c in data['cards']:
    if not c.get('effects'):errors.append('Empty card effect '+c['id'])
assert len(data['relics'])==13
assert len([c for c in data['cards'] if c.get('card_type')=='room'])==3
assert len([c for c in data['cards'] if c.get('card_type')=='equipment'])==3
assert len(data['classes'][0]['champions'])==2
assert len([c for c in data['cards'] if c.get('pools')==['UnitsAllBanner','@DevaBannerPool']])==9
characters={c['id']:c for c in data['characters']}
tokens={'Perfect1','Perfect2','Perfect3','Giant'}
for id in tokens:
    assert {'status':'cardless','count':1} in characters[id]['starting_status_effects'], id+' must be cardless'
assert not any(s['status']=='cardless' for s in characters['NayutaConstruct']['starting_status_effects']), 'Starter must remain a normal card'
random_ids=set(re.findall(r'"([^"\n]+)"', re.search(r'RandomConstructs\s*=\s*\{([^}]+)',code).group(1)))
assert random_ids=={'GuardConstruct','ResonanceConstruct','EmberConverter','AttackConstruct'}, 'Random pool must contain four eligible Constructs'
assert not random_ids.intersection(tokens|{'NayutaConstruct','Mara','Nayuta'})
effects={e['id']:e for e in data['effects']}
cards={c['id']:c for c in data['cards']}
relics={r['id']:r for r in data['relics']}
assert relics['SingingBowl']['relic_effects']==['@Marker'], 'Bowl must not attach upgrades to cards'
assert relics['SingingBowl']['descriptions']['chinese']=='一个友方角色使用主动能力后，使其获得+3/+3。'
assert not {'BowlUpgrade','BowlIncant','BowlEffect','IncantGrowth'}.intersection(allids), 'Remove obsolete global spell trigger'
assert next(s for s in data['status_effects'] if s['id']=='temporary')['display_category']=='persistent'
chant=effects['ChantEffect']
assert chant['name']=='@CardEffectOtherAllyStatus' and chant['target_mode']=='drop_target_character' and chant['target_team']=='monsters'
assert chant['param_status_effects'][0]['count']==2
assert cards['Chant']['targetless'] is False and cards['Chant']['targets_room'] is True
assert cards['Chant']['cooldown']==2 and cards['Chant']['can_ability_target_other_floors'] is False
assert {s['status'] for s in characters['Idaten']['starting_status_effects']}=={'ambush','burst'}
assert not any(s.get('status')=='haste' for s in characters['Idaten']['starting_status_effects'])
for cid in ['Perfect1','Perfect2','Perfect3']:
    assert {'status':'@temporary','count':1} in characters[cid]['starting_status_effects']
assert cards['NayutaConstruct']['pools']==['StarterCardsOnly'], 'NayutaConstruct must remain a starter card'
assert cards['Indulgence']['pools']==['StarterCardsOnly'], 'Indulgence must be the Mara starter card'
assert cards['Mantra']['pools']==['MegaPool'] and cards['Mantra']['cost']==1, 'Mantra must be a 1-cost normal spell'
assert cards['Asceticism']['cost']==3, 'Asceticism must cost 3'
assert data['classes'][0]['champions'][0]['starter_card']=='@Indulgence'
upgrades={u['id']:u for u in data['upgrades']}
assert cards['SoulBackup']['cost']==1
assert upgrades['SoulBackupUpgrade']['bonus_damage']==10 and upgrades['SoulBackupUpgrade']['bonus_hp']==10
assert effects['MantraEffect']['param_status_effects']==[{'status':'@karmergy','count':1}]
assert effects['AsceticismEffect']['param_status_effects']==[{'status':'@karmergy','count':3}]
assert cards['CollectiveRites']['effects']==['@CollectiveRitesEffect']
assert effects['RevengeCharge']['name']=='@CardEffectGuardCharge'
assert effects['AsuraArenaAttach']['target_ignore_bosses'] is True
assert effects['AsuraArenaAttach']['target_team']=='heroes'
for trigger in data['character_triggers']:
    if trigger['id'].startswith('NayutaRecreateSummon'):
        assert 'directly in front' in trigger['descriptions']['english'] and '在自身紧邻身前' in trigger['descriptions']['chinese']
        assert '20/20' not in trigger['descriptions']['chinese'] and '20/20' not in trigger['descriptions']['english']
assert characters['Giant']['size']==2 and characters['Giant']['attack_damage']==20 and characters['Giant']['health']==20
assert characters['Giant']['hide_in_logbook'] is True and cards['Giant']['hide_in_logbook'] is True
assert '不含' not in cards['Creation']['descriptions']['chinese'] and 'Excludes' not in cards['Creation']['descriptions']['english']
assert 'descriptions' not in cards['GuardConstruct']
assert '主动能力' not in cards['MeditationChamber']['descriptions']['chinese'] and 'Ability' not in cards['MeditationChamber']['descriptions']['english']
upgrades={u["id"]:u for u in data["upgrades"]}
statuses={s["id"]:s for s in data["status_effects"]}
for level, all_buff, enchant_bonus in [(1,2,5),(2,4,10),(3,6,15)]:
    assert effects['NayutaSwarmEvoke%dEffect'%level]['param_int']==all_buff
    e=effects['NayutaSwarmEnchant%dEffect'%level]
    assert e['name']=={'id':'@CardEffectEnchant','mod_reference':'Conductor'}
    assert e['target_subtype']=='@Construct'
    assert e['param_status_effects']==[{'status':'@NayutaSwarmAura%d'%level,'count':1}]
    t=next(x for x in data['character_triggers'] if x['id']=='NayutaSwarmEvoke%d'%level)
    assert t['effects']==['@NayutaSwarmEvoke%dEffect'%level]
    et=next(x for x in data['character_triggers'] if x['id']=='NayutaSwarmEnchant%d'%level)
    assert et['effects'][0]=='@NayutaSwarmEnchant%dEffect'%level
    assert et['trigger']=={'id':'@AfterSpawnBetterEnchant','mod_reference':'Conductor'}
    aura=statuses['NayutaSwarmAura%d'%level]
    assert aura['param_int']==enchant_bonus and aura['is_stackable'] is False
    if level>=2:
        assert any(x['status']=='ambush' for i in et['effects'] for x in effects[i.lstrip('@')].get('param_status_effects',[]))
    if level>=3:
        assert any(x['status']=='multistrike' for i in et['effects'] for x in effects[i.lstrip('@')].get('param_status_effects',[]))
# Siren: room-wide daze + root, CD2, one custom effect applies both
assert cards['SirenSong']['cooldown']==2 and cards['SirenSong']['targetless'] is True
assert cards['SirenSong']['effects']==['@SirenSongEffect']
assert effects['SirenSongEffect']['name']=='@CardEffectSirenSong'
assert effects['SirenSongEffect']['target_mode']=='room' and effects['SirenSongEffect']['target_team']=='heroes'
assert [s['status'] for s in effects['SirenSongEffect']['param_status_effects']]==['dazed','rooted']
assert 'effect0.status1.power' in cards['SirenSong']['descriptions']['chinese']
# Vajra Slay reduces its own ability cooldown
assert '@VajraSlay' in characters['Vajra']['triggers']
vslay=next(x for x in data['character_triggers'] if x['id']=='VajraSlay')
assert vslay['trigger']=='on_kill' and vslay['effects']==['@VajraSlayCooldown']
assert effects['VajraSlayCooldown']['name']=='@CardEffectGainCharge' and effects['VajraSlayCooldown']['param_int']==1
assert next(u for u in data['upgrades'] if u['id']=='EssenceVajra')['bonus_size']==2
# Banner unit swap
assert 'SubtypesData_BannerUnit' in characters['AttackConstruct']['subtypes'] and cards['AttackConstruct']['pools']==['UnitsAllBanner','@DevaBannerPool']
assert 'SubtypesData_BannerUnit' not in characters['RitualTechnician']['subtypes'] and cards['RitualTechnician']['pools']==['MegaPool']
# Double-stack eligibility: all normal spells except sacrifice spells and the room ability
for cid in ['Mantra','Creation','Restart','Exorcise','Asceticism','Nirvana','Protect','Hologram','Purify','SixRealms','Debauchment']:
    assert '@KarmergyZero' in cards[cid]['effects'], cid
for cid in ['Liberation','Format']:
    assert '@KarmergyZero' not in cards[cid]['effects'], cid
assert effects['KarmergyZero']['target_mode']=='room' and effects['KarmergyZero']['param_status_effects']==[{'status':'@karmergy','count':0}]
purify=cards['Purify']; assert purify['effects']==['@PurifySilence','@PurifyDamage','@KarmergyZero']
assert effects['PurifySilence']['name']=='CardEffectAddStatusEffect' and effects['PurifySilence']['param_status_effects']==[{'status':'silenced','count':1}] and effects['PurifyDamage']['name']=='CardEffectDamage' and effects['PurifyDamage']['param_int']==5
assert 'effect1.power' in purify['descriptions']['english'] and 'effect1.power' in purify['descriptions']['chinese']
assert '@Permafrost' in cards['SixRealms']['traits'] and '@Retain' not in cards['SixRealms']['traits']
assert effects['ExorciseEffect']['name']=='CardEffectDamage' and effects['ExorciseCharge']['param_int']==1
assert cards['Exorcise']['triggers']==['@ExorciseSlay']
slay=next(t for t in data['card_triggers'] if t['id']=='ExorciseSlay')
assert slay['trigger']=='on_kill' and slay['effects']==['@ExorciseCharge']
assert not cards['ChargedSpear'].get('descriptions') and not cards['AsuraDrive'].get('descriptions')
assert 'Samadhi' not in cards and 'SamadhiEffect' not in effects
assert cards['Debauchment']['cost']==2 and cards['Debauchment']['rarity']=='uncommon'
assert cards['Debauchment']['effects']==['@DebauchmentEffect','@KarmergyZero']
assert effects['DebauchmentEffect']['name']=='@CardEffectDebauchment'
assert effects['DebauchmentEffect']['param_status_effects']==[{'status':'@karmergy','count':4}]
assert '纵欲' in cards['Debauchment']['names']['chinese']
assert upgrades['MaraAsura2']['bonus_damage']==10
assert effects['MaraAsuraSlay2Effect']['param_int']==1
assert cards['Anoint']['effects']==['@AnointEffect','@AnointConvert']
assert cards['HeavenlyWrath']['effects']==['@HeavenlyWrathEffect','@HeavenlyWrathAttack']
assert cards['AsuraSecret']['effects']==['@AsuraSecretEffect','@AsuraSecretDaze']
replacements={r['key'] for r in data.get('replacement_texts',[])} | {s['id'] for s in data['status_effects'] if s.get('replacement_texts')}
for key in re.findall(r'\[\.sanson\.DevaClan_([^\]]+)\]',json.dumps(data)):
    assert key in replacements, 'Unregistered keyword '+key
dynamic_cards={'Mantra':'effect0.status0.power','Chant':'effect0.status0.power','SirenSong':'effect0.status0.power','Nectar':'effect0.status0.power','Exorcise':'effect0.power','Asceticism':'effect0.status0.power','Feast':'effect0.status0.power','Anoint':'effect0.status0.power','BookOfRebirth':'effect0.status0.power','HeavenlyWrath':'effect0.status0.power','Purify':'effect1.power','SixRealms':'effect0.power','Debauchment':'effect0.status0.power'}
for cid,token in dynamic_cards.items():
    assert token in cards[cid].get('descriptions',{}).get('english',''), f'{cid} missing dynamic text token'
upgrades={u['id']:u for u in data['upgrades']}
assert effects['AnointConvert']['param_int']==2
assert '+2/+2' in cards['Anoint']['descriptions']['chinese']
assert cards['HeavenlyWrath']['cost']==5
assert effects['ExorciseEffect']['target_team']=='both'
assert characters['ChargeGunner']['attack_damage']==20 and 'SubtypesData_BannerUnit' in characters['ChargeGunner']['subtypes']
assert 'SubtypesData_BannerUnit' not in characters['Idaten']['subtypes'] and cards['Idaten']['pools']==['MegaPool']
assert {'status':'burst','count':3} in characters['Idaten']['starting_status_effects']
assert not characters['AsuraSwordsman']['starting_status_effects'] and effects['AsuraSlashEffect']['name']=='@CardEffectSweepingAttack'
assert {'status':'restricted','count':1} in characters['Vajra']['starting_status_effects'] and characters['Vajra']['attack_damage']==180
assert '@GuardRevenge' in characters['GuardConstruct']['triggers']
assert 'ability' not in characters['Mara'] and 'CasualCreation' not in cards
assert cards['Mara']['names']['english']=='Mara poshin'
for level in range(1,4):
    u=upgrades['NayutaServer'+str(level)]
    assert u['bonus_damage']==5*level and u['bonus_hp']==0
    assert {'status':'multistrike','count':1} in u['status_effect_upgrades']
    if level>1: assert '@MaraAsuraSlay'+str(level-1) in u['trigger_upgrades']
    assert f'+{level}/+1' in cards['Improve'+str(level)]['descriptions']['chinese']
    assert upgrades['MaraCreator'+str(level)]['ability_upgrade']=='@PerfectCreation'+str(level)
assert next(x for x in data['status_effects'] if x['id']=='retention')['display_category']=='persistent'
assert all(upgrades['MaraLiberation'+str(i)]['status_effect_upgrades']==[{'status':'@retention','count':1}] for i in range(1,4))
assert not {'Isolation','Firewall'} & cards.keys() and 'Firewall' not in characters
assert cards['Indulgence']['cost']==1 and cards['Indulgence']['rarity']=='common'
assert cards['Indulgence']['effects']==['@IndulgenceKarma']
assert effects['IndulgenceKarma']['param_status_effects']==[{'status':'@karmergy','count':1}]
assert 'IndulgenceHealth' not in effects
assert upgrades['CreationCostReduction']['cost_reduction']==1
assert relics['BlissStone']['type']=='enhancer' and relics['MindfulnessStone']['type']=='enhancer'
assert upgrades['BlissStoneUpgrade']['trigger_upgrades']==['@SinnerSummon']
assert upgrades['MindfulnessStoneUpgrade']['filters']==['@MindfulnessMask']
assert not any(old in json.dumps(data,ensure_ascii=False) for old in ['波甸','Papiyas','Podian','Marobhodi','Bhodi'])
# --- DivineWar / Conductor essence contract -------------------------------
# DivineWar rebuilds its own CardUpgradeData from the Conductor-registered
# upgrade and rejects anything it cannot reproduce (see
# DivineWar.ExternalEssenceUpgrade.Unavailable). Keep designs inside that set,
# otherwise the temple shows "unsupported" instead of the essence.
ESSENCE_FORBIDDEN={
    'filters','remove_upgrades','remove_trait_upgrades','room_ability_upgrade',
    'bonus_unhealed_hp','x_cost_reduction','bonus_heal','restrict_size_to_room_capacity',
    'restrict_to_room_capacity','bonus_equipment','bonus_upgrade_slot_count',
    'upgrade_will_be_scaled_by_non_magic_power_trait','is_region_run_upgrade',
    'is_unique','exclude_from_clones','skip_default_status_effect_notification',
}
def unref(v):return v[1:] if isinstance(v,str) and v.startswith('@') else v
essence_list=data.get('essences',[])
essence_upgrades={u['id']:u for u in data['upgrades']}
trigger_ids={t['id'] for t in data['character_triggers']}
local_statuses={s['id'] for s in data['status_effects']}
donors=[unref(e['character']) for e in essence_list]
if len(donors)!=len(set(donors)):errors.append('Duplicate essence donor character')
for e in essence_list:
    donor=unref(e['character']);upid=unref(e['upgrade'])
    if donor not in characters:errors.append('Essence donor is not a character: '+donor)
    elif any(s['status']=='cardless' for s in characters[donor]['starting_status_effects']):
        errors.append('Essence donor is cardless and cannot be sacrificed: '+donor)
    if upid not in essence_upgrades:errors.append('Essence upgrade missing: '+upid);continue
    u=essence_upgrades[upid]
    for field in sorted(ESSENCE_FORBIDDEN & set(u)):
        errors.append(f'{upid}: {field} is unsupported by DivineWar')
    if u.get('bonus_size',0)<0:errors.append(upid+': DivineWar rejects negative bonus_size')
    if u.get('ability_upgrade'):
        ab=unref(u['ability_upgrade'])
        if ab not in cards:errors.append(f'{upid}: ability_upgrade card missing: {ab}')
        elif 'cooldown' not in cards[ab]:errors.append(f'{upid}: ability_upgrade must reference an ability card: {ab}')
        elif cards[ab].get('card_type')!='spell':errors.append(f'{upid}: ability_upgrade must be a spell-shaped ability card: {ab}')
    for s in u.get('status_effect_upgrades',[]):
        if s.get('status','').startswith('@') and unref(s['status']) not in local_statuses:
            errors.append(f'{upid}: unknown status {s["status"]}')
    for t in u.get('trigger_upgrades',[]):
        if unref(t) not in trigger_ids:errors.append(f'{upid}: unknown trigger {t}')
    if not any(k in u for k in ('bonus_damage','bonus_hp','bonus_size','status_effect_upgrades','trait_upgrades','trigger_upgrades','card_trigger_upgrades','room_modifier_upgrades','ability_upgrade')):
        errors.append(upid+': essence has no effect')
# Conductor.UnitEssenceProcessor resolves each reference with
# ReferencedObject.ToId(pluginKey, template) => "<key>-<template>-<id>" for @refs,
# then looks the id up in the CharacterData / CardUpgradeData registers.
MOD_KEY='sanson.DevaClan'
def form_id(template,ident):return MOD_KEY+'-'+template+'-'+ident
def resolve(template,ref):
    if isinstance(ref,str) and ref.startswith('@'):return form_id(template,ref[1:])
    return ref
character_registry={form_id('Character',c['id']) for c in data['characters']}
upgrade_registry={form_id('Upgrade',u['id']) for u in data['upgrades']}
for e in essence_list:
    if resolve('Character',e['character']) not in character_registry:
        errors.append('Conductor cannot resolve essence donor: '+str(e['character']))
    if resolve('Upgrade',e['upgrade']) not in upgrade_registry:
        errors.append('Conductor cannot resolve essence upgrade: '+str(e['upgrade']))

print('\n'.join(errors) if errors else 'PASS: schema, local references, bilingual text, artwork, effect handlers and 0.5.1 balance contracts.')
(R/'validation.json').write_text(json.dumps({'passed':not errors,'errors':errors,'counts':{k:len(v) for k,v in data.items()}},ensure_ascii=False,indent=2),'utf-8')
sys.exit(bool(errors))
