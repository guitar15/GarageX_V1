# GarageX — Quotation / Work Order

Source: GarageX Master Prompt v2.17.

อ่าน [Shared Core](00-shared-core.md) ร่วมกับไฟล์นี้เสมอ

Owning module: WorkOrders

ทำเฉพาะ Feature ที่ระบุ ข้อกำหนดข้ามโมเดลใช้ Contract ของ Module เจ้าของ ห้ามเริ่มโมเดลถัดไปอัตโนมัติ

## ข้อกำหนดเพิ่มเติม — Notification ไทย/อังกฤษ

เมื่อ Feature ต้องแสดงปัญหา ผลลัพธ์ หรือแจ้งผู้เกี่ยวข้อง ให้อ่าน [Notification ไทย/อังกฤษตาม Business Model](NOTIFICATION-I18N-DESIGN.md) เลือก template/event ของโมเดลนี้และภาษา UI ผู้ใช้ บอกเกิดอะไร ผลกระทบ และทำอะไรต่อจากข้อมูลที่ตรวจแล้ว

ใช้ stable error/event codes และ matching Thai/English templates ตรวจ scope/permission ของ recipient และ action ไม่ถือว่าอ่านข้อความแล้วเท่ากับทำรายการสำเร็จ ข้อกำหนดภาษาเป็นคำขอผู้ใช้ ส่วน channel/recipients/schema เป็นแบบเสนอ ไม่อนุญาตพัฒนาทุกโมเดลหรือส่งช่องทางภายนอกอัตโนมัติ

## ข้อเสนอเพิ่มเติม — HR และ Payroll

อ่าน [กฎ HR — Proposal v1.0](HR-BUSINESS-RULES.md) เฉพาะ Feature ที่เกี่ยวข้อง แหล่งคือเอกสาร HR ที่ผู้ใช้แนบวันที่ 2026-10-09 ยังเป็นข้อเสนอเพื่อยืนยันก่อนพัฒนา/ใช้งานจริง ไม่ใช่กฎที่คัดจาก Master v2.17

ใช้เมื่อจัดช่าง ลงเวลางาน หรือเกิดค่าผลงาน: ตรวจ availability/skills/leave และส่ง source work-line events ให้ HR; WorkOrders ไม่จ่ายค่าผลงานหรือเขียน payroll เอง

## แบบออกแบบเพิ่มเติม — CRM ลูกค้า

อ่าน [CRM ลูกค้า — Design v1.0](CRM-CUSTOMER-RULES.md) ตาม Feature ที่เกี่ยวข้อง ขอบเขตประเภทลูกค้า/ผู้ติดต่อ/ผู้ชำระ/ตรวจซ้ำ-รวม/ความเป็นส่วนตัวมาจากคำขอผู้ใช้ ส่วน schema/API/lifecycle/privacy policies เป็นข้อเสนอออกแบบ

ใช้เมื่อระบุ service customer/owner/contact/approver/payer: บทบาทและ evidence แยกกัน เก็บ work revision snapshots; merge customer ไม่เปลี่ยนรถ/custody rights

## แบบออกแบบเพิ่มเติม — Service Catalog

อ่าน [Service Catalog — Design v1.0](SERVICE-CATALOG-RULES.md) ตาม Feature ขอบเขตรหัส/หน่วย/ชั่วโมงมาตรฐาน/รุ่นราคา/เปิด–ปิดมาจากคำขอผู้ใช้ ส่วน effective pricing/lifecycle/API/policy values เป็นแบบเสนอ

เลือกบริการ/ราคาแล้วเก็บ code/name/unit/quantity/standard hours/PriceVersion snapshots ใน estimate/job lines เปลี่ยนราคาไม่ rewrite approved work; actual logs แยกกัน

## แบบออกแบบเพิ่มเติม — Company / Branch lifecycle

อ่าน [เปิด–ปิดสาขา ย้ายสมาชิก และเอกสารค้าง — Design v1.0](COMPANY-BRANCH-LIFECYCLE-RULES.md) ตาม Feature ขอบเขตมาจากคำขอผู้ใช้ ส่วน states/closure gates/API/policies เป็นแบบเสนอ

แยก new jobs จาก complete/cancel/approved carryover ใน Closing; งานเดิม/vehicle/custody/party snapshots คง source branch และมีผู้รับผิดชอบ

## แบบออกแบบเพิ่มเติม — Service flow ที่เหลือ

อ่านเฉพาะ Feature ที่เกี่ยวข้องตามเอกสารเสริมต่อไปนี้ สูตร/เงื่อนไข/ผู้อนุมัติยังไม่ถือว่า Confirmed:

- [WORKORDER-LIFECYCLE-RULES.md](WORKORDER-LIFECYCLE-RULES.md)
- [ITEM-UOM-RULES.md](ITEM-UOM-RULES.md)

ใช้ [แบบบันทึกนโยบาย](BUSINESS-POLICY-DECISIONS.md) ระบุ selected rule/effective version/actual approval evidence ก่อน implementation ที่ได้รับผล ไม่ทำทุกโมเดลจากการอ่านลิงก์

## ข้อกำหนดจากต้นฉบับ
## 46. Parts Requisition, Issue, Usage and Return — Confirmed Workflow

Source: user-provided GarageX parts workflow, 2026-10-08. The business rules in this section are confirmed requirements. They refine the simplified issue examples in sections 30, 38 and 41. Technical model and status suggestions below remain design proposals. Job Order and Work Order refer to the same repair job; keep `WorkOrders` as the existing module name.

### วัตถุประสงค์

ควบคุมการเบิก จ่าย ใช้ และคืนอะไหล่ โดยผูกกับใบงานซ่อม เพื่อระบุรถ ลูกค้า ผู้เบิก และต้นทุนแต่ละงาน พร้อมตรวจสอบย้อนหลังได้

### ขั้นตอนที่ยืนยันแล้ว

| ขั้นตอน | ผู้รับผิดชอบ | ข้อกำหนด |
| --- | --- | --- |
| 1. เปิดใบงานซ่อม | ที่ปรึกษาบริการ / เจ้าหน้าที่รับรถ | ระบุรถ ลูกค้า อาการ และรายการซ่อม |
| 2. ขอเบิกอะไหล่ | ช่าง | ระบุใบงาน รหัสอะไหล่ จำนวน และเหตุผลการเบิก; ยังไม่ตัดสต็อก |
| 3. ตรวจสอบสต็อก | เจ้าหน้าที่คลัง | ตรวจยอดพร้อมเบิกและตำแหน่งจัดเก็บ; หากไม่พอให้แจ้งจัดซื้อหรือรอสินค้า |
| 4. อนุมัติการเบิก | หัวหน้าช่าง / ผู้มีอำนาจ | ตรวจรายการและจำนวนตามเงื่อนไขบริษัท |
| 5. จ่ายอะไหล่ | เจ้าหน้าที่คลัง | บันทึกจำนวนจ่ายจริง คลัง ผู้จ่าย และวันเวลา; ตัดสต็อกเมื่อยืนยันจ่าย |
| 6. รับอะไหล่ | ช่าง | ตรวจรายการและยืนยันรับของ; ไม่ตัดสต็อกซ้ำ |
| 7. บันทึกการใช้หรือคืน | ช่าง + เจ้าหน้าที่คลัง | บันทึกใช้จริง คืนของไม่ได้ใช้ และแยกของเสียหรือชำรุด |
| 8. สรุปต้นทุนใบงาน | ระบบ / เจ้าหน้าที่ปิดงาน | รวมต้นทุนสุทธิหลังหักคืน และจัดการรายการคงค้างก่อนปิดงาน |

### เอกสารและการอ้างอิง

1. Job Order: รถ ลูกค้า และงานซ่อม
2. Parts Requisition: รายการและจำนวนขอเบิก ผู้ขอ และผลอนุมัติ
3. Parts Issue: อ้างอิงใบขอเบิกและรายการขอเบิก พร้อมจำนวนจ่ายจริง; รองรับจ่ายหลายครั้ง
4. Parts Return: อ้างอิงรายการจ่ายเดิม จำนวนคืน เหตุผล และผลตรวจรับ

Proposed ownership: WorkOrders owns job usage and requisition/approval workflow; Inventory owns stock reservations, issues, returns, inspection and movements. Confirm the precise contract boundaries during design; do not duplicate stock or document sources of truth. All document relationships must enforce Company/Branch and authorized warehouse scope.

### กติกาธุรกิจที่ต้องรักษา

- การสร้างหรือส่งใบขอเบิกยังไม่ตัดสต็อก; ตัดเมื่อคลังยืนยันจ่ายจริงเท่านั้น
- แยกยอดจองจากยอดคงเหลือ: ยอดพร้อมเบิก = ยอดคงเหลือที่พร้อมใช้ − ยอดจอง
- ห้ามจ่ายเกินยอดพร้อมเบิก ยกเว้นส่วนที่ใช้ยอดจองของรายการนั้นเอง ซึ่งต้องนำยอดจองที่เกี่ยวข้องมาใช้และปลดจองพร้อมการจ่ายใน Transaction เดียวกัน
- ห้ามนำยอดจองของงานอื่นมาใช้โดยไม่มี Workflow ที่อนุญาต
- รองรับจ่ายบางส่วน: ขอ 5 จ่าย 3 เหลือค้างจ่าย 2; ต้องพิจารณาจำนวนอนุมัติจริงและจำนวนที่ยกเลิกอย่างชัดเจน
- ใบจ่ายที่ยืนยันแล้วไม่ลบประวัติ; ใช้ใบคืนหรือการกลับรายการที่อ้างอิงเดิม
- จำนวนคืนสะสมต้องไม่เกินจำนวนจ่ายจริงของรายการอ้างอิง
- ของคืนต้องผ่านการตรวจรับก่อนเพิ่มกลับเป็นสต็อกพร้อมใช้; ของเสียหรือชำรุดแยกสถานะ
- แยกต้นทุนอะไหล่ออกจากราคาขายลูกค้า
- บันทึกผู้ทำรายการและวันเวลา รวมประวัติอนุมัติ จ่าย รับของ และตรวจรับคืน
- ก่อนปิดใบงาน ต้องจัดการยอดค้างเบิก ยอดจอง และรายการคืนที่ยังไม่เสร็จครบถ้วน

### Reservation-safe issue calculation — proposed implementation invariant

For one eligible stock bucket, define U = usable on-hand, R = total active reservations, A = U − R. For issue quantity q, let r be the amount consumed from this requisition's eligible reservation, with 0 ≤ r ≤ q and r no greater than its remaining reservation.

Require q − r ≤ A and q ≤ U. In one atomic operation set U' = U − q and R' = R − r; therefore A' = A − (q − r). Fully reserved issue reduces on-hand and reservation equally; it must not deduct available stock twice. Lock/version-check the balance and reservation records together. An earlier availability check is advisory; revalidate at confirmation.

Example: U=10, R=6, A=4, with all 6 reserved for this requisition. Issue q=6 using r=6 yields U'=4, R'=0, A'=4. Another job without its own reservation can issue at most A=4 before this transaction, not U=10.

Define cancellation, expiration, unit conversion and partial reservation allocation before implementing them. Returning issued parts does not automatically authorize additional issues or restore reservations; those policies require a recorded decision.

### Returns, receipt and cost integrity

Maintain distinct records for warehouse issue, technician acknowledgement, actual usage, return request and warehouse inspection. Technician acknowledgement cannot create a second stock movement. Record discrepancies without silently changing confirmed issue history; resolution policy remains an open decision.

Use controlled pending-return quantities to prevent multiple simultaneous return requests allocating the same issued quantity. At confirmation, atomically recheck cumulative accepted returns, pending allocations and prior reversals against the original issue. Failed or cancelled return requests release their allocation according to the documented workflow.

A submitted return does not increase usable stock. Record physical receipt and inspection disposition separately where needed. Good accepted returns may restore usable stock; damaged, quarantine or rejected returns must not become available for issue. The exact damaged-stock, financial-credit and write-off policies must be confirmed before those transactions are implemented.

Preserve original issue cost references/layers needed by the selected costing method. Return cost follows the original issue and the approved valuation policy, not the current sales price or an arbitrary current purchase price. Do not double-credit a quantity through both return and reversal.

Net job parts cost = issue cost − recognized return cost linked to original issues. Treatment of damaged returns and additional charges is pending a business decision. Do not claim that net issued quantity always proves actual installed/used quantity while parts remain with the technician or inspection is pending.

### ตัวอย่างที่ยืนยันแล้ว

ช่างขอไส้กรอง 2 ชิ้น คลังจ่าย 2 ชิ้น ใช้จริง 1 ชิ้น และคืนของที่ไม่ได้ใช้ 1 ชิ้น เมื่อคลังตรวจรับคืนเรียบร้อย ใบงานมีการใช้อะไหล่สุทธิ 1 ชิ้น

| รายการ | จำนวน |
| --- | --- |
| ขอเบิก | 2 |
| จ่ายจริง | 2 |
| ตรวจรับคืนแล้ว | 1 |
| ใช้สุทธิเมื่อกระทบยอดครบ | 1 |

ต้นทุนอะไหล่สุทธิ = ต้นทุนรายการจ่าย − ต้นทุนรายการรับคืนที่อ้างอิงการจ่ายเดิม

### Proposed lifecycle and UI

Design separate status dimensions instead of one overloaded status field:

- Requisition approval: Draft / Submitted / Approved / Rejected / Cancelled, subject to the agreed approval policy.
- Fulfilment: Not Issued / Partially Issued / Fully Issued, derived from authorized quantities and confirmed issues.
- Issue document: Draft / Confirmed / Reversed as supported by the agreed reversal rules; technician receipt status is tracked separately.
- Return: Draft / Submitted / Awaiting Inspection / Completed / Cancelled, with inspection disposition on each line. Final transitions require design validation.

Implement authorized screens using section 45: job parts tab, requisition form, approval queue, stock/reservation view, partial issue form, technician receipt, return/inspection screen and job reconciliation summary. Show requested, approved, reserved, issued, pending receipt, used, pending return, accepted return and outstanding quantities with explicit meanings. Show cost and sales price separately and only to authorized roles.

### Required acceptance scenarios

1. Creating a requisition of 5 leaves on-hand unchanged.
2. Issue is blocked when required approval is absent; unauthorized users cannot approve or issue.
3. Approved quantity 5, first issue 3: exactly one movement of 3 and outstanding quantity 2; a subsequent issue cannot exceed the remaining authorized quantity.
4. Reserved issue uses the invariant above without reducing availability twice or consuming another job's reservation.
5. Concurrent issues cannot overdraw stock, over-consume reservations or exceed the requisition's remaining authorized quantity.
6. Repeated issue/receipt/return confirmations do not create duplicate movements, cost effects or acknowledgements.
7. Return submission alone does not increase usable stock. Accepted good return does; damaged return does not.
8. Concurrent returns cannot exceed the original eligible issue quantity, including quantities allocated to other active returns and prior reversals.
9. The two-filter example reconciles to net quantity 1 and cost based on the original issue.
10. Failure before commit rolls back balance, reservation, movement, document progress, required audit and idempotency outcome together.
11. Cross-company/branch references are rejected throughout all document steps.
12. Closing a job with outstanding requisitions, reservations or unfinished returns is blocked until each is resolved through the agreed policy. Concurrent closure and issue/return cannot bypass this check.
13. Historical issues remain traceable after returns or reversals and cannot be deleted through ordinary endpoints.

### เงื่อนไขที่ยังต้องกำหนดก่อนพัฒนาส่วนที่เกี่ยวข้อง

