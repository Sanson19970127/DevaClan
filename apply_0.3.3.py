import json
from pathlib import Path

ROOT = Path(__file__).resolve().parent
J = ROOT / "json"


def load(name):
    with open(J / name, encoding="utf-8-sig") as f:
        return json.load(f)


def save(name, data):
    with open(J / name, "w", encoding="utf-8", newline="\n") as f:
        json.dump(data, f, ensure_ascii=False, indent=2)
        f.write("\n")


def by_id(items, item_id):
    return next(x for x in items if x.get("id") == item_id)


data = {p.name: load(p.name) for p in J.glob("*.json")}

# ---- cards -------------------------------------------------------------
card_list = data["cards.json"]["cards"]
mantra = by_id(card_list, "Mantra")
mantra["cost"] = 0
mantra["pools"] = ["MegaPool"]

indulgence = by_id(card_list, "Indulgence")
indulgence.update({
    "names": {"english": "Indulgence", "chinese": "享乐"},
    "cost": 1,
    "rarity": "common",
    "targets_room": True,
    "targetless": False,
    "effects": ["@IndulgenceKarma"],
    "pools": ["StarterCardsOnly"],
    "traits": [],
    "descriptions": {
        "english": "Give a friendly unit [sanson.DevaClan_karmergy] 1.",
        "chinese": "令一个友方单位获得[sanson.DevaClan_karmergy]1。",
    },
    "lore_tooltips": [{
        "english": "Long thwarted in his pursuit of perfect order, Mara poshin has lost the drive that once defined him as a creator. Like other celestial beings, he cast aside the precepts he once upheld and surrendered to the pleasures of the senses, using them to mask the emptiness and anxiety gnawing at his heart.",
        "chinese": "由于在探寻完美秩序的道路上长期受阻，魔罗波旬已经失去了身为创造者的进取之心。像其他天人一样，他放弃了自己过去遵守的戒律，沉迷于声色带来的快感之中，以此来掩饰自己内心的空虚与忧虑。",
    }],
})
card_list[:] = [c for c in card_list if c["id"] != "CasualCreation"]
collective = by_id(card_list, "CollectiveRites")
collective["effects"] = ["@CollectiveRitesEvoke", "@CollectiveRitesEffect"]

# ---- characters --------------------------------------------------------
char_list = data["characters.json"]["characters"]
vajra = by_id(char_list, "Vajra")
vajra["attack_damage"] = 180
vajra["starting_status_effects"] = [{"status": "restricted", "count": 1}]
vajra.pop("can_attack", None)

mara = by_id(char_list, "Mara")
mara.pop("ability", None)
mara["names"] = {"english": "Mara poshin", "chinese": "“魔罗”波旬"}

guard = by_id(char_list, "GuardConstruct")
guard["triggers"] = ["@GuardRevenge"]

# ---- effects -----------------------------------------------------------
effect_list = data["effects.json"]["effects"]
effect_list[:] = [e for e in effect_list if e["id"] != "IndulgenceHealth"]
by_id(effect_list, "IndulgenceKarma")["param_status_effects"] = [
    {"status": "@karmergy", "count": 1}
]
revenge = by_id(effect_list, "RevengeCharge")
revenge["name"] = "@CardEffectGuardCharge"
revenge["target_mode"] = "self"
revenge["target_team"] = "monsters"

if not any(e["id"] == "CollectiveRitesEvoke" for e in effect_list):
    effect_list.append({
        "id": "CollectiveRitesEvoke",
        "name": "@CardEffectEvokeRoom",
        "target_mode": "room",
        "target_team": "monsters",
        "param_int": 0,
    })

# ---- classes -----------------------------------------------------------
mara_champion = next(c for c in data["classes.json"]["classes"][0]["champions"] if c["id"] == "MaraChampion")
mara_champion["starter_card"] = "@Indulgence"

# ---- text --------------------------------------------------------------
def fix_text(s):
    if not isinstance(s, str):
        return s
    s = s.replace("Mara Papiyas", "Mara poshin")
    s = s.replace("Mara Podian", "Mara poshin")
    s = s.replace("Maraposhin", "Mara poshin")
    s = s.replace("Papiyas’s", "Mara’s")
    s = s.replace("Papiyas's", "Mara's")
    s = s.replace("Papiyas’", "Mara’s")
    s = s.replace("Papiyas'", "Mara's")
    s = s.replace("Papiyas", "poshin")
    s = s.replace("Podian", "poshin")
    s = s.replace("波甸", "波旬")
    return s


def walk(o):
    if isinstance(o, dict):
        return {k: walk(v) for k, v in o.items()}
    if isinstance(o, list):
        return [walk(v) for v in o]
    return fix_text(o)

for name, obj in data.items():
    save(name, walk(obj))

for p in J.glob("*.json"):
    text = p.read_text(encoding="utf-8")
    assert "波甸" not in text, p
    assert "Papiyas" not in text, p
    assert "Podian" not in text, p

print("Applied 0.3.3 balance changes.")
