# GarageX — Service Center

Source: GarageX Master Prompt v2.17.

อ่าน [Shared Core](00-shared-core.md) ร่วมกับไฟล์นี้เสมอ

Owning module: Service

ทำเฉพาะ Feature ที่ระบุ ข้อกำหนดข้ามโมเดลใช้ Contract ของ Module เจ้าของ ห้ามเริ่มโมเดลถัดไปอัตโนมัติ

## ข้อกำหนดเพิ่มเติม — Notification ไทย/อังกฤษ

เมื่อ Feature ต้องแสดงปัญหา ผลลัพธ์ หรือแจ้งผู้เกี่ยวข้อง ให้อ่าน [Notification ไทย/อังกฤษตาม Business Model](NOTIFICATION-I18N-DESIGN.md) เลือก template/event ของโมเดลนี้และภาษา UI ผู้ใช้ บอกเกิดอะไร ผลกระทบ และทำอะไรต่อจากข้อมูลที่ตรวจแล้ว

ใช้ stable error/event codes และ matching Thai/English templates ตรวจ scope/permission ของ recipient และ action ไม่ถือว่าอ่านข้อความแล้วเท่ากับทำรายการสำเร็จ ข้อกำหนดภาษาเป็นคำขอผู้ใช้ ส่วน channel/recipients/schema เป็นแบบเสนอ ไม่อนุญาตพัฒนาทุกโมเดลหรือส่งช่องทางภายนอกอัตโนมัติ

## แบบออกแบบเพิ่มเติม — Service Catalog

อ่าน [Service Catalog — Design v1.0](SERVICE-CATALOG-RULES.md) ตาม Feature ขอบเขตรหัส/หน่วย/ชั่วโมงมาตรฐาน/รุ่นราคา/เปิด–ปิดมาจากคำขอผู้ใช้ ส่วน effective pricing/lifecycle/API/policy values เป็นแบบเสนอ

Service owns codes/units/StandardHours/availability/effective prices; standard quote hours ไม่ใช่ actual time หรือ payroll input อัตโนมัติ

## แบบออกแบบเพิ่มเติม — Excel Import

อ่าน [Excel Import — Design v1.0](EXCEL-IMPORT-RULES.md) เมื่อ Feature นำเข้าข้อมูล ใช้ template/schema/duplicate policy/mode ที่ owner รองรับ แม่แบบและค่า limits เป็นแบบเสนอ ยังไม่ใช่ไฟล์ .xlsx หรือการอนุมัติ financial migration

service/price template เป็น draft ผ่าน owner validation/version/interval guards ไม่ auto-publish หรือตีความ missing price เป็น0

## แบบออกแบบเพิ่มเติม — Admin Master Data

อ่าน [Admin Master Data — Design v1.0](ADMIN-MASTER-DATA-RULES.md) ตาม Feature รายการ/fields/lifecycle เป็นแบบเสนอ ใช้ owner contracts และ required permissions ไม่สร้าง CRUD ข้ามตาราง

service/price master ผ่าน Service owner permission/readiness/effective-version guards Admin/import ไม่ publish หรือเปลี่ยน snapshots เอง

## ข้อกำหนดจากต้นฉบับ
## 35. Module Ownership and Persistence Boundaries

| Module | Primary ownership |
| --- | --- |
| Auth | Identity, sessions, refresh tokens and authorization policies |
| Company | Companies, branches and user scope membership |
| Admin | Administrative operations over owner-provided contracts; no universal table bypass |
| CRM | Customers, vehicles and ownership relationships |
| Service | Service/labor catalog and service definitions |
| WorkOrders | Quotations, work order lifecycle and consumed-service/part references |
| Inventory | Items, warehouses, reservations, balances and stock movements |
| Purchasing | Suppliers, purchase orders and goods receipt workflow |
| Billing | Commercial billing documents, receipts and payment allocation |
| Tax | Required tax document lifecycle and tax-specific rules |
| Accounting | Chart of accounts, periods, journal entries and posting rules |
| POS | Retail checkout orchestration through Inventory and Billing contracts |
| Loyalty | Point ledger and redemption |
| HR | Workforce records; payroll only if explicitly scoped |
| Import | Upload, preview, validation and owner-module import orchestration |
| CMS / Navigation | Branding/content/media and menu configuration |
| Notifications / Reporting | Delivery processing and authorized read models |

