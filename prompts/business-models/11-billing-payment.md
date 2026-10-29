# GarageX — Billing / Payment

Source: GarageX Master Prompt v2.17.

อ่าน [Shared Core](00-shared-core.md) ร่วมกับไฟล์นี้เสมอ

Owning module: Billing

ทำเฉพาะ Feature ที่ระบุ ข้อกำหนดข้ามโมเดลใช้ Contract ของ Module เจ้าของ ห้ามเริ่มโมเดลถัดไปอัตโนมัติ

## อ้างอิงข้ามโมเดลตาม Feature

อ่านเฉพาะหัวข้อที่เกี่ยวข้องกับ Feature จากไฟล์ที่ลิงก์ด้านล่างร่วมกับ Shared Core ไม่ต้องอ่านหรือพัฒนาทุกโมเดลตามลิงก์ต่อเนื่อง กฎที่เป็นข้อเสนอยังคงต้องยืนยันตามสถานะเดิม

| ใช้เมื่อ | อ่านเพิ่มเติม | ขอบเขตและเจ้าของข้อมูล |
| --- | --- | --- |
| รับเงินหรือคืนเงินผ่าน provider และติดตามผลไม่ชัดเจน | [POS](14-pos.md) — หัวข้อ 50 | ใช้ durable attempt, verified callbacks, deduplication และ recovery; การอ้างกฎนี้ไม่บังคับสร้างหน้าร้าน POS |

ใน Feature specification ให้ระบุหัวข้อที่เลือกใช้ Module เจ้าของ Contract และเจ้าของ Transaction; ถ้า dependency ยังไม่มี ให้รายงาน Blocked หรือจำกัดขอบเขตตามคำขอ ไม่ใช้ mock success แทนพฤติกรรมจริง

## ข้อเสนอเพิ่มเติม — CMS และโปรโมชัน

อ่าน [CMS และโปรโมชัน — Proposal v1.0](CMS-PROMOTION-RULES.md) ตาม Feature ที่เกี่ยวข้อง แหล่งคือข้อเสนอของผู้ใช้วันที่ 2026-10-09 เป็นเอกสารเสริม ไม่ใช่ข้อกำหนดที่คัดจาก Master v2.17 และยังไม่ใช่นโยบายที่ยืนยัน

ใช้เมื่อคิดส่วนลดจากโปรโมชัน CMS: แยก eligible lines จัดสรรส่วนลด เก็บ revision และคุม refund จาก net/paid allocation ต้นทางตามกฎ Billing/POS

ใช้ [CMS](17-cms-branding-media.md), [POS](14-pos.md), [Billing](11-billing-payment.md) และ [Reporting](20-dashboard-reporting.md) เฉพาะ dependency ของ Feature การอ่านลิงก์ไม่อนุญาตให้เริ่มพัฒนาทุกโมเดล

## ข้อกำหนดเพิ่มเติม — Notification ไทย/อังกฤษ

เมื่อ Feature ต้องแสดงปัญหา ผลลัพธ์ หรือแจ้งผู้เกี่ยวข้อง ให้อ่าน [Notification ไทย/อังกฤษตาม Business Model](NOTIFICATION-I18N-DESIGN.md) เลือก template/event ของโมเดลนี้และภาษา UI ผู้ใช้ บอกเกิดอะไร ผลกระทบ และทำอะไรต่อจากข้อมูลที่ตรวจแล้ว

ใช้ stable error/event codes และ matching Thai/English templates ตรวจ scope/permission ของ recipient และ action ไม่ถือว่าอ่านข้อความแล้วเท่ากับทำรายการสำเร็จ ข้อกำหนดภาษาเป็นคำขอผู้ใช้ ส่วน channel/recipients/schema เป็นแบบเสนอ ไม่อนุญาตพัฒนาทุกโมเดลหรือส่งช่องทางภายนอกอัตโนมัติ

## ข้อเสนอเพิ่มเติม — HR และ Payroll

อ่าน [กฎ HR — Proposal v1.0](HR-BUSINESS-RULES.md) เฉพาะ Feature ที่เกี่ยวข้อง แหล่งคือเอกสาร HR ที่ผู้ใช้แนบวันที่ 2026-10-09 ยังเป็นข้อเสนอเพื่อยืนยันก่อนพัฒนา/ใช้งานจริง ไม่ใช่กฎที่คัดจาก Master v2.17

ใช้เมื่อรับเงินครบ/คืนเงิน/ยกเลิกมีผลต่อค่าผลงานช่าง: Billing ส่ง verified settlement/adjustment source events; HR ตรวจ entitlement ครั้งเดียวไม่ว่าปิดงานหรือรับเงินเกิดก่อน

## แบบออกแบบเพิ่มเติม — CRM ลูกค้า

อ่าน [CRM ลูกค้า — Design v1.0](CRM-CUSTOMER-RULES.md) ตาม Feature ที่เกี่ยวข้อง ขอบเขตประเภทลูกค้า/ผู้ติดต่อ/ผู้ชำระ/ตรวจซ้ำ-รวม/ความเป็นส่วนตัวมาจากคำขอผู้ใช้ ส่วน schema/API/lifecycle/privacy policies เป็นข้อเสนอออกแบบ

ใช้เมื่อรับ payer/insurer/customer references: Billing owns allocations/credit/refunds และ paid source identities; CRM merge ไม่ offset หนี้หรือรวม credit limits เอง

## แบบออกแบบเพิ่มเติม — Service Catalog

อ่าน [Service Catalog — Design v1.0](SERVICE-CATALOG-RULES.md) ตาม Feature ขอบเขตรหัส/หน่วย/ชั่วโมงมาตรฐาน/รุ่นราคา/เปิด–ปิดมาจากคำขอผู้ใช้ ส่วน effective pricing/lifecycle/API/policy values เป็นแบบเสนอ

Billing คำนวณ amount/discount/refund จาก approved unit/price snapshot ไม่ดึงราคาปัจจุบันทับ source; per-visit price ไม่คูณ StandardHours ซ้ำ

## แบบออกแบบเพิ่มเติม — Company / Branch lifecycle