| Decision | เรื่องที่ต้องยืนยัน |
| --- | --- |
| PARTS-01 | ผู้มีอำนาจอนุมัติ รายการหรือวงเงินที่ต้องอนุมัติ และอนุมัติจำนวนบางส่วนได้หรือไม่ |
| PARTS-02 | เริ่มจองเมื่อใด อายุการจอง และเงื่อนไขปลดจอง |
| PARTS-03 | วิธีคิดต้นทุน ความละเอียด การปัดเศษ และการคืนต้นทุน |
| PARTS-04 | ของเสีย/ชำรุด การตรวจรับ การตัดจำหน่าย และผลต่อต้นทุนใบงาน |
| PARTS-05 | การเบิกเพิ่มหลังปิดงาน การเปิดงานใหม่ หรือการเปิดงานเดิมกลับมา |
| PARTS-06 | วิธีแก้จำนวนรับจริงไม่ตรงกับใบจ่าย และกติกาบันทึกใช้จริง |
| PARTS-07 | การคืนทำให้เบิกใหม่ได้หรือไม่ และการจัดการค้างเบิก/ยกเลิกก่อนปิดงาน |

PARTS-01 through PARTS-05 capture the user's outstanding decisions; PARTS-06 and PARTS-07 are implementation clarification proposals. No values or policies are assumed approved. Record decisions in DECISIONS.md and mirror confirmed rules in BUSINESS-RULES.md when implementing. Continue independent unblocked work; do not silently select financial or authorization rules.

## 47. Job Order Business Model — Proposal v1.0

Source: user-supplied Business Rules / Business Model, dated 8 October 2026.
Status: ข้อเสนอเริ่มต้นสำหรับออกแบบและพัฒนาระบบ (Proposed).

Preserve BR-001–BR-043 as stable rule identifiers. Inclusion in this Master Prompt does not approve unresolved policies. Use these rules for design and acceptance planning; record acceptance or changes in DECISIONS.md before implementing affected behavior. Section 46 remains the confirmed parts workflow; any conflict with this proposed section requires an explicit recorded decision, not a silent override.

### วัตถุประสงค์และขอบเขต

ใช้ใบสั่งงานซ่อม (Job Order / Repair Order) เป็นเอกสารหลักในการควบคุมงานตั้งแต่รับรถ ตรวจอาการ ประเมินราคา ขออนุมัติ มอบหมายช่าง เบิก–คืนอะไหล่ ตรวจคุณภาพ จนถึงส่งมอบและปิดงาน โดยเชื่อมข้อมูลลูกค้า รถ ต้นทุน และรายได้ของแต่ละงานให้ตรวจสอบย้อนหลังได้

### ผู้เกี่ยวข้อง

| บทบาท | หน้าที่หลัก |
| --- | --- |
| ลูกค้า | แจ้งอาการ อนุมัติงานและราคา รับรถ |
| เจ้าหน้าที่รับรถ / ที่ปรึกษาบริการ | เปิดงาน ประเมินราคา ประสานลูกค้า และส่งมอบ |
| หัวหน้าช่าง | มอบหมายงานและอนุมัติตามสิทธิ์ |
| ช่าง | ตรวจอาการ ซ่อม เบิกอะไหล่ และบันทึกผล |
| เจ้าหน้าที่คลัง | ตรวจสต็อก จ่ายอะไหล่ และตรวจรับคืน |
| ผู้ตรวจ QC | ตรวจคุณภาพและบันทึกผลตรวจ |
| การเงิน / บัญชี | ตรวจยอด ออกเอกสารการเงิน และรับชำระ |
| ผู้มีอำนาจอนุมัติ | อนุมัติข้อยกเว้นตามนโยบายร้าน |

### ลูกค้าและรถยนต์

| รหัส | กฎธุรกิจ |
| --- | --- |
| BR-001 | ลูกค้าหนึ่งรายมีรถได้หลายคัน และรถหนึ่งคันมีประวัติใบสั่งงานได้หลายใบ |
| BR-002 | ใบสั่งงานหนึ่งใบต้องระบุรถหนึ่งคัน ลูกค้าผู้รับบริการ และสาขาที่รับงาน |
| BR-003 | เก็บข้อมูลลูกค้าและรถ ณ วันที่เปิดงาน เพื่อให้การแก้ข้อมูลหลักไม่เปลี่ยนประวัติเอกสาร |
| BR-004 | ก่อนรับรถต้องบันทึกเลขไมล์ อาการที่แจ้ง สภาพรถ และผู้รับรถ |

### การเปิดใบสั่งงาน

| รหัส | กฎธุรกิจ |
| --- | --- |
| BR-005 | เลขที่ใบสั่งงานต้องไม่ซ้ำ และห้ามนำเลขเอกสารที่ยกเลิกกลับมาใช้ใหม่ |
| BR-006 | ใบสั่งงานมีรายการซ่อมได้หลายรายการ โดยแต่ละรายการมีสถานะของตนเอง |
| BR-007 | แยกอาการที่ลูกค้าแจ้ง ผลตรวจของช่าง และงานที่ลูกค้าอนุมัติ |
| BR-008 | บันทึกผู้สร้าง วันเวลาสร้าง และประวัติการเปลี่ยนแปลงข้อมูลสำคัญ |

### การประเมินราคาและอนุมัติ

| รหัส | กฎธุรกิจ |
| --- | --- |
| BR-009 | ใบประเมินราคาแยกค่าแรง ค่าอะไหล่ ค่าใช้จ่ายอื่น ส่วนลด และภาษี |
| BR-010 | ก่อนทำงานที่มีค่าใช้จ่าย ต้องมีหลักฐานอนุมัติขอบเขตและวงเงินจากลูกค้า รวมค่าตรวจวิเคราะห์ถ้ามี |
| BR-011 | ลูกค้าอนุมัติบางรายการได้ รายการที่ไม่อนุมัติห้ามดำเนินการหรือเรียกเก็บ |
| BR-012 | งานเพิ่ม การเปลี่ยนขอบเขต หรือยอดเกินวงเงิน ต้องขออนุมัติเพิ่มก่อนดำเนินการ |
| BR-013 | การแก้ใบประเมินราคาต้องเก็บประวัติรุ่น และเชื่อมหลักฐานอนุมัติกับรุ่นและรายการที่อนุมัติ |

### การมอบหมายและดำเนินงาน

| รหัส | กฎธุรกิจ |
| --- | --- |
| BR-014 | ใบสั่งงานมีช่างหลายคนได้ แต่ละรายการซ่อมต้องมีผู้รับผิดชอบหลัก |
| BR-015 | ช่างเริ่มงานได้เฉพาะรายการที่อนุมัติและได้รับมอบหมาย |
| BR-016 | บันทึกเวลาเริ่ม–สิ้นสุด ผลการซ่อม และหมายเหตุของแต่ละรายการ |
| BR-017 | การหยุดรอต้องระบุเหตุผล เช่น รออะไหล่ รอลูกค้าอนุมัติ หรือรอผู้เชี่ยวชาญ |
| BR-018 | งานไม่ผ่าน QC ต้องส่งกลับแก้ไข โดยเก็บสาเหตุและผลตรวจซ้ำ |

### การเบิก ใช้ และคืนอะไหล่

| รหัส | กฎธุรกิจ |
| --- | --- |
| BR-019 | ใบเบิกทุกใบต้องอ้างอิงใบสั่งงานและรายการซ่อมที่เกี่ยวข้อง |
| BR-020 | ใบประเมินราคาและใบขอเบิกยังไม่ตัดสต็อก ตัดเมื่อคลังยืนยันจ่ายจริง |
| BR-021 | จำนวนจ่ายต้องไม่เกินจำนวนอนุมัติและยอดพร้อมจ่าย โดยไม่อนุญาตให้สต็อกติดลบ |
| BR-022 | จ่ายอะไหล่บางส่วนได้ และต้องติดตามจำนวนค้างจ่าย |
| BR-023 | อะไหล่เหลือต้องทำรายการคืน เพิ่มสต็อกพร้อมใช้ได้เมื่อคลังตรวจรับว่าสภาพพร้อมใช้ |
| BR-024 | ก่อนปิดงาน จำนวนจ่ายต้องเท่ากับจำนวนใช้จริง + จำนวนคืนที่ตรวจรับแล้ว + จำนวนเสียหายหรือสูญหายที่อนุมัติจัดการแล้ว |
| BR-025 | แยกต้นทุนอะไหล่จากราคาขาย และเก็บมูลค่าที่ใช้จริงกับรายการเคลื่อนไหว |
| BR-026 | รายการจ่ายหรือรับคืนที่ยืนยันแล้วห้ามลบ ต้องแก้ด้วยรายการกลับรายการที่ตรวจสอบย้อนหลังได้ |

### ค่าใช้จ่ายและการเรียกเก็บ

| รหัส | กฎธุรกิจ |
| --- | --- |
| BR-027 | เรียกเก็บตามงานที่ทำจริงและอะไหล่ที่ใช้จริง ภายใต้ขอบเขตและราคาที่ลูกค้าอนุมัติ |
| BR-028 | อะไหล่ที่คืนแล้วห้ามเรียกเก็บเป็นอะไหล่ที่ใช้ในงาน |
| BR-029 | ส่วนลดต้องอยู่ในสิทธิ์ของผู้ดำเนินการ หากเกินสิทธิ์ต้องได้รับอนุมัติ |
| BR-030 | แยกยอดเรียกเก็บ ต้นทุน และยอดรับชำระ เพื่อคำนวณกำไรและยอดค้างชำระ |
| BR-031 | ใบสั่งงาน ใบแจ้งหนี้ ใบเสร็จ และใบกำกับภาษีเป็นเอกสารแยกกันและอ้างอิงถึงกันได้ |

### QC การส่งมอบและปิดงาน

| รหัส | กฎธุรกิจ |
| --- | --- |
| BR-032 | พร้อมส่งมอบได้เมื่อรายการที่อนุมัติทำเสร็จและผ่าน QC ครบ หรือมีหลักฐานยกเลิกรายการที่ไม่ได้ทำ |
| BR-033 | บันทึกผู้ตรวจ QC วันเวลา ผลตรวจ และผลทดลองรถเมื่อจำเป็น |
| BR-034 | ก่อนส่งมอบต้องตรวจการชำระเงิน เงื่อนไขเครดิต หรือหลักฐานอนุมัติส่งมอบก่อนชำระ |
| BR-035 | บันทึกผู้ส่งมอบ ผู้รับรถ วันเวลา และเงื่อนไขรับประกันงานซ่อม |
| BR-036 | ปิดงานได้เมื่อส่งมอบแล้ว เคลียร์อะไหล่ครบ และตรวจยอดค่าใช้จ่ายเรียบร้อย |
| BR-037 | งานปิดแล้วห้ามแก้โดยตรง การเปิดกลับต้องใช้สิทธิ์เฉพาะ พร้อมเหตุผลและประวัติอนุมัติ |

### สถานะ สิทธิ์ และการยกเลิก

| รหัส | กฎธุรกิจ |
| --- | --- |
| BR-038 | สถานะหลัก: ร่าง รับรถแล้ว กำลังตรวจอาการ รอลูกค้าอนุมัติ รอซ่อม กำลังซ่อม รอตรวจ QC พร้อมส่งมอบ ปิดงาน และยกเลิก |
| BR-039 | แยกสถานะงานซ่อม สถานะอะไหล่ และสถานะชำระเงินออกจากกัน |
| BR-040 | การเปลี่ยนสถานะต้องตรวจเงื่อนไขและสิทธิ์ พร้อมบันทึกผู้เปลี่ยนและวันเวลา |
| BR-041 | การยกเลิกต้องระบุเหตุผล และเคลียร์อะไหล่ ค่าใช้จ่าย และเงินรับล่วงหน้าที่เกี่ยวข้องก่อน |
| BR-042 | เอกสารที่มีธุรกรรมแล้วห้ามลบถาวร ให้ยกเลิกหรือกลับรายการ |
| BR-043 | ผู้ใช้เข้าถึงข้อมูลและทำรายการตามบทบาทและสาขาที่ได้รับสิทธิ์ |

### ความสัมพันธ์ของข้อมูลหลัก

| ข้อมูล | ความสัมพันธ์ |
| --- | --- |
| Customer → Vehicle | ลูกค้าหนึ่งรายมีรถหลายคัน |
| Vehicle → JobOrder | รถหนึ่งคันมีใบสั่งงานหลายใบ |
| JobOrder → JobOrderItem | ใบสั่งงานหนึ่งใบมีรายการซ่อมหลายรายการ |
| JobOrderItem → TechnicianAssignment | รายการซ่อมมอบหมายช่างได้หลายคน |
| JobOrder → EstimateVersion | ใบสั่งงานเก็บใบประเมินราคาได้หลายรุ่น |
| EstimateVersion → CustomerApproval | หลักฐานอนุมัติระบุรุ่นและรายการที่อนุมัติ |
| JobOrderItem → PartsIssue / PartsReturn | รายการซ่อมเบิกและคืนอะไหล่ได้หลายครั้ง |
| JobOrder → QualityInspection | ตรวจ QC ได้หลายครั้งและเก็บผลทุกครั้ง |
| JobOrder → FinancialDocument | เชื่อมเอกสารเรียกเก็บและการรับชำระ |

### ลำดับงานหลัก

1. รับรถและเปิดใบสั่งงาน
2. ตรวจวิเคราะห์อาการ
3. ประเมินราคาและขออนุมัติลูกค้า
4. มอบหมายช่างและดำเนินงาน
5. เบิก ใช้ และคืนอะไหล่ตามงานจริง
6. ตรวจ QC; หากไม่ผ่านให้กลับไปแก้ไขและตรวจซ้ำ
7. ตรวจยอดค่าใช้จ่ายและเงื่อนไขชำระเงิน
8. ส่งมอบรถและปิดงาน

ค่าตรวจวิเคราะห์ที่มีค่าใช้จ่ายต้องได้รับอนุมัติก่อนเริ่มตรวจ และงานเพิ่มระหว่างซ่อมต้องกลับไปขออนุมัติตาม BR-012

### นโยบายที่ต้องกำหนดก่อนพัฒนา

- วิธีคิดต้นทุนอะไหล่และต้นทุนค่าแรง
- วงเงินส่วนลดและสิทธิ์อนุมัติแต่ละบทบาท
- เงื่อนไขเครดิตและการส่งมอบก่อนรับชำระ
- เงื่อนไขรับประกันและการซ่อมซ้ำภายใต้การรับประกัน
- วิธีจัดการอะไหล่เสียหาย สูญหาย และอะไหล่ที่ลูกค้านำมาเอง
- รูปแบบเลขที่เอกสารและการแยกเลขตามสาขา
- หลักฐานการอนุมัติที่ร้านยอมรับ

กฎชุดนี้เป็นข้อเสนอเริ่มต้น ไม่ถือว่านโยบายที่ยังไม่ได้กำหนดได้รับอนุมัติแล้ว

### Integration and design clarifications — proposals, not new approvals