One deployable API and one primary database are retained. A single DbContext is allowed initially. Folders alone do not enforce isolation: use explicit contracts, code review and meaningful dependency checks. Keep Domain independent of Infrastructure and endpoints. Add separate assemblies only when justified by enforcement needs.

Each module owns entity configurations and table naming. Cross-module writes use contracts. Report joins may use documented read-only query services with mandatory scope filters; they must not become a backdoor for writes. Define ownership of shared documents to prevent Billing, Tax and Accounting each becoming competing sources of truth.

The top-level use case owns the transaction. Participants share the scoped DbContext/connection and transaction. SaveChanges may flush within the transaction but participant services must not independently commit it. Dapper writes, if justified, must enlist in that same transaction; use Dapper mainly for measured read needs.

## 51. Parts and Labor Costing — Proposal v1.0

Source: user-provided GarageX costing proposal, 8 October 2026.
Status: ข้อเสนอสำหรับออกแบบระบบ (Proposed).
Scope: management job costing, pricing and cost-system design. This is not an approved statutory accounting or tax policy. Moving weighted average remains a proposed method, not a confirmed decision. Coordinate with sections 46–50 and record accepted policies before affected implementation.

### 1. หลักการ

แยกต้นทุนที่ร้านรับภาระออกจากราคาที่เรียกเก็บลูกค้า และแยกต้นทุนตรงของงานออกจากค่าใช้จ่ายส่วนกลางปันส่วน เพื่อให้ตรวจสอบกำไรต่อใบสั่งซ่อมได้

```text
ต้นทุนตรงของงาน
= ต้นทุนอะไหล่ + ค่าแรงช่าง + วัสดุสิ้นเปลืองของงาน + ค่าจ้างภายนอก

ต้นทุนรวมเพื่อใช้ตั้งราคา
= ต้นทุนตรงของงาน + ค่าใช้จ่ายส่วนกลางปันส่วน
```

ตัวเลขตัวอย่างใช้ฐานก่อนภาษี ไม่มีส่วนลดขาย และสมมติว่าหน่วยอะไหล่ที่รับเข้าพร้อมใช้งานทั้งหมด เอกสารนี้เป็นแนวทางต้นทุนเพื่อบริหาร ไม่ใช่ข้อกำหนดการบันทึกบัญชีหรือภาษี

### 2. ต้นทุนอะไหล่

```text
ต้นทุนรับเข้าต่อหน่วย
= (ราคาซื้อ − ส่วนลดซื้อ + ค่าขนส่งเข้า + ค่าใช้จ่ายจัดซื้อที่เกี่ยวข้อง)
  ÷ จำนวนหน่วยที่รับเข้าตามฐานต้นทุนเดียวกัน
```

ค่าใช้จ่ายที่เกี่ยวข้องหลายรายการสินค้าต้องปันส่วนตามเกณฑ์ที่กำหนด เช่น มูลค่าหรือน้ำหนัก และใช้เกณฑ์อย่างสม่ำเสมอ กรณีของเสีย ของขาด หรือของคืน ต้องแยกรายการตรวจสอบ ไม่เฉลี่ยภาระทั้งหมดเข้าหน่วยที่เหลือโดยอัตโนมัติ

| รายการ | จำนวนเงิน |
| --- | ---: |
| ซื้อไส้กรอง 10 ชิ้น | 3,000 บาท |
| หักส่วนลด | −200 บาท |
| ค่าขนส่งเข้า | 200 บาท |
| ต้นทุนรวม | 3,000 บาท |
| ต้นทุนต่อชิ้น | 300 บาท |

#### ต้นทุนถัวเฉลี่ยเคลื่อนที่

เป็นวิธีที่เสนอสำหรับระบบ โดยคำนวณใหม่เมื่อรับสินค้าเข้า

```text
ต้นทุนเฉลี่ยใหม่
= (มูลค่าสต็อกเดิม + มูลค่ารับเข้าใหม่)
  ÷ (จำนวนคงเหลือเดิม + จำนวนรับเข้าใหม่)

ของเดิม 10 ชิ้น × 300 บาท = 3,000 บาท
รับใหม่  5 ชิ้น × 360 บาท = 1,800 บาท
ต้นทุนเฉลี่ยใหม่ = 4,800 ÷ 15 = 320 บาท/ชิ้น
เบิกใช้ 2 ชิ้น = ต้นทุนงาน 640 บาท
คงเหลือ 13 ชิ้น = มูลค่าสต็อก 4,160 บาท
```