อ่าน [เปิด–ปิดสาขา ย้ายสมาชิก และเอกสารค้าง — Design v1.0](COMPANY-BRANCH-LIFECYCLE-RULES.md) ตาม Feature ขอบเขตมาจากคำขอผู้ใช้ ส่วน states/closure gates/API/policies เป็นแบบเสนอ

ลูกหนี้/advances/refunds/provider Unknown คง source identity และ owner settlement plan; Closed ไม่ลบหนี้/offset หรือห้าม legitimate refunds โดยไร้ policy

## แบบออกแบบเพิ่มเติม — Service flow ที่เหลือ

อ่านเฉพาะ Feature ที่เกี่ยวข้องตามเอกสารเสริมต่อไปนี้ สูตร/เงื่อนไข/ผู้อนุมัติยังไม่ถือว่า Confirmed:

- [WORKORDER-LIFECYCLE-RULES.md](WORKORDER-LIFECYCLE-RULES.md)
- [SUPPLIER-RULES.md](SUPPLIER-RULES.md)
- [REPORTING-KPI-RULES.md](REPORTING-KPI-RULES.md)

ใช้ [แบบบันทึกนโยบาย](BUSINESS-POLICY-DECISIONS.md) ระบุ selected rule/effective version/actual approval evidence ก่อน implementation ที่ได้รับผล ไม่ทำทุกโมเดลจากการอ่านลิงก์

## แบบออกแบบเพิ่มเติม — Loyalty

อ่าน [Loyalty — Design v1.0](LOYALTY-RULES.md) เฉพาะ Feature รับ/แลก/ระดับ/หมดอายุ/คืนแต้ม/ข้ามสาขา ขอบเขตมาจากคำขอผู้ใช้ ส่วนอัตรา สูตร เงื่อนไข และผู้อนุมัติยังต้องเลือก

Billing supplies verified earn base/payment/refund allocations; cash refund แยก reverse earned/restore redeemed points ไม่แปลงแต้มเป็นเงินเอง

## แบบออกแบบเพิ่มเติม — Excel Import

อ่าน [Excel Import — Design v1.0](EXCEL-IMPORT-RULES.md) เมื่อ Feature นำเข้าข้อมูล ใช้ template/schema/duplicate policy/mode ที่ owner รองรับ แม่แบบและค่า limits เป็นแบบเสนอ ยังไม่ใช่ไฟล์ .xlsx หรือการอนุมัติ financial migration

generic Excel upload ไม่ mark paid/refund หรือเปลี่ยน receivable ledger; migration ต้อง explicit approved owner workflow/source reconciliation

## ข้อกำหนดเพิ่มเติม — Production Operations

อ่าน [Production Operations](PRODUCTION-OPERATIONS-RULES.md) เมื่อ Feature กระทบ deployment/recovery/configuration หรือ release gates ใช้ actual evidence และ owner contracts; ค่า POLICY-16 ยัง Pending ไม่ถือว่า production-ready และไม่อนุญาต deploy อัตโนมัติ

## ข้อกำหนดเพิ่มเติม — นโยบายตั้งค่าจากหลังบ้าน

อ่าน [Back-office Policy Configuration](BACKOFFICE-POLICY-CONFIGURATION.md) เมื่อ Feature กระทบสูตรบัญชี ภาษี ส่วนลด เครดิต หรือสายอนุมัติ ให้ผู้มีสิทธิ์ตั้งค่าผ่าน owner contracts พร้อม revision/effective dates/approval/snapshot; ค่าจริงและ authority ยังต้องยืนยัน

## ข้อกำหนดจากต้นฉบับ
## 49. Accounting and Tax Business Model — Proposal v1.0

Source: user-provided GarageX accounting/tax rules, dated 8 October 2026. Scope: automotive repair businesses in Thailand. Status: ข้อเสนอสำหรับออกแบบและพัฒนาระบบ (Proposed).

Preserve ACC-001–ACC-028 and TAX-001–TAX-012. These are proposed system requirements, not automatically approved accounting policies or a universal tax configuration. An accountant must confirm revenue recognition and the applicable tax rule set before production activation. The supplied official sources were opened and the cited passages checked during this revision; this is not verification of every amendment or transaction-specific treatment in force on the transaction date.

### วัตถุประสงค์

กำหนดกฎตั้งแต่ใบสั่งซ่อม การเบิกอะไหล่ การวางบิล การรับเงิน จนถึงการปิดบัญชี โดยแยกวันที่รับรู้รายได้ วันที่เกิดภาษี และวันที่รับเงินออกจากกัน เพื่อให้ตรวจสอบรายการและประวัติย้อนหลังได้

การตั้งค่าภาษีต้องตรงกับรูปแบบกิจการ สถานะจด VAT และกฎหมายที่มีผลในวันที่ทำรายการ ให้นักบัญชียืนยันนโยบายก่อนเปิดใช้งานจริง

### ข้อมูลกิจการและการตั้งค่า

| รหัส | กฎ | รายละเอียด |
| --- | --- | --- |
| ACC-001 | ระบุรูปแบบกิจการ | แยกบุคคลธรรมดาและนิติบุคคล เพื่อกำหนดการทำบัญชีและภาษีเงินได้ |
| ACC-002 | ระบุสถานะ VAT | บันทึกสถานะจดทะเบียนและวันที่มีผล เพื่อใช้กับเอกสารแต่ละช่วงเวลา |
| ACC-003 | แยกบริษัทและสาขา | เอกสารต้องมีบริษัท สาขา เลขประจำตัวผู้เสียภาษี และที่อยู่ที่เกี่ยวข้อง |
| ACC-004 | เก็บประวัติอัตราภาษี | อัตราภาษีต้องมีวันเริ่มและสิ้นสุด ห้ามเปลี่ยนค่าจนกระทบเอกสารย้อนหลัง |
| ACC-005 | กำหนดผังบัญชี | แยกรายได้ค่าแรง รายได้อะไหล่ ต้นทุนอะไหล่ ค่าจ้างภายนอก ค่าใช้จ่าย และภาษี |

### รายได้และลูกหนี้

