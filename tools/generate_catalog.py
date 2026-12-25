#!/usr/bin/env python3
"""Build Furina-Trader's baseline catalog from a local SPT 5.0.0 database.

This script is a development tool. The generated JSON files are committed, so
the mod never needs the game database at runtime. It only reads templates and
globals; it never writes to the game directory.

Usage:
    python tools/generate_catalog.py
    python tools/generate_catalog.py --data-dir "E:/.../SPT_Data/database" --out-dir Server/Data
"""

from __future__ import annotations

import argparse
import json
from pathlib import Path
from typing import Any, Iterable


REPO_ROOT = Path(__file__).resolve().parent.parent
DEFAULT_DATA_DIR = Path(r"E:\Escape From Takov\SPT_Runtime\SPT_Data\database")
DEFAULT_OUT_DIR = REPO_ROOT / "Server" / "Data"

# Fixed IDs. They were generated once and must stay stable so existing saves
# keep recognising the custom item and the traders after upgrades.
CUSTOM_SICC_TPL = "b6f0079070ece11c171acff9"
# The All-Keys SICC is sold by Rossi.
SICC_TRADER_ID = "bae2ba4b12f0eb254c80af7e"
ORIGINAL_SICC_TPL = "5d235bb686f77443f4331278"
RANDOM_LOOT_CONTAINER_NODE_TPL = "62f109593b54472778797866"

# Base classes from EFT 1.3.5.1 / SPT 5.0.0.
BASE_WEAPON = "5422acb9af1c889c16000029"
BASE_ARMOR = "5448e54d4bdc2dcc718b4568"
BASE_HEADWEAR = "5a341c4086f77401f2541505"
BASE_VEST = "5448e5284bdc2dcb718b4567"
BASE_KEY = "543be5e94bdc2df1348b4568"
AMMO_PACK_PARENT = "543be5cb4bdc2deb348b4568"
EQUIPMENT_BASES = {BASE_ARMOR, BASE_HEADWEAR, BASE_VEST}


def load_json(path: Path) -> Any:
    with path.open("r", encoding="utf-8") as handle:
        return json.load(handle)


def write_json(path: Path, payload: Any, *, pretty: bool = False) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    if pretty:
        text = json.dumps(payload, ensure_ascii=False, indent=2) + "\n"
    else:
        text = json.dumps(payload, ensure_ascii=False, separators=(",", ":")) + "\n"
    path.write_text(text, encoding="utf-8", newline="\n")


def ancestry(items: dict[str, dict[str, Any]], template_id: str) -> set[str]:
    """Return the template and all its ancestors (cycle-safe)."""
    chain: set[str] = set()
    current: str | None = template_id
    while current and current not in chain:
        chain.add(current)
        current = (items.get(current) or {}).get("_parent")
    return chain


class PriceBook:
    def __init__(
        self,
        prices: dict[str, Any],
        handbook: dict[str, Any],
    ) -> None:
        self.flea_like: dict[str, int] = {}
        for tpl, value in prices.items():
            if isinstance(value, (int, float)) and value > 0:
                self.flea_like[tpl] = int(value)
        self.handbook: dict[str, int] = {}
        for entry in (handbook.get("Items") or []):
            price = entry.get("Price")
            if isinstance(price, (int, float)) and price > 0:
                self.handbook[entry["Id"]] = int(price)

    def base_price(self, tpl: str) -> int | None:
        if tpl in self.flea_like:
            return self.flea_like[tpl]
        return self.handbook.get(tpl)


def build_preset_nodes(
    preset: dict[str, Any],
    price_book: PriceBook,
) -> tuple[list[dict[str, Any]], list[str]]:
    raw_items = preset.get("_items") or []
    problems: list[str] = []
    if not raw_items:
        return [], ["preset has no _items"]
    raw_root = raw_items[0]
    if raw_root.get("_id") != preset.get("_parent"):
        problems.append("first item id does not equal preset._parent")
    if raw_root.get("_tpl") != preset.get("_encyclopedia"):
        problems.append("first item template does not equal preset._encyclopedia")

    original_ids = [item.get("_id") for item in raw_items]
    if any(not item_id for item_id in original_ids):
        problems.append("preset contains an item without _id")
    if len(set(original_ids)) != len(original_ids):
        problems.append("preset contains duplicate item ids")
    id_to_index = {item_id: index for index, item_id in enumerate(original_ids)}

    nodes: list[dict[str, Any]] = []
    for index, raw in enumerate(raw_items):
        if index == 0:
            parent_index = -1
            slot = None
            upd = None  # Root update data (e.g. FireMode) must not leak into the shop.
        else:
            parent_original = raw.get("parentId")
            parent_index = id_to_index.get(parent_original, -1)
            if parent_index < 0:
                problems.append(f"child {raw.get('_id')} has unknown parent {parent_original}")
            slot = raw.get("slotId")
            upd = raw.get("upd") or None
        tpl = raw.get("_tpl")
        if not tpl:
            problems.append(f"node {index} has no _tpl")
        nodes.append(
            {
                "tpl": tpl,
                "slot": slot,
                "parent": parent_index,
                "upd": upd,
                "basePrice": price_book.base_price(tpl) if tpl else None,
            }
        )
    return nodes, problems


def find_keys(items: dict[str, dict[str, Any]]) -> list[str]:
    result: list[str] = []
    for tpl, template in items.items():
        if template.get("_type") != "Item":
            continue
        if BASE_KEY in ancestry(items, tpl):
            result.append(tpl)
    return sorted(result)


def build_locked_plate_nodes(
    template: dict[str, Any],
    price_book: PriceBook,
) -> list[dict[str, Any]]:
    """Build the implicit built-in plate children of a bare armour template.

    Only the first filter of each slot is considered, matching the baseline
    data layout used by the 5.0.0 client. Preset-covered armour already carries
    its plates and must not call this helper.
    """
    nodes: list[dict[str, Any]] = []
    for slot in (template.get("_props") or {}).get("Slots") or []:
        filters = (slot.get("_props") or {}).get("filters") or []
        if not filters:
            continue
        first = filters[0]
        if not isinstance(first, dict) or first.get("locked") is not True:
            continue
        plate_tpl = first.get("Plate")
        if not plate_tpl:
            continue
        nodes.append(
            {
                "tpl": plate_tpl,
                "slot": slot.get("_name"),
                "parent": 0,
                "upd": None,
                "basePrice": price_book.base_price(plate_tpl),
            }
        )
    return nodes


def build_ammo_pack_child(
    template: dict[str, Any],
    price_book: PriceBook,
) -> dict[str, Any] | None:
    """Build the first full ammo stack that belongs inside a baseline ammo pack."""
    stack_slot = ((template.get("_props") or {}).get("StackSlots") or [None])[0]
    if not isinstance(stack_slot, dict):
        return None
    filters = (stack_slot.get("_props") or {}).get("filters") or []
    if not filters:
        return None
    first = filters[0]
    if isinstance(first, list):
        ammo_tpl = first[0] if first else None
    elif isinstance(first, dict):
        allowed = first.get("Filter") or []
        ammo_tpl = allowed[0] if allowed else None
    else:
        ammo_tpl = None
    if not ammo_tpl:
        return None
    try:
        stack_count = int(stack_slot.get("_max_count") or 0)
    except (TypeError, ValueError):
        return None
    if stack_count <= 0:
        return None
    return {
        "tpl": ammo_tpl,
        "slot": stack_slot.get("_name") or "cartridges",
        "parent": 0,
        "upd": {"StackObjectsCount": stack_count},
        "basePrice": price_book.base_price(ammo_tpl),
    }


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--data-dir", type=Path, default=DEFAULT_DATA_DIR)
    parser.add_argument("--out-dir", type=Path, default=DEFAULT_OUT_DIR)
    args = parser.parse_args()

    data_dir: Path = args.data_dir
    out_dir: Path = args.out_dir
    templates_dir = data_dir / "templates"

    items = load_json(templates_dir / "items.json")
    prices = load_json(templates_dir / "prices.json")
    handbook = load_json(templates_dir / "handbook.json")
    globals_doc = load_json(data_dir / "globals.json")

    if CUSTOM_SICC_TPL in items:
        raise SystemExit(f"custom SICC id collides with an existing item: {CUSTOM_SICC_TPL}")
    if SICC_TRADER_ID in items:
        raise SystemExit(f"SICC trader id collides with an existing template: {SICC_TRADER_ID}")

    item_templates = {
        tpl: template for tpl, template in items.items() if template.get("_type") == "Item"
    }
    node_count = len(items) - len(item_templates)
    price_book = PriceBook(prices, handbook)

    no_prefab: list[str] = []
    eligible: list[str] = []
    for tpl, template in item_templates.items():
        prefab = (template.get("_props") or {}).get("Prefab") or {}
        path = prefab.get("path")
        if isinstance(path, str) and path.strip():
            eligible.append(tpl)
        else:
            no_prefab.append(tpl)
    eligible.sort()
    eligible_set = set(eligible)

    weapon_tpls = {tpl for tpl in items if BASE_WEAPON in ancestry(items, tpl)}
    equipment_tpls = {
        tpl for tpl in items if ancestry(items, tpl) & EQUIPMENT_BASES
    }

    raw_presets = globals_doc.get("ItemPresets") or {}
    if isinstance(raw_presets, list):
        raw_presets = {entry.get("_id"): entry for entry in raw_presets}
    default_presets: dict[str, dict[str, Any]] = {}  # root tpl -> preset
    weapon_preset_count = 0
    equipment_preset_count = 0
    armor_roots_with_inserted_plates = 0
    locked_plate_nodes_inserted = 0
    ammo_packs_filled = 0
    ammo_nodes_inserted = 0
    other_default_presets = 0
    for preset in raw_presets.values():
        root_tpl = preset.get("_encyclopedia")
        if not root_tpl:
            continue
        if root_tpl in weapon_tpls:
            kind = "weapon"
        elif root_tpl in equipment_tpls:
            kind = "equipment"
        else:
            other_default_presets += 1
            continue
        if root_tpl in default_presets:
            raise SystemExit(f"two default presets share root template {root_tpl}")
        if root_tpl not in eligible_set:
            raise SystemExit(f"default preset root is not an eligible Item: {root_tpl}")
        default_presets[root_tpl] = {"preset": preset, "kind": kind}
        if kind == "weapon":
            weapon_preset_count += 1
        else:
            equipment_preset_count += 1

    listings: list[dict[str, Any]] = []
    preset_problems: list[str] = []
    unpriced_roots = 0
    unpriced_composites = 0
    missing_prices: set[str] = set()
    for root_tpl in eligible:
        root_price = price_book.base_price(root_tpl)
        if root_tpl in default_presets:
            nodes, problems = build_preset_nodes(default_presets[root_tpl]["preset"], price_book)
            if problems:
                preset_problems.extend(f"{root_tpl}: {problem}" for problem in problems)
            for node in nodes:
                if node["basePrice"] is None:
                    missing_prices.add(node["tpl"])
        else:
            nodes = [
                {
                    "tpl": root_tpl,
                    "slot": None,
                    "parent": -1,
                    "upd": None,
                    "basePrice": root_price,
                }
            ]
            if root_tpl in equipment_tpls:
                extra_nodes = build_locked_plate_nodes(item_templates[root_tpl], price_book)
                if extra_nodes:
                    nodes.extend(extra_nodes)
                    armor_roots_with_inserted_plates += 1
                    locked_plate_nodes_inserted += len(extra_nodes)
            elif item_templates[root_tpl].get("_parent") == AMMO_PACK_PARENT:
                ammo_node = build_ammo_pack_child(item_templates[root_tpl], price_book)
                if ammo_node is not None:
                    nodes.append(ammo_node)
                    ammo_packs_filled += 1
                    ammo_nodes_inserted += 1
        if any(node["basePrice"] is None for node in nodes):
            if len(nodes) > 1:
                unpriced_composites += 1
            else:
                unpriced_roots += 1
        listings.append({"tpl": root_tpl, "nodes": nodes})

    if preset_problems:
        raise SystemExit("preset validation failed:\n  " + "\n  ".join(preset_problems[:20]))
    keys = find_keys(items)
    sicc_price = price_book.base_price(ORIGINAL_SICC_TPL)
    if sicc_price is None:
        raise SystemExit("original SICC has no baseline price")
    non_1x1_keys: list[str] = []
    for key_tpl in keys:
        props = item_templates[key_tpl].get("_props") or {}
        if props.get("Width") != 1 or props.get("Height") != 1:
            # The baseline contains one 1x2 key (item_key_labyrinth_torch). It
            # still has to be granted; the one-shot grant does not depend on a
            # 25-cell grid.
            non_1x1_keys.append(key_tpl)

    complete_listings = sum(
        1 for listing in listings if all(node["basePrice"] is not None for node in listing["nodes"])
    )
    catalog = {
        "schemaVersion": 1,
        "source": "SPT 5.0.0 baseline items.json / prices.json / handbook.json / globals.json",
        "counts": {
            "templatesTotal": len(items),
            "itemTemplates": len(item_templates),
            "nodeTemplates": node_count,
            "excludedNoPrefab": len(no_prefab),
            "eligibleItems": len(eligible),
            "eligibleWithoutPrice": sum(
                1 for tpl in eligible if price_book.base_price(tpl) is None
            ),
            "catalogListings": len(listings),
            "listingsWithCompleteBasePrice": complete_listings,
            "defaultPresets": len(default_presets),
            "weaponPresets": weapon_preset_count,
            "equipmentPresets": equipment_preset_count,
            "armorRootsWithInsertedPlates": armor_roots_with_inserted_plates,
            "lockedPlateNodesInserted": locked_plate_nodes_inserted,
            "ammoPacksFilled": ammo_packs_filled,
            "ammoNodesInserted": ammo_nodes_inserted,
            "otherDefaultPresetsIgnored": other_default_presets,
            "unpricedSingleRoots": unpriced_roots,
            "unpricedCompositeRoots": unpriced_composites,
            "presetNodesWithoutBasePrice": len(missing_prices),
            "presetNodesWithoutBasePriceIds": sorted(missing_prices),
            "keys": len(keys),
            "keysNotOneByOne": len(non_1x1_keys),
            "keysNotOneByOneIds": sorted(non_1x1_keys),
            "priceSheetEntries": len(prices),
            "handbookEntries": len(handbook.get("Items") or []),
        },
        "listings": listings,
    }
    write_json(out_dir / "catalog.json", catalog)
    write_json(
        out_dir / "sicc-keys.json",
        {
            "templateId": CUSTOM_SICC_TPL,
            "originalTemplateId": ORIGINAL_SICC_TPL,
            "parentTemplateId": RANDOM_LOOT_CONTAINER_NODE_TPL,
    "traderId": SICC_TRADER_ID,
            "basePrice": sicc_price,
            "keyCount": len(keys),
            "keys": keys,
        },
        pretty=True,
    )

    print(json.dumps(catalog["counts"], ensure_ascii=False, indent=2))
    print(f"wrote {out_dir / 'catalog.json'} ({ (out_dir / 'catalog.json').stat().st_size } bytes)")
    print(f"wrote {out_dir / 'sicc-keys.json'} ({ (out_dir / 'sicc-keys.json').stat().st_size } bytes)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