การเบิกตามปกติไม่เปลี่ยนต้นทุนเฉลี่ยต่อหน่วย ระบบต้องเก็บต้นทุน ณ วันที่เบิกไว้กับรายการนั้น

### 3. ต้นทุนค่าแรงช่าง

```text
ต้นทุนช่างต่อชั่วโมง
= ค่าใช้จ่ายช่างต่อเดือน ÷ ชั่วโมงซ่อมที่ใช้เป็นฐาน
ต้นทุนค่าแรงของงาน
= ผลรวม (ชั่วโมงทำงานจริงของช่างแต่ละคน × อัตราต้นทุนของช่างคนนั้น)
```

| รายการ | จำนวน |
| --- | ---: |
| เงินเดือนและค่าใช้จ่ายที่เกี่ยวกับช่าง | 24,000 บาท/เดือน |
| ชั่วโมงซ่อมที่ใช้เป็นฐาน | 120 ชั่วโมง/เดือน |
| ต้นทุนต่อชั่วโมง | 200 บาท |
| ชั่วโมงทำงานจริงในใบสั่งซ่อม | 2 ชั่วโมง |
| ต้นทุนค่าแรงของงาน | 400 บาท |

- ชั่วโมงฐานต้องสะท้อนกำลังทำงานซ่อม ไม่ใช้ชั่วโมงเข้างานทั้งหมดโดยไม่พิจารณาเวลางานอื่น
- หากใช้อัตราจากชั่วโมงตามแผน ให้แสดงเป็นต้นทุนปันส่วนตามอัตรา และเทียบกับค่าใช้จ่ายจริงสิ้นเดือน
- ช่างหลายคนทำงานพร้อมกันให้นับคน-ชั่วโมง เช่น 2 คนทำคนละ 2 ชั่วโมง เท่ากับ 4 คน-ชั่วโมง
- ค่าจ้างรายงานหรือค่าจ้างภายนอกให้บันทึกตรงกับงาน และไม่ซ้ำกับต้นทุนที่รวมในอัตราชั่วโมงแล้ว
- แยกชั่วโมงมาตรฐานสำหรับเสนอราคาออกจากชั่วโมงทำจริงสำหรับวิเคราะห์ต้นทุน

### 4. ค่าใช้จ่ายส่วนกลางปันส่วน

ตัวอย่าง ได้แก่ ค่าเช่า ค่าไฟ ค่าเสื่อมเครื่องมือ และค่าใช้จ่ายฝ่ายสนับสนุนที่ยังไม่ได้รวมในต้นทุนตรง

```text
อัตราส่วนกลางต่อชั่วโมง
= ค่าใช้จ่ายส่วนกลางต่อเดือน ÷ ชั่วโมงซ่อมรวมของร้านที่ใช้เป็นฐาน
ส่วนกลางของงาน = ชั่วโมงซ่อมของงาน × อัตราส่วนกลาง

60,000 ÷ 600 = 100 บาท/ชั่วโมง
งานใช้ 2 ชั่วโมง → ปันส่วน 200 บาท
```

กำหนดให้ชัดว่าใช้คน-ชั่วโมงหรือชั่วโมงช่องซ่อม และใช้หน่วยเดียวกันทั้งตัวหารและฐานปันส่วนรายงาน ห้ามนำค่าแรงหรือวัสดุที่ลงเป็นต้นทุนตรงแล้วมารวมซ้ำในส่วนกลาง

### 5. ตัวอย่างรวมต้นทุนต่อใบสั่งซ่อม

| รายการ | ต้นทุน |
| --- | ---: |
| อะไหล่ 2 ชิ้น × 320 บาท | 640 บาท |
| ค่าแรง 2 ชั่วโมง × 200 บาท | 400 บาท |
| วัสดุสิ้นเปลืองของงาน | 60 บาท |
| ค่าจ้างภายนอก | 0 บาท |
| รวมต้นทุนตรง | 1,100 บาท |
| ส่วนกลางปันส่วน | 200 บาท |
| ต้นทุนรวมเพื่อใช้ตั้งราคา | 1,300 บาท |