| รหัส | กฎ | รายละเอียด |
| --- | --- | --- |
| ACC-006 | อ้างอิงงานต้นทาง | รายการเรียกเก็บงานซ่อมต้องอ้างอิงใบสั่งซ่อม ส่วนการขายอะไหล่หน้าร้านอ้างอิงใบขาย |
| ACC-007 | แยกประเภทรายได้ | แสดงค่าแรง อะไหล่ วัสดุ และบริการภายนอกให้ตรวจสอบได้ |
| ACC-008 | ใบเสนอราคาไม่ใช่รายได้ | การอนุมัติใบเสนอราคาหรือเปิดใบสั่งซ่อมยังไม่ทำให้เกิดรายได้โดยอัตโนมัติ |
| ACC-009 | รับรู้รายได้ตามผลงาน | สำหรับบัญชีเกณฑ์คงค้าง ให้กำหนดเงื่อนไขตามการให้บริการและการส่งมอบ งานระยะสั้นอาจใช้จุดงานเสร็จและลูกค้ารับมอบเมื่อเหมาะสม |
| ACC-010 | เงินล่วงหน้าแยกจากรายได้ | เงินรับก่อนทำงานให้ติดตามเป็นเงินรับล่วงหน้า พร้อมประเมิน VAT แยกต่างหาก |
| ACC-011 | แยกผู้เกี่ยวข้อง | เจ้าของรถ ผู้นำรถมา ผู้รับใบแจ้งหนี้ และผู้จ่ายเงินอาจเป็นคนละราย |
| ACC-012 | งานประกันมีผู้รับผิดชอบชัดเจน | แยกยอดเรียกเก็บบริษัทประกันและลูกค้า โดยยอดรวมต้องไม่เกินมูลค่างาน |
| ACC-013 | ป้องกันวางบิลซ้ำ | รายการงานเดียวกันห้ามเรียกเก็บซ้ำ เว้นแต่เป็นการแบ่งงวดที่ระบุยอดไว้ชัดเจน |

### ต้นทุนอะไหล่และค่าใช้จ่าย

| รหัส | กฎ | รายละเอียด |
| --- | --- | --- |
| ACC-014 | รับอะไหล่เข้าสต็อก | อะไหล่ที่ซื้อมาเก็บขายหรือใช้ซ่อมต้องติดตามเป็นสินค้าคงเหลือ |
| ACC-015 | เบิกอะไหล่เข้ารายงานต้นทุนงาน | การเบิกต้องอ้างอิงใบสั่งซ่อม จำนวน และต้นทุน โดยแยกงานระหว่างทำกับต้นทุนที่รับรู้แล้วตามนโยบายบัญชี |
| ACC-016 | คืนอะไหล่ต้องย้อนต้นทุน | คืนของที่ยังใช้ได้เข้าสต็อก และลดต้นทุนของงานตามรายการเบิกเดิม |
| ACC-017 | อะไหล่ลูกค้าไม่ใช่สต็อกร้าน | บันทึกการรับฝากและการใช้งาน แต่ไม่เพิ่มมูลค่าสินค้าของร้าน |
| ACC-018 | ค่าจ้างภายนอกผูกกับงาน | เช่น กลึง เจียร หรือทำสี ต้องระบุผู้รับจ้าง หลักฐาน และใบสั่งซ่อม |
| ACC-019 | เครื่องมือใช้งานระยะยาว | พิจารณาเป็นสินทรัพย์และคิดค่าเสื่อมตามนโยบาย ไม่ลงเป็นต้นทุนงานทั้งหมดโดยอัตโนมัติ |
| ACC-020 | งานรับประกันแยกต้นทุน | อ้างอิงงานเดิม ระบุผู้รับภาระค่าใช้จ่าย และไม่สร้างลูกหนี้หากไม่มีสิทธิเรียกเก็บ |

### VAT

User-supplied legal context: for an activity subject to VAT, annual receipts exceeding THB 1.8 million trigger the stated registration obligation within 30 days of exceeding the threshold [1]. Design the proposed alert at the taxpayer level across its branches, with accountant-confirmed eligible receipts and period logic. Do not automatically register the business or enable tax invoices merely because an alert fires.

| รหัส | กฎ | รายละเอียด |
| --- | --- | --- |
| TAX-001 | ควบคุมสิทธิออกใบกำกับภาษี | เปิดการเรียกเก็บ VAT และออกใบกำกับภาษีตามสถานะและวันที่จดทะเบียน |
| TAX-002 | รองรับราคารวม/ไม่รวม VAT | เอกสารต้องระบุวิธีคิดราคา และใช้การปัดเศษอย่างสม่ำเสมอ |
| TAX-003 | แยกวันที่เกิดภาษี | เก็บวันที่เกิดความรับผิด VAT แยกจากวันเปิดงาน วันวางบิล และวันรับรู้รายได้ |
| TAX-004 | ตรวจเงินรับล่วงหน้า | เงินที่เป็นส่วนหนึ่งของค่าซ่อมอาจทำให้เกิด VAT ก่อนงานเสร็จ ห้ามยกเว้นเพียงเพราะใช้ชื่อว่า “มัดจำ” |
| TAX-005 | ตรวจภาษีซื้อก่อนใช้สิทธิ | แยกภาษีซื้อที่ใช้สิทธิได้ รอตรวจสอบ และใช้สิทธิไม่ได้ พร้อมเอกสารประกอบ |
| TAX-006 | ปรับยอดผ่านเอกสารอ้างอิง | การลดหรือเพิ่มยอดหลังออกใบกำกับภาษีต้องพิจารณาใบลดหนี้หรือใบเพิ่มหนี้ตามเหตุที่กฎหมายรองรับ |

The supplied service tax-point explanation distinguishes payment from earlier tax-invoice issuance or use of services, to the relevant extent. Goods sales have their own tax-point rules [2]. Do not implement a universal “VAT only on cash receipt” trigger. Transaction classification and applicable exceptions require the verified rule set.

### ภาษีหัก ณ ที่จ่าย

The cited historical ruling treats repair work with parts supplied by the repairer as subject, in its stated facts, to 3% withholding on labor and parts, including separately billed parts and the described parts-only charge [3]. This does not classify every retail parts sale or every payer the same way. Preserve the distinction between that ruling and current transaction-specific applicability.

