# GarageX — Item / UOM — Design v1.0

วันที่: 2026-10-09
Scope: เติมแบบออกแบบสินค้าและหน่วยตามคำขอ; fields/conversion/tracking policies ยัง Proposed
Inventory owns item/units/balances/valuation; ไม่เปลี่ยน costing method ที่ยังไม่ยืนยัน

## Rules

| ID | กฎ |
| --- | --- |
| ITEM-UOM-001 | item code unique ในบริษัท stable ItemId; barcode uniqueness/scope เป็น policy แยก |
| ITEM-UOM-002 | หนึ่ง base unit ต่อ item; quantity/movement/reservation ใช้ฐานเดียวและ historical snapshots |
| ITEM-UOM-003 | conversion ผูก item/source unit/base unit/version/effective date; positive decimal factor ไม่ float |
| ITEM-UOM-004 | แปลงตรงเป็น base unit เก็บ input quantity/unit/factor/version/base quantity ไม่สร้าง transitive conversion graph |
| ITEM-UOM-005 | quantity > 0 และ scale/divisibility ตาม command; ห้าม silent rounding เปลี่ยน stock |
| ITEM-UOM-006 | indivisible/Serial ใช้จำนวนเต็มฐาน; fractional เฉพาะ unit/item ที่ policy อนุญาต |
| ITEM-UOM-007 | pack-size revision ใหม่ไม่แปลง receipts/issues/returns เดิมใหม่ |
| ITEM-UOM-008 | เปลี่ยน base unit/tracking หลังมี transactions/balances ใช้ controlled migration ไม่ ordinary edit |
| ITEM-UOM-009 | buckets แยก company/branch/warehouse/bin/item/condition/lot-serial/ownership ตาม need; custody ไม่ใช่ owned value |
| ITEM-UOM-010 | tracking-mode required Lot/Serial, scoped uniqueness/status และ serial count ตรง base qty; reuse ต้องมี return lineage |
| ITEM-UOM-011 | convert ก่อน mutable quantity check; reservation/issue ใช้ 46/56 และ atomic movements ไม่หัก reserved ซ้ำ |
| ITEM-UOM-012 | inactive ปิด new use ตาม policy แต่ source return/correction/warranty ไม่หาย; server guard ทุกช่องทาง |
| ITEM-UOM-013 | qty/value precision แยก; issue/return costs ใช้ original lineage/accepted valuation ไม่ใช่ sale price |
| ITEM-UOM-014 | master/conversion publish ใช้ permission/scope/version/audit; GR/POS/import/transfer/count ใช้ owner contracts |

## Mechanics fixtures — ไม่ใช่นโยบายราคา/ต้นทุนอนุมัติ

item A: 1 กล่อง = 12 ชิ้น รับ 2 กล่อง → 24 ชิ้น
item B: 1 กล่อง = 6 ชิ้น ห้ามใช้ factor ของ A
A แบบนับเต็มชิ้น 0.1 กล่อง → 1.2 ชิ้น ต้อง reject หาก precision/divisibility ไม่รองรับ ไม่ปัดเป็น 1
factor รุ่นใหม่12→10 ไม่แก้ receipt เดิม24; คืนจาก issue เดิมใช้ original base/valuation snapshot

## Schema / UI / API proposal

Item: identity/company/code/name/base unit/scale/divisible/tracking/status/version
reuse UnitOfMeasure, ItemUnitConversionVersion, Lot/Serial และ stock movement models เดิม
unique company/code/scoped FKs; conversion effective intervals ตรวจ race-safe ตาม use case
GET/POST /api/v1/inventory/items; PUT /items/{id}; activate/deactivate commands
conversion draft/publish endpoints ตาม existing conventions ไม่สร้าง price engine
UI item form/base+alternate units/conversion preview/precision/tracking/history; permissions แยก edit/publish/migration

## Acceptance plan — ยังไม่รัน

| AC | Scenario / rules |
| --- | --- |
| ITEM-UOM-AC01 | unique company item/scope and permissions; 001/014 |
| ITEM-UOM-AC02 | box12×2=24; box6 item อื่นไม่ปน; 002–004 |
| ITEM-UOM-AC03 | invalid factor/quantity/unit rejected; 003/005 |
| ITEM-UOM-AC04 | fractional base indivisible rejected ไม่ silent round; 005–006 |
| ITEM-UOM-AC05 | conversion revision ไม่แก้ old receipts/returns; 007 |
| ITEM-UOM-AC06 | base/tracking change มี migration gate; 008 |
| ITEM-UOM-AC07 | ownership/quarantine ไม่รวม available; 009/011 |
| ITEM-UOM-AC08 | serial duplicate/wrong count/concurrent reuse rejected; 010 |
| ITEM-UOM-AC09 | converted GR/reservation/issue race ไม่เกินยอด; 011 |
| ITEM-UOM-AC10 | inactive new use กับ authorized return แยก; 012 |
| ITEM-UOM-AC11 | import/publish interval/stale edit/fault checks; 007/014 |
| ITEM-UOM-AC12 | qty/value reconcile ไม่ใช้ sale price; 013 |

TH: “จำนวนหลังแปลงหน่วยใช้ไม่ได้ — ตรวจหน่วย อัตราแปลง และจำนวนที่แบ่งได้”
EN: “The converted quantity is invalid — Check the unit, conversion factor, and allowed quantity increments.”

## Dependencies / Decisions

[Inventory](09-inventory.md), [Purchasing](10-purchasing.md), [Supplier](SUPPLIER-RULES.md),
[POS](14-pos.md), [WorkOrders](08-quotation-work-order.md), [Accounting](13-accounting.md),
[Import](16-excel-import.md), [Notification](NOTIFICATION-I18N-DESIGN.md)
ต้องเลือก units/scales/divisibility, serial/lot scope, conversion version/inactive rules และ valuation method
Mode: DISCOVERY_ONLY. Complete section 40 for one Item/UOM feature.
Use pinned MariaDB for conversion/concurrency persistence tests; return design, do not modify real stock.