วัสดุ เช่น น้ำยาหรือจาระบี ต้องเลือกลงตรงกับงานหรือรวมในส่วนกลางตามนโยบาย ไม่บันทึกทั้งสองทาง

### 6. ตั้งราคาขายและคำนวณกำไร

```text
ราคาขายแบบบวกต้นทุน (Markup) = ต้นทุน × (1 + อัตราบวกเพิ่ม)
ราคาขายแบบกำหนดกำไรต่อยอดขาย (Margin) = ต้นทุน ÷ (1 − อัตรากำไรที่ต้องการ)
กำไรตามฐานต้นทุนที่เลือก = ยอดขายสุทธิ − ต้นทุนตามฐานนั้น
Margin (%) = กำไร ÷ ยอดขายสุทธิ × 100
```

| วิธี | ราคาขาย | กำไร | Margin |
| --- | ---: | ---: | ---: |
| ต้นทุน 1,300 บาท บวกเพิ่ม 30% | 1,690.00 | 390.00 | 23.08% |
| ต้นทุน 1,300 บาท ต้องการ Margin 30% | 1,857.14 | 557.14 | 30.00% |

ยอดขายสุทธิต้องหักส่วนลดขายและยอดคืนแล้ว ใช้ฐานภาษีเดียวกับต้นทุนที่นำมาเปรียบเทียบ กำไรหลังส่วนกลางในตัวอย่างไม่ควรเรียกว่ากำไรสุทธิของกิจการ หากยังมีค่าใช้จ่ายอื่นที่ไม่ได้รวม

### 7. กฎที่เสนอสำหรับ GarageX

COST identifiers below are editorial identifiers added for traceability; the source provided numbered rules 1–12. All remain Proposed.

| รหัส | กฎ |
| --- | --- |
| COST-001 | ทุกต้นทุนต้องอ้างอิงบริษัท สาขา ใบสั่งซ่อม และรายการต้นทาง |
| COST-002 | แยกยอดประมาณการออกจากยอดที่เกิดขึ้นจริง และแสดงส่วนต่าง |
| COST-003 | บันทึกต้นทุนต่อหน่วย ณ ตอนเบิกอะไหล่ พร้อมจำนวนและมูลค่า |
| COST-004 | คืนอะไหล่จากงานให้ย้อนอ้างอิงต้นทุนรายการเบิกเดิม ไม่ใช้ราคาซื้อล่าสุด |
| COST-005 | บันทึกช่าง ชั่วโมงทำงานจริง อัตราต้นทุน และวันที่อัตรามีผล |
| COST-006 | ป้องกันเวลาทำงานซ้ำซ้อนของช่างคนเดียวกันและการลงค่าใช้จ่ายซ้ำ |
| COST-007 | เก็บรุ่นของอัตราส่วนกลางและฐานปันส่วนที่ใช้กับงาน |
| COST-008 | ราคาขายและต้นทุนเป็นคนละข้อมูล การแก้ราคาขายต้องไม่แก้ต้นทุน |
| COST-009 | ไม่คำนวณต้นทุนงานที่ปิดแล้วใหม่โดยอัตโนมัติเมื่อราคาซื้อหรืออัตราค่าแรงเปลี่ยน |
| COST-010 | การปรับต้นทุนย้อนหลังต้องมีรายการปรับปรุง เหตุผล ผู้ดำเนินการ และประวัติตรวจสอบ |
| COST-011 | ใช้เลขฐานสิบสำหรับจำนวนเงิน เก็บต้นทุนต่อหน่วยละเอียดกว่ายอดแสดง และกำหนดหลักปัดเศษเดียวกัน |
| COST-012 | ป้องกันการหารด้วยศูนย์ และกำหนดนโยบายไม่ให้เบิกเกินสต็อกสำหรับวิธีต้นทุนนี้ |

### 8. ข้อมูลขั้นต่ำที่ควรเก็บ