| รหัส | กฎ | รายละเอียด |
| --- | --- | --- |
| TAX-007 | ตรวจหน้าที่ผู้จ่าย | พิจารณาประเภทผู้จ่าย ผู้รับ ลักษณะเงินได้ และเงื่อนไขที่ใช้บังคับ ไม่หักทุกลูกค้าอัตโนมัติ |
| TAX-008 | แยกขายสินค้าและรับจ้างซ่อม | ขายอะไหล่อย่างเดียวกับรับซ่อมพร้อมอะไหล่ต้องมีการจำแนกธุรกรรม |
| TAX-009 | เก็บฐานและอัตราที่ใช้จริง | บันทึกฐานก่อน VAT อัตรา จำนวนภาษี และกฎที่ใช้ ณ วันจ่าย |
| TAX-010 | ภาษีถูกหักไม่ใช่ส่วนลด | แยกเงินรับจริงกับภาษีถูกหัก ณ ที่จ่าย เพื่อเคลียร์ลูกหนี้ได้ถูกต้อง |
| TAX-011 | ติดตามหนังสือรับรอง | เก็บผู้หัก เลขที่เอกสาร วันที่ ยอดเงิน และสถานะได้รับหลักฐาน |
| TAX-012 | รองรับภาษีฝั่งจ่าย | เมื่อร้านจ่ายค่าจ้างหรือบริการ ให้ตรวจหน้าที่หักภาษีและติดตามการนำส่งแยกจากภาษีที่ลูกค้าหักร้าน |

### ตัวอย่างการคำนวณ — fixture only

สมมติรายการใช้ VAT 7% และเข้าเงื่อนไขหัก ณ ที่จ่าย 3% จากค่าซ่อมรวมอะไหล่ทั้งหมด อัตรานี้ใช้เป็นตัวอย่าง ไม่ใช่อัตราถาวรหรือการยืนยันอัตราปัจจุบัน

| รายการ | จำนวนเงิน (บาท) |
| --- | ---: |
| ค่าแรง | 2,000.00 |
| ค่าอะไหล่ | 8,000.00 |
| รวมก่อน VAT | 10,000.00 |
| VAT 7% | 700.00 |
| ยอดตามเอกสาร | 10,700.00 |
| ภาษีหัก ณ ที่จ่าย 3% × 10,000 | 300.00 |
| เงินรับจริง | 10,400.00 |

ลูกหนี้ถูกชำระด้วยเงิน 10,400 บาท และภาษีถูกหัก 300 บาท โดยมีหลักฐานรองรับ ไม่บันทึก 300 บาทเป็นส่วนลด

### รับเงินและควบคุมบัญชี

| รหัส | กฎ | รายละเอียด |
| --- | --- | --- |
| ACC-021 | รับเงินได้หลายครั้ง | รองรับมัดจำ ชำระบางส่วน และหลายช่องทาง พร้อมจัดสรรเข้าหนี้แต่ละใบ |
| ACC-022 | ใช้มัดจำได้ไม่เกินคงเหลือ | ตัดยอดมัดจำที่ใช้แล้ว และป้องกันรับรู้รายได้หรือ VAT ซ้ำ |
| ACC-023 | แยกค่าธรรมเนียมรับชำระ | ค่าธรรมเนียมบัตรหรือผู้ให้บริการรับเงินเป็นรายการแยกจากยอดที่ลูกค้าชำระ |
| ACC-024 | แยกสถานะงานกับการเงิน | งานซ่อมเสร็จอาจยังค้างชำระ และรับเงินครบอาจยังซ่อมไม่เสร็จ |
| ACC-025 | ห้ามลบรายการผ่านบัญชี | แก้ด้วยการกลับรายการหรือเอกสารปรับปรุง พร้อมเหตุผลและผู้อนุมัติ |
| ACC-026 | ปิดงวดและเก็บประวัติ | งวดปิดแล้วห้ามแก้ย้อนหลังโดยไม่มีสิทธิและบันทึกการเปิดงวด |
| ACC-027 | ป้องกันบันทึกซ้ำ | เอกสารต้นทางหนึ่งรายการต้องไม่สร้างรายการบัญชีซ้ำเมื่อกดบันทึกหรือส่งข้อมูลใหม่ |
| ACC-028 | ตรวจสมดุล | ใบสำคัญบัญชีต้องมียอดเดบิตเท่ากับเครดิตก่อนผ่านบัญชี |

### รายงานหลัก

1. กำไรต่อใบสั่งซ่อม
2. ลูกหนี้คงค้าง
3. เงินรับล่วงหน้าคงเหลือ
4. สต็อกและต้นทุนงาน
5. รายงานภาษีซื้อและภาษีขาย
6. ภาษีหัก ณ ที่จ่าย แยกภาษีถูกหักกับภาษีที่ร้านหักผู้รับเงิน
7. รายงานกระทบยอดเงินรับกับธนาคาร

### แหล่งอ้างอิง