- Keep `WorkOrders` as module name; JobOrder / RepairOrder are domain terminology, not additional competing modules. Customer/vehicle master data belongs to CRM, stock to Inventory, financial documents to Billing/Tax/Accounting. Use existing contracts and preserve company scope in addition to BR-043 branch permissions.
- Distinguish customer approval of scope/price from internal approval of parts requisitions. Neither approval substitutes for the other. Link approved work lines, estimate version and allocated amount explicitly; parallel actions must not exceed approved quantities or monetary limits.
- BR-004 applies to vehicle intake: determine which fields may remain incomplete in Draft. Do not silently require unavailable intake facts merely to save a draft, or allow intake without the required facts.
- Model immutable estimate versions and approval evidence. Editing a version must not mutate the version already approved. Define whether untouched approved lines remain valid after a revision; do not reuse approval for changed lines without an explicit rule.
- Keep main job state, item state, waiting reason, parts state, payment state and delivery evidence separate. BR-038 does not list a Delivered state: propose a delivery event/record with timestamp and recipient, or seek acceptance of an additional state. Never conflate Ready for Delivery with actual handover or silently change the user's state list.
- BR-032–BR-036 require guarded transitions, not a freely editable status field. Produce a transition table containing source, target, actor, prerequisites, side effects and rejection code. Retain every failed QC and reinspection; define when later work invalidates a prior QC pass.
- For BR-024 reconcile in a common unit per issue/item: effective issued quantity = actual used + inspected accepted returns + approved damage/loss disposition. Define how reversals affect effective issued quantities and accepted return quantities. Categories must be mutually exclusive: a damaged physical return must not count both as an accepted return and damage disposition. Unresolved classifications block closure.
- A received damaged part can remain in quarantine and need not be usable stock. Its physical disposition, job cost impact and possible write-off are separate decisions. Do not infer a financial credit from physical receipt alone.
- BR-028 after billing requires the appropriate linked adjustment/credit workflow; do not directly rewrite an issued financial document or assume a refund is automatic.
- Closing with valid credit does not necessarily require zero receivables: BR-034 allows approved credit or authorized handover before payment. Validate the accepted policy rather than imposing a cash-only rule.
- Reopening under BR-037 does not automatically unlock posted invoices, tax documents, ledger periods or historical stock movements. Additional financial changes use their owning module's correction process.
- Cancellation and reopening must coordinate safely with concurrent issue/return, payments and work updates. Use the shared transaction where atomic database work is possible; record pending settlement explicitly when external side effects are involved. Do not mark cancellation complete before required settlements succeed.
- Do not infer lifetime vehicle ownership or a globally unique license plate from Customer → Vehicle. Preserve service-customer snapshots and confirm ownership-transfer and vehicle-identity policies separately.

### Traceability and acceptance planning

When implementation is authorized, map every accepted rule to code/API behavior and evidence in `docs/UAT.md` or the feature specification. Keep proposed, accepted, implemented and verified states distinct.

| Rule group | Minimum acceptance coverage |
| --- | --- |
| BR-001–004 | Multiple vehicles/jobs; exactly one vehicle per job; immutable customer/vehicle snapshot; required intake fields |
| BR-005–008 | Concurrent unique numbering, no reuse after cancellation, separate complaint/diagnosis/approved scope and audit |
| BR-009–013 | Item-level approval; paid diagnosis requires prior approval; changed price/scope cannot reuse stale approval |
| BR-014–018 | Assigned authorized technician; accountable lead; work time/results; waiting reasons; failed QC and rework history |
| BR-019–026 | Job-item links, approval limits, partial issues, inspected returns, no negative stock and exact quantity reconciliation |
| BR-027–031 | Bill only eligible actual work/parts; returned parts excluded; discount permission; separate cost/revenue/payment records |
| BR-032–037 | QC and delivery guards, actual handover evidence, accepted credit rules, reconciled closure and controlled reopening |
| BR-038–043 | Illegal transitions rejected, independent state dimensions, settled cancellation, no destructive history deletion and tenant isolation |

Include duplicate-request, concurrency and rollback tests for approval, issue/return, closure and other critical transitions. Test that an unapproved new line cannot start while previously approved lines remain subject to their recorded policy. Record unavailable integration/UAT checks as Blocked or Not Run.

Frontend scope proposals: intake form, job list and detail, estimate version comparison, approval evidence, assignment/work log, parts tab, QC history, settlement summary, handover and close/reopen actions. Use section 45's Tailwind blue/white light theme; show readiness blockers clearly and do not imply an unimplemented financial step passed.

### Ready-to-use discovery prompt

```text
Use GarageX Master Prompt v2.17. Mode: DISCOVERY_ONLY.
Analyze section 47's proposed BR-001–BR-043 together with the confirmed
parts workflow in section 46 and the actual repository.
Preserve rule IDs and distinguish proposed policy from accepted requirements.
Return module ownership, entity relationships, immutable estimate/approval
model, guarded status transitions, quantity/cost reconciliation, API and UI
scope, and acceptance criteria mapped to BR IDs.
Identify conflicts, unresolved policies and prerequisites for the selected MVP.
Do not assume that approved credit means payment is complete or that reopening
a job permits editing posted financial documents.
Do not modify application code or mark this proposal approved automatically.
```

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

## 52. Discount Limits and Approval Authority — Proposal v1.0

Source: user-provided GarageX discount policy proposal, 8 October 2026.
Status: ข้อเสนอสำหรับออกแบบระบบ (Proposed).
Scope: discount calculation, profitability protection and approval per repair job.

เพดานส่วนลดและระดับผู้อนุมัติเป็นตัวอย่างนโยบายภายใน ต้องกำหนดค่าจริงก่อนใช้งาน ไม่ถือว่าการเพิ่มเอกสารนี้เป็นการอนุมัติวงเงินจริงหรือมอบสิทธิ์ให้ผู้ใช้

### 1. หลักการ

ตรวจส่วนลดด้วยเงื่อนไขร่วมกัน 3 ข้อ ได้แก่ เปอร์เซ็นต์ส่วนลด จำนวนเงินส่วนลด และอัตรากำไรหลังลด ผู้อนุมัติต้องผ่านทุกเงื่อนไขของระดับตนเอง หากเกินข้อใดข้อหนึ่งให้ส่งระดับสูงขึ้น

ใช้ยอดขายและต้นทุนบนฐานก่อน VAT เดียวกัน กำหนดองค์ประกอบต้นทุนให้ชัดเจน เช่น อะไหล่ ค่าแรงช่าง วัสดุสิ้นเปลือง และค่าจ้างภายนอก หากนำค่าใช้จ่ายส่วนกลางมาปันส่วน ต้องใช้นโยบายเดียวกันในการคำนวณและกำหนดเกณฑ์กำไร

### 2. สูตรคำนวณ

```text
ยอดก่อนส่วนลด = Σ (จำนวน × ราคาขายต่อหน่วย)
ส่วนลดรวม = ส่วนลดรายรายการ + ส่วนลดท้ายบิล
ส่วนลดรวม (%) = ส่วนลดรวม ÷ ยอดก่อนส่วนลด × 100
ยอดขายสุทธิ = ยอดก่อนส่วนลด − ส่วนลดรวม
กำไรหลังลด = ยอดขายสุทธิ − ต้นทุนของงาน
อัตรากำไรหลังลด (%) = กำไรหลังลด ÷ ยอดขายสุทธิ × 100
```

กรณีส่วนลดรายรายการและท้ายบิลเป็นเปอร์เซ็นต์ ให้คิดส่วนลดท้ายบิลจากยอดหลังหักส่วนลดรายรายการ เฉพาะรายการที่มีสิทธิ์รับส่วนลด ห้ามนำเปอร์เซ็นต์ทั้งสองมาบวกตรง ๆ อัตรากำไรนี้เป็น Margin ไม่ใช่ Markup

### 3. วงเงินส่วนลดสูงสุดตามเกณฑ์กำไร

```text
ยอดขายขั้นต่ำ = ต้นทุน ÷ (1 − อัตรากำไรขั้นต่ำ)
วงเงินส่วนลดสูงสุดตามเกณฑ์กำไร = ยอดก่อนส่วนลด − ยอดขายขั้นต่ำ
```

ใช้อัตราเป็นทศนิยม เช่น 20% = 0.20

| รายการ | จำนวน |
| --- | ---: |
| ยอดขายก่อนส่วนลด | 10,000 บาท |
| ต้นทุนของงาน | 7,000 บาท |
| อัตรากำไรขั้นต่ำ | 20% |
| ยอดขายขั้นต่ำ = 7,000 ÷ 0.80 | 8,750 บาท |
| วงเงินส่วนลดสูงสุดตามเกณฑ์กำไร | 1,250 บาท |

หากวงเงินติดลบ ราคาขายเดิมไม่ผ่านเกณฑ์กำไร ต้องตรวจราคาและต้นทุนหรือขออนุมัติข้อยกเว้น แม้ไม่มีส่วนลด

### 4. ตารางผู้มีอำนาจอนุมัติ — ตัวอย่างเท่านั้น

| ระดับผู้อนุมัติ | ส่วนลดรวมสูงสุด | วงเงินสูงสุดต่อใบสั่งซ่อม | กำไรหลังลดขั้นต่ำ |
| --- | ---: | ---: | ---: |
| พนักงานรับรถ | 3% | 300 บาท | 25% |
| หัวหน้าศูนย์ | 5% | 1,000 บาท | 22% |
| ผู้จัดการสาขา | 10% | 3,000 บาท | 20% |
| เจ้าของกิจการ | พิจารณาข้อยกเว้น | พิจารณาข้อยกเว้น | ต้องระบุเหตุผล |

เลือกระดับต่ำสุดที่ผ่านทุกเงื่อนไขและมีสิทธิ์ในบริษัท/สาขาของงาน การส่งถึงเจ้าของกิจการไม่ได้หมายถึงอนุมัติอัตโนมัติ

### 5. วงเงินที่แต่ละระดับอนุมัติได้จริง

```text
วงเงินอนุมัติได้จริง = MIN(
    ยอดก่อนส่วนลด × เปอร์เซ็นต์ส่วนลดสูงสุดของระดับ,
    จำนวนเงินส่วนลดสูงสุดของระดับ,
    ยอดก่อนส่วนลด − ต้นทุน ÷ (1 − กำไรขั้นต่ำของระดับ)
)

ผู้จัดการสาขา: ยอดขาย 10,000 ต้นทุน 7,000
MIN(10,000 × 10%, 3,000, 10,000 − 7,000 ÷ 0.80)
= MIN(1,000, 3,000, 1,250)
= 1,000 บาท
```

วงเงินนี้เป็นส่วนลดรวมสูงสุดของงาน หากมีส่วนลดแล้วต้องหักส่วนลดเดิมเพื่อหาวงเงินลดเพิ่ม และตรวจทุกเกณฑ์อีกครั้ง

### 6. ตัวอย่างเลือกผู้อนุมัติ

ยอดก่อนส่วนลด 10,000 บาท ต้นทุน 7,000 บาท

| ส่วนลดที่ขอ | ส่วนลดรวม (%) | กำไรหลังลด (%) | ผู้มีอำนาจตามตัวอย่าง |
| --- | ---: | ---: | --- |
| 300 บาท | 3% | 27.84% | พนักงานรับรถ |
| 500 บาท | 5% | 26.32% | หัวหน้าศูนย์ |
| 1,000 บาท | 10% | 22.22% | ผู้จัดการสาขา |
| 1,250 บาท | 12.5% | 20.00% | เจ้าของกิจการ เพราะเกินเพดานเปอร์เซ็นต์ |
| 1,500 บาท | 15% | 17.65% | เจ้าของกิจการพิจารณาข้อยกเว้น ทั้งส่วนลดและกำไร |

### 7. ขั้นตอนทำงาน

1. พนักงานระบุรายการขาย ต้นทุน ส่วนลดที่ขอ และเหตุผล
2. ระบบรวมส่วนลดรายการ ท้ายบิล และโปรโมชั่นที่ร้านรับภาระ โดยไม่รวมซ้ำ
3. ระบบคำนวณยอดสุทธิ เปอร์เซ็นต์ส่วนลด และกำไรหลังลด
4. ระบบตรวจนโยบายที่มีผลกับบริษัท/สาขาและเลือกผู้มีอำนาจ
5. ผู้มีอำนาจอนุมัติ ปฏิเสธ หรือส่งกลับแก้ไข
6. ระบบใช้ส่วนลดกับข้อมูลรุ่นที่ได้รับอนุมัติและบันทึกประวัติ
7. หากข้อมูลที่กระทบการคำนวณเปลี่ยน ให้ยกเลิกผลอนุมัติเดิมสำหรับข้อมูลรุ่นใหม่และขออนุมัติใหม่

### 8. กฎควบคุมระบบ

DISC identifiers are editorial traceability labels for the user's eleven rules, not additional approvals.

| รหัส | กฎ |
| --- | --- |
| DISC-001 | ตรวจส่วนลดรวมต่อใบสั่งซ่อม ห้ามแบ่งรายการหรือเอกสารเพื่อหลบเพดาน |
| DISC-002 | กำหนดเพดานอะไหล่และค่าแรงแยกกันได้ แต่ต้องตรวจยอดรวมทั้งงานด้วย |
| DISC-003 | หากต้นทุนยังไม่ครบ ห้ามอนุมัติอัตโนมัติจากเกณฑ์กำไร |
| DISC-004 | เมื่อราคา จำนวน ต้นทุน หรือส่วนลดเปลี่ยนหลังอนุมัติ ต้องคำนวณและขออนุมัติใหม่ |
| DISC-005 | การอนุมัติข้อยกเว้นต้องแยกผู้ขอออกจากผู้อนุมัติ และบันทึกเหตุผล |
| DISC-006 | สิทธิ์ผู้ดูแลระบบไม่ได้ให้สิทธิ์อนุมัติส่วนลดโดยอัตโนมัติ |
| DISC-007 | เก็บนโยบายและข้อมูลคำนวณ ณ เวลาอนุมัติ เพื่อไม่ให้การเปลี่ยนนโยบายภายหลังแก้ผลย้อนหลัง |
| DISC-008 | ส่วนลดต้องไม่ติดลบและไม่เกินยอดที่มีสิทธิ์รับส่วนลด |
| DISC-009 | หากยอดก่อนส่วนลดหรือยอดสุทธิเป็นศูนย์ ห้ามหารหาเปอร์เซ็นต์ ให้เข้าขั้นตอนงานฟรี/ข้อยกเว้น |
| DISC-010 | อัตรากำไรขั้นต่ำสำหรับสูตรต้องอยู่ในช่วง 0 ถึงน้อยกว่า 100% |
| DISC-011 | ใช้ Decimal กำหนดหลักปัดเศษร่วมกัน และไม่ใช้เปอร์เซ็นต์ที่ปัดเพื่อแสดงผลตัดสินสิทธิ์ |

### 9. ข้อมูลที่ควรจัดเก็บ

| กลุ่มข้อมูล | ข้อมูลหลัก |
| --- | --- |
| DiscountPolicy | บริษัท สาขา ระดับผู้อนุมัติ เพดานเปอร์เซ็นต์ เพดานจำนวนเงิน กำไรขั้นต่ำ วันที่มีผล เวอร์ชัน |
| DiscountRequest | ใบสั่งซ่อม รุ่นข้อมูล ยอดก่อนลด ต้นทุน ส่วนลดรวม ยอดสุทธิ กำไร เหตุผล ผู้ขอ สถานะ |
| DiscountApprovalHistory | คำขอ ผู้ดำเนินการ ระดับสิทธิ์ ผลพิจารณา เหตุผล วันเวลา และข้อมูลคำนวณ ณ เวลาพิจารณา |

สถานะตัวอย่าง: Draft → PendingApproval → Approved / Rejected / Returned; Cancelled สำหรับคำขอที่ยกเลิก

### 10. เกณฑ์ตรวจรับเบื้องต้น