| กลุ่มข้อมูล | รายการสำคัญ |
| --- | --- |
| ใบสั่งซ่อม | บริษัท สาขา เลขที่งาน วันที่ สถานะ |
| อะไหล่ | รหัส หน่วย จำนวนเบิก/คืน ต้นทุนต่อหน่วย มูลค่า เอกสารอ้างอิง |
| ค่าแรง | ช่าง งานย่อย ชั่วโมงมาตรฐาน ชั่วโมงจริง อัตราต้นทุน มูลค่า |
| ค่าใช้จ่ายอื่น | ประเภท จำนวนเงิน เอกสารอ้างอิง วิธีลงตรงหรือปันส่วน |
| ส่วนกลาง | งวด อัตรา หน่วยฐาน จำนวนฐาน รุ่นอัตรา |
| ยอดขาย | ราคา ส่วนลด ยอดคืน ยอดขายสุทธิ |
| ประวัติปรับปรุง | ค่าเดิม ค่าใหม่ เหตุผล ผู้ดำเนินการ วันเวลา |

### 9. ตัวอย่างเกณฑ์ตรวจรับ

- รับของเดิม 10 ชิ้นที่ 300 บาท และใหม่ 5 ชิ้นที่ 360 บาท ต้องได้เฉลี่ย 320 บาท
- เบิก 2 ชิ้น ต้องได้ต้นทุนงาน 640 บาท และเหลือมูลค่าสต็อก 4,160 บาท
- ช่างทำ 2 ชั่วโมงที่อัตรา 200 บาท ต้องได้ต้นทุนค่าแรง 400 บาท
- ต้นทุนตรง 1,100 บาท และส่วนกลาง 200 บาท ต้องรวมได้ 1,300 บาท
- ตั้ง Margin 30% จากต้นทุน 1,300 บาท ต้องได้ราคาประมาณ 1,857.14 บาทก่อนส่วนลดและภาษี
- เปลี่ยนราคาซื้อหรืออัตราค่าแรงใหม่ ต้องไม่เปลี่ยนต้นทุนที่บันทึกในงานเก่าโดยอัตโนมัติ
- ข้อมูลชั่วโมงฐานเป็นศูนย์ต้องแจ้งข้อผิดพลาด ไม่บันทึกต้นทุนศูนย์แทนโดยเงียบ

### Integration clarifications and decision gates

These are technical design proposals, not an assertion of accounting compliance:

- Resolve PARTS-03 and related costing decisions only after the user/accountant accepts a method. Record valuation scope (company/item or company/warehouse/item), currency, base unit, decimal precision, rounding and effective date. Do not mix differing units, currencies, ownership or valuation pools in one average.
- Inventory owns quantity/value movements and issue-cost snapshots; WorkOrders owns job cost aggregation and actual work logs; HR supplies effective-dated labor cost inputs; Accounting owns posting/WIP recognition and financial policy. POS reads eligible source values and cannot reissue parts or repost repair revenue.
- COST-001 applies to costs assigned to a repair job. A stock receipt, monthly overhead pool or retail sale may legitimately have no JobOrderId. Keep its source identity and scope, then trace subsequent job allocations; do not invent a job to satisfy a blanket foreign-key requirement.
- Ordinary issues preserve the average except precision residual handling. Reservation changes available quantity, not inventory value or average. Lock or version-check receipt/issue quantity and value together so concurrent operations use one reproducible ordering. Movement, cost snapshot, audit and idempotency commit together.
- A good return reverses the job at the original issue cost. Adding that quantity/value back to an inventory pool can change its current average if intervening receipts changed the pool. It does not rewrite the original issue. Separate this from supplier returns, damaged returns and financial credits, whose valuation policies remain open.
- Define late purchase invoices, freight allocation, backdated receipts and supplier credits before implementing repricing. Store transaction order and effective dates, preserve posted history, and use explicit adjustment entries or an approved controlled revaluation process. Do not silently recalculate closed jobs or closed accounting periods.
- For an empty pool, positive receipt establishes a new average; a zero total quantity cannot be divided. Define final-unit rounding residual treatment so quantity and value reconcile without unexplained balances. Avoid premature rounding of unit costs; allocate monetary residuals deterministically and record them.
- Actual hours multiplied by a planned rate remain an allocated cost based on actual hours, not necessarily actual payroll cost. Store rate source/version, basis hours, components and effective period. Compare allocated labor/overhead with actual expense pools separately at period end; never overwrite old job snapshots merely to hide under/over-allocation.
- Reject same-technician overlapping allocated work intervals under concurrency, while allowing different technicians to work simultaneously. Confirm breaks, waiting time, minimum time increments, cross-midnight work, rate changes mid-task and shared supervision. Standard quoted hours are separate from actual person-hours and bay-hours.
- Prevent duplicate cost allocation using source identity and component classification. Direct consumables, outside labor and depreciation already included in a rate/pool cannot also be charged as a separate direct component. Shared expense allocation totals must reconcile to the approved pool with an explicit unallocated/variance balance.
- Pricing calculations are recommendations subject to existing approval and customer quotation rules. Keep cost basis, markup target and margin target labelled distinctly. For the margin pricing formula, reject a target >= 100%; confirm allowed negative targets separately. For zero net sales, margin is undefined and must display N/A with an explanation rather than divide by zero or invent 0%.
- The displayed 1,857.14 price yields approximately 30% margin after currency rounding, not an exact guarantee. If the business requires a minimum achieved margin, confirm an explicit rounding-up policy; do not silently replace the supplied rounding convention.
- Management overhead allocation must not automatically create inventory capitalization or general-ledger entries. Any financial treatment follows accepted section 49 policies. Customer-owned parts remain outside shop-owned inventory valuation.

### Additional verification proposals

Test original-cost return after an intervening receipt; simultaneous receipt/issue; final stock depletion and precision residual; duplicate freight/consumable allocation; zero valuation denominator; overlapping technician logs; historical labor-rate change; immutable closed-job costs; zero-sale margin; target margin of 100%; and adjustment audit/period controls. Record evidence under section 42.

Proposed UI: estimate-versus-recorded cost breakdown, issue/return trace, labor person-hours and rate provenance, overhead basis/version, explicit cost-basis selector for pricing, and audited adjustments. Use section 45's Tailwind light theme and restrict payroll-derived rates/cost visibility. Report direct-cost contribution and after-allocation result by their actual basis, not as an unexplained single profit figure.

During authorized implementation, document the selected method and examples in `docs/COSTING.md`, accepted decisions in `docs/DECISIONS.md`, and financial implications in `docs/ACCOUNTING-POLICIES.md` without treating a proposal as approved.

```text
Use GarageX Master Prompt v2.17. Mode: DISCOVERY_ONLY.
Analyze section 51's costing proposal with sections 46–50 and actual code.
Preserve COST-001–COST-012 and the Proposed status of moving weighted average.
Design quantity/value movements, original-issue-cost returns, labor rate versions,
overhead allocation, management versus accounting boundaries and pricing formulas.
Return unresolved valuation scope, rounding, backdating and labor/overhead policies,
plus schema/API/UI impacts and acceptance tests for the supplied examples.
Do not silently approve costing policy, rewrite historical costs or modify code.
```

## Prompt สำหรับนำไปใช้

```text
Read prompts/business-models/00-shared-core.md and prompts/business-models/06-service-center.md.
Use the preserved GarageX Master Prompt v2.17 requirements.
Mode: [DISCOVERY_ONLY / IMPLEMENT; select one]
Business Model: Service Center
Owning module: Service
Feature: [one specific business outcome]
In scope: [authorized feature only]
Out of scope: [explicit exclusions]
Confirmed requirement sources: [documents/code/approved decisions]
Open decisions: [unresolved business policies; never invent approval]
Acceptance criteria: [Given / When / Then]
Inspect existing code and applicable dependencies. Complete section 40.
For master-data administration, read ADMIN-MASTER-DATA-RULES.md and resolve POLICY-15 per owner, required fields, permissions and reference-safe lifecycle.
For model imports, read EXCEL-IMPORT-RULES.md and resolve POLICY-14: exact template columns, duplicate handling, commit unit, revalidation and result evidence.
For service codes/units/standard hours/effective prices/activation, read SERVICE-CATALOG-RULES.md and preserve document snapshots.
For user-facing errors or notifications, read NOTIFICATION-I18N-DESIGN.md and use matching Thai/English messages for this business model.
Preserve Confirmed / Proposal / Design Requirements status.
DISCOVERY_ONLY: return design and acceptance tests; do not edit application code.
BOOTSTRAP, if selected for Foundation: implement only section 33 and required shell.
IMPLEMENT: complete the authorized feature, relevant UI, tests and documentation.
Finish independent work when material business decisions block part of the scope.
Use owner-module contracts and authorized Company/Branch scope.
Preserve applicable atomicity, audit, concurrency and idempotency requirements.
Do not implement unrelated modules or deploy without explicit authorization.
Report Passed / Failed / Not Run / Blocked / Not Applicable with evidence.
```