1. [กรมสรรพากร — ผู้มีหน้าที่จดทะเบียน VAT และกำหนดเวลา](https://www.rd.go.th/7061.html)
2. [กรมสรรพากร — ประมวลรัษฎากร มาตรา 77–79 โดยเฉพาะ 78 และ 78/1](https://www.rd.go.th/5205.html)
3. [กรมสรรพากร — ข้อหารือ กค 0811/7660 วันที่ 2 สิงหาคม 2544](https://www.rd.go.th/25352.html)

Accessed for the cited passages on 8 October 2026. This access date is not a legal effective date or proof that all subsequent amendments were reviewed. The historical ruling is fact-specific. Revalidate current applicability and official rate/effective-date sources before enabling a production tax rule.

### Integration design — proposals requiring policy confirmation

- Billing owns billing lines, payer allocations, receivables and receipts; Tax owns tax classification, effective-dated rules, tax evidence and tax-document lifecycle; Accounting owns recognition policy, mappings, journals and periods. Inventory owns quantity/valuation movements. WorkOrders supplies approved actual work and usage through contracts. Do not create competing balances or duplicate financial documents across modules.
- Track service/delivery events, document date, recognition date, tax-point date, payment date and posting period separately. Persist the triggering event and selected policy/rule version. Job closure must not indiscriminately generate revenue, VAT and cash entries together.
- Define source-event uniqueness by CompanyId + source document/line + event type + installment/sequence as appropriate. One job may legitimately produce several distinct accounting events; uniqueness by JobOrderId alone would incorrectly prevent later payments or adjustments. Reversals reference original entries and cannot be replayed twice.
- Persist effective-dated VAT registration, transaction classification, tax base, rate, amount, rounding policy, legal reference and approval evidence. Prevent ambiguous overlapping rule versions. Correcting configuration must not recalculate posted history. Do not hardcode example 7% or 3% values as universal defaults.
- Advance receipt, application, refund, tax recognition and final settlement are distinct events. Link previously recognized taxable portions so later application does not tax or recognize revenue twice. Define forfeitures, refundable security deposits and partial cancellations with the accountant rather than relying on document labels.
- Maintain separate ledgers for tax withheld by customers and tax withheld from suppliers. Define pending/missing certificate treatment explicitly; an entered certificate number alone must not silently validate a tax credit or settle unsupported amounts. Keep provisional and verified evidence distinguishable.
- Payment allocation and advance application require atomic remaining-balance checks under concurrency. Enforce aggregate billing ceilings across installments and insurer/customer splits. Approved adjustments change the eligible ceiling through traceable events, not by bypassing duplicate controls.
- Keep provider settlement fees separate from customer payment and bank net settlement. Bank reconciliation must match gross payment, fee and settlement timing without treating the fee as a customer discount.
- Parts issue can affect work-in-progress under the accepted policy, not necessarily immediate expense. Returns preserve original cost references. Customer-owned parts use a custody record excluded from owned-inventory valuation. Damaged returns, warranty jobs, labor costing and capitalization remain explicit policy decisions.
- Validate journal balance, open period, scope, account eligibility, source uniqueness and mapping version in the posting transaction. Period closure and concurrent posting must serialize or conflict safely. Reopening a job does not reopen a financial period.
- Reports must state date basis and status inclusion. Reconcile receivables, advances, tax balances and inventory/WIP to their control accounts where implemented. Job profitability must distinguish estimated versus actual, accrued versus posted, and provisional versus finalized cost.
- Create `docs/ACCOUNTING-POLICIES.md` and `docs/TAX-RULES.md` during authorized implementation. Capture entity type, accounting framework/basis, recognition trigger, inventory/labor cost method, WIP release, chart mappings, rounding, tax applicability/effective dates, source evidence, approver and unresolved items. Do not interpret these 40 rules as complete statutory compliance or full tax-return filing support.

### Acceptance planning

| Rules | Minimum verification |
| --- | --- |
| ACC-001–005, TAX-001–003 | Effective-dated company configuration; no retrospective mutation; separate dates and appropriate document authorization |
| ACC-006–013 | Source traceability; quotation alone posts no revenue; advances separated; concurrent billing/insurance allocation cannot exceed eligible amount |
| ACC-014–020 | Inventory/WIP/cost follows approved mapping; usable returns reverse original cost; customer-owned items excluded from valuation; warranty without billing entitlement creates no receivable |
| TAX-004–006 | Advance VAT tracked without duplication; input-tax eligibility states; referenced lawful adjustments preserve original documents |
| TAX-007–012 | Goods/repair and payer classification; saved applied base/rate; incoming/outgoing withholding separated; certificate workflow and the illustrative fixture |
| ACC-021–024 | Partial/multi-channel allocation; concurrent advance use cannot exceed remaining balance; fees separate; job and payment states independent |
| ACC-025–028 | Posted-entry deletion blocked; closed period blocked without authorized workflow; retry creates one posting; unequal debits/credits rejected |

Use the illustrative amounts only in explicitly configured test fixtures: 2,000 + 8,000 = 10,000; VAT 700; gross receivable 10,700; cash 10,400 + withholding 300 = 10,700. Add rate-change boundary, partial payment, rounding and reversal tests after their policies are confirmed. Confirm tax and accounting scenarios with the accountant before marking UAT passed.

### Frontend and task prompt

Follow section 45 for billing details, payment allocation, advance balance, tax breakdown, withholding certificates, journal review, period status and reconciliation screens. Clearly distinguish estimated tax, finalized tax, posted accounting and pending evidence. Restrict sensitive configuration and period actions by permission.

```text
Use GarageX Master Prompt v2.17. Mode: DISCOVERY_ONLY.
Analyze proposed ACC-001–ACC-028 and TAX-001–TAX-012 in section 49,
with job, parts and vehicle rules in sections 46–48.
Separate business event, revenue recognition, VAT tax point, payment and posting.
Design source traceability, effective-dated tax rules, advance/receivable
allocation, original-cost returns, idempotent balanced journals and period locks.
Map each rule to modules, schema, API/UI and acceptance evidence.
List accountant decisions and official current-source checks still required.
Do not hardcode illustrative rates, approve policies or modify application code.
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

## 54. Revenue Recognition and Tax Rule Configuration — Design Requirements v1.0

Source: user's revenue/tax document of 8 October 2026 and subsequent instruction to integrate the seven design points.
Status: accepted requirements for system design; entity-specific accounting policies, transaction classification, rates and legal applicability still require confirmation before production activation. Scope: Thai vehicle service and parts businesses, including VAT-registered Individuals and JuristicPersons.

This section refines section 49 rather than replacing its ACC-001–ACC-028 / TAX-001–TAX-012 controls. Use qualified references `54/REV-01` and `54/TAX-01`; never normalize these to section 49's three-digit identifiers. BusinessId denotes the existing company/business scope unless an explicit mapping is designed; do not create a competing tenant identity.

### 1. Required integration decisions

| ประเด็น | ข้อกำหนด |
| --- | --- |
| ประเภทกิจการ | บังคับเลือก Individual / JuristicPerson พร้อมนโยบายบัญชีรายกิจการ |
| การรับรู้รายได้ | แยกเหตุการณ์ส่งมอบ งานข้ามงวด แพ็กเกจ และเงินล่วงหน้า |
| วันที่สำคัญ | แยกวันรับรู้รายได้ วันเกิด VAT วันรับเงิน และวันผ่านบัญชี |
| รหัสกฎ | อ้างอิง 54/TAX-01 เพื่อไม่สับสนกับ TAX-001 ในหัวข้อ 49 |
| เงินล่วงหน้า | ติดตามฐานที่เสีย VAT แล้วแยกตามรายการและรุ่นอัตรา ป้องกันนำไปหักซ้ำ |
| กฎหมดอายุ | แจ้งเตือนและระงับการคำนวณที่ไม่มีกฎรองรับ ไม่เดาอัตราใหม่ |
| สถานะนโยบาย | รับเป็นข้อกำหนดการออกแบบ แต่การตั้งค่ารายกิจการยังต้องยืนยัน |

วันที่รับรู้รายได้ วันที่เกิด VAT และวันที่รับเงินอาจเป็นคนละวัน การจด VAT ไม่ทำให้กฎภาษีเงินได้ของบุคคลธรรมดาเหมือนนิติบุคคล ระบบต้องแยกชุดกฎและไม่ตั้งมาตรฐานบัญชีให้ทุกกิจการโดยอัตโนมัติ

### 2. Entity configuration and activation gate

| ข้อมูล | กฎการตั้งค่า |
| --- | --- |
| LegalEntityType | Individual หรือ JuristicPerson ตามข้อเท็จจริง |
| VAT registration | วันที่เริ่มมีผลและประวัติสถานะ ไม่ใช้สถานะปัจจุบันกับเอกสารทุกยุค |
| Tax identity | ชื่อ เลขผู้เสียภาษี ที่อยู่ สำนักงานใหญ่/สาขาตามทะเบียน |
| AccountingPolicy | มาตรฐานหรือเกณฑ์ที่กิจการใช้ พร้อมรุ่นและผู้ยืนยัน ไม่ตั้ง TFRS for NPAEs ให้บุคคลธรรมดาทุกราย |
| Income-tax rules | แยกตามประเภทผู้ประกอบการ ไม่ถือว่ารายได้บัญชีเป็นฐานภาษีโดยไม่มีการปรับปรุง |
| TaxRuleVersion | ประเภทธุรกรรม ช่วงวันที่มีผล แหล่งอ้างอิง และผู้อนุมัติ |

Before activating financial processing, require a recorded entity configuration and applicable approved rule versions. The current scope specifies revenue and VAT/WHT for core transactions, not complete annual income-tax calculation or filing. Do not introduce annual filing support as if these requirements defined it.

### 3. Revenue events and evidence

The supplied policy references TFRS for NPAEs where that framework applies: goods recognition depends on the applicable transfer and recognition conditions, and services on reliable measurement of progress and results. The following operational mapping must be confirmed for each entity and contract; it is not a universal rule that job closure creates all revenue.

| รายการ | นโยบายที่เสนอ | หลักฐาน |
| --- | --- | --- |
| ขายอะไหล่หน้าร้าน | รับรู้เมื่อส่งมอบและเข้าเงื่อนไขการขาย | ใบขายและหลักฐานส่งมอบ |
| งานซ่อมระยะสั้น | งานเสร็จ ผ่าน QC และรับมอบเป็นเหตุการณ์ปกติ เมื่อสอดคล้องเนื้อหางานและมาตรฐาน | ใบงาน ผล QC ใบรับมอบ |
| งานซ่อมข้ามงวด | ประเมินขั้นความสำเร็จและเงื่อนไขมาตรฐาน ไม่รอปิดงานทั้งหมดอัตโนมัติ | ผลงาน ต้นทุน ประมาณการงานคงเหลือ |
| เงินรับล่วงหน้า | เป็นหนี้สินจนเข้าเงื่อนไขรับรู้รายได้ | ใบรับเงินและเอกสารอ้างอิง |
| แพ็กเกจบำรุงรักษา | รับรู้ตามบริการที่ส่งมอบ; ใช้เวลาเมื่อสัญญามีสาระเป็นการพร้อมให้บริการ | สัญญาและประวัติใช้บริการ |
| งานขายเชื่อ | รับรู้รายได้และลูกหนี้เมื่อเข้าเงื่อนไข แม้ยังไม่รับเงิน | ใบรับมอบและใบแจ้งหนี้ |
| งานประกันเดิม | ไม่สร้างรายได้ใหม่เมื่อไม่มีค่าตอบแทนเพิ่ม | ใบงานประกันอ้างอิงงานเดิม |

Opening jobs, approving quotations, reserving or issuing parts does not automatically recognize revenue. Match relevant costs under the accepted accounting policy. Separate revenue categories for analysis without assuming that this alone determines tax classification. Output VAT is not revenue; customer withholding does not reduce revenue. Individual management reporting remains distinct from income-tax reporting.

For cross-period and package recognition, store the cumulative eligible amount, prior recognized amount and current incremental event. Re-running period processing must not recognize the cumulative total again. Require approved progress/contract allocation methods; do not invent percentage completion or recognize package revenue solely from cash collection.

### 4. VAT events and dated rules

The supplied source reports a proposed extension of combined VAT 7% through 30 September 2027. The official press release checked in this conversation describes approval in principle of a draft decree. Preserve that source status: before activating the rate interval, verify the enacted decree, applicability and effective dates. Do not treat the press release alone as evidence of enactment or seed an automatically active production rate from it.

| ธุรกรรม | หลักที่ต้องรองรับและตรวจตามกฎที่ใช้จริง |
| --- | --- |
| ขายอะไหล่เป็นสินค้า | การส่งมอบ และเหตุโอนกรรมสิทธิ์ รับชำระ หรือออกใบกำกับภาษีก่อน ตามส่วนที่เกี่ยวข้อง |
| บริการซ่อม | การรับชำระ และเหตุออกใบกำกับภาษีหรือใช้บริการก่อน ตามส่วนที่เกี่ยวข้อง |
| เงินล่วงหน้าค่าสินค้า/บริการ | ประเมินภาษีตามจำนวนและลักษณะเงิน แม้ยังไม่รับรู้รายได้ |
| เงินประกันคืนได้จริง | จำแนกจากเนื้อหาสัญญา ไม่ใช้ชื่อ “มัดจำ” เป็นข้อยุติ |

Keep Invoice and TaxInvoice distinct. Persist tax-point event, taxable amount, selected rule and evidence. Refund completion alone does not reduce VAT: follow accepted adjustment-document rules. Input VAT requires document/eligibility status rather than automatic deductibility.

```text
ราคายังไม่รวม VAT:
VAT = ฐานภาษี × อัตรา
ยอดรวม = ฐานภาษี + VAT

ราคารวม VAT:
ฐานภาษี = ยอดรวม ÷ (1 + อัตรา)
VAT = ยอดรวม − ฐานภาษี
```

Use decimal and the accepted rounding policy. Resolve tax rates by the relevant tax-point date, not by today's date or job opening date. For a missing/expired/ambiguous rule, block the affected financial calculation/finalization with an actionable error and alert. Do not silently use zero, extend an expired rate, or halt unrelated read-only and operational work. Historical calculations remain valid when their event falls inside the stored applicable interval.

### 5. Advance tax allocation without duplication

Track each advance's gross/net amounts and taxable portions by source line, tax-point event and rule version. Store already-taxed base, tax amount, applied base and remaining eligible base separately from remaining cash/advance liability. These balances are related but not interchangeable.

At final billing, allocate only eligible previously taxed portions and tax the remaining applicable portion under its own rule. Do not simply subtract all advances from every line, or recalculate old advance VAT at the final document's rate. Check concurrent applications, cumulative allocations and reversals atomically. Preserve separate tax-event history when advance and final supply span different rate intervals; the accepted legal treatment determines document presentation.

### 6. WHT classification and settlement

Use payer, payee, income type, contract substance, payment date and applicable measures to choose the rule. The user's 3% repair example is conditional, not an automatic rate for all clients. The cited rulings concern specified repair transactions; separately listing parts/labor is not sufficient to classify them as independent retail sales.

| กรณี | ข้อกำหนดระบบ |
| --- | --- |
| บุคคลทั่วไปซ่อมรถส่วนตัว | ไม่ตั้ง WHT 3% อัตโนมัติ |
| นิติบุคคลจ่ายค่าซ่อมเข้าเงื่อนไข | เลือกฐานค่าซ่อมรวมอะไหล่ก่อน VAT ตามข้อเท็จจริงและกฎ |
| ขายอะไหล่ล้วน | ใช้การจำแนกขายสินค้าและข้อยกเว้นที่เกี่ยวข้อง |
| ลูกค้าหักภาษีจากร้าน | แยกภาษีถูกหัก ติดตามหนังสือรับรอง ไม่ลดรายได้ |
| ร้านจ่ายผู้รับเหมาช่วง | ตรวจหน้าที่ผู้จ่าย ประเภทผู้รับ และลักษณะเงินได้แยกจากฝั่งรับ |

Do not assign identical outgoing withholding obligations to every Individual and JuristicPerson solely because both are VAT-registered. Certificate verification/provisional treatment follows section 49's accepted policy.

### 7. Supplied conditional example

Assume this transaction qualifies for VAT 7% and WHT 3% on both labor and parts. These are fixture conditions, not general defaults.

| รายการ | บาท |
| --- | ---: |
| ค่าอะไหล่ | 8,000.00 |
| ค่าแรง | 2,000.00 |
| รายได้ก่อน VAT | 10,000.00 |
| VAT | 700.00 |
| ลูกหนี้ | 10,700.00 |
| WHT | 300.00 |
| เงินรับธนาคาร | 10,400.00 |

```text
เมื่อรับชำระและมีหลักฐานหักภาษี:
เดบิต เงินฝากธนาคาร                 10,400.00
เดบิต ภาษีเงินได้ถูกหัก ณ ที่จ่าย       300.00
เครดิต ลูกหนี้การค้า                10,700.00
```

Revenue remains 10,000. The revenue/VAT dates depend on actual events; this receipt example does not assign them to the payment date. Post this settlement once against eligible receivable allocation, not as a second revenue event.

### 8. Logical data requirements

| กลุ่ม | ฟิลด์เสนอสำหรับออกแบบ |
| --- | --- |
| ผู้ประกอบการ | BusinessId, LegalEntityType, TaxId, BranchCode, VatRegisteredFrom, AccountingPolicy |
| รายได้ | SourceDocumentId, RevenueRecognitionDate, RecognizedAmount, RecognitionBasis |
| VAT | TaxPointDate, TaxPointEvent, TaxableBase, VatRate, VatAmount, TaxInvoiceId |
| เงินล่วงหน้า | AdvanceReceiptId, OriginalAmount, AppliedAmount, RemainingAmount, TaxedBase |
| การรับชำระ | PaymentDate, BankAmount, WhtAmount, AllocatedReceivableAmount |
| WHT | PayerType, PayeeType, IncomeType, WhtBase, WhtRate, CertificateNo, CertificateStatus |
| ประวัติกฎ | TaxRuleId, RuleVersion, EffectiveFrom, EffectiveTo, SourceReference, ApprovedBy |

Add posting date/period, event identity, source-line allocations and immutable version references as required. These are design fields, not installed tables. Company scope and permissions apply throughout. An approved entity-type change must be effective-dated and must not reclassify issued historical documents automatically.

### 9. Stable business rules

| Qualified ID | Source ID | กฎ |
| --- | --- | --- |
| 54/REV-01 | REV-01 | แยกวันที่รับรู้รายได้ วันที่เกิด VAT และวันที่รับเงิน |
| 54/REV-02 | REV-02 | เงินล่วงหน้ามีบัญชีคงเหลือและประวัติการใช้ |
| 54/REV-03 | REV-03 | ตรวจงานค้าง งานเสร็จยังไม่วางบิล และเงินล่วงหน้าทุกสิ้นงวด |
| 54/TAX-01 | TAX-01 | ตั้งประเภทผู้ประกอบการและข้อมูล VAT แยกรายกิจการ |
| 54/TAX-02 | TAX-02 | จำแนกขายสินค้าและรับจ้างซ่อมตามเนื้อหาธุรกรรม |
| 54/TAX-03 | TAX-03 | บันทึกรุ่นกฎและค่าภาษีที่ใช้จริง ไม่คำนวณเอกสารเก่าทับด้วยอัตราใหม่ |
| 54/TAX-04 | TAX-04 | ป้องกัน VAT ซ้ำจากการตัดเงินล่วงหน้า |
| 54/TAX-05 | TAX-05 | ตรวจเหตุและเอกสารก่อนลดภาษีจากการคืนสินค้า/เงิน |
| 54/TAX-06 | TAX-06 | เอกสารลงบัญชีแล้วแก้ผ่านรายการปรับปรุงหรือกลับรายการ พร้อม audit log |
| 54/TAX-07 | TAX-07 | กระทบยอดรายได้ ลูกหนี้ เงินรับ VAT และ WHT ทุกงวด |
| 54/TAX-08 | TAX-08 | แยกกฎภาษีเงินได้บุคคลธรรมดาและนิติบุคคล |
| 54/TAX-09 | TAX-09 | กฎหมดช่วงมีผลต้องแจ้งเตือนตรวจสอบ ไม่เดาอัตราทดแทน |

### 10. Acceptance and implementation sequence

1. Configure and validate entity type, VAT identity/effective date and accounting policy; record remaining decisions without approving them implicitly.
2. Design distinct business, recognition, VAT, payment and posting events with idempotency and lineage.
3. Implement dated rule lookup and missing-rule blocking; test interval boundaries and immutable history.
4. Implement advance balances and source-line tax allocations; test final invoicing without duplicate VAT, concurrent use, reversal and mixed rule versions.
5. Implement supported recognition policies only after confirmation; test cross-period incremental recognition and package delivery separately from cash receipt.
6. Implement conditional WHT/receivable settlement; verify 10,400 cash + 300 WHT clears 10,700 without reducing revenue.
7. Test credit sale date separation; entity-specific rules without rewriting history; referenced credit adjustments/refunds without duplicate effects.
8. Reconcile period balances and record evidence, outstanding decisions and accountant UAT results.

The user's eight acceptance outcomes are covered above: advance versus revenue; no duplicate VAT on final invoice; separate dates on credit jobs; eligible repair WHT base; complete 10,700 settlement; entity-specific rules; dated rate changes; and referenced nonduplicate credit/refund adjustments. Do not mark UAT passed because arithmetic alone succeeds.

During authorized development, update ACCOUNTING-POLICIES.md, TAX-RULES.md, DATABASE.md, API.md and TESTING.md. Use existing Billing/Tax/Accounting ownership and section 45's UI. Show rule status, effective dates, recognition basis, taxed/applied advance portions and reconciliation blockers only to authorized roles.

### 11. Source register and verification limits

The following sources were supplied by the user. Relevant passages were checked in the previous review in this conversation; this revision does not assert a new exhaustive legal review.

1. [TFAC — TFRS for NPAEs revised 2565](https://acpro-std.tfac.or.th/test_std/uploads/files/บทความ/TFRS%20for%20NPAEs_Revise%202565.pdf): apply only to entities using this framework and its relevant conditions.
2. [Revenue Department press release 18/2569](https://www.rd.go.th/fileadmin/user_upload/news/2569thai/news18_2569.pdf): describes approval in principle of a draft extension; enacted-decree verification remains required for activation.
3. [Revenue Code sections 77–79, including 78 and 78/1](https://www.rd.go.th/5205.html).
4. [Ruling 0811/7660](https://www.rd.go.th/25352.html): specific repair facts.
5. [Ruling 0706/6476](https://www.rd.go.th/32689.html): specific forklift repair/service facts.

Record each source's legal effective interval separately from retrieval date and internal policy approval date. Historical rulings do not replace current transaction-specific checks. Before production, confirm legal entity, framework, contract classification, enacted applicable rates and required document set with the responsible accountant. Annual income-tax filing rules remain outside this specification.

```text
Use GarageX Master Prompt v2.17. Mode: DISCOVERY_ONLY.
Read section 54 and related sections 49–53.
Treat the seven integration points as design requirements; do not assume
entity-specific policies or rates have been approved.
Map 54/REV-01–03 and 54/TAX-01–09 without renaming section 49 rule IDs.
Plan entity configuration, separate recognition/tax/payment/posting events,
versioned advance-tax allocation and fail-closed missing-rule handling.
Identify enacted-source checks and accountant decisions required for activation.
Return designs and tests following section 54's implementation sequence.
Do not modify application code in this mode.
```

## Prompt สำหรับนำไปใช้

```text
Read prompts/business-models/00-shared-core.md and prompts/business-models/11-billing-payment.md.
Use the preserved GarageX Master Prompt v2.17 requirements.
Mode: [DISCOVERY_ONLY / IMPLEMENT; select one]
Business Model: Billing / Payment
Owning module: Billing
Feature: [one specific business outcome]
In scope: [authorized feature only]
Out of scope: [explicit exclusions]
Confirmed requirement sources: [documents/code/approved decisions]
Open decisions: [unresolved business policies; never invent approval]
Acceptance criteria: [Given / When / Then]
Inspect existing code and applicable dependencies. Complete section 40.
For configurable accounting, tax, discount, credit or approval policies, read BACKOFFICE-POLICY-CONFIGURATION.md. Implement authorized back-office configuration through owner contracts; preserve approvals, effective revisions and confirmed transaction snapshots.
For production configuration, release or recovery work, read PRODUCTION-OPERATIONS-RULES.md. Record actual owners/configuration/evidence; never invent readiness or deployment authorization.
For model imports, read EXCEL-IMPORT-RULES.md and resolve POLICY-14: exact template columns, duplicate handling, commit unit, revalidation and result evidence.
For membership/earn/redeem/tier/expiry/return/cross-branch points features, read LOYALTY-RULES.md and resolve POLICY-13 without inventing rates or approval.
Read applicable service-flow supplements and record affected decisions in BUSINESS-POLICY-DECISIONS.md; never invent approval.
For branch lifecycle/membership moves/outstanding closure work, read COMPANY-BRANCH-LIFECYCLE-RULES.md and revalidate owner guards and source scope.
For service codes/units/standard hours/effective prices/activation, read SERVICE-CATALOG-RULES.md and preserve document snapshots.
For customer/contact/payer/duplicate-merge/privacy features, read CRM-CUSTOMER-RULES.md and preserve owner-module history and scope.
For HR/payroll integration, read the relevant parts of HR-BUSINESS-RULES.md; preserve Proposed status and select one authorized feature.
For user-facing errors or notifications, read NOTIFICATION-I18N-DESIGN.md and use matching Thai/English messages for this business model.
For CMS shop content or promotions, read CMS-PROMOTION-RULES.md; preserve Proposed status and resolve affected decisions.
Read the applicable sections in the cross-model reference table above.
Record selected dependencies and transaction ownership; links do not authorize additional features.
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