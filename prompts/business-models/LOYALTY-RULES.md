# GarageX — Loyalty — Design v1.0

วันที่: 2026-10-09
แหล่ง: คำขอผู้ใช้ให้เติมรับ–แลกแต้ม ระดับสมาชิก หมดอายุ คืนแต้ม และใช้ข้ามสาขา
Confirmed scope: แบบออกแบบทั้งหกเรื่อง
Proposed design: formulas/triggers/tier/expiry/ledger/permissions/API ด้านล่าง
เอกสารเสริม Master v2.17 ไม่ใช่ implementation; ไม่มีอัตราหรือระดับจริงที่อนุมัติแล้ว

## 1. เจ้าของและสมาชิก

Loyalty owns membership, point ledger/lots, redemption allocations, tiers และ policy versions
CRM owns customer identity/contacts; Billing owns eligible amounts/payments/refunds; POS owns sale confirmation
Accounting/Tax owns accepted financial treatment ไม่ตั้ง point liability หรือ tax adjustment จากชื่อ ledger เอง

MemberId/CompanyId/CustomerId/MemberCode, Status, JoinedAtUtc, Version
identity proof/authority ใช้ customer/member linking policy; การเห็นเบอร์โทรไม่เป็นสิทธิ์ใช้แต้มผู้อื่น
membership acceptance และ marketing consent แยกกัน การเป็นสมาชิกไม่อนุญาตส่งการตลาดทุกช่องทาง

## 2. Ledger และการรับแต้ม

| Rule ID | กฎออกแบบ |
| --- | --- |
| LOYALTY-001 | หนึ่ง membership ต่อ customer/company ตาม identity policy ที่เลือก รหัสสมาชิก unique scoped; CRM merge ไม่รวมแต้ม/tier/grants/consent อัตโนมัติ |
| LOYALTY-002 | points ใช้จำนวนเต็มหรือ decimal ตาม precision ที่ยืนยัน ไม่ float/double; ledger append-only adjustments อ้างต้นทาง ไม่แก้ balance CRUD |
| LOYALTY-003 | แยก pending/available/reserved/spent/expired/reversed/debt เป็นเหตุการณ์/allocations ที่ไม่ซ้ำ ห้ามบวก category ที่เป็นประวัติรวมเป็น current balance |
| LOYALTY-004 | earn base ระบุ eligible lines/หลังส่วนลด/ภาษี/ค่าจัดส่ง/credit/advances/points-discount treatment และ currency ชัด; verified source amount ไม่ใช่ UI total |
| LOYALTY-005 | earn formula/rate/rounding มี effective version เช่น eligible amount ÷ amount-per-point แล้ว round ตาม policy; ตัวอย่างสูตรไม่เลือก rate ให้กิจการ |
| LOYALTY-006 | เลือก trigger ให้แต้มใช้ได้ เช่น confirmed sale/paid/full settlement/fulfillment; pending event ไม่แสดงเป็น available และสอง events ที่เงื่อนไขครบไม่ earn ซ้ำ |
| LOYALTY-007 | unique company/member/source sale-or-line/entitlement component ป้องกัน earn ซ้ำข้าม event/version/retry; installment eligibility มี lineage ชัด ไม่ใช้ rule version ใหม่สร้าง earn ของ source เดิม |
| LOYALTY-008 | เก็บ source amount/policy/version/tier-at-earn/allocated points/expiry snapshot เปลี่ยน rate/tier ภายหลังไม่แก้แต้มที่ให้ไปแล้ว |

## 3. การแลกแต้ม

| Rule ID | กฎออกแบบ |
| --- | --- |
| LOYALTY-009 | ผู้ใช้/พนักงานต้องมีสิทธิ์ทำรายการแทนสมาชิกและตรวจ member/scope/current status ไม่ใช้แค่ MemberId จาก client |
| LOYALTY-010 | point-to-money value/minimum/increment/max/cap/eligible lines/stacking กำหนด version; currency และ rounding ต้อง compatible กับ Billing |
| LOYALTY-011 | redemption ไม่เกิน available nonexpired lots/บิล eligible amount และไม่ทำยอดสุทธิติดลบ; points benefit ไม่เป็น cash tender โดยอัตโนมัติ |
| LOYALTY-012 | เลือกลำดับใช้ lot เช่น earliest-expiry-first เฉพาะหลังยืนยัน policy เก็บ lot allocations เพื่อคืน/หมดอายุได้ถูกต้นทาง |
| LOYALTY-013 | preview ไม่ตัดแต้ม confirm ตรวจ balance/expiry/tier/policy/member/sale ใหม่ใน transaction; reservation หากใช้ต้องมี owner/TTL/release/recovery ที่ออกแบบ |
| LOYALTY-014 | redemption + source sale/discount allocations/audit/idempotency commit atomic ใน local DB; partial failure ไม่เสียแต้ม และ external payment Unknown ใช้ durable recovery ไม่ปลดแต้มแล้ว charge ใหม่เอง |

ค่าเริ่มต้นโปรโมชัน CMS ไม่ให้ใช้ร่วมส่วนลดสมาชิกตาม CMS-PROMO-008 การอนุญาตแลกแต้มร่วมโปรโมชันต้องยืนยัน classification/stacking ก่อน ไม่ถือว่าแต้มข้ามข้อห้ามเพราะเรียกว่า payment

## 4. ระดับสมาชิกและหมดอายุ

| Rule ID | กฎออกแบบ |
| --- | --- |
| LOYALTY-015 | tiers มี threshold/basis/window/effective version/benefits ที่เลือกจริง แยก qualifying spend/points จาก redeemable balance เพื่อไม่ downgrade เพราะใช้แต้มเอง |
| LOYALTY-016 | upgrade/downgrade/review/grace และ return impact กำหนดชัด; เก็บ qualification source snapshot/review dates ไม่แก้ประวัติ earn/price จาก tier ใหม่ |
| LOYALTY-017 | earn lots มี expiry ตาม version ที่ยืนยัน ป้อน/แสดง Bangkok เก็บ UTC; start/end boundary รวม end-exclusive เป็นข้อเสนอที่ต้องเลือก |
| LOYALTY-018 | expiry worker และ confirm ใช้ atomic lot guard/revision เดียวกัน; หมดเวลาแล้วใช้ไม่ได้แม้ worker ล่าช้า ไม่ expire หรือ release allocation ซ้ำ |
| LOYALTY-019 | member inactive/closed หยุด new earn/redeem ตาม policy แต่ source corrections/refunds/history ใช้ owner contract ไม่ลบ ledger หรือริบแต้มเอง |

## 5. คืนสินค้า ยกเลิก และคืนแต้ม

| Rule ID | กฎออกแบบ |
| --- | --- |
| LOYALTY-020 | reverse earned points ตาม original source/policy/line allocation/cumulative eligible returned amount ไม่คำนวณใหม่ด้วย rate/tier ปัจจุบัน |
| LOYALTY-021 | partial returns/credits/pending allocations จำกัด reversal และ restored redemption ไม่เกิน original entitlement; concurrent/repeated return ไม่คืนหรือหักแต้มซ้ำ |
| LOYALTY-022 | คืน earned points ที่ถูกใช้ไปแล้วต้อง policy สำหรับ point debt/offset/block/manual review ไม่ทำ available ติดลบหรือหัก cash refund โดยไร้ policy |
| LOYALTY-023 | คืนแต้มที่เคยใช้แลกแยกจาก reverse แต้มที่เคยได้รับ; restore ผ่าน original redemption/lot lineage เก็บ expiry เดิมหรือ grace ตาม policy ไม่เริ่มอายุใหม่เอง |
| LOYALTY-024 | cash refund คิดจาก eligible original paid/net allocations ของ Billing; การคืนแต้มไม่แปลงเป็นเงินสดหรือเพิ่ม cash refund อัตโนมัติ |

## 6. ใช้ข้ามสาขาและการควบคุม

| Rule ID | กฎออกแบบ |
| --- | --- |
| LOYALTY-025 | ข้ามสาขาเริ่มจาก company เดียวและ participating branches ที่อนุญาต; cross-company redemption/transfer ไม่รวมใน scope นี้ |
| LOYALTY-026 | shared balance ตรวจ per-member/lot concurrency ข้ามทุก POS/API/job ไม่แยก cache balance ต่อสาขาจนใช้แต้มเดียวสองครั้ง |
| LOYALTY-027 | เก็บ earning/redeeming/source/return branch แยกกัน cross-branch returns ใช้ original sale owner rules ไม่เปลี่ยน branch ของประวัติ |
| LOYALTY-028 | branch Closing/Closed และ membership/auth guards มีผล; history/approved source adjustment ไม่ถือเป็น new redemption เพื่อ bypass closure |
| LOYALTY-029 | adjustment/export/view/ใช้แทนสมาชิก แยก permissions มี reason/approval/actor/audit; technical admin ไม่ได้สิทธิ์แก้ยอดเอง |
| LOYALTY-030 | notifications/reporting ใช้ verified ledger snapshots/date/status/policy basis ไม่เปิดยอดแต้มของสมาชิกอื่นจาก phone lookup |

## 7. UI / Schema / API proposal

UI: รายชื่อสมาชิก/สิทธิ์และ tier, pending/available/expiring/transaction history แยกความหมาย,
POS choose member/benefit preview/confirm, return reconciliation และ authorized adjustments
ไม่มีซื้อแต้ม โอนแต้มให้ผู้อื่น gift cards หรือ loyalty admin page builder โดยอัตโนมัติ

Logical records: Membership, LoyaltyPolicyVersion, PointLedgerEvent, EarnLot,
Redemption/LotAllocation, TierQualification/Review, AdjustmentSource
reuse source IDs/audit/outbox ไม่สร้าง payment/accounting ledger คู่แข่ง
unique source entitlement และ idempotency keys scoped; balanced projections reconcile to ledger
event payload metadata ใช้ JSON ได้ แต่ point allocations/relationships/balances relational ตามกฎกลาง

Proposed API:
GET /api/v1/loyalty/members/{id}/balance และ /ledger: authorized own/customer scope, ไม่ public lookup
POST /api/v1/loyalty/redemptions/preview: advisory quote
confirm ผ่าน POS/Billing use case ที่ถือ transaction ใช้ Loyalty contract ไม่ client-call debit แล้วค่อยขาย
POST /api/v1/loyalty/adjustments: privileged source/reason/approval/version
policy/tier publish commands ใช้ actual permissions/version ไม่ให้ ordinary cashier ตั้งสูตร
routes reuse repository conventions ถ้ามี

## 8. Mechanics fixtures — ไม่ใช่อัตราหรือนโยบายจริง

- available100 สองสาขาขอแลก80 พร้อมกัน → สำเร็จได้หนึ่งรายการ อีกคำขอ conflict/insufficient เหลือ20
- source earned10, reversal accepted4 → source earned remaining6; replay reversal เดิมยัง6
- sale redeemed20, approved original-linked restoration5 → consumed net15; ไม่บวก5ซ้ำจาก cash refund event อีก
- lot หมดเวลา ณ confirmation → ใช้ไม่ได้แม้ UI แสดงยอดก่อนหมดและ worker ยังไม่รัน
- earned points ถูกใช้ไปแล้วก่อน return → controlled debt/review ตาม policy ที่ต้องเลือก ไม่ auto-cut cash

## 9. Notification ไทย/อังกฤษ — Proposed templates

| Key | ไทย | English |
| --- | --- | --- |
| loyalty.points_earned | เพิ่มแต้มแล้ว — ตรวจสอบแต้มที่ใช้ได้และวันหมดอายุในหน้าสมาชิก | Points awarded — Check your available points and expiry dates on the membership page. |
| loyalty.points_pending | แต้มยังรอยืนยัน — ยังใช้แลกไม่ได้จนผ่านเงื่อนไข | Points pending — They cannot be redeemed until the required conditions are met. |
| loyalty.insufficient_points | แต้มที่ใช้ได้ไม่พอ — ตรวจสอบยอดล่าสุดหรือปรับการแลก | Insufficient available points — Check the latest balance or adjust the redemption. |
| loyalty.points_expired | แต้มที่เลือกหมดอายุแล้ว — ตรวจสอบแต้มที่ยังใช้ได้ก่อนยืนยัน | The selected points have expired — Check the remaining valid points before confirming. |
| loyalty.return_review | การคืนรายการนี้ต้องตรวจแต้มเพิ่มเติม — ยังไม่ปรับยอดเอง | This return requires a points review — No points have been adjusted automatically. |
| loyalty.branch_not_eligible | สาขานี้ไม่ร่วมใช้สิทธิ์ — เลือกสาขาที่ได้รับอนุญาตหรือติดต่อผู้ดูแล | This branch is not eligible — Choose an authorized participating branch or contact support. |

earned/pending ใช้จาก actual committed states เท่านั้น ไม่เปิด member identity/balance ให้คนไม่มีสิทธิ์

## 10. Acceptance plan — ยังไม่รันทดสอบ

| AC | Scenario / Rules |
| --- | --- |
| LOYALTY-AC01 | member uniqueness/customer linking/cross-company/privacy; 001/009/030 |
| LOYALTY-AC02 | earn base/rate/rounding/version fixtures ตาม policy ที่เลือก; 004–005 |
| LOYALTY-AC03 | paid-first/fulfilled-first/duplicate events earned ครั้งเดียว; 006–008 |
| LOYALTY-AC04 | tier/rate เปลี่ยนไม่ rewrite earned/sale snapshots; 008/015–016 |
| LOYALTY-AC05 | redemption min/increment/value/cap/eligible lines ไม่มี negative bill; 010–011 |
| LOYALTY-AC06 | CMS promo stacking กับ points ตาม classification จริง; 010 |
| LOYALTY-AC07 | preview กับ confirm balance/expiry/policy race revalidate; 012–014 |
| LOYALTY-AC08 | two branches balance100/redeem80 ได้หนึ่ง success; 025–027 |
| LOYALTY-AC09 | confirm/fault rollback/idempotent retry ไม่เสียแต้ม; 014 |
| LOYALTY-AC10 | external Unknown/recovery ไม่ debit/release/charge ซ้ำ; 013–014 |
| LOYALTY-AC11 | tier spend/points basis ไม่ลด tier เพราะ redemption อย่างเดียว; 015–016 |
| LOYALTY-AC12 | expiry vs redemption vs worker race ไม่มีใช้หรือ expire ซ้ำ; 017–018 |
| LOYALTY-AC13 | inactive/closed member/branch guards และ approved source corrections; 019/028 |
| LOYALTY-AC14 | partial/concurrent return ไม่ reverse/restore เกิน source; 020–021 |
| LOYALTY-AC15 | spent-earned return ใช้ explicit debt policy ไม่หัก cash เอง; 022/024 |
| LOYALTY-AC16 | restoration original lots/expired policy และ event replay; 023 |
| LOYALTY-AC17 | cross-company transfer/unauthorized adjustment denied/audited; 025/029 |
| LOYALTY-AC18 | bilingual/report snapshots/ledger reconciliation/no double-count; 002–003/030 |

ใช้ pinned MariaDB/independent connections สำหรับ source uniqueness/concurrency และ actual APIs ไม่ตรวจเพียง frontend balance

## 11. Dependencies / Decisions

[CRM](CRM-CUSTOMER-RULES.md), [POS](14-pos.md), [Billing](11-billing-payment.md),
[CMS](CMS-PROMOTION-RULES.md), [Accounting](13-accounting.md), [Tax](12-tax.md),
[Branch](COMPANY-BRANCH-LIFECYCLE-RULES.md), [Auth](AUTHENTICATION-LIFECYCLE-RULES.md),
[Notification](NOTIFICATION-I18N-DESIGN.md), [Reporting](REPORTING-KPI-RULES.md),
[Shared Core](00-shared-core.md), [Policy decisions](BUSINESS-POLICY-DECISIONS.md)

ต้องเลือก point precision/base/rate/rounding/trigger, redeem value/caps/stacking,
tier thresholds/window/review, expiry/boundaries/lot order/grace,
return debt/offset/restoration, branch participation/settlement ownership และ actual approvers
accounting/tax treatment ตาม policy ที่ยืนยัน ไม่เดา financial liability จากยอดแต้ม
Out of scope: ซื้อ/โอนแต้ม, cross-company clearing, retroactive auto-repricing และ implicit marketing consent

Mode: DISCOVERY_ONLY. Feature: [one earn/redeem/tier/expiry/return/cross-branch outcome].
Read 15-loyalty.md, LOYALTY-RULES.md and Shared Core; inspect relevant CRM/POS/Billing contracts.
Complete section40; preserve confirmed scope and proposed policies separately.
Define source-unique ledger/lot allocations, local atomicity and external payment recovery.
Map relevant rules/AC to tests, return schema/API/UI/messages/decisions; do not issue or redeem real points.