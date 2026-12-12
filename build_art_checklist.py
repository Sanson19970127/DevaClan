"""Build a human-readable art replacement checklist from the loaded content."""

import csv

import json

from collections import defaultdict

from pathlib import Path



from PIL import Image



ROOT = Path(__file__).resolve().parent

J = ROOT / "json"

T = ROOT / "textures"





def load(name):

    with open(J / name, encoding="utf-8-sig") as f:

        return json.load(f)





def ref(x):

    return x[1:] if isinstance(x, str) and x.startswith("@") else x





def zh(en):

    return en.get("chinese") or en.get("english") or ""





def en(en):

    return en.get("english") or en.get("chinese") or ""





sprites = {x["id"]: x["path"] for x in load("sprites.json")["sprites"]}

game_objects = {x["id"]: x for x in load("game_objects.json")["game_objects"]}

cards = {x["id"]: x for x in load("cards.json")["cards"]}

characters = {x["id"]: x for x in load("characters.json")["characters"]}

relics = {x["id"]: x for x in load("relics.json")["relics"]}

classes = load("classes.json")["classes"]

styles = {x["id"]: x for x in load("class_card_styles.json")["class_card_styles"]}

map_nodes = load("map_nodes.json")["map_nodes"]

huds = load("huds.json")["huds"]

statuses = load("status_effects.json")["status_effects"]

trigger_types = load("character_trigger_types.json")["character_trigger_types"]



rows = []





def add(category, item_id, cn, english, usage, path, note=""):

    if not path:

        return

    p = ROOT / path

    size = ""

    if p.is_file():

        try:

            with Image.open(p) as im:

                size = f"{im.width}x{im.height}"

        except Exception:

            size = "无法读取"

    rows.append({

        "类别": category,

        "内容ID": item_id,

        "中文名": cn,

        "English": english,

        "用途": usage,

        "文件路径": path.replace("\\\\", "/"),

        "当前尺寸": size,

        "替换注意": note,

    })





def go_sprite(go_id, field="sprite"):

    go = game_objects.get(ref(go_id))

    if not go:

        return None

    ext = go.get("extensions", {})

    for value in ext.values():

        if isinstance(value, dict) and field in value:

            return sprites.get(ref(value[field]))

    return None





for cid, c in cards.items():

    if c.get("card_art"):

        path = go_sprite(c["card_art"])

        add("卡牌原画", cid, zh(c.get("names", {})), en(c.get("names", {})),

            f"{c.get('card_type', 'card')} 卡面", path,

            "保持 512x512 或同比例；不要改文件名")



for uid, u in characters.items():

    if u.get("character_art"):

        path = go_sprite(u["character_art"])

        add("角色战斗立绘", uid, zh(u.get("names", {})), en(u.get("names", {})),

            "战斗单位立绘（可复用为卡面）", path,

            "保持透明背景与脚底锚点；建议 512x512 或更高")



for rid, r in relics.items():

    for field, usage in [("icon", "遗物/强化石主图标"), ("icon_small", "遗物/强化石小图标")]:

        if r.get(field):

            add("遗物/强化石图标", rid, zh(r.get("names", {})), en(r.get("names", {})),

                usage, sprites.get(ref(r[field])),

                "主图标 256x256，小图标通常 48x48；强化石必须同时检查主/小图标")



for cls in classes:

    for field, usage in [("small", "氏族小图标"), ("medium", "氏族图鉴中图标"),

                         ("large", "氏族大图标"), ("silhouette", "氏族剪影")]:

        if cls.get("icons", {}).get(field):

            add("氏族图标", cls["id"], zh(cls.get("titles", {})), en(cls.get("titles", {})),

                usage, sprites.get(ref(cls["icons"][field])), "保留透明通道")

    if cls.get("card_draft_icon"):

        add("氏族图标", cls["id"], zh(cls.get("titles", {})), en(cls.get("titles", {})),

            "卡牌抽取图标", sprites.get(ref(cls["card_draft_icon"])))

    style = styles.get(ref(cls.get("card_style")))

    if style:

        for field, usage in [("equipment_card_frame_sprite", "装备卡框"),

                             ("unit_card_frame_sprite", "单位卡框"),

                             ("room_card_frame_sprite", "房间卡框"),

                             ("spell_card_frame_sprite", "法术卡框")]:

            if style.get(field):

                add("卡框", style["id"], "天人卡框", "Deva frame", usage,

                    sprites.get(ref(style[field])), "504x588，保留透明区域")



for node in map_nodes:

    add("战旗/地图", node["id"], zh(node.get("titles", {})), en(node.get("titles", {})),

        "战旗地图图标", sprites.get(ref(node.get("map_icon"))))

    add("战旗/地图", node["id"], zh(node.get("titles", {})), en(node.get("titles", {})),

        "小地图图标", sprites.get(ref(node.get("minimap_icon"))))

    go = game_objects.get(ref(node.get("prefab")))

    if go:

        for key, value in go.get("extensions", {}).get("map_node_icon", {}).items():

            add("战旗/地图", node["id"], zh(node.get("titles", {})), en(node.get("titles", {})),

                "地图节点：" + key, sprites.get(ref(value)))



for hud in huds:

    add("UI/HUD", hud["id"], zh(hud.get("tooltip_titles", {})), en(hud.get("tooltip_titles", {})),

        "HUD 背景", sprites.get(ref(hud.get("background"))), "小号 HUD 背景 124x172")

    for i, icon in enumerate(hud.get("icons", [])):

        add("UI/HUD", hud["id"], zh(hud.get("tooltip_titles", {})), en(hud.get("tooltip_titles", {})),

            f"HUD 图标 {i + 1}", sprites.get(ref(icon)), "小号 HUD 图标约 72x88")



for s in statuses:

    if s.get("icon"):

        add("状态图标", s["id"], zh(s.get("names", {})), en(s.get("names", {})),

            "状态效果图标", sprites.get(ref(s["icon"])), "50x50，透明背景")



for t in trigger_types:

    if t.get("sprite"):

        add("触发图标", t["id"], zh(t.get("names", {})), en(t.get("names", {})),

            "角色触发图标", sprites.get(ref(t["sprite"])), "50x50")



# Anything in sprites.json not already listed: useful custom icons / placeholders.

known = {r["文件路径"] for r in rows}

for sid, path in sprites.items():

    if path.replace("\\\\", "/") not in known:

        add("其他/备用", sid, "", "", "未归类或备用素材", path,

            "当前未被主内容直接引用；替换前先确认用途")



# Mark 0.3.2+ new art explicitly.

new_art = {

    "textures/card_art/Indulgence.png": "0.3.2 新增“享乐”卡面",

    "textures/relic_art/BlissStoneIcon.png": "0.3.2 新增“极乐石”图标",

    "textures/relic_art/MindfulnessStoneIcon.png": "0.3.2 新增“正念石”图标",

}

for r in rows:

    r["是否新增/重点"] = "是" if r["文件路径"] in new_art else ""

    if r["文件路径"] in new_art:

        r["替换注意"] = (r["替换注意"] + "；" + new_art[r["文件路径"]]).strip("；")



# Stable ordering.

cat_order = ["卡牌原画", "角色战斗立绘", "遗物/强化石图标", "氏族图标", "卡框", "战旗/地图",

             "UI/HUD", "状态图标", "触发图标", "其他/备用"]

rows.sort(key=lambda r: (cat_order.index(r["类别"]) if r["类别"] in cat_order else 99,

                         r["内容ID"], r["文件路径"]))



csv_path = ROOT / "美术素材替换清单.csv"

with open(csv_path, "w", encoding="utf-8-sig", newline="") as f:

    writer = csv.DictWriter(f, fieldnames=["类别", "内容ID", "中文名", "English", "用途",

                                           "文件路径", "当前尺寸", "是否新增/重点", "替换注意"])

    writer.writeheader()

    writer.writerows(rows)



md_path = ROOT / "美术素材替换清单.md"

with open(md_path, "w", encoding="utf-8", newline="") as f:

    f.write("# 天人氏族美术素材替换清单\n\n")

    f.write("基于 0.5.1 内容生成。替换时保持原文件名与相对路径；改尺寸/锚点后必须重新进游戏检查卡面、立绘和图标。\n\n")

    f.write("## 新增/重点素材\n\n")

    f.write("| 用途 | 文件 | 当前尺寸 | 说明 |\n|---|---|---|---|\n")

    for r in rows:

        if r["是否新增/重点"] == "是":

            f.write(f"| {r['用途']} | `{r['文件路径']}` | {r['当前尺寸']} | {r['中文名']} / {r['English']} |\n")

    f.write("\n## 全量清单\n\n")

    f.write("| 类别 | 内容 ID | 中文名 | English | 用途 | 文件 | 当前尺寸 | 新增 |\n")

    f.write("|---|---|---|---|---|---|---|---|\n")

    for r in rows:

        f.write(f"| {r['类别']} | {r['内容ID']} | {r['中文名']} | {r['English']} | {r['用途']} | `{r['文件路径']}` | {r['当前尺寸']} | {r['是否新增/重点']} |\n")

    f.write("\n## 替换规则\n\n")

    f.write("1. 只替换 `textures/` 下的文件，不改 `json/sprites.json` 路径；否则需要同步改 JSON。\n")

    f.write("2. 卡面原画建议 512x512；角色立绘建议 512x512 或更大，保持透明背景和脚底锚点。\n")

    f.write("3. 遗物/强化石主图标 256x256，小图标 48x48；新增的极乐石/正念石当前主/小图标共用同一张图。\n")

    f.write("4. 卡框 504x588；氏族图标/剪影保留透明通道；HUD 背景 124x172，HUD 图标约 72x88。\n")

    f.write("5. 替换后至少检查：卡牌图鉴/手牌、战斗立绘、遗物栏、强化石商店、氏族选择、战旗地图、充能 HUD。\n")

    f.write("6. 新增卡/强化石重点：享乐、极乐石、正念石；原有卡重点可按 `是否新增/重点` 列筛选。\n")



print(f"wrote {csv_path} ({len(rows)} rows)")

print(f"wrote {md_path}")