- ยอดขาย 10,000 ต้นทุน 7,000 ลด 1,000 ต้องได้กำไรแสดงผล 22.22% และส่งผู้จัดการสาขาตามตารางตัวอย่าง
- ลด 1,250 แม้กำไรถึง 20% ต้องส่งเจ้าของกิจการเพราะเกินเพดาน 10%
- ไม่อนุมัติระดับเดิมหากผ่านเพียงวงเงิน แต่ไม่ผ่านเปอร์เซ็นต์หรือกำไรขั้นต่ำ
- ข้อมูลที่กระทบการคำนวณเปลี่ยนหลังอนุมัติ ต้องไม่ใช้ผลอนุมัติเดิมกับข้อมูลใหม่
- ตรวจย้อนหลังได้ว่าใครอนุมัติ ภายใต้นโยบายรุ่นใด และใช้ตัวเลขใดตัดสินใจ

### Implementation integration — proposals and unresolved policy

- Apply the same cost basis and completeness status as section 51. Store whether costs are estimated, allocated or finalized and the accepted basis version. Missing cost must not become zero. Define which reliable cost state is sufficient for approval; never claim forecast margin is realized margin.
- Use Billing's commercial calculation contract for consistent line/bill discount allocation; WorkOrders owns job-linked requests and application to estimate revisions. POS consumes the same accepted policy/calculation contract, but this job-based proposal does not automatically establish retail policy. Confirm the retail aggregate scope separately. Auth checks real permissions and company/branch scope; a role label alone is insufficient.
- For positive base B and net N, compare exact decimal conditions: D ≤ B × p, D ≤ amount limit, and N − C ≥ N × minimum margin. This avoids using a rounded displayed percentage or a rounded division-derived limit for the authorization decision. Still validate all line/category eligibility caps and final monetary totals.
- Treat MIN as an explanatory upper bound, not a substitute for eligibility checks. Apply the discountable amount ceiling too. If the bound is negative, return a failed margin condition; do not clamp it to zero and approve an already under-margin job. Round an offered maximum conservatively to the permitted currency increment and recheck the final amounts.
- Additional capacity = total permitted discount − existing effective discount, not a fresh allowance on each document. Count store-funded promotions once using source allocation identifiers. Define reference price/price-override treatment so a price reduction cannot bypass approval by avoiding the discount field.
- Bind approval to immutable document revision, calculation payload/hash, cost snapshot, policy version and scope. On changed inputs, retain the old historical decision but invalidate its applicability to the new revision. Concurrent edit versus approval/application must conflict or serialize; recheck applicability at finalization.
- Internal discount approval is separate from customer approval of scope/price in section 47. Neither replaces the other. A post-issue financial correction uses section 49's linked adjustment workflow rather than editing a posted document to apply a new discount.
- Define policy precedence for company/branch/category, activation date, expiry and treatment of pending requests when policies change. Prevent ambiguous effective-date overlaps. Changing policy does not rewrite prior approval evidence; confirm whether unconsumed approvals need renewed review.
- Route to the lowest qualifying authorized level using an explicit ordering; do not assume all future matrices are monotonic. If no approver is available, leave pending/blocked, never auto-approve. Delegation must have a defined scope and expiry. Owners must remain distinct from requesters for exception approval under DISC-005; do not silently bypass this in a single-owner business.
- Enforce aggregate job limits under concurrent requests and revisions. A request represents the proposed total discount, not an amount to add repeatedly. Define replacement/cancellation of overlapping active requests and idempotency for submission, decision and application.
- Exception approval must explicitly record which constraints are overridden and why. Normal-level approval cannot override incomplete-cost, below-margin or free-job cases simply because the actor has administrator access.
- Protect detailed cost and margin visibility by permission. The cashier can receive an eligibility result and approval requirement without unrestricted payroll-derived cost disclosure. Audit calculation inputs, before/after revision, actor, reason and decision atomically with the business action.

Open before production activation: real authority matrix, cost completeness/basis, category restrictions, promotion/price-override treatment, ordinary self-approval policy, delegated authority, approval expiry, policy-change handling, free-job process and exception approval routing. The supplied matrix remains a test fixture until accepted.

### Additional verification and UI

Test sequential percentage discounts (10% then 5% on an eligible 1,000 base gives 145 total, not 150), prior discounts reducing remaining capacity, exact boundary values, tiny margin breaches hidden by display rounding, zero net sales, negative capacity, missing cost, concurrent approval/edit, duplicate application, cross-branch authority and exception self-approval rejection. Do not mark business UAT passed merely because fixture arithmetic passes.

Use section 45's theme for the discount editor, policy administration, approval queue and decision history. Show requested total and additional discount, eligible base, failed conditions and required approver. Separate proposed, approved and applied amounts, and clearly label fixture policies as inactive examples.

```text
Use GarageX Master Prompt v2.17. Mode: DISCOVERY_ONLY.
Analyze section 52 with the pricing, costing, POS and job approval rules.
Preserve the Proposed status and example-only authority matrix.
Design exact three-condition eligibility, aggregate discount control,
version-bound approval, exception separation and safe concurrent application.
Return ownership, schema/API/UI impact, open policy decisions and tests mapped
to DISC-001–DISC-011. Do not grant permissions, approve policy or change code.
```

## 53. Customer Credit, Refunds and Waste Handling — Proposal v1.0

Source: user-provided GarageX rules, 8 October 2026.
Status: ข้อเสนอสำหรับออกแบบระบบ (Proposed).
Scope: เครดิตลูกค้า การรับคืนสินค้า การลดหนี้ การคืนเงิน และการจัดการของเสีย.

วงเงิน จำนวนวัน และระดับผู้อนุมัติเป็นนโยบายภายในที่ต้องกำหนดค่าจริงก่อนใช้งาน ตัวเลขเป็นเพียงตัวอย่าง Integrate with sections 46–52 without treating inclusion as policy approval. This section specifies proposed system controls, not legal entitlement to refuse refunds or authority to dispose of regulated waste.

### 1. เงื่อนไขเครดิตลูกค้า

เครดิตคือการอนุญาตให้ลูกค้ารับรถหรือสินค้าไปก่อน และชำระเงินภายในกำหนด

| หัวข้อ | กฎธุรกิจ |
| --- | --- |
| สิทธิ์ใช้เครดิต | ต้องได้รับอนุมัติบัญชีเครดิตก่อน ลูกค้าทั่วไปชำระทันที |
| วงเงิน | กำหนดแยกตามลูกค้าและบริษัท เช่น 30,000 บาท |
| ระยะเวลา | กำหนดจำนวนวัน เช่น 15 หรือ 30 วัน และระบุวันเริ่มนับ |
| วันครบกำหนด | คำนวณจากวันฐานที่ตกลง เช่น วันที่ออกใบแจ้งหนี้ และเก็บไว้ในเอกสาร |
| ตรวจวงเงิน | ตรวจเมื่ออนุมัติขายเชื่อ และตรวจซ้ำก่อนส่งมอบรถหรือสินค้า |
| หนี้เกินกำหนด | ระงับเครดิตใหม่ตามนโยบาย แม้วงเงินยังเหลือ |
| เกินวงเงิน | ชำระบางส่วนก่อน หรือขออนุมัติข้อยกเว้นเฉพาะรายการ |
| ปรับวงเงิน | ต้องมีผู้อนุมัติ เหตุผล และประวัติวงเงินก่อน–หลัง |
| ปลดระงับ | ต้องผ่านเงื่อนไขที่กำหนด หรือได้รับอนุมัติจากผู้มีอำนาจ |

#### สูตรวงเงินคงเหลือ

```text
วงเงินคงเหลือ = วงเงินเครดิตที่อนุมัติ
              − ยอดลูกหนี้คงค้าง
              − ยอดขายเชื่อที่อนุมัติแล้วแต่ยังไม่ตั้งลูกหนี้
```

- ห้ามนับเอกสารเดียวกันซ้ำ เมื่อเปลี่ยนยอดผูกพันเป็นลูกหนี้ ต้องปลดยอดผูกพันพร้อมกัน
- เงินรับล่วงหน้าลดความเสี่ยงเครดิตได้เมื่อจัดสรรให้รายการนั้นแล้ว
- การอนุมัติหลายเอกสารพร้อมกันต้องควบคุมยอดรวมไม่ให้เกินวงเงินโดยไม่มีข้อยกเว้น

ตัวอย่าง: วงเงิน 30,000 บาท หนี้คงค้าง 18,000 บาท และยอดผูกพัน 5,000 บาท เหลือวงเงินสำหรับงานใหม่ 7,000 บาท

### 2. เงื่อนไขการรับคืนสินค้าและคืนเงิน

แยกกระบวนการรับคืนสินค้า ลดหนี้ และจ่ายเงินคืน เพราะอาจเกิดคนละเวลา การลดหนี้ลูกค้าเครดิตอาจไม่มีเงินที่ต้องคืน

| กรณี | แนวทางดำเนินการ |
| --- | --- |
| ยกเลิกก่อนเริ่มงาน | คืนเงินที่รับไว้ หักเฉพาะค่าใช้จ่ายที่ตกลงกับลูกค้าและเกิดขึ้นจริง |
| ยกเลิกหลังเริ่มงาน | ประเมินงานและอะไหล่ที่ใช้จริงก่อนคำนวณยอดคืน |
| อะไหล่ยังไม่ใช้ | ตรวจสภาพและเงื่อนไขรับคืนก่อนอนุมัติ |
| อะไหล่ติดตั้งหรือใช้แล้ว | ตรวจเป็นกรณีเคลม งานแก้ไข หรือข้อยกเว้น ไม่คืนเข้าสต็อกพร้อมขายทันที |
| งานบริการไม่ผ่าน | เปิดงานตรวจสอบหรือแก้ไข และพิจารณาคืนบางส่วนหรือทั้งหมดตามผลอนุมัติ |
| รับชำระเกินหรือซ้ำ | ตรวจหลักฐานรับเงินจริงก่อนคืนส่วนเกิน |
| ขายเชื่อยังไม่ชำระ | ลดลูกหนี้ตามยอดอนุมัติ โดยไม่มีการจ่ายเงินคืน |
| ชำระบางส่วน | ปรับยอดหนี้ใหม่ แล้วคืนเฉพาะเงินที่รับเกินยอดที่ต้องชำระจริง |

#### กฎควบคุม

1. อ้างอิงใบขาย ใบสั่งซ่อม และรายการรับเงินต้นทางทุกครั้ง
2. ระบุเหตุผล รายการ จำนวน สภาพสินค้า และหลักฐานประกอบ
3. คำนวณจากราคาขายจริงหลังส่วนลด พร้อมจัดสรรส่วนลดระดับเอกสารอย่างเหมาะสม
4. จำนวนคืนสะสมต้องไม่เกินจำนวนขายที่เข้าเงื่อนไข ยอดเงินคืนสะสมต้องไม่เกินเงินรับที่คืนได้
5. แยกผู้ขอ ผู้อนุมัติ และผู้จ่ายเงินตามสิทธิ์
6. คืนผ่านช่องทางเดิมเป็นหลัก หากเปลี่ยนบัญชีหรือช่องทาง ต้องตรวจสอบผู้รับและอนุมัติข้อยกเว้น
7. บันทึกคืนเงินสำเร็จเมื่อมีหลักฐานยืนยันการจ่าย ไม่ใช่เพียงอนุมัติ
8. ตรวจสภาพสินค้าก่อนตัดสินใจเข้าสต็อกพร้อมขาย กักกัน เคลม หรือเป็นของเสีย
9. ป้องกันจ่ายคืนซ้ำเมื่อส่งคำขอใหม่หรือเกิดข้อผิดพลาดระหว่างดำเนินการ

#### สถานะคืนเงิน

```text
ร่าง → รอตรวจสอบ → รออนุมัติ → รอจ่ายคืน → คืนเงินสำเร็จ
```

สถานะเพิ่มเติม: ไม่อนุมัติ / ยกเลิก / จ่ายคืนไม่สำเร็จ

### 3. การจัดการของเสียและอะไหล่ชำรุด

ต้องแยกของเสียที่เป็นทรัพย์สินร้านออกจากอะไหล่เก่าของลูกค้าก่อนดำเนินการ

| ประเภท | วิธีจัดการ |
| --- | --- |
| อะไหล่ร้านชำรุดก่อนใช้ | ย้ายเข้ากักกัน ตรวจสาเหตุและสิทธิ์เคลม |
| อะไหล่เสียจากการทำงาน | อ้างอิงใบสั่งซ่อม ผู้ปฏิบัติงาน และสาเหตุ เพื่อพิจารณาผู้รับภาระต้นทุน |
| อะไหล่ถอดจากรถลูกค้า | บันทึกว่าคืนลูกค้า ฝากไว้เคลม หรืออนุญาตให้ร้านกำจัด |
| อะไหล่รอเคลมผู้จำหน่าย | แยกจากของเสียรอตัดจำหน่ายและติดตามผลเคลม |
| วัสดุใช้แล้ว เช่น น้ำมันหรือสารเคมี | แยกประเภท พื้นที่จัดเก็บ และบันทึกส่งมอบให้ผู้รับดำเนินการ |
| เศษวัสดุขายได้ | บันทึกจำนวนหรือน้ำหนัก ผู้ซื้อ ราคาขาย และเงินรับ |
| สินค้าสูญหาย | ใช้กระบวนการตรวจสอบและปรับปรุงสต็อกแยกจากของเสีย |

#### กฎควบคุม

1. กักกันทันทีเมื่อพบปัญหา เพื่อป้องกันการขายหรือเบิกใช้
2. การกักกันยังไม่ใช่การตัดมูลค่าสินค้า ต้องแยกสถานะทางกายภาพกับการอนุมัติตัดจำหน่าย
3. ห้ามตัดของเสียเกินจำนวนคงเหลือในคลังและล็อตนั้น
4. บันทึกรหัสอะไหล่ จำนวน หน่วย ล็อตหรือ Serial ถ้ามี ต้นทุน เหตุผล และรูปถ่าย
5. ตัดมูลค่าด้วยต้นทุนตามวิธีประเมินสินค้าคงคลังของระบบ ไม่ใช้ราคาขาย
6. ห้ามตัดต้นทุนซ้ำ หากอะไหล่ถูกเบิกและรับรู้เป็นต้นทุนงานแล้ว
7. ห้ามขายหรือทิ้งอะไหล่ของลูกค้าโดยไม่มีหลักฐานยินยอม
8. ปิดรายการเมื่อมีหลักฐานคืนผู้จำหน่าย ขายเศษ หรือกำจัดแล้ว
9. เงินขายเศษต้องบันทึกแยกและเชื่อมกับรายการของเสียเพื่อให้ตรวจสอบได้

### 4. ผู้มีอำนาจอนุมัติ

| รายการ | ผู้ตรวจสอบ | ผู้อนุมัติตามวงเงิน/เงื่อนไข |
| --- | --- | --- |
| เปิดหรือเพิ่มเครดิต | ฝ่ายบัญชี/ผู้ดูแลเครดิต | ผู้จัดการหรือเจ้าของ |
| ขายเกินวงเงิน | ฝ่ายบัญชี/ผู้ดูแลเครดิต | ผู้มีอำนาจอนุมัติเครดิต |
| รับคืนสินค้า | คลังและผู้รับผิดชอบงาน | หัวหน้างานหรือผู้จัดการ |
| คืนเงิน | ฝ่ายบัญชีตรวจยอดและหลักฐาน | ผู้มีอำนาจอนุมัติคืนเงิน |
| ตัดจำหน่ายของเสีย | คลังและช่างตรวจสภาพ | ผู้มีอำนาจอนุมัติตัดจำหน่าย |
| ขายเศษวัสดุ | คลังตรวจจำนวนและราคา | ผู้จัดการหรือเจ้าของ |

- ตั้งวงเงินอนุมัติแยกตามประเภทรายการ
- หากผู้ขอเป็นผู้อนุมัติระดับนั้นเอง ให้ส่งต่อผู้อนุมัติคนอื่นตามนโยบาย
- การเปลี่ยนยอดหรือรายการหลังอนุมัติต้องยกเลิกผลอนุมัติเดิมและส่งอนุมัติใหม่
- เก็บผู้ดำเนินการ เวลา เหตุผล เอกสารอ้างอิง และประวัติการเปลี่ยนสถานะ

### 5. เงื่อนไขตรวจรับระบบ

Preserve the supplied AC identifiers. Reference them as section 53 / AC-01, etc., to avoid collisions with acceptance IDs elsewhere.

| รหัส | สถานการณ์ | ผลลัพธ์ที่คาดหวัง |
| --- | --- | --- |
| AC-01 | วงเงินเหลือแต่หนี้เกินกำหนด | ระงับเครดิตตามนโยบาย |
| AC-02 | เปิดขายเชื่อพร้อมกันหลายใบ | ยอดรวมไม่เกินวงเงินโดยไม่มีอนุมัติข้อยกเว้น |
| AC-03 | คืนสินค้าจากใบขายเชื่อที่ยังไม่ชำระ | ลดลูกหนี้และไม่สร้างเงินคืน |
| AC-04 | ขอคืนเงินซ้ำจากรายการเดิม | ควบคุมยอดสะสมและป้องกันจ่ายซ้ำ |
| AC-05 | รับคืนสินค้าชำรุด | เข้ากักกันและยังเบิกขายไม่ได้ |
| AC-06 | ตัดของเสียจากอะไหล่ที่บันทึกต้นทุนงานแล้ว | ไม่เกิดต้นทุนซ้ำ |
| AC-07 | เปลี่ยนยอดหรือรายการหลังอนุมัติ | ยกเลิกผลอนุมัติเดิมและส่งอนุมัติใหม่ |
| AC-08 | ตรวจประวัติอนุมัติและเปลี่ยนสถานะ | พบผู้ดำเนินการ เวลา เหตุผล และเอกสารอ้างอิงครบถ้วน |

### Integration clarifications — design proposals

- Billing owns credit accounts, commitments, receivables, payment allocation and refund obligations; Inventory owns stock/inspection/disposition; WorkOrders owns job impact and customer-part custody references; Accounting owns approved recognition/write-off entries; Tax owns financial tax-document adjustments. Approval permissions are operation-specific; section 52's discount authority does not grant credit/refund/write-off authority.
- Credit aggregates across branches within the accepted customer/company credit account. Confirm currency, tax-inclusive exposure basis, due-date calendar, aging threshold, disputed debts and insurer/customer account mapping. Do not offset unrelated customer/company balances. Persist the due date and policy snapshot, not a dynamic date recalculated when master terms change.
- Reserve credit exposure atomically on approved credit commitments. When invoicing, replace the matching commitment with receivable exposure in the same transaction; do not count both. At delivery, evaluate the projected total including the existing reservation once, rather than charging the document to available credit a second time. Use per-account concurrency control for approval, invoicing, settlement, limit change and delivery validation.
- Allocated, verified advances reduce only the appropriate exposure and only once. Unallocated money is not blanket permission to release credit. Define how cancellations, reversed payments and adjustments reinstate exposure. An exception is scoped to a document/revision/amount/expiry and does not silently increase the permanent credit limit.
- For refunds, distinguish commercial adjustment entitlement from payment availability. First determine the approved adjusted amount owed, then the verified overpayment and eligible original receipts. Refund no more than both entitlement and refundable receipts after successful refunds and pending allocations. Do not assume every credit note requires cash payment; unpaid sales reduce receivables only.
- Example for mechanics only: original eligible charge 10,000, verified receipts 6,000. After an approved adjustment to 8,000, remaining receivable is 2,000 and refund is zero. If adjusted charge becomes 5,000 instead, potential overpayment is 1,000 before prior/pending refunds and other constraints. Taxes, fees, withholding, advance ownership and cancellation charges need accepted policies; do not infer them from this example.
- Source links are conditional: a retail refund has a sale, not necessarily a repair job; a credit-only adjustment has no cash receipt to refund. Require the actual relevant lineage without dummy jobs or receipts. Link each disbursement to eligible original payment allocations.
- Preserve proposed refund business states. Track each provider attempt independently, including Pending/Unknown/ConfirmedFailure/Succeeded. Timeout is not proof of failed payment. Reconcile the original attempt before retrying; a cancelled request cannot undo an externally completed refund. Reuse section 50's durable attempts, callback deduplication, evidence verification and recovery.
- Apply segregation of duties through actual user identity and operation permissions, not role labels alone. Destination-account changes invalidate applicability of prior payout approval and require recipient verification plus an exception decision. Preserve old approvals as history when a new revision requires reapproval; never erase their audit trail.
- Quarantine reduces usable availability but preserves physically held stock and its recorded value until the authorized valuation/disposition event. If quarantined items have active reservations, block their issue and mark/reallocate affected reservations through a controlled operation; do not let stale reservations authorize damaged stock release.
- Distinguish shop-owned inventory, issued/WIP or already-expensed job parts, customer-owned removed parts, and custody items. A shop-stock write-off validates current scoped quantity and valuation. Disposal of an already-issued expensed part records custody/disposition without a second stock issue or expense. WIP reclassification, if needed, follows accepted accounting policy rather than automatically creating another expense.
- Supplier claim, physical disposal, accounting write-off and scrap proceeds are separate events. Track their references so returning goods, receiving supplier credit, selling scrap or disposing a zero-book-value item cannot remove quantity or cost twice. Do not automatically net scrap cash against historical job cost. Customer consent is recorded evidence, not a substitute for verifying applicable disposal requirements before operational deployment.
- A case cannot close while its required disposition evidence or settlement is missing. Where repair-and-release from quarantine is allowed, define a separate accepted release outcome; the supplied closure examples do not silently authorize it. Lost inventory uses a separate investigation/adjustment process.

### Decisions still required

Actual credit limits/days, overdue/grace rules, calendar basis, currency/exposure basis, valid advance offsets, temporary exception expiry, refund eligibility/windows, allowed cancellation charges, acceptable payment evidence, refund destination changes, duty separation, waste valuation/approval thresholds, supplier claims, customer consent and disposition evidence. Regulated-material handling and tax treatment must be verified for the actual activity before implementation; this prompt supplies no blanket legal approval.

### Verification and UI additions

Add tests for commitment-to-receivable conversion preserving exposure; delivery not double-counting its own commitment; concurrent credit approvals exceeding a shared 7,000 remainder; receipt reversal increasing exposure; partial-payment adjustment without unnecessary refund; simultaneous refunds bounded by entitlement and receipts; unknown refund outcome reconciliation; unauthorized destination change; quarantine versus concurrent issue; and already-expensed disposal producing no duplicate cost.

Use section 45's Tailwind blue/white light theme for credit account/history, commitment exposure, overdue holds, refund review/approval/payout status, quarantine inspection, supplier claim, customer-part consent and disposition evidence. Display physical disposition, financial adjustment and payment result independently. Keep evidence and financial fields permission-scoped.

```text
Use GarageX Master Prompt v2.17. Mode: DISCOVERY_ONLY.
Analyze section 53's proposed credit/refund/waste rules with sections 46–52.
Design aggregate credit exposure and atomic commitment conversion; distinguish
return, credit adjustment and verified payout; distinguish ownership, quarantine,
physical disposal and accounting write-off without duplicate cost.
Preserve example-only limits and proposed policies. Map section 53 AC-01–AC-08
to API/UI behavior, transaction boundaries, recovery and meaningful tests.
List unresolved decisions. Do not approve policy or modify application code.
```

## 56. กฎการจองและปลดจองอะไหล่ — Proposal v1.0

วันที่จัดทำ: 8 ตุลาคม 2026
สถานะ: ข้อเสนอ Business Rules สำหรับให้กิจการยืนยันก่อนนำไปใช้งานจริง
ขอบเขต: POS คำสั่งซื้อ งานซ่อม งานนัดหมาย การจัดสรรสต็อก และการรับชำระเงินหลังหมดอายุการจอง

ระยะเวลาและสิทธิ์อนุมัติเป็นค่าเริ่มต้นที่เสนอ ไม่ใช่นโยบายที่เปิดใช้งานแล้ว หัวข้อนี้ขยาย PARTS-02 ในหัวข้อ 46 และเชื่อมกับหัวข้อ 50, 53 และ 54 การเพิ่มข้อเสนอไม่ได้เปลี่ยนสถานะ PARTS-02 เป็น Confirmed

### 56.1 หลักการและจำนวนสต็อก

การจองลดจำนวนพร้อมขายหรือพร้อมเบิก แต่ไม่ตัดสต็อกจริง การตัดสต็อกเกิดเมื่อยืนยันจ่ายอะไหล่ออกจากคลัง

| จำนวน | ความหมาย |
|---|---|
| OnHand | จำนวนคงเหลือจริงในคลัง |
| Reserved | จำนวนจองที่ยังไม่ได้เบิกหรือปลดจอง |
| Unavailable | จำนวนขายหรือเบิกไม่ได้ เช่น ชำรุดหรือกักตรวจ |
| Available | OnHand − Reserved − Unavailable |

- ห้ามหักซ้ำระหว่าง Reserved และ Unavailable
- แยกตามกิจการ สาขา คลัง รหัสอะไหล่ และมิติ Lot/Serial/หน่วยฐานเมื่อเกี่ยวข้อง
- ชำระแล้วแต่ยังไม่เบิกต้องกันจำนวนที่จัดสรรแล้วใน Reserved จนเบิกหรือปลดสิทธิ์ จำนวนค้างส่งที่ยังไม่มีสินค้าไม่ใช่ Reserved
- ตรวจ Available และบันทึกการจองในธุรกรรมเดียว ป้องกันจองชิ้นสุดท้ายพร้อมกัน

### 56.2 เริ่มจองเมื่อใด

| เหตุการณ์ | การจอง | เงื่อนไข |
|---|---|---|
| สร้างใบเสนอราคา | ไม่จอง | ตรวจพร้อมใช้เท่านั้น |
| เพิ่มสินค้าในตะกร้า POS | ไม่จอง | ป้องกันตะกร้าค้างกันสินค้า |
| ยืนยันคำสั่งซื้อและเข้าสู่ชำระเงิน | จอง | ตรวจราคาและจำนวนใหม่ |
| ลูกค้าอนุมัติใบเสนอราคางานซ่อม | จอง | ใบงานอนุมัติแล้วและถึงช่วงเตรียมงาน |
| นัดหมายล่วงหน้า | ไม่จองทันที | เริ่มก่อนนัดตามนโยบาย |
| เพิ่มอะไหล่ระหว่างซ่อม | จองเฉพาะส่วนเพิ่ม | ผ่านอนุมัติตามวงเงิน |
| สั่งซื้อจากผู้จำหน่าย | ไม่จองสต็อกจริง | บันทึกความต้องการรอสินค้าเข้า |

### 56.3 อายุการจอง — ค่าเริ่มต้นที่เสนอ

| ประเภท | ระยะเวลา | เมื่อครบกำหนด |
|---|---|---|
| POS/ออนไลน์รอชำระ | 15 นาทีหลังจองสำเร็จ | หมดอายุและคืนพร้อมใช้ |
| งานซ่อมอนุมัติรอเริ่ม | 24 ชั่วโมงหลังจองสำเร็จ | ปลดหากยังไม่เริ่มและไม่ต่ออายุ |
| นัดหมาย | เริ่มก่อนนัด 24 ชั่วโมง หมดอายุหลังนัด 2 ชั่วโมง | ปลดกรณีไม่มา |
| งานซ่อมเริ่มแล้ว | ทบทวนทุก 24 ชั่วโมง | แจ้งผู้รับผิดชอบให้ต่อหรือคืนการจอง |
| ชำระแล้วรอส่งมอบ | เปลี่ยนเป็นจัดสรรให้รายการชำระแล้ว | ไม่ใช้วันหมดอายุรอชำระ |

- งานซ่อมเริ่มแล้วไม่ปลดอัตโนมัติโดยไม่มีการตรวจสอบ ต้องมีผู้รับผิดชอบและแจ้งเตือนค้าง
- แยก ReviewAt ออกจาก ExpiresAt ซึ่งใช้ปลดอัตโนมัติ
- ใช้เวลาระบบ: now >= ExpiresAt ถือว่าหมดอายุสำหรับรายการที่กำหนดหมดอายุ
- แม้งานเบื้องหลังยังไม่ทำงาน ห้ามใช้สิทธิ์หมดอายุยืนยันเบิกหรือดำเนินการชำระต่อโดยไม่ตรวจใหม่

### 56.4 การต่ออายุ

- ต่อได้เฉพาะการจองที่ยังมีผลและมีจำนวนจองเหลือ
- หมดอายุต้องจองใหม่และตรวจ Available ใหม่ ห้ามแก้เวลาเพื่อคืนสิทธิ์เดิม
- POS รอชำระ: พนักงานต่อได้ 1 ครั้ง เพิ่ม 15 นาที พร้อมเหตุผล
- งานซ่อมรอเริ่ม: ผู้รับผิดชอบต่อได้ 1 ครั้ง เพิ่ม 24 ชั่วโมง ครั้งถัดไปหัวหน้างานอนุมัติ
- งานเริ่มแล้ว: ตามแผน พร้อมเหตุผลและวันทบทวนถัดไป
- เปิดหน้าจอ รีเฟรช หรือเรียก API ซ้ำไม่ต่ออายุอัตโนมัติ
- ต่ออายุไม่เพิ่มจำนวน ส่วนเพิ่มตรวจและจองแยก
- เก็บผู้ต่อ เหตุผล เวลาเดิม/ใหม่ และจำนวนครั้ง

### 56.5 การจองบางส่วน

กำหนด AllowPartialReservation ระดับรายการ ตัวอย่างต้องการ 5 ชุด มี Available 3 ชุด:

| นโยบาย | ผล |
|---|---|
| อนุญาตบางส่วน | จอง 3 รอจัดสรร 2 |
| ต้องครบ | ไม่จอง แจ้งขาด 2 |
| ชุดใช้ร่วมกัน | จองเมื่อส่วนประกอบครบตามจำนวนชุดใช้งานได้ |

- จำนวนรอจัดสรรไม่รวมใน Reserved
- สินค้าเข้าต้องจัดตามคิวและตรวจเอกสารยังมีผล
- ได้สินค้าบางส่วนไม่ต่ออายุเดิมอัตโนมัติ
- รับเงินเต็มทั้งที่จองไม่ครบต้องให้ลูกค้ารับทราบค้างส่งและเงื่อนไขส่งมอบก่อน
- เบิกบางส่วนลด OnHand และ Reserved เฉพาะเบิกจริง ที่เหลือคงกำหนดเดิม

### 56.6 ลำดับจัดสรร

ใช้เฉพาะของว่างหรือรับเข้าใหม่ ไม่แย่งการจองที่ยังมีผล

| ลำดับ | กลุ่ม |
|---|---|
| 1 | ชำระแล้วแต่ยังขาดสินค้า |
| 2 | งานซ่อมเริ่มแล้ว |
| 3 | งานอนุมัติถึงช่วงเตรียมงาน |
| 4 | คำสั่งซื้อยืนยันและมีสิทธิ์รอจัดสรร |

ภายในกลุ่มเรียงเวลาที่เข้าสู่สถานะมีสิทธิ์จัดสรรก่อน แล้วใช้รหัสรายการตัดสินเมื่อเวลาเท่ากัน รายการใหม่ที่ต้องใช้ทันทีเข้ากระบวนการเดียวกัน ไม่ข้ามคิว ผู้จัดการเปลี่ยนลำดับได้พร้อมเหตุผลและประวัติ แต่ไม่ยกเลิกการจองผู้อื่นอัตโนมัติ ข้ามสาขาต้องผ่านโอนสินค้า สต็อกต่างสาขาไม่ใช่พร้อมเบิกในสาขานี้

### 56.7 การปลดจอง

ปลดเฉพาะที่ยังไม่เบิกเมื่อหมดอายุ ยกเลิกคำสั่งซื้อ/ใบงาน/รายการ ลดจำนวน เปลี่ยนอะไหล่หรือคลัง ลูกค้าไม่มาเกินผ่อนผัน หรือผู้มีอำนาจสั่งพร้อมเหตุผล

ลดจำนวนให้ปลดเฉพาะส่วนลด เปลี่ยนอะไหล่/คลังต้องตรวจความพร้อมใหม่ก่อนยืนยัน อะไหล่เบิกแล้วต้องคืนผ่านกระบวนการคืน การปลดไม่เพิ่ม OnHand และไม่แทนรับคืน หากชำระแล้ว แยกสถานะสินค้าและเงิน การปลดไม่แปลว่าคืนเงินสำเร็จ

### 56.8 เงินสำเร็จหลังหมดอายุ

ต้องบันทึกว่าได้รับเงินแล้ว แต่ไม่คืนสิทธิ์เดิมอัตโนมัติ:

1. ตรวจผลผู้ให้บริการ เลขธุรกรรม ยอด สกุลเงิน และคำสั่งซื้อ
2. บันทึกผลแบบไม่ซ้ำ
3. ตรวจการจองและคำสั่งซื้อปัจจุบัน
4. หมดอายุให้จัดสรรใหม่ตาม Available และคิว
5. ดำเนินการตามผลและแจ้งผู้รับผิดชอบ

| สถานการณ์ | การดำเนินการ |
|---|---|
| มีครบและคำสั่งซื้อยังดำเนินการได้ | จัดสรรใหม่เป็นชำระแล้วรอส่งมอบ |
| มีบางส่วน | ชำระแล้วจัดสรรไม่ครบ ให้ลูกค้าเลือกรอ รับบางส่วน หรือคืนเงิน |
| หมด | ชำระแล้วรอแก้ไข แจ้งผู้รับผิดชอบและลูกค้าเลือกรอหรือคืน |
| คำสั่งซื้อยกเลิก | รับเงินหลังยกเลิก เข้ากระบวนการคืน ไม่เปิดกลับเอง |
| แจ้งธุรกรรมเดิมซ้ำ | ผลเดิม ไม่บันทึกเงิน จอง หรือตัดซ้ำ |

แม้ผู้ให้บริการระบุว่าชำระก่อนหมดอายุแต่แจ้งล่าช้า ต้องตรวจสิทธิ์สต็อกปัจจุบัน ไม่ดึงของที่จัดสรรให้ผู้อื่นแล้วกลับเอง

### 56.9 การควบคุมและประวัติ

แยกสถานะคำสั่งซื้อ ชำระเงิน และการจอง ทุกคำสั่งจอง ปลด เบิก และผลชำระต้อง idempotent การหมดอายุกับการยืนยันชำระพร้อมกันต้องควบคุมธุรกรรมข้อมูลที่เกี่ยวข้อง ห้าม Reserved ติดลบหรือจองเกิน Available เก็บเอกสาร ผู้ดำเนินการ เวลา จำนวน เหตุผลทุกครั้ง

### 56.10 เกณฑ์ยอมรับจากข้อเสนอ

| รหัส | กรณี | ผลที่ต้องได้ |
|---|---|---|
| 56/RES-AC01 | สองคนจองชิ้นสุดท้าย | สำเร็จคนเดียว |
| 56/RES-AC02 | ปลดซ้ำ | พร้อมใช้เพิ่มครั้งเดียว |
| 56/RES-AC03 | ถึง ExpiresAt แต่งานเบื้องหลังยังไม่ทำ | ใช้สิทธิ์เดิมไม่ได้ ต้องตรวจและจัดสรรใหม่ |
| 56/RES-AC04 | ต่อรายการหมดอายุ | ปฏิเสธ ต้องสร้างใหม่ |
| 56/RES-AC05 | ต้องการ 5 มี 3 อนุญาตบางส่วน | Reserved เพิ่ม 3 รอ 2 |
| 56/RES-AC06 | เบิก 2 จากจอง 3 | OnHand และ Reserved ลด 2 เหลือจอง 1 |
| 56/RES-AC07 | ผลชำระซ้ำ | ไม่บันทึกเงินหรือจัดสรรซ้ำ |
| 56/RES-AC08 | รับเงินหลังหมดอายุและไม่พอ | บันทึกสำเร็จพร้อมรอแก้ไข สต็อกไม่ติดลบ |
| 56/RES-AC09 | รับเงินล่าช้า ของเป็นสิทธิ์ผู้อื่น | ไม่แย่งการจองยังมีผล |
| 56/RES-AC10 | รับเงินหลังยกเลิก | เข้ากระบวนการคืน ไม่เปิดคำสั่งซื้อเอง |
| 56/RES-AC11 | งานเริ่มแล้วถึงทบทวน | แจ้งผู้รับผิดชอบ ไม่ปลดอัตโนมัติ |

### 56.11 Integration clarifications — ข้อเสนอออกแบบเพิ่มเติม

- เชื่อมสูตรหัวข้อ 46 โดย U = OnHand − Unavailable และ A = U − Reserved การเบิก q ใช้สิทธิ์ของตน r ต้องผ่าน q ≤ U และ q − r ≤ A ลด OnHand ด้วย q และ Reserved ด้วย r ใน transaction เดียว ไม่ลด Available ซ้ำ
- เมื่อของที่ถูกจองเข้ากักกัน ต้องย้าย/ปลด allocation ที่ใช้ไม่ได้พร้อมย้ายจำนวนไป Unavailable และสร้างความต้องการรอจัดสรรตามนโยบาย ห้ามนับหน่วยเดียวทั้ง Reserved และ Unavailable หรือทำให้คำสั่งซื้อดูว่ามีของครบทั้งที่ของใช้ไม่ได้
- การหมดอายุต้องปลด ledger และยอดรวมครั้งเดียวภายใต้ lock/การควบคุมรุ่นข้อมูล ก่อนคำนวณพร้อมจัดสรรใหม่ ห้าม API หักรายการหมดอายุออกเองแล้ว worker ปลดซ้ำอีกครั้ง
- Payment Pending/Unknown ไม่ใช่ชำระล้มเหลว ตามข้อเสนอสามารถหมดอายุการจองได้แต่ต้องติดตาม payment attempt ต่อ ห้ามสร้างการเรียกเก็บใหม่อัตโนมัติเพียงเพราะหมดอายุ กรณีสำเร็จภายหลังใช้ 56.8
- ยืนยันเงินที่ตรวจสอบแล้วต้องเก็บได้แม้ไม่มีสต็อก แยกการรับเงินสำเร็จจาก fulfillment การจัดสรรล้มเหลวต้องไม่ทำให้หลักฐานรับเงินสูญหาย ใช้ durable event/inbox และ recovery ตามขอบเขต modular monolith ไม่อ้างว่าธุรกรรมฐานข้อมูลย้อนเงินผู้ให้บริการได้
- ผล callback ซ้ำ/สลับลำดับต้องไม่ถอยสถานะสำเร็จกลับเป็นรอ การคำนวณรายได้ ภาษี และคืนเงินคงใช้หัวข้อ 53–54 ไม่ถือว่าจองหรือจัดสรรสำเร็จเท่ากับรับรู้รายได้
- การเปลี่ยนคลัง/อะไหล่ต้องออกแบบ atomic swap หากจัดสรรใหม่ไม่ได้ให้คงสิทธิ์เดิมที่ยังมีผล หรือใช้ข้อยกเว้นที่อนุมัติ ห้ามปลดเดิมก่อนโดยไม่แสดงผลกระทบ
- การจองชุดต้องตรวจทุกส่วนประกอบในธุรกรรมเดียว คิวต้องใช้วิธีเดียวกันทุกช่องทาง รวมงานจัดสรรอัตโนมัติและคำสั่งจองใหม่
- เก็บ policy version, scope, source document/line, reservation/allocation ID, quantity history, ExpiresAt, ReviewAt, extension count, eligible queue time, payment reference และผู้อนุมัติ ใช้ UTC timestamps และแสดง Asia/Bangkok
- กำหนดเพิ่มเติมก่อนพัฒนา: จุดเริ่มช่วงเตรียมงาน, เวลาเริ่มนับการต่ออายุจากกำหนดเดิมหรือเวลาปัจจุบัน, อายุ allocation ใหม่หลังได้บางส่วน, เปลี่ยนนัด/เริ่มงานแล้วเปลี่ยน TTL อย่างไร, นิยามชำระแล้วเมื่อจ่ายบางส่วน, ยกเลิก/คืนเงินระหว่างรอส่งมอบ และสิทธิ์ปลด allocation ของงานชำระแล้ว ค่าเริ่มต้นจากข้อเสนอจะเปิดใช้ได้เมื่อกิจการยืนยัน

### 56.12 ลำดับออกแบบและตรวจรับ

1. บันทึก policy decisions และเชื่อม PARTS-02 โดยไม่ปิดประเด็นที่ยังไม่ยืนยัน
2. ออกแบบ state transitions ของ reservation, allocation, demand และ payment แยกกัน ระบุผู้มีสิทธิ์และผลต่อจำนวนทุก transition
3. ออกแบบฐานข้อมูล/transaction สำหรับจอง ต่ออายุ หมดอายุ ปลด เบิก และคิว พร้อมข้อบังคับ Company/Branch และ idempotency
4. ออกแบบ recovery สำหรับรับเงินล่าช้า/ไม่ทราบผล และการจัดสรรหลัง callback ล้มเหลว
5. ใช้ Tailwind ธีมน้ำเงิน–ขาวโทนสว่าง แสดงจำนวนจอง/รอจัดสรร เวลาหมดอายุ/ทบทวน ผลชำระ และงานต้องแก้ไขอย่างชัดเจน
6. ทดสอบ 11 เกณฑ์ข้างต้น พร้อม expiration-versus-payment, extension-versus-expiration, quarantine-versus-issue, queue fairness, atomic swap failure, duplicate/out-of-order callbacks และ cross-company access รายงานผลจริง ไม่ถือว่ามีรายการทดสอบเท่ากับผ่านแล้ว

```text
Use GarageX Master Prompt v2.17. Mode: DISCOVERY_ONLY.
Design section 56 reservation lifecycle integrated with sections 46, 50, 53–54.
Preserve proposed TTLs and approval limits as inactive until confirmed.
Define stock invariants, queue allocation, expiry and review semantics,
partial fulfillment, paid allocations, late-payment recovery and audit.
Return policy decisions, schema/API/UI proposals and mapped test scenarios.
Do not modify application code in this design round.
```

## 60. กฎรับประกันงานซ่อมและงานแก้ไข — Proposal v1.0

วันที่จัดทำ: 8 ตุลาคม 2026
สถานะ: ข้อเสนอ Business Rules สำหรับให้กิจการยืนยันก่อนใช้งานจริง
ขอบเขต: รับแจ้ง → ตรวจสิทธิ → วิเคราะห์สาเหตุ → อนุมัติ → แก้ไข → QC → ส่งมอบและปิดงาน

ระยะรับประกัน เลขไมล์ และวงเงินตั้งค่าตามกิจการ งานรับประกันต้องอ้างใบงานและรายการซ่อมเดิม ระบุสิทธิ ผู้รับภาระต้นทุน และส่วนเรียกเก็บเป็นรายรายการ การรวมข้อเสนอนี้ไม่ถือว่าอนุมัตินโยบายแล้ว

### 60.1 ระยะเวลาและเลขไมล์

| หัวข้อ | กฎที่เสนอ |
|---|---|
| เริ่มสิทธิ | วันที่ส่งมอบหลังซ่อมพร้อมเลขไมล์ส่งมอบ |
| รูปแบบ | เวลา ระยะทาง หรือทั้งสอง |
| ใช้ทั้งสอง | สิ้นสุดเมื่อถึงอย่างใดก่อน ตามเงื่อนไขที่แจ้งลูกค้า |
| กำหนดสิทธิ | แยกอะไหล่และค่าแรงรายรายการได้ |
| วันตรวจสิทธิ | วันที่แจ้งปัญหาพร้อมหลักฐานเลขไมล์ ตรวจไม่ได้ส่งผู้มีอำนาจ |
| นัดตรวจภายหลัง | แจ้งภายในสิทธิ ไม่ตัดเพราะกิจการนัดหลังหมดระยะ |
| ไมล์ผิดปกติ | ลดลง เปลี่ยนเรือนไมล์ อ่านไม่ได้ ต้องตรวจหลักฐาน ไม่ปฏิเสธอัตโนมัติ |

90 วัน หรือ 5,000 กิโลเมตร แล้วแต่อย่างใดถึงก่อน เป็นตัวอย่างเท่านั้น เก็บเงื่อนไขฉบับส่งมอบ นโยบายใหม่ไม่แก้สิทธิเดิมอัตโนมัติ

### 60.2 รายการคุ้มครอง

| ปัญหา | การพิจารณา |
|---|---|
| ประกอบ/ติดตั้งผิด | ค่าแรงและวัสดุจำเป็นตามขอบเขตอนุมัติ |
| อะไหล่กิจการขายชำรุด | ตรวจสิทธิอะไหล่ แยกค่าแรงถอด–ติดตั้ง |
| อาการเดิมกลับ | ตรวจว่าเกี่ยวงานเดิมหรือเสียใหม่ |
| เสียหายต่อเนื่อง | หลักฐานและอนุมัติขอบเขตชดเชย |
| ลูกค้านำอะไหล่เอง | แยกคุณภาพอะไหล่จากคุณภาพติดตั้ง |
| แก้ก่อนส่งมอบ | งานแก้ภายใน ยังไม่เริ่มประกันลูกค้า |

อาการเหมือนเดิมไม่เท่ากับสาเหตุเดิม ต้องเก็บวิเคราะห์และเหตุผลอนุมัติ/ปฏิเสธ

### 60.3 ข้อยกเว้น

กิจการอาจกำหนดสึกหรอปกติ อุบัติเหตุ ใช้ผิดประเภท ดัดแปลง หรือละเลยบำรุงที่เกี่ยวกับความเสียหาย โดย:

- มีหลักฐานความเกี่ยวข้องกับความเสียหาย
- ซ่อมที่อื่นไม่ยกเลิกสิทธิทุกส่วนอัตโนมัติ พิจารณารายการ
- สิ้นเปลืองอาจคุ้มครองหากเสียจากติดตั้งผิดหรือข้อบกพร่องที่คุ้มครอง
- แจ้งปฏิเสธพร้อมช่องทางทบทวน
- ตรวจความสอดคล้องกฎหมายก่อนใช้นโยบายจริง เอกสารนี้ยังไม่ใช่ผลการตรวจทางกฎหมาย

### 60.4 ผู้รับภาระต้นทุน

| สาเหตุยืนยัน | ภาระตามนโยบายอนุมัติ |
|---|---|
| ฝีมือ/กระบวนการกิจการ | กิจการรับต้นทุนแก้ไข |
| อะไหล่บกพร่อง ผู้ขายรับเคลม | เรียกคืนตามขอบเขตรับรอง |
| ผู้ขายรับเฉพาะอะไหล่ | แยกค่าแรง/อื่นตามสิทธิให้ลูกค้า |
| ลูกค้าใช้ผิดและมีหลักฐาน | เฉพาะงานที่ลูกค้ายินยอม |
| หลายสาเหตุ | แบ่งรายรายการ/สัดส่วนพร้อมเหตุผลและอนุมัติ |
| ยังสรุปไม่ได้ | ติดตามต้นทุนรอพิจารณา ไม่ตั้งหนี้ลูกค้าอัตโนมัติ |
| ช่วยเหลือนอกประกัน | กิจการรับภาระ goodwill ที่อนุมัติ |

สิทธิลูกค้าแยกจากสิทธิเรียกคืนผู้ขาย ผู้ขายปฏิเสธภายหลังไม่ทำให้เรียกเก็บลูกค้าอัตโนมัติ ระบุช่างเพื่อติดตามคุณภาพ ไม่หักเงินพนักงานอัตโนมัติ

### 60.5 เรียกเก็บเพิ่มเติม

เฉพาะนอกความคุ้มครองและลูกค้าอนุมัติขอบเขต/ราคาก่อนทำ เช่น งานใหม่ไม่เกี่ยวเดิม อัปเกรดอะไหล่โดยยอมรับส่วนต่าง ค่าตรวจเมื่อไม่เข้าเงื่อนไขที่แจ้งไว้ก่อนตรวจ หรืองานเพิ่มที่อนุมัติใบเสนอราคารุ่นใหม่

1. ใบงานเดียวแยกรับประกัน / ลูกค้าชำระ / กิจการช่วยเหลือได้
2. หลักฐานยินยอมมีเวลา ผู้ยืนยัน รุ่นใบเสนอราคา
3. เกินวงเงินต้องขอเพิ่มก่อนทำส่วนเกิน
4. ไม่อนุมัติให้หยุดส่วนนั้น เก็บสภาพรถและแนวทางส่งคืน
5. ห้ามเก็บซ้ำส่วนอนุมัติประกัน เว้นข้อเท็จจริงใหม่ผ่านทบทวนและแจ้งลูกค้า การเปลี่ยนเป็นงานมีค่าใช้จ่ายยังต้องผ่านกฎยินยอมข้างต้น

### 60.6 ขั้นตอนและผู้อนุมัติ

| ขั้นตอน | ผู้รับผิดชอบ | ข้อมูล |
|---|---|---|
| รับแจ้ง | ที่ปรึกษา | งานเดิม อาการ วันแจ้ง ไมล์ หลักฐาน |
| ตรวจสิทธิ | ที่ปรึกษา/ระบบ | เวลา ระยะทาง เงื่อนไขเดิม |
| หาสาเหตุ | ช่าง/หัวหน้า | ผลตรวจ สาเหตุ รายการแก้ |
| อนุมัติประกัน | ตามวงเงิน | ขอบเขต ผู้รับต้นทุน เหตุผล |
| อนุมัติเรียกเก็บ | ลูกค้า | รายการ ราคา วงเงิน |
| แก้และ QC | ช่าง/ผู้ตรวจ | อะไหล่ ค่าแรง ผลทดสอบ งานจริง |
| ส่งมอบปิด | ที่ปรึกษา | วัน ไมล์ สิทธิหลังแก้ |

ผู้เสนอไม่ควรอนุมัติเอง หากบุคลากรจำกัดต้องกำหนดข้อยกเว้นสิทธิ์และบันทึกการตรวจทาน

### 60.7 สิทธิหลังแก้และควบคุม

- ต้องเลือกสิทธิเดิมต่อ / เริ่มใหม่เฉพาะส่วนแก้ / ระยะขั้นต่ำหลังแก้ให้ชัด
- อะไหล่และค่าแรงแยกสิทธิได้ แสดงวัน/ไมล์สิ้นสุดบนส่งมอบ
- เปิดใบงานแก้ใหม่เชื่อมงานและรายการเดิม ห้ามเขียนทับประวัติ
- เก็บต้นทุนจริงแม้ลูกค้าจ่ายศูนย์
- อะไหล่ถอดรอเคลมแยกสถานะและตำแหน่ง ไม่กลับพร้อมขายทันที
- คำสั่งซ้ำไม่เบิก ตัด หรือเรียกเก็บซ้ำ
- ทุกสถานะเก็บผู้ทำ ผู้อนุมัติ เหตุผล

### 60.8 นโยบายที่กิจการต้องยืนยัน

- [ ] เวลา/ไมล์ของแต่ละประเภทงาน
- [ ] ค่าแรงกรณีเคลมอะไหล่
- [ ] ข้อยกเว้นและหลักฐาน
- [ ] ค่าตรวจและเงื่อนไขเรียกเก็บ
- [ ] วงเงินและผู้อนุมัติ
- [ ] ช่วยเหลือนอกประกัน
- [ ] สิทธิหลังแก้ไข

### 60.9 Integration clarifications — ข้อเสนอออกแบบเพิ่มเติม

1. ผูก WarrantyEntitlement กับ original job item, vehicle, delivery event และ policy snapshot แยก Claim, diagnosis, coverage decision, repair job และ supplier recovery พร้อม Company/Branch scope การรวมรถหัวข้อ 55 ไม่เพิ่มสิทธิหรือทำใบงานเดิมสูญหาย
2. กำหนดขอบเขตวันเริ่ม/วันสิ้นสุด การนับวัน/เดือน และไมล์เท่าขีดจำกัดก่อนพัฒนา เก็บหน่วยและหลักฐานแปลงไมล์/กิโลเมตรตามหัวข้อ 48 ไม่เอาค่าไมล์คนละหน่วยมาเทียบ ไม่ตัดสินสิทธิจากวันนัดแทนวันแจ้งที่พิสูจน์ได้ ข้อมูลขาด/ขัดแย้งส่งทบทวน ไม่อนุมานว่าเข้าเงื่อนไขหรือหมดสิทธิ
3. แยกงานแก้ก่อนส่งมอบตาม QC หัวข้อ 47 จาก claim หลังส่งมอบ เปิดรายการแก้ไขที่ตรวจย้อนกลับได้โดยไม่เริ่มสิทธิจาก failed QC และไม่เปิดแก้งานเก่าที่ปิดแล้วเพื่อซ่อนต้นทุน
4. Coverage approval ไม่เท่ากับ customer charge approval หรือ supplier recovery approval ผูกแต่ละผลกับรุ่นข้อมูลและขอบเขต รายการมีหลายผู้รับภาระให้แยก amount/สัดส่วนที่รวมตรงต้นทุนหรือยอดที่กำลังจัดสรร ห้ามสับสน cost allocation กับราคาที่เรียกเก็บ
5. ต้นทุนงานแก้ใช้หัวข้อ 46/51 ของรอเคลมใช้ custody/condition ตามกรรมสิทธิ์ ห้ามบวกเป็นสินค้าของร้านเพียงเพราะรับคืนจากลูกค้า เก็บชิ้นเดิม/Serial และชิ้นทดแทนเชื่อมกัน การเคลมผ่านไม่แปลว่ารับของทดแทนหรือรับเครดิตแล้ว
6. ต้นทุนรอพิจารณาเป็นสถานะติดตาม ไม่ได้สั่งลงบัญชีพักอัตโนมัติ ให้ใช้ account mapping ที่กิจการยืนยัน ยอดเรียกคืนผู้ขายคงเป็น proposed/approved/recognized/settled แยกกัน ไม่สร้างลูกหนี้หรือรายได้จากเพียงคำขอเคลม ใช้หัวข้อ 49/54 สำหรับนโยบายบัญชีที่เกี่ยวข้อง
7. ปิดงานซ่อมลูกค้าแยกจากปิดเคลมผู้ขายได้ตามนโยบายที่ยืนยัน ต้องมีรายการติดตาม recovery ค้าง การปฏิเสธผู้ขายไม่ย้อนสิทธิลูกค้าหรือสร้างยอด POS ใหม่เอง การคืนเงินลูกค้าผ่านหัวข้อ 53 แยกจากอนุมัติรับประกัน
8. ตรวจ claim ซ้ำตามงานเดิม รายการ และเหตุการณ์ แต่ไม่ห้ามแจ้งซ้ำอาการใหม่โดยเด็ดขาด ใช้ idempotency กับคำขอเดิมและตรวจ active claims ป้องกันเบิก/เรียกคืนซ้ำ พร้อม audit เก็บผลทบทวนและเหตุผลเดิมทุกครั้ง
9. สิทธิหลังแก้ผูกชิ้น/รายการที่แก้และ delivery ใหม่ ไม่ reset ทุกส่วนของรถ เก็บสิทธิเดิมและใหม่เพื่อคำนวณตามนโยบาย ไม่เปลี่ยนย้อนหลังด้วย master policy ล่าสุด สิทธิข้ามสาขา การเปลี่ยนเจ้าของ และข้อยกเว้นผู้อนุมัติยังต้องกำหนด

### 60.10 เกณฑ์ตรวจรับที่เสนอเพิ่มเติม

| รหัส | กรณี | ผลคาดหวัง |
|---|---|---|
| 60/WAR-AC01 | แจ้งในสิทธิ นัดตรวจหลังหมด | ใช้วันแจ้งและหลักฐาน ไม่ปฏิเสธจากวันนัด |
| 60/WAR-AC02 | เวลา/ระยะทางแตะขีดจำกัด | ใช้ boundary ของ policy snapshot ที่ยืนยัน |
| 60/WAR-AC03 | ไมล์ลด/อ่านไม่ได้/หน่วยต่าง | ตรวจหลักฐาน/แปลงหน่วย ไม่ปฏิเสธอัตโนมัติ |
| 60/WAR-AC04 | นโยบายเปลี่ยน | งานเดิมใช้ฉบับเดิม |
| 60/WAR-AC05 | อาการเดิม | ต้องมีสาเหตุและผลพิจารณา ไม่อนุมัติอัตโนมัติ |
| 60/WAR-AC06 | ประกัน+ลูกค้าจ่าย+goodwill | แยกต้นทุนและยอดเรียกเก็บเฉพาะอนุมัติ |
| 60/WAR-AC07 | ผู้ขายปฏิเสธเคลมภายหลัง | ไม่เรียกเก็บลูกค้าหรือหักช่างอัตโนมัติ |
| 60/WAR-AC08 | ค่าตรวจ/งานเพิ่มไม่อนุมัติ | ไม่ทำส่วนคิดเงินเกินสิทธิ |
| 60/WAR-AC09 | งานแก้ลูกค้าจ่ายศูนย์ | ยังเก็บอะไหล่/ค่าแรง/ต้นทุนจริง |
| 60/WAR-AC10 | ชิ้นถอดรอเคลม | ไม่เป็นพร้อมขายหรือเพิ่มมูลค่าร้านโดยไม่มีฐาน |
| 60/WAR-AC11 | คำสั่งเดิมซ้ำ/พร้อมกัน | ไม่เปิดงาน เบิก หรือตั้งเรียกเก็บซ้ำ |
| 60/WAR-AC12 | ส่งมอบงานแก้ | ออกสิทธิหลังแก้ตามนโยบายเฉพาะส่วน ไม่ทับงานเก่า |
| 60/WAR-AC13 | ผู้เสนออนุมัติเอง | บังคับแยกหน้าที่หรือข้อยกเว้นที่ยืนยันและตรวจทาน |
| 60/WAR-AC14 | อ้างงานข้ามกิจการ/สาขา | ตรวจ scope และสิทธิ์ก่อนเปิดเผย/ดำเนินการ |

### 60.11 ลำดับออกแบบ

ยืนยันนโยบาย → ออกแบบสิทธิและ policy snapshot → claim/diagnosis/review → อนุมัติรายรายการและ customer consent → repair/QC/cost → ส่งมอบสิทธิหลังแก้ → แยกติดตาม supplier recovery → ตรวจรับตามเกณฑ์

UI ใช้ Tailwind น้ำเงิน–ขาวโทนสว่าง แสดงงานเดิม เงื่อนไขส่งมอบ วันแจ้ง หลักฐานไมล์ ผลวิเคราะห์ รายการคุ้มครอง/เรียกเก็บ ผู้รับต้นทุน และสิทธิหลังแก้ โดยแยกสถานะลูกค้ากับเคลมผู้ขาย

```text
Use GarageX Master Prompt v2.17. Mode: DISCOVERY_ONLY.
Design section 60 warranty and rework linked to original repair items.
Preserve proposed policies and historical entitlement snapshots.
Separate customer coverage, charge consent, internal cost and supplier recovery.
Define evidence-based eligibility, policy boundaries, repeat claims, approval
revisions, replacement-part custody and post-repair entitlement before coding.
Return decisions, schema/API/UI proposals and tests mapped to 60/WAR-AC01–14.
Do not modify application code in this design round.
```

## 61. กฎอะไหล่ที่ลูกค้านำมาเอง — Proposal v1.0

วันที่จัดทำ: 8 ตุลาคม 2026
สถานะ: ข้อเสนอ Business Rules สำหรับให้กิจการยืนยันก่อนใช้งานจริง
ขอบเขต: ตรวจรับ → ตรวจความเหมาะสม → จัดเก็บ → ใช้กับงาน → คืน/จัดการความเสียหาย → ปิดรายการ

ติดตามจำนวน เจ้าของ และผู้ถือครองแยกจากสต็อกและต้นทุนอะไหล่ร้าน เชื่อมกับหัวข้อ 47, 49, 51, 53, 59 และ 60 ไม่ถือว่าข้อเสนอเป็นนโยบายอนุมัติแล้ว

### 61.1 ตรวจรับ

- เชื่อมลูกค้า รถ ใบงาน พร้อมชื่ออะไหล่ ยี่ห้อ รุ่น รหัส Serial/Lot และหน่วย
- แยกจำนวนลูกค้าแจ้งกับตรวจรับจริง วันที่ ผู้ส่งมอบ ผู้รับ
- เก็บสภาพใหม่/ใช้แล้ว ปิดผนึก/เปิดแล้ว ชำรุด/ยังตรวจไม่ได้
- ภาพสินค้า บรรจุภัณฑ์ ตำหนิ และหลักฐานลูกค้ายืนยันรับ
- ปิดผนึกต้องระบุว่าตรวจเฉพาะภายนอก ตรวจภายในเมื่อเปิด พบต่างต้องบันทึกและแจ้ง
- รับฝากไม่เท่ากับยืนยันตรงรุ่น เหมาะสม หรือพร้อมติดตั้ง

### 61.2 ตรวจความเหมาะสม

| ผล | การดำเนินการ |
|---|---|
| ตรงรุ่น สภาพเหมาะ | ใช้ตามงานอนุมัติ |
| ข้อมูลไม่พอ | พักให้ช่างตรวจ |
| ผิดรุ่น/ใช้ร่วมไม่ได้ | ระงับ แจ้งลูกค้า |
| ชำรุด/ไม่ปลอดภัย | ปฏิเสธติดตั้งพร้อมเหตุผล |

ลูกค้ายินยอมไม่ทำให้ติดตั้งของที่ช่างประเมินว่าไม่ปลอดภัยได้

### 61.3 จัดเก็บและจำนวน

- แยกพื้นที่/ภาชนะ ป้ายเจ้าของและใบงาน ไม่รวม Available, Reserved หรือมูลค่าสินค้าร้าน
- ห้ามใช้รถ/งานอื่นโดยไม่มีอนุมัติและหลักฐานเจ้าของ
- รับ ส่งช่าง รับกลับ ใช้ คืน สูญหาย ทำลาย ต้องมีคน เวลา จำนวน อ้างอิง
- แยกสถานที่/ผู้ถือครองจากการใช้งาน ส่งช่างแต่ไม่ติดตั้งยังเป็นคงเหลือ

สมการตามข้อเสนอในกรณีไม่มีผลต่างค้าง:

```text
รับเข้าสะสม = ใช้กับงานสุทธิ + คืนลูกค้าสะสม + ตัดออกอนุมัติแล้ว + คงเหลือในความดูแล
ใช้สุทธิ = ติดตั้ง/ใช้จริง − ถอดกลับเข้าความดูแล
```

ของชำรุดยังอยู่ร้านเป็นคงเหลือแยกสภาพจนคืนหรือจัดการอนุมัติ สูญหายรอสอบสวนแสดงผลต่างรอตรวจ ไม่เป็นพร้อมใช้ ไม่ปิดโดยไร้อนุมัติ ต้องแสดงผลต่างแยกในรายงานจนได้ข้อยุติ

### 61.4 ใช้กับงาน

- เฉพาะผ่านตรวจและขอบเขตอนุมัติ เก็บส่งช่าง ใช้จริง เหลือ ผู้ติดตั้ง เวลา
- ไม่ใช้เกินพร้อมใช้และไม่ยืนยันซ้ำ
- ถอดกลับบันทึกรับกลับ/สภาพใหม่ ไม่ลบติดตั้งเดิม
- พบผิดปกติหยุดส่วนเกี่ยวข้องและแจ้งก่อนทำเพิ่ม
- ค่าแรงตรวจ ติดตั้ง ดัดแปลง ถอดเปลี่ยนต้องเสนอและอนุมัติก่อนทำ

### 61.5 คืน

| ประเภท | ข้อมูล |
|---|---|
| ไม่ใช้ | จำนวน/สภาพขณะคืน |
| ติดตั้งแล้วถอด | เหตุผลและสภาพหลังใช้ |
| ของเดิมถอดจากรถ | ทะเบียนแยกจากของนำมา |
| บรรจุภัณฑ์/อุปกรณ์ | รายการที่ตกลงคืน |

ระบุผู้รับ วัน จำนวน หลักฐาน ผู้รับแทนต้องมีสิทธิ์ตามนโยบาย คืนบางส่วนคงยอดเหลือ ไม่เปลี่ยนเป็นคืนครบ ของเดิมจากรถต้องมีเหตุการณ์รับเข้าทะเบียนของตน ไม่ปนยอดรับของนำมา

### 61.6 เสียหาย/สูญหาย

- เก็บจำนวน สภาพ ภาพ เวลาพบ ผู้ถือครองล่าสุด ผลกระทบ
- สาเหตุแยกเดิม/บกพร่อง/จัดเก็บ/ติดตั้ง/รอสอบสวน ไม่สรุปจากผู้พบ
- ผู้มีอำนาจตรวจและอนุมัติซ่อม เปลี่ยน ชดเชย หรือคืน
- มูลค่าลูกค้าแจ้ง/หลักฐานซื้อแยกจากต้นทุนร้านและชดเชยอนุมัติ
- ห้ามทิ้ง ทำลาย ส่งเคลมแทนโดยไม่มีอนุญาต
- ตัดออกมีเหตุผล ผู้อนุมัติ หลักฐานและป้องกันซ้ำ

### 61.7 รับประกัน

| เรื่อง | เงื่อนไข |
|---|---|
| ตัวอะไหล่ | ระบุรับประกันหรือไม่ ใครเคลม |
| ฝีมือติดตั้ง | เวลา/ไมล์/ขอบเขตแยก |
| เสียหายจากติดตั้ง | ตรวจสาเหตุและความรับผิดร้าน |
| บกพร่อง/ผิดรุ่น | ตรวจและระบุภาระถอด–ติดตั้งใหม่ |
| เสียหายส่วนอื่น | ตามหลักฐาน ไม่ปฏิเสธทั้งหมดอัตโนมัติ |

แจ้งและเก็บยอมรับก่อนงาน ไม่ใช้ “ลูกค้านำมา ร้านไม่รับผิดชอบทุกกรณี” แทนตรวจสาเหตุ แยกตัวอะไหล่จากการจัดเก็บ/ทำงานร้าน เชื่อมงานเดิม รายการติดตั้ง เงื่อนไขฉบับส่งมอบตามหัวข้อ 60 เวลา/ไมล์ จุดเริ่ม ค่าใช้จ่ายต้องกำหนดโดยกิจการ

### 61.8 ปิดงานและค้างคืน

กระทบยอดรับ–ใช้–คืน–ตัด–คงเหลือก่อนปิดรับฝาก งานซ่อมอาจปิดตามนโยบายขณะของค้างคืนได้ แต่รับฝากยังเปิดติดตาม ห้ามปิดจนคืนหรือจัดการอนุมัติครบ มีหลักฐาน หากไม่มารับเก็บการติดต่อและใช้เงื่อนไขตกลง ไม่เป็นของร้านหรือทิ้งเอง รายงานแสดงเจ้าของ งาน จำนวน สภาพ ที่เก็บ ติดต่อล่าสุด

### 61.9 สิทธิและประวัติ

| บทบาท | หน้าที่เสนอ |
|---|---|
| รับรถ/รับฝาก | ตรวจรับ หลักฐาน ประสาน |
| ผู้ดูแล | เก็บ ส่งช่าง รับกลับ คืน |
| ช่าง | เหมาะสม ใช้จริง สภาพหลังใช้ |
| ผู้จัดการ/ผู้มีอำนาจ | ข้อยกเว้น ตัดออก ชดเชย |

Company/Branch scope ทุกครั้ง ยืนยันแล้วแก้ด้วย reversal/adjustment มีเหตุผลไม่ลบเดิม เก็บผู้ทำ ผู้อนุมัติ เวลา เอกสาร

### 61.10 เกณฑ์ตรวจรับจากข้อเสนอ

| รหัส | กรณี | ผล |
|---|---|---|
| 61/COP-AC01 | รับ4 ใช้3 | เหลือ1 |
| 61/COP-AC02 | ส่งช่าง4 ไม่ติดตั้ง | ใช้0 เหลือกับช่าง4 |
| 61/COP-AC03 | ยืนยันใช้ซ้ำ | ไม่ตัดซ้ำ |
| 61/COP-AC04 | ใช้เกินพร้อมใช้ | ปฏิเสธ |
| 61/COP-AC05 | คืนแล้ว | ใช้/คืนซ้ำไม่ได้ |
| 61/COP-AC06 | ชำรุดยังอยู่ | เหลือแยกสภาพ ไม่พร้อมใช้ |
| 61/COP-AC07 | ถอดกลับ | ลดใช้สุทธิ เพิ่มคงเหลือ เก็บติดตั้งเดิม |
| 61/COP-AC08 | สูญหายสอบสวน | แสดงผลต่าง ไม่พร้อมใช้ |
| 61/COP-AC09 | รับของลูกค้า | ไม่เพิ่มมูลค่าสต็อกร้าน/ยอดขายอะไหล่ |
| 61/COP-AC10 | งานปิดค้างคืน | ยังติดตามเจ้าของ จำนวน ที่เก็บ |
| 61/COP-AC11 | แก้ยืนยันแล้ว | คงเดิมพร้อมเหตุผลกลับ/ปรับ |

### 61.11 นโยบายที่ต้องกำหนด

- ประเภทรับ/ไม่รับติดตั้งและผู้ตรวจ
- หลักฐานรับ ลูกค้ายืนยัน รับแทน
- เวลา/ไมล์รับประกันฝีมือ ค่าแรงตรวจ/ถอดติดตั้งใหม่
- ผู้มีอำนาจ วงเงินชดเชย/ตัดออก
- ระยะติดตามค้างคืน เงื่อนไขรับฝาก ไม่มารับ
- ปิดงานเมื่อรับฝากค้าง

เอกสารนี้ไม่กำหนดระยะประกันหรือวงเงินชดเชยแทนกิจการ

### 61.12 Integration clarifications — ข้อเสนอออกแบบเพิ่มเติม

1. ใช้ custody ledger แยก inventory valuation พร้อม OwnerCustomerId, VehicleId, JobOrderItemId, receipt line, provenance type (customer supplied/original removed), holder/location, condition และ event history รหัสสินค้าเดียวกับร้านได้แต่ ownership bucket ต้องต่าง ห้ามขาย จอง หรือเคลื่อนเข้าสต็อกร้านด้วย receipt นี้
2. ขยายสมการรายงานเมื่อมีของสูญหายรอสอบสวน: รับสุทธิหลังแก้รับที่อนุมัติ = ใช้สุทธิ + คืน + ตัดออกอนุมัติ + คงเหลือที่ระบุผู้ถือครองได้ + ผลต่างขาดรอตรวจสอบ ทุกจำนวนต้องไม่ซ้ำกัน หากเลือกคงยอดขาดใน book custody balance ต้องแยก physical accounted และ pending discrepancy ภายในยอดนั้นและห้ามบวกซ้ำ การอนุมัติสูญหายย้าย pending discrepancy ไปตัดออกครั้งเดียว การพบคืนย้ายกลับ custody พร้อมใช้ได้เมื่อผ่านตรวจ
3. แยกจำนวนที่ยืนยันตรวจแล้วจากจำนวนลูกค้าแจ้งในห่อปิดสนิท ระบุหน่วยห่อ/ชิ้นและ inspection status ไม่สร้างจำนวนชิ้นพร้อมติดตั้งจากค่าประมาณ การเปิดตรวจและแก้ discrepancy เก็บ receipt revision และลูกค้ารับทราบ ไม่ทับรับเดิม
4. ส่งให้ช่างเป็น custody transfer ไม่ใช่ consumption ใช้จริงต้องอ้างจำนวนตรวจผ่านและอยู่กับผู้ถือครองที่เหมาะสม คุมใช้/คืน/ถอดกลับ/ตัดออกพร้อมกันด้วย transaction และ idempotency ถอดกลับไม่เกินติดตั้งสุทธิที่ยังไม่ถอดตามรายการต้นทาง
5. ส่งเคลมแทนลูกค้าเป็นเปลี่ยนผู้ถือครองภายนอกที่ยังติดตามได้ ไม่ตัดกรรมสิทธิ์หรือปิดรายการทันที ต้องมีความยินยอม การกลับจากเคลม/เปลี่ยนชิ้นเชื่อมชิ้นเดิมและ Serial ใหม่ แยกจากการตัดสูญหายถาวร
6. ต้นทุนอะไหล่ลูกค้าไม่ลงเป็นต้นทุน owned parts แต่ค่าแรง วัสดุร้าน และค่าเสียหายที่ร้านรับจริงใช้ต้นทุนตามหัวข้อ 51 ภายใต้นโยบายบัญชีที่ยืนยัน มูลค่าแจ้งเพื่ออ้างอิงไม่ใช่ยอดตั้งเจ้าหนี้ชดเชย การอนุมัติชดเชย การจ่าย และการจัดการจำนวนแยกสถานะ
7. การปิด custody ต้องยืนยัน installed/used net พร้อมหลักฐานเป็นผลจัดการที่เสร็จได้ ไม่บังคับถอดชิ้นติดตั้งเพื่อคืน เฉพาะของเหลือ/ของรอเคลม/ผลต่างค้างต้องติดตามต่อ การปิดงานซ่อมไม่ลบหรือปิด custody ที่ไม่จบตาม 61.8
8. ของลูกค้าข้ามงาน/สาขาต้องมี consent และ chain of custody โดยไม่ใช้โอนสินค้าของกิจการหัวข้อ 58 แทนโดยไม่มี ownership control การรวมรถหัวข้อ 55 ไม่รวมเจ้าของหรือเปลี่ยนผู้มีสิทธิ์รับของย้อนหลัง
9. หน้าจอ Tailwind น้ำเงิน–ขาวโทนสว่างแสดงเจ้าของ ผู้ถือครอง สภาพ ความเหมาะสม ใช้จริง ค้างคืน และ pending discrepancy แยกกัน ห้ามเรียกส่งช่างว่าใช้แล้ว หรือแสดงของสูญหายเป็นพร้อมใช้

### 61.13 ลำดับออกแบบและตรวจเพิ่มเติม

ยืนยันนโยบาย → custody model/units/inspection → suitability และ consent → movement/usage/return → discrepancy/claim/compensation → warranty/closure → UI/report และทดสอบ

เพิ่มแผนทดสอบ use แข่งกับ return, ถอดกลับซ้ำ, ห่อปิดผนึกพบจำนวนไม่ตรง, สูญหายแล้วพบก่อน/หลังตัด, original removed ไม่ปน supplied, ส่งเคลมภายนอกไม่หายจากความรับผิดติดตาม, ปิดใบงานแล้วคืนของได้ และ cross-company access ผลรวมจำนวนต้องกระทบยอดได้ทุก transition แผนนี้ไม่ใช่หลักฐานว่าระบบพัฒนาและทดสอบแล้ว

```text
Use GarageX Master Prompt v2.17. Mode: DISCOVERY_ONLY.
Design section 61 customer-owned parts custody, separate from owned stock value.
Preserve supplied policy proposal and map 61/COP-AC01–11 to acceptance tests.
Define receipt inspection, safe suitability, custody versus consumption,
returns, unresolved discrepancies, external claims and compensation separately.
Reconcile quantities without double-counting pending losses; preserve warranty
snapshots and outstanding custody after repair closure where policy permits.
Return policy decisions, schema/API/UI proposals and test scenarios.
Do not modify application code in this design round.
```

## Prompt สำหรับนำไปใช้

```text
Read prompts/business-models/00-shared-core.md and prompts/business-models/08-quotation-work-order.md.
Use the preserved GarageX Master Prompt v2.17 requirements.
Mode: [DISCOVERY_ONLY / IMPLEMENT; select one]
Business Model: Quotation / Work Order
Owning module: WorkOrders
Feature: [one specific business outcome]
In scope: [authorized feature only]
Out of scope: [explicit exclusions]
Confirmed requirement sources: [documents/code/approved decisions]
Open decisions: [unresolved business policies; never invent approval]
Acceptance criteria: [Given / When / Then]
Inspect existing code and applicable dependencies. Complete section 40.
Read applicable service-flow supplements and record affected decisions in BUSINESS-POLICY-DECISIONS.md; never invent approval.
For branch lifecycle/membership moves/outstanding closure work, read COMPANY-BRANCH-LIFECYCLE-RULES.md and revalidate owner guards and source scope.
For service codes/units/standard hours/effective prices/activation, read SERVICE-CATALOG-RULES.md and preserve document snapshots.
For customer/contact/payer/duplicate-merge/privacy features, read CRM-CUSTOMER-RULES.md and preserve owner-module history and scope.
For HR/payroll integration, read the relevant parts of HR-BUSINESS-RULES.md; preserve Proposed status and select one authorized feature.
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