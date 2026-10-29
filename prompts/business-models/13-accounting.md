# GarageX — Accounting

Source: GarageX Master Prompt v2.17.

อ่าน [Shared Core](00-shared-core.md) ร่วมกับไฟล์นี้เสมอ

Owning module: Accounting

ทำเฉพาะ Feature ที่ระบุ ข้อกำหนดข้ามโมเดลใช้ Contract ของ Module เจ้าของ ห้ามเริ่มโมเดลถัดไปอัตโนมัติ

## อ้างอิงข้ามโมเดลตาม Feature

อ่านเฉพาะหัวข้อที่เกี่ยวข้องกับ Feature จากไฟล์ที่ลิงก์ด้านล่างร่วมกับ Shared Core ไม่ต้องอ่านหรือพัฒนาทุกโมเดลตามลิงก์ต่อเนื่อง กฎที่เป็นข้อเสนอยังคงต้องยืนยันตามสถานะเดิม

| ใช้เมื่อ | อ่านเพิ่มเติม | ขอบเขตและเจ้าของข้อมูล |
| --- | --- | --- |
| ลงต้นทุนหรือรับรู้ค่าใช้จ่ายจากงานประกัน | [Quotation / Work Order](08-quotation-work-order.md) — หัวข้อ 60 | แยกผู้รับภาระต้นทุน รายได้เพิ่ม และเคลม; ไม่เดานโยบายบัญชีจากการปิดงาน |
| อะไหล่ลูกค้า การสูญหาย หรือการชดเชย | [Quotation / Work Order](08-quotation-work-order.md) — หัวข้อ 61 | custody ไม่ใช่ owned inventory valuation; มูลค่าแจ้งไม่ใช่ยอดชดเชยอนุมัติ |

ใน Feature specification ให้ระบุหัวข้อที่เลือกใช้ Module เจ้าของ Contract และเจ้าของ Transaction; ถ้า dependency ยังไม่มี ให้รายงาน Blocked หรือจำกัดขอบเขตตามคำขอ ไม่ใช้ mock success แทนพฤติกรรมจริง

## ข้อกำหนดเพิ่มเติม — Notification ไทย/อังกฤษ

เมื่อ Feature ต้องแสดงปัญหา ผลลัพธ์ หรือแจ้งผู้เกี่ยวข้อง ให้อ่าน [Notification ไทย/อังกฤษตาม Business Model](NOTIFICATION-I18N-DESIGN.md) เลือก template/event ของโมเดลนี้และภาษา UI ผู้ใช้ บอกเกิดอะไร ผลกระทบ และทำอะไรต่อจากข้อมูลที่ตรวจแล้ว

ใช้ stable error/event codes และ matching Thai/English templates ตรวจ scope/permission ของ recipient และ action ไม่ถือว่าอ่านข้อความแล้วเท่ากับทำรายการสำเร็จ ข้อกำหนดภาษาเป็นคำขอผู้ใช้ ส่วน channel/recipients/schema เป็นแบบเสนอ ไม่อนุญาตพัฒนาทุกโมเดลหรือส่งช่องทางภายนอกอัตโนมัติ

## ข้อเสนอเพิ่มเติม — HR และ Payroll

อ่าน [กฎ HR — Proposal v1.0](HR-BUSINESS-RULES.md) เฉพาะ Feature ที่เกี่ยวข้อง แหล่งคือเอกสาร HR ที่ผู้ใช้แนบวันที่ 2026-10-09 ยังเป็นข้อเสนอเพื่อยืนยันก่อนพัฒนา/ใช้งานจริง ไม่ใช่กฎที่คัดจาก Master v2.17

ใช้เมื่อเชื่อม payroll/commission/labor costs: แยกเงินจริงกับ allocated rate costs ใช้ accepted mapping/period และ source uniqueness ไม่โพสต์ component ซ้ำ

## แบบออกแบบเพิ่มเติม — Company / Branch lifecycle

อ่าน [เปิด–ปิดสาขา ย้ายสมาชิก และเอกสารค้าง — Design v1.0](COMPANY-BRANCH-LIFECYCLE-RULES.md) ตาม Feature ขอบเขตมาจากคำขอผู้ใช้ ส่วน states/closure gates/API/policies เป็นแบบเสนอ

branch operational closure ไม่ปิด journal period หรือลง write-off/transfer liabilities เอง; revalidate posting/settlement/source scope และ preserve balances

## แบบออกแบบเพิ่มเติม — Service flow ที่เหลือ

อ่านเฉพาะ Feature ที่เกี่ยวข้องตามเอกสารเสริมต่อไปนี้ สูตร/เงื่อนไข/ผู้อนุมัติยังไม่ถือว่า Confirmed:

- [ITEM-UOM-RULES.md](ITEM-UOM-RULES.md)
- [SUPPLIER-RULES.md](SUPPLIER-RULES.md)
- [REPORTING-KPI-RULES.md](REPORTING-KPI-RULES.md)

ใช้ [แบบบันทึกนโยบาย](BUSINESS-POLICY-DECISIONS.md) ระบุ selected rule/effective version/actual approval evidence ก่อน implementation ที่ได้รับผล ไม่ทำทุกโมเดลจากการอ่านลิงก์

## แบบออกแบบเพิ่มเติม — Loyalty

อ่าน [Loyalty — Design v1.0](LOYALTY-RULES.md) เฉพาะ Feature รับ/แลก/ระดับ/หมดอายุ/คืนแต้ม/ข้ามสาขา ขอบเขตมาจากคำขอผู้ใช้ ส่วนอัตรา สูตร เงื่อนไข และผู้อนุมัติยังต้องเลือก

Loyalty points ไม่สร้าง financial liability/revenue/tax journal อัตโนมัติ ต้องยืนยัน treatment/source mapping และคืนเงินไม่เท่ากับคืนแต้ม

## แบบออกแบบเพิ่มเติม — Excel Import

อ่าน [Excel Import — Design v1.0](EXCEL-IMPORT-RULES.md) เมื่อ Feature นำเข้าข้อมูล ใช้ template/schema/duplicate policy/mode ที่ owner รองรับ แม่แบบและค่า limits เป็นแบบเสนอ ยังไม่ใช่ไฟล์ .xlsx หรือการอนุมัติ financial migration

ไม่มี generic posted journal/tax/payroll state import; financial migration เป็น scopeเพิ่มพร้อม actual mapping/period/approval/source uniqueness

## แบบออกแบบเพิ่มเติม — Admin Master Data

อ่าน [Admin Master Data — Design v1.0](ADMIN-MASTER-DATA-RULES.md) ตาม Feature รายการ/fields/lifecycle เป็นแบบเสนอ ใช้ owner contracts และ required permissions ไม่สร้าง CRUD ข้ามตาราง

chart/account/mapping/period master ใช้ Accounting eligibility/reference/period workflow แยก ไม่ deactivate account เพื่อซ่อน balances หรือ unlock history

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

## 57. กฎจัดซื้อและรับสินค้า — Proposal v1.0

วันที่จัดทำ: 8 ตุลาคม 2026
สถานะ: ข้อเสนอ Business Rules สำหรับให้กิจการยืนยันก่อนนำไปใช้งานจริง
ขอบเขต: ขอซื้อ → อนุมัติ → สั่งซื้อ → รับบางส่วน/ครบ → จัดการจำนวนเกิน–ขาดและสินค้าผิดรายการ → ปิดยอดค้างรับ

วงเงินอนุมัติและเงื่อนไขรับสินค้าเป็นนโยบายที่กิจการต้องกำหนด การเพิ่มหัวข้อนี้ไม่ได้อนุมัติค่าเริ่มต้นโดยอัตโนมัติ เชื่อมกับหัวข้อ 46, 49, 51, 53, 54 และ 56 โดยรักษาขอบเขต Purchasing, Inventory และ Accounting

### 57.1 ลำดับเอกสาร

| ขั้นตอน | เอกสาร | เงื่อนไข |
|---|---|---|
| ขอซื้อ | PR | สินค้า จำนวน เหตุผล วันที่ต้องการ สาขาที่ใช้ |
| อนุมัติ | ผลอนุมัติ PR | ความจำเป็น งบประมาณ สิทธิ์ |
| สั่งซื้อ | PO | ผู้ขาย ราคา ส่วนลด เงื่อนไขส่งมอบและชำระ |
| รับสินค้า | GR | อ้างอิง PO และจำนวนตรวจรับจริง |
| ติดตาม | รายการค้างรับ | ส่วนที่ผู้ขายยังส่งไม่ครบ |
| ปิด | ปิด PO/ยอดค้างรับ | รับครบหรืออนุมัติยุติส่วนเหลือ |

หนึ่ง PR แยกหลาย PO ได้ หนึ่ง PO รับหลายครั้งได้ ต้องเชื่อมจำนวนระดับรายการ แยกสถานะสั่งซื้อ รับสินค้า และชำระเงิน

### 57.2 ขอซื้อและอนุมัติ

- ระบุรหัส หน่วย จำนวน คลัง/สาขาปลายทาง วัตถุประสงค์เติมสต็อกหรือใบงานที่เกี่ยวข้อง
- แสดงคงเหลือ จอง และค้างรับเพื่อช่วยป้องกันซื้อซ้ำ
- ร่างแก้ไขได้ ส่งอนุมัติแล้วล็อกข้อมูลที่มีผลต่อการอนุมัติ
- อนุมัติทั้งหมด บางรายการ ลดจำนวน ส่งกลับ หรือปฏิเสธพร้อมเหตุผลได้
- เพิ่มจำนวนหรือเปลี่ยนสาระสำคัญหลังอนุมัติต้องอนุมัติใหม่
- ข้อเสนอเริ่มต้นแยกผู้ขอจากผู้อนุมัติ และกำหนดผู้อนุมัติตามวงเงิน

### 57.3 การสั่งซื้อ

PO ต้องระบุผู้ขาย สาขา/คลังปลายทาง สกุลเงิน สินค้า หน่วยซื้อ อัตราแปลง ราคา ส่วนลด ภาษี และกำหนดส่ง

- จำนวนสั่งรวมไม่เกิน PR ที่อนุมัติและยังไม่ใช้ เว้นแต่อนุมัติเพิ่ม
- PR อนุมัติไม่เท่ากับอนุมัติราคา PO
- PO ยืนยันแล้วเก็บรุ่นและประวัติแก้ไข
- เมื่อรับบางส่วน ห้ามลดจำนวนสั่งต่ำกว่ารับสุทธิที่นับตาม PO บวกจำนวนปิดค้างรับแล้ว
- ยกเลิกส่วนยังไม่รับไม่ลบประวัติรับเดิม

### 57.4 รับสินค้าและผลต่อสต็อก

ตรวจ PO ใบส่งของ รหัส หน่วย จำนวน สภาพ และ Serial/Lot ตามที่กำหนด

| ผลตรวจ | การดำเนินการ | ผลต่อพร้อมใช้ |
|---|---|---|
| ถูกต้องผ่านตรวจ | ยืนยันรับเข้าคลัง | เพิ่มพร้อมใช้ |
| รอตรวจคุณภาพ | เข้าพื้นที่กักกัน | ยังไม่เพิ่มพร้อมใช้ |
| ชำรุด/ไม่ผ่าน | แยกพักเพื่อคืนหรือรอข้อสรุป | ไม่เพิ่มพร้อมใช้ |
| ผิดรายการ | บันทึกของจริงและข้อคลาดเคลื่อน | ไม่รับแทนรหัสเดิมอัตโนมัติ |

การมาถึง การเข้ากักกัน และการตรวจรับผ่านเป็นคนละเหตุการณ์ ข้อเสนอเริ่มต้นลดค้างรับเมื่อยืนยันตรวจรับผ่านเท่านั้น กักกันต้องติดตามจำนวน/สถานที่ได้ แต่ห้ามขาย เบิก หรือจัดสรรเป็นของพร้อมใช้

### 57.5 รับบางส่วนและรับครบ

คำนวณต่อรายการด้วยหน่วยฐานเดียวกัน:

```text
จำนวนรับสุทธิที่นับตาม PO
= จำนวนตรวจรับผ่านสะสม − จำนวนคืนผู้ขายที่ตกลงให้ส่งทดแทน

ยอดค้างรับ
= MAX(จำนวนสั่งซื้อล่าสุดที่อนุมัติ
      − จำนวนรับสุทธิที่นับตาม PO − จำนวนปิดค้างรับ, 0)
```

คืนเพื่อคืนเงินโดยไม่ส่งทดแทนเป็นการคืนแบบไม่เปิดค้างรับ ติดตามยอดคืนแยกจากยอดสำเร็จ PO จำนวนรับสุทธิที่นับตาม PO จึงไม่ใช่สต็อกคงเหลือจริง

| สถานการณ์ | สถานะรายการ |
|---|---|
| ยังไม่รับและมีค้าง | รอรับ |
| รับบางส่วนและมีค้าง | รับบางส่วน |
| รับครบจำนวนอนุมัติ | รับครบ |
| ยุติส่วนเหลือ | ปิดค้างรับ |
| ไม่เคยรับและยกเลิกทั้งหมด | ยกเลิก |

สถานะหัว PO สรุปจากทุกรายการ ไม่เป็นรับครบเพียงเพราะรายการหนึ่งครบ

### 57.6 จำนวนเกิน–ขาด

| กรณี | กฎ |
|---|---|
| ส่งน้อย | รับผ่านตามจริง ส่วนเหลือค้าง |
| ใบส่งของมากกว่าของจริง | บันทึกจริงและหลักฐานขาด |
| ส่งเกิน PO | ค่าเริ่มต้นไม่รับส่วนเกินเป็นพร้อมใช้ |
| ยอมรับส่วนเกิน | อนุมัติแก้ PO หรืออนุมัติรับเกินก่อนยืนยัน |
| ไม่รับส่วนเกิน | แยกพักส่งคืน ไม่ลดค้างรับเพิ่ม |
| ส่งต่อไม่ได้ | ขออนุมัติปิดค้างพร้อมเหตุผล |

เสนอค่ารับเกินเริ่มต้น 0% หากยอมรับ tolerance ต้องกำหนดจำนวน/เปอร์เซ็นต์ มูลค่าสูงสุด และผู้อนุมัติให้ชัดเจน

### 57.7 ผิดรายการและสินค้าทดแทน

- ห้ามรับรหัสอื่นเข้ารหัสเดิมเพื่อปิด PO
- บันทึกรหัสจริง จำนวน ภาพ/หลักฐาน และการติดต่อผู้ขาย
- ไม่ยอมรับให้คืนและคงค้างเดิม
- ยอมรับทดแทนต้องอนุมัติความเหมาะสม ราคา หน่วย และรับประกัน
- แก้ PO หรือเพิ่มรายการทดแทนก่อนผ่านตรวจ พร้อมลด/ปิดรายการเดิมตามอนุมัติ
- ซื้อเฉพาะงานซ่อมต้องให้ผู้รับผิดชอบงานยืนยันว่าใช้แทนได้

### 57.8 ปิดยอดค้างรับ

คือยุติการรอส่วนที่เหลือ ไม่ใช่ได้รับครบ เหตุผล เช่น ของหมด งานยกเลิก เปลี่ยนผู้ขาย หรือไม่ต้องการแล้ว

1. ระบุรายการ จำนวน เหตุผล
2. ตรวจไม่มี GR ร่าง ของรอตรวจ หรือข้อพิพาทที่ยังไม่จัดการสำหรับจำนวนนั้น
3. ผู้มีสิทธิ์อนุมัติ
4. เก็บผู้ดำเนินการ ผู้อนุมัติ เวลา
5. เงินล่วงหน้าต้องติดตามคืนหรือหักรายการอื่นตามข้อตกลง
6. ห้ามรับเพิ่มในส่วนที่ปิด เว้นแต่เปิดใหม่ตามสิทธิ์หรือ PO ใหม่

ปิดค้างไม่เพิ่มสต็อก ไม่สร้างรับจำลอง และไม่เท่ากับชำระครบ

### 57.9 ตัวอย่าง

| รายการ | จำนวน |
|---|---:|
| สั่ง | 10 |
| รับผ่านครั้งแรก | 6 |
| รับผ่านครั้งสอง | 2 |
| รับสุทธิรวม | 8 |
| ค้างก่อนปิด | 2 |
| อนุมัติปิด | 2 |
| ค้างหลังปิด | 0 |
| สต็อกเพิ่มจากการรับ | 8 |

สถานะ “ปิดแล้ว — รับบางส่วนและปิดค้างรับ” รายงานต้องเห็นสั่ง 10 รับจริง 8 ยุติ 2

### 57.10 ข้อกำหนดควบคุม

- ตรวจค้างอีกครั้งตอนยืนยัน ป้องกันรับเกินพร้อมกัน
- ยืนยันรับกับ movement สต็อกในธุรกรรมเดียว
- ยืนยันซ้ำไม่เพิ่มสต็อกซ้ำ
- GR ยืนยันแล้วห้ามลบ/แก้จำนวนโดยตรง ใช้กลับรายการหรือคืนอ้างต้นฉบับ
- ตรวจ Serial ไม่ซ้ำและจำนวน Serial ตรงสินค้า
- แยก PO / การรับ / ใบแจ้งหนี้ผู้ขาย / การชำระ
- รายงานแสดงสั่ง รับผ่าน รอตรวจ คืนผู้ขาย ปิดค้าง และค้างรับพร้อมที่มา

### 57.11 Integration clarifications — ข้อเสนอสำหรับออกแบบ

1. **กักกันและกรรมสิทธิ์:** แยกการครอบครองทางกายภาพจากสินค้าของกิจการและมูลค่าบัญชี ต้องกำหนดว่าเมื่อใดเข้า inventory ledger หากเข้า OnHand แล้วขณะกักกัน ให้เพิ่ม Unavailable เท่ากัน เมื่อผ่านตรวจย้ายออกจาก Unavailable โดยไม่เพิ่ม OnHand ซ้ำ หากเป็นของผู้ขายที่รับพัก ให้ใช้ custody ledger แยก และสร้างรับเข้าของกิจการครั้งเดียวเมื่อเข้าเงื่อนไข ห้ามนำสองวิธีมานับซ้ำ
2. **ค้างรับกับของที่มาถึง:** ค้างตามสูตรยังรวมของรอตรวจได้ จึงแสดง Incoming/PendingInspection แยกเพื่อไม่สั่งซื้อหรือรับร่างซ้ำ โดยไม่ลดค้างตาม PO ก่อนผ่านตรวจ กำหนดเพดานการมาถึงและ pending receipts นอกเหนือจากเพดาน accepted quantity
3. **รับเกิน:** MAX(...,0) ใช้แสดงค้าง ไม่ใช่สิทธิ์รับเกิน ตรวจ accepted quantity และอนุมัติรับเกินก่อน commit เก็บจำนวนเกิน/ฐาน tolerance/รุ่นอนุมัติแยก กำหนดวิธีสรุปสถานะเมื่อรับเกินที่ได้รับอนุมัติแต่ไม่แก้จำนวน PO
4. **คืนและกลับรายการ:** แยกคืนเพื่อทดแทน คืนเพื่อเครดิต/เงิน และ reversal ของ GR ผิดพลาด คืนทดแทนเปิดค้างเฉพาะจำนวนที่อนุมัติและคืนจริงตามเหตุการณ์ที่กำหนด การรับทดแทนต้องอ้าง claim/return ไม่รับซ้ำ กรณี PO ปิดแล้วต้องกำหนดขั้นตอนเปิดใหม่หรือ PO ทดแทน ไม่เปิดเองโดยเงียบ Reversal ต้องแก้ contribution เดิมในการคำนวณรับผ่านโดยเก็บประวัติ ไม่ใช้เป็น supplier return ซ้ำอีกครั้ง
5. **PR allocation:** คุมยอด PR ที่ถูกใช้ข้ามหลาย PO ภายใต้ concurrency เดียวกัน อนุมัติผูก document revision การยกเลิก PO/ปิดค้างจะคืนสิทธิ์สั่งซื้อจาก PR หรือไม่ต้องกำหนด ห้ามคืนสิทธิ์อัตโนมัติแล้วเกิดซื้อซ้ำกับ PO ที่ยังมีภาระ
6. **ต้นทุนและเจ้าหนี้:** รับสินค้าไม่เท่ากับได้รับใบแจ้งหนี้หรือชำระแล้ว ต้นทุนรับ ราคาประมาณการ ค่าใช้จ่ายจัดซื้อ ผลต่างใบซื้อ และวันที่ผ่านบัญชีใช้หัวข้อ 49/51/54 หลังยืนยันนโยบาย ห้ามถือว่าทุกรับใช้ภาษีซื้อได้หรือทับต้นทุนงานปิดแล้ว
7. **การจัดสรร:** ของผ่านตรวจเข้าสู่กระบวนการคิวหัวข้อ 56 เท่านั้น PR/PO สำหรับงานเฉพาะไม่ให้สิทธิ์แย่งคิวอัตโนมัติ หากต้องการสิทธิ์เฉพาะต้องบันทึกนโยบายที่ยืนยันก่อน การจองไม่เพิ่ม movement รับอีกครั้ง
8. **ธุรกรรมและสิทธิ์:** ตรวจ Company/Branch/warehouse/vendor scope ทุกการเชื่อม ใช้ lock/version check สำหรับ PR consumption, PO revision, GR acceptance และ close/reopen พร้อม idempotency, movement และ audit ใน transaction ไม่ถือว่าการส่งแจ้งผู้ขายภายนอก rollback ตามฐานข้อมูลได้
9. **ข้อยกเว้นที่ยังต้องยืนยัน:** วงเงินและการแยกผู้อนุมัติ, ซื้อไม่ผ่าน PR/ซื้อฉุกเฉิน, tolerance, จุดโอนกรรมสิทธิ์/ประเมินมูลค่ากักกัน, ขั้นตอนตรวจคุณภาพ, เงื่อนไขคืน/ทดแทน, ปิดบางจำนวนและเปิดกลับ, สกุลเงิน/อัตราแลกเปลี่ยน, การคืนสิทธิ์ PR และหลักฐานเทียบใบซื้อกับ PO/GR

### 57.12 เกณฑ์ตรวจรับที่เสนอเพิ่มเติม

| รหัส | สถานการณ์ | ผลคาดหวัง |
|---|---|---|
| 57/PUR-AC01 | หลาย PO ใช้ PR เดียวพร้อมกัน | รวมไม่เกินอนุมัติที่เหลือ |
| 57/PUR-AC02 | PR ผ่านแต่ราคา PO ยังไม่อนุมัติ | ไม่ถือว่าราคาอนุมัติแล้ว |
| 57/PUR-AC03 | แก้สาระสำคัญหลังอนุมัติ | ใช้รุ่นใหม่และขออนุมัติใหม่ |
| 57/PUR-AC04 | สั่ง 10 รับ 6 แล้ว 2 ปิด 2 | รับจริง 8 ค้าง 0 ไม่รับจำลอง |
| 57/PUR-AC05 | สองคนยืนยัน GR พร้อมกัน | ไม่เกินเพดานรับที่อนุมัติ |
| 57/PUR-AC06 | ส่งยืนยัน GR ซ้ำ | movement และยอดรับครั้งเดียว |
| 57/PUR-AC07 | กักกันแล้วผ่านตรวจ | เพิ่มพร้อมใช้ครั้งเดียว ไม่เพิ่ม OnHand ซ้ำ |
| 57/PUR-AC08 | ส่งเกินโดยไม่มีอนุมัติ | ส่วนเกินไม่เข้าพร้อมใช้ |
| 57/PUR-AC09 | ผิดรหัสหรือทดแทน | ไม่รับเข้ารหัสเดิม ปรับเอกสารและอนุมัติก่อน |
| 57/PUR-AC10 | คืนทดแทนเทียบคืนเงินไม่ทดแทน | เปิดค้างเฉพาะแบบทดแทนตามนโยบาย |
| 57/PUR-AC11 | ปิดค้างขณะมีของรอตรวจ/GR ร่างเกี่ยวข้อง | บล็อกจนจัดการ ไม่สูญหายจากรายงาน |
| 57/PUR-AC12 | รับเพิ่มในส่วนปิด | บล็อกจนเปิดตามสิทธิ์หรือมี PO ใหม่ |
| 57/PUR-AC13 | Serial ซ้ำ/จำนวนไม่ตรง | ปฏิเสธก่อนยืนยัน |
| 57/PUR-AC14 | ล้มเหลวระหว่างยืนยัน | ย้อนยอด PO, GR, stock, audit และผล idempotency ที่ต้อง atomic |
| 57/PUR-AC15 | ปิดค้างที่มีเงินล่วงหน้า | ไม่ถือว่าจ่ายครบ สร้างงานติดตามยอด |
| 57/PUR-AC16 | สินค้าผ่านตรวจและมีคิวรอ | จัดสรรตามหัวข้อ 56 ไม่จอง/รับซ้ำ |
| 57/PUR-AC17 | เชื่อมเอกสารข้ามกิจการโดยไม่มีสิทธิ์ | ปฏิเสธ ไม่เผยข้อมูลกิจการอื่น |

### 57.13 ลำดับการออกแบบ

จัดทำ rule traceability ของข้อ 57.1–57.10 → ยืนยันนโยบายที่จำเป็น → ออกแบบ PR/PO/GR และ revision/allocation → แยก physical receipt/inspection/ownership → ออกแบบ transaction และสูตรค้าง → เชื่อมต้นทุน/เจ้าหนี้/คิวจอง → ออกแบบ UI → จัดทำแผนตรวจรับ

UI ใช้ Tailwind สีน้ำเงิน–ขาวโทนสว่าง: ขอซื้อ อนุมัติ PO รับสินค้า ตรวจคุณภาพ ข้อคลาดเคลื่อน และปิดค้าง แสดงจำนวนสั่ง/มาถึง/รอตรวจ/ผ่าน/คืน/ปิด/ค้างแยกกัน ห้ามเรียกปิดค้างว่ารับครบ

```text
Use GarageX Master Prompt v2.17. Mode: DISCOVERY_ONLY.
Design section 57 PR approval, PO revisions, goods receipt and outstanding closure.
Preserve proposed policies; do not activate approval limits or tolerance implicitly.
Separate physical custody, quarantine, acceptance, ownership, valuation and payment.
Prevent duplicated stock, concurrent over-receipt and repeated PR consumption.
Integrate sections 49, 51, 53, 54 and 56 and map 57/PUR-AC01–17 to tests.
Return policy decisions, schema/API/UI design and migration/test proposals.
Do not modify application code in this design round.
```

## 58. กฎโอนคลังและโอนสาขา — Proposal v1.0

วันที่จัดทำ: 8 ตุลาคม 2026
สถานะ: ข้อเสนอ Business Rules สำหรับให้กิจการยืนยันก่อนใช้งานจริง
ขอบเขต: ต้นทางจ่าย → ระหว่างทาง → ปลายทางรับ → รับไม่ครบ/สูญหาย → ยกเลิกและปิดการโอน

กิจการต้องกำหนดผู้อนุมัติ ระยะเวลาติดตาม และเงื่อนไขรับผิดชอบความเสียหายก่อนใช้จริง เชื่อมกับหัวข้อ 46, 51, 53 และ 56 โดยการรวมเอกสารนี้ไม่ถือเป็นการอนุมัตินโยบาย

### 58.1 เอกสารและข้อมูล

| รายการ | กฎ |
|---|---|
| ใบโอน | เลขไม่ซ้ำ บริษัท สาขา/คลังต้นทางและปลายทาง |
| สินค้า | รหัส หน่วย จำนวน Lot/Serial เมื่อเกี่ยวข้อง |
| ผู้รับผิดชอบ | ผู้ขอ ผู้อนุมัติ ผู้จ่าย ผู้ขนส่ง ผู้รับ |
| วันที่ | ขอ จ่ายจริง คาดว่าจะถึง รับจริง |
| หลักฐาน | ใบส่ง ภาพ ลายเซ็นรับ และข้อผิดปกติ |
| อ้างอิง | ใบจ่าย ใบรับ ใบส่งคืน และเอกสารสูญหายเชื่อมใบโอนเดิม |

ต้นทางและปลายทางต้องต่างคลัง ต่างบริษัทต้องใช้กระบวนการระหว่างบริษัทที่กำหนด ไม่ใช้ใบโอนภายในแทนอัตโนมัติ

### 58.2 ลำดับงาน

| ขั้นตอน | เงื่อนไขและผล |
|---|---|
| สร้าง | ไม่เปลี่ยนสต็อก |
| อนุมัติ | ตรวจสิทธิ์ จำนวนโอนได้ จองตามนโยบาย |
| จ่ายต้นทาง | ลดต้นทางและเพิ่มระหว่างทางพร้อมกัน |
| ระหว่างทาง | ยังไม่เพิ่มพร้อมใช้ปลายทาง |
| รับปลายทาง | ลดระหว่างทางและเพิ่มปลายทางตามรับจริง |
| รับบางส่วน | รับหลายครั้งได้ ที่เหลือยังระหว่างทาง |
| ปิด | ไม่มีค้างจ่ายหรือค้างจัดการ |

### 58.3 ต้นทางจ่าย

- เฉพาะใบโอนอนุมัติและไม่เกินจำนวนอนุมัติคงเหลือ
- ตรวจพร้อมจ่ายใหม่ขณะยืนยัน ห้ามสต็อกติดลบ
- ห้ามใช้ยอดจองงานซ่อม/คำสั่งซื้ออื่น เว้นแต่ปลดหรือจัดสรรใหม่ตามสิทธิ์
- จ่ายบางส่วนและหลายเที่ยวได้ แต่ละเที่ยวมีใบจ่ายและผู้ขนส่ง
- ยืนยันแล้วห้ามแก้จำนวนหรือ Serial โดยตรง ใช้เอกสารแก้ไข/ย้อนรายการที่ตรวจสอบได้

### 58.4 ระหว่างทาง

ติดตามตามใบโอน เที่ยว สินค้า Lot/Serial ห้ามขาย เบิก หรือจองที่ปลายทาง

```text
ค้างระหว่างทาง = ต้นทางจ่ายสะสม
                − ปลายทางรับสะสม
                − ส่งกลับที่ต้นทางรับคืนแล้ว
                − สูญหาย/เสียหายที่อนุมัติตัดระหว่างทางแล้ว
```

แจ้งว่าส่งกลับหรือคาดว่าสูญหายยังไม่ปิดยอด ต้องมีรับคืนจริงหรือเอกสารอนุมัติที่เกี่ยวข้อง

### 58.5 ปลายทางรับ

| กรณี | การจัดการ |
|---|---|
| ครบถูกต้อง | ตรวจจำนวนจริง หน่วย Lot/Serial |
| ไม่ครบ | รับเฉพาะจริง เปิดขาดรับ คงขาดระหว่างทาง |
| เกินจ่าย | พักเกินตรวจสอบ ไม่เข้าพร้อมใช้ด้วยใบเดิมทันที |
| ผิดสินค้า | แยกพักแจ้งต้นทาง ไม่รับแทนรายการเดิม |
| Serial ไม่ตรง | ระงับรายการจนตรวจและแก้ตามหลักฐาน |
| เสียหาย | กักกัน หากรับมอบแล้วต้องไม่เป็นพร้อมใช้ |
| รับซ้ำ | ป้องกันยืนยันซ้ำ |

รับเพิ่มไม่เกินยอดจ่ายที่เปิดให้รับหลังหักรับแล้ว รับคืนต้นทางแล้ว และตัดสูญหายแล้ว ตรวจภายใต้ concurrency control

### 58.6 รับไม่ครบ สูญหาย เสียหาย

เก็บจำนวนขาด เหตุผล ผู้ติดตาม และหลักฐาน

| ผลตรวจ | การจัดการ |
|---|---|
| ยังขนส่ง | คงระหว่างทาง กำหนดติดตาม |
| จ่ายจริงน้อยกว่าบันทึก | เอกสารแก้ไข/ย้อนจ่ายที่อนุมัติ ตรวจยอดต้นทาง |
| ส่งผิดปลายทาง | รับหรือส่งต่อผ่านเอกสารติดตามเส้นทาง |
| ส่งกลับ | ติดตามจนต้นทางรับคืนจริง |
| ยืนยันสูญหาย | อนุมัติตัดระหว่างทางตามจำนวน |
| รับแล้วเสียหาย | กักกัน/ของเสียปลายทาง ไม่ตัดระหว่างทางซ้ำ |

ผู้แจ้งสูญหายไม่ควรอนุมัติเอง การเรียกชดเชยผู้ขนส่งแยกจากจำนวนสินค้า เงินชดเชยไม่เพิ่มสต็อกอัตโนมัติ

### 58.7 ยกเลิก

| สถานะ | กฎ |
|---|---|
| ร่าง/รออนุมัติ | ยกเลิกพร้อมเหตุผล |
| อนุมัติยังไม่จ่าย | ตามสิทธิ์ คืนยอดจองทั้งหมดที่เกี่ยวข้อง |
| จ่ายบางส่วน | ยกเลิกเฉพาะยังไม่จ่าย ส่วนจ่ายต้องรับ/ส่งกลับ/จัดการ |
| ระหว่างทาง | ขอเรียกคืนได้ ไม่คืนต้นทางจนรับจริง |
| รับบางส่วน | ส่วนรับแล้วทำใบโอนกลับ ระหว่างทางติดตามแยก |
| รับครบ | ใบโอนกลับอ้างต้นฉบับ |
| ปิดแล้ว | ห้ามลบ/แก้ประวัติ ใช้เอกสารแก้ไขตามสิทธิ์ |

การขอยกเลิกไม่ทำให้ของจ่ายแล้วกลับคลังต้นทางอัตโนมัติ

### 58.8 สถานะ

| กลุ่ม | ตัวอย่าง |
|---|---|
| อนุมัติ | ร่าง / รอ / อนุมัติ / ไม่อนุมัติ / ยกเลิก |
| จ่าย | ยังไม่จ่าย / บางส่วน / ครบ |
| รับ | ยังไม่รับ / บางส่วน / ครบ |
| ข้อผิดปกติ | ไม่มี / รอตรวจ / จัดการ / จัดการแล้ว |
| ปิด | เปิด / ปิดครบ / ปิดมีข้อยกเว้น |

แยกทุกกลุ่ม เพราะใบเดียวมีทั้งยังไม่จ่าย ระหว่างทาง และรับแล้วได้ สูญหายต้องปิดมีข้อยกเว้นพร้อมจำนวน/อนุมัติ ไม่แสดงรับครบ

### 58.9 ตัวอย่าง

โอน 10 ชิ้น ต้นทุนต่อชิ้น 500 บาท

| เหตุการณ์ | ต้นทางเปลี่ยนสะสม | ระหว่างทาง | ปลายทางรับสะสม | สูญหายสะสม |
|---|---:|---:|---:|---:|
| จ่าย 10 | -10 | 10 | 0 | 0 |
| รับ 8 | -10 | 2 | 8 | 0 |
| อนุมัติสูญหาย 2 | -10 | 0 | 8 | 2 |

ปิดมีข้อยกเว้น ติดตามมูลค่าสูญหาย 1,000 บาทและผู้รับผิดชอบตามนโยบาย

### 58.10 เกณฑ์ตรวจรับจากข้อเสนอ

- [ ] ยืนยันจ่าย/รับซ้ำไม่มี movement ซ้ำ
- [ ] ลดต้นทางและเพิ่มระหว่างทางสำเร็จหรือย้อนพร้อมกัน
- [ ] ลดระหว่างทางและเพิ่มปลายทางสำเร็จหรือย้อนพร้อมกัน
- [ ] รับบางส่วนหลายครั้งได้ ไม่เกินยอดเปิดให้รับ
- [ ] จ่าย/รับพร้อมกันไม่เกินหรือทำให้สต็อกติดลบ
- [ ] ยกเลิกยังไม่จ่ายคืนยอดจองถูกต้อง
- [ ] เรียกคืนระหว่างทางไม่เพิ่มต้นทางจนรับคืนจริง
- [ ] ปิดไม่ได้หากมีค้างจ่ายไม่ยกเลิก ระหว่างทาง หรือข้อผิดปกติไม่เสร็จ
- [ ] ตรวจทุกการจ่าย รับ ส่งกลับ ยกเลิก อนุมัติสูญหาย พร้อมผู้ทำและเวลาได้

### 58.11 Integration clarifications — ข้อเสนอออกแบบเพิ่มเติม

1. Inventory เป็นเจ้าของ movement และ transfer ledger ระบุ CompanyId กับ Source/DestinationBranchId และ WarehouseId ตรวจสิทธิ์แต่ละขาก่อนทำ ไม่ใช้สิทธิ์ต้นทางเป็นสิทธิ์รับปลายทางอัตโนมัติ ห้ามใช้เส้นทางนี้โอนข้ามบริษัท
2. ระหว่างทางเป็น bucket แยก ไม่รวมพร้อมใช้ต้นทางหรือปลายทาง จำนวนรวมกิจการนับต้นทาง + ระหว่างทาง + ปลายทางครั้งเดียว การรับกักกันลด transit และเพิ่ม OnHand กับ Unavailable ปลายทางเท่ากัน ภายหลังผ่านตรวจลด Unavailable ไม่เพิ่ม OnHand ซ้ำ
3. หากจองเพื่อโอน ใช้ invariant หัวข้อ 46/56 และ consume เฉพาะ reservation ของใบโอนนั้นใน transaction จ่าย ต้องกำหนด priority, TTL และผู้มีสิทธิ์ใหม่ เพราะหัวข้อ 56 ยังไม่ได้จัดลำดับกลุ่มโอนโดยชัดเจน ของคาดว่าจะเข้าไม่ใช่ปลายทาง Reserved จนรับจริงและพร้อมใช้
4. ใบจ่ายแต่ละเที่ยวมี quantity/cost snapshot อ้างอิง การรับ คืนต้นทาง และตัดสูญหายต้อง consume จำนวนคงเหลือของเที่ยวเดียวกันภายใต้ lock/version check ป้องกันรับพร้อมตัดสูญหายหรือรับคืนแล้วรับปลายทางซ้ำ จำกัด cumulative settlement ไม่เกิน net dispatched หลัง reversal ที่อนุมัติ
5. เมื่อส่งกลับระหว่างทาง ให้เก็บ return-in-transit เป็นส่วนย่อยของ transit รวม ไม่บวกสองครั้งและไม่เพิ่มต้นทางจนรับจริง ส่วนที่ปลายทางรับแล้วทำใบโอนกลับใหม่ ไม่หักกลับจาก transit เดิมที่ปิดไปแล้ว
6. ต้นทุนระหว่างทางยึดมูลค่าที่ออกจากต้นทางตามวิธีต้นทุนที่ยืนยัน ไม่ใช้ราคาขายหรือต้นทุนปัจจุบันใหม่เมื่อรับหลายครั้ง กำหนดขอบเขต cost pool ในหัวข้อ 51: หากแยกคลัง ให้รับด้วย transferred value และคำนวณเฉลี่ยปลายทางตามนโยบาย หากรวมกิจการ อย่าสร้างมูลค่าเพิ่มจากการย้ายคลัง ค่าขนส่งและการปัดเศษต้องกำหนดแยก
7. แยกการย้ายมูลค่าระหว่างคลังกับค่าเสียหาย/ชดเชย เอกสารรับมอบของเสียหายลด transit แล้ว ห้ามตัด transit ซ้ำใน workflow ของเสียหัวข้อ 53 การกลับจ่ายต้องตรวจ downstream receipts/claims ก่อน ไม่ย้อนขาจ่ายอย่างเดียวจน transit ติดลบ
8. การปิดต้องตรวจจำนวนค้างจ่ายหลังยกเลิกส่วนเหลือ ยอด transit และข้อผิดปกติ ภายใต้ concurrency เดียวกับจ่าย/รับ/คืน/สูญหาย อย่าใช้ MAX(...,0) ซ่อนยอดติดลบจากข้อมูลผิด
9. เก็บ approval revision, shipment/dispatch IDs, receipt IDs, return IDs, adjustment IDs, unit conversion snapshot, Serial custody, carrier evidence, follow-up deadline และ audit แบบ append-only คำขอซ้ำ payload ต่างต้อง conflict ไม่คืนผลเก่าโดยถือว่าจำนวนใหม่ทำสำเร็จ
10. ผู้อนุมัติ วงเงิน/จำนวน ระยะติดตาม ผู้รับผิดชอบเสียหาย นโยบายจองโอน หลักฐานรับมอบ การโอนสินค้ากักกัน และค่าใช้จ่ายขนส่งยังต้องยืนยัน ไม่เปิดใช้ค่าเริ่มต้นที่ AI กำหนดเอง

### 58.12 แผนออกแบบและตรวจเพิ่มเติม

จัดทำ state transitions และ permission matrix → ออกแบบ transfer/shipment/transit settlement → เชื่อม reservation/cost → ออกแบบ atomic dispatch/receive/return/loss/closure → UI และ acceptance mapping

ใช้ Tailwind น้ำเงิน–ขาวโทนสว่าง แสดงอนุมัติ จ่าย รับ transit ส่งกลับ สูญหาย และค้างจ่ายแยกกัน พร้อม timeline และหลักฐาน ห้ามแสดงปิดมีข้อยกเว้นเป็นรับครบ

กรณีเพิ่มเติมก่อนประกาศพร้อมใช้งาน: รับแข่งกับสูญหาย, รับคืนแข่งกับรับปลายทาง, close แข่งกับ dispatch, Serial เดียวถูกใช้หลายเที่ยว, กลับจ่ายหลังมีรับ, กักกันแล้วผ่านตรวจไม่เพิ่มซ้ำ, มูลค่ารับหลายครั้งรวมตรง dispatch, จองโอนไม่แย่งสิทธิ์งานเดิม, และการเข้าถึงข้ามบริษัท/สาขา ต้องรายงานผลจริงแยกจากแผนทดสอบ

```text
Use GarageX Master Prompt v2.17. Mode: DISCOVERY_ONLY.
Design section 58 internal warehouse and branch transfers.
Keep proposed policies pending confirmation; reject intercompany use.
Model dispatch, transit, receipt, return, loss and closure independently.
Preserve quantity/value conservation and serial provenance; prevent duplicate
settlement across concurrent receipt, source return and approved loss.
Integrate sections 46, 51, 53 and 56. Return policy decisions, schema/API/UI
proposals and tests for all nine supplied acceptance criteria.
Do not modify application code in this design round.
```

## 59. กฎตรวจนับและปรับสต็อก — Proposal v1.0

วันที่จัดทำ: 8 ตุลาคม 2026
สถานะ: ข้อเสนอ Business Rules สำหรับให้กิจการยืนยันก่อนใช้งานจริง
ขอบเขต: รอบตรวจนับ → ควบคุมการเคลื่อนไหว → ตรวจผลต่าง → อนุมัติ → คำนวณมูลค่าและปรับสต็อก → ปิดรอบ

รอบนับ เกณฑ์นับซ้ำ วิธีต้นทุน และวงเงินอนุมัติเป็นนโยบายที่ต้องกำหนด การบรรจุข้อเสนอนี้ไม่ถือว่าอนุมัตินโยบายแล้ว เชื่อมกับหัวข้อ 49, 51, 53 และ 56–58

### 59.1 รอบและขอบเขต

| ประเภท | แนวทาง |
|---|---|
| ทั้งคลัง | ตามรอบ เช่น สิ้นปีหรือส่งมอบผู้ดูแล |
| หมุนเวียน | รายกลุ่ม/ตำแหน่ง เช่น อะไหล่มูลค่าสูงรายเดือน |
| เฉพาะกรณี | ยอดผิดปกติ สูญหาย เปลี่ยนผู้ดูแล |
| นับซ้ำ | ผลต่างเกินเกณฑ์ จำนวนไม่ชัด หรือผู้อนุมัติร้องขอ |

- ใบตรวจนับระบุบริษัท สาขา คลัง ตำแหน่ง วันเวลาอ้างอิง ผู้รับผิดชอบ
- แยกสินค้า หน่วย สภาพ Lot/Serial ตามที่เกี่ยวข้อง
- ห้ามเปิดรอบที่ขอบเขตและช่วงเวลาทับซ้อน
- สินค้าฝากขาย/ลูกค้าแยกจากของกิจการ
- ระหว่างโอนตรวจแยก ไม่ถือว่าปลายทางรับแล้ว

### 59.2 การเคลื่อนไหวระหว่างนับ

เลือกวิธีต่อใบ ห้ามเปลี่ยนหลังเริ่มโดยไม่ยกเลิกและเริ่มใหม่

| วิธี | กฎ |
|---|---|
| หยุดเฉพาะพื้นที่ | ระงับรับ เบิก โอน คืน ปรับในขอบเขต |
| เปิดแบบควบคุม | เก็บยอดตั้งต้น ทุก movement และเวลานับต่อรายการ เพื่อเทียบเวลาเดียวกัน |

ข้อเสนอเริ่มต้นคือหยุดเฉพาะพื้นที่เพื่อลดความซับซ้อน ไม่ถือว่าเลือกใช้แทนกิจการแล้ว

```text
ยอดระบบ ณ เวลานับ = ยอดตั้งต้น ณ เปิดรอบ + รับเข้าจนเวลานับ − จ่ายออกจนเวลานับ
ผลต่างจำนวน = นับจริง − ยอดระบบ ณ เวลานับ
```

ใช้เวลารับ/จ่ายจริงและหลักฐานอ้างอิง ห้ามลงย้อนหลังที่กระทบช่วงนับโดยไม่คำนวณผลต่างใหม่ การย้ายพื้นที่ต้องควบคุมไม่ให้นับซ้ำ/ตกหล่น หากพิสูจน์ movement ไม่ได้ให้หยุดและนับรายการใหม่ การเปลี่ยนโหมดต้องยกเลิกและเปิดรอบใหม่ตามกฎข้างต้น

### 59.3 ขั้นตอนนับ

1. สร้างใบและกำหนดขอบเขต
2. ตรวจเอกสารรับ–จ่ายค้างบันทึกและเก็บยอดตั้งต้น
3. เริ่มควบคุม movement
4. บันทึกจำนวนจริง โดยควรซ่อนยอดระบบในการนับครั้งแรก
5. คำนวณผลต่าง ส่งผิดปกติให้นับซ้ำ
6. ตรวจสาเหตุและแนบหลักฐาน
7. อนุมัติจำนวนและมูลค่า
8. ปรับ ตรวจผล และปิดรอบ

ช่องว่างหมายถึงยังไม่นับ เลข 0 หมายถึงนับแล้วไม่พบ ห้ามใช้แทนกัน

### 59.4 การจัดการผลต่าง

| กรณี | การดำเนินการ |
|---|---|
| ตรงระบบ | ยืนยัน ไม่สร้าง adjustment |
| เกิน | ตรวจรับตกหล่น คืนไม่บันทึก หรือนับผิด |
| ขาด | ตรวจเบิก/โอนค้าง สูญหาย หรือนับไม่ครบ |
| รวมตรงแต่ผิดตำแหน่ง | แก้ตำแหน่ง/โอนตามจริง |
| รวมตรงแต่ Lot/Serial ผิด | ตรวจแก้ทะเบียนพร้อมหลักฐาน |
| ชำรุด | แยกกักกันและกฎของเสีย |
| เอกสารต้นทางผิด/ตกหล่น | แก้ตามสิทธิ์แล้วคำนวณผลต่างใหม่ |

ทุกผลต่างมีรหัสสาเหตุ ห้ามหักกลบคนละสินค้า คลัง สาขา Lot/Serial นับซ้ำเก็บผลเดิม คน เวลา ผลใหม่ เกินเกณฑ์ให้คนละผู้ตรวจนับ ห้ามใช้ adjustment แทนแก้เอกสารต้นทางที่ทราบสาเหตุ

### 59.5 ผู้อนุมัติและแบ่งหน้าที่

| บทบาท | หน้าที่ |
|---|---|
| ผู้ตรวจนับ | จำนวนจริงและหลักฐาน |
| ผู้ตรวจสอบคลัง | นับซ้ำ สาเหตุ เอกสาร movement |
| ผู้ตรวจต้นทุน/บัญชี | ต้นทุนและมูลค่า |
| ผู้อนุมัติ | ตามวงเงินและประเภท |
| ผู้บันทึก | ผ่านรายการอนุมัติแล้ว หรือระบบทำอัตโนมัติ |

- ผู้จัดทำห้ามอนุมัติเอง วงเงินตั้งค่าได้ เช่น ผู้จัดการคลัง → สาขา → ผู้บริหาร
- ฐานอนุมัติใช้ผลรวมค่าสัมบูรณ์ ไม่ใช้ยอดสุทธิหักกลบ
- จำนวนสูง สินค้าควบคุม หรือสงสัยสูญหาย บังคับระดับสูงได้แม้มูลค่าต่ำ
- เปลี่ยนจำนวน สาเหตุ ต้นทุน หรือมูลค่าหลังอนุมัติต้องทำผลอนุมัติเดิมใช้กับรุ่นใหม่ไม่ได้และส่งใหม่ โดยคงประวัติเดิม
- ห้ามแบ่ง adjustment หลบวงเงิน

### 59.6 มูลค่า

```text
มูลค่ารายการ = ผลต่างจำนวน × ต้นทุนต่อหน่วยที่ใช้ปรับ
ฐานวงเงินอนุมัติ = SUM(ABS(มูลค่าปรับแต่ละรายการ))
```

| ประเภท | ต้นทุน |
|---|---|
| ลด | ตามวิธีตีราคาที่ใช้ ณ วันที่บันทึก เช่น ถัวเฉลี่ย/ชั้น FIFO |
| เพิ่ม | มีหลักฐานและตรงนโยบาย |
| ไม่พบต้นทุน | พักตรวจ ห้ามใช้ราคาขายหรือศูนย์อัตโนมัติ |
| ลดมูลค่าชำรุด | แยกจากจำนวน เพราะของอาจยังครบ |

FIFO ต้องรวมมูลค่าจากชั้นจริง ไม่จำเป็นต้องมีต้นทุนหน่วยเดียว เอกสารนี้ไม่ได้เปลี่ยนข้อเสนอถัวเฉลี่ยหัวข้อ 51 เป็นการเลือก FIFO

| สินค้า | ระบบ | จริง | ต่าง | ต้นทุน | มูลค่า |
|---|---:|---:|---:|---:|---:|
| ไส้กรองน้ำมัน | 20 | 18 | -2 | 150 | -300 |
| ผ้าเบรก | 10 | 11 | +1 | 800 | +800 |

ตัวอย่างถัวเฉลี่ย: สุทธิ +500 บาท แต่ฐานอนุมัติ 1,100 บาท

### 59.7 บันทึกและปิดรอบ

- ปรับด้วยผลต่างที่อนุมัติ ไม่เขียนทับปัจจุบันด้วยยอดนับ เพราะอาจมี movement หลังนับ
- ก่อนบันทึกตรวจจำนวน/ต้นทุนกับที่อนุมัติ หากเปลี่ยนกระทบมูลค่าให้คำนวณและอนุมัติใหม่
- adjustment ผ่านได้ครั้งเดียว กด/ส่งซ้ำไม่ปรับซ้ำ
- ปรับและ movement สำเร็จพร้อมกัน
- งวดปิดห้ามปรับ ใช้เปิดงวดหรือวันที่ในงวดที่อนุญาตตามนโยบาย
- ลดจนคงเหลือต่ำกว่าจองต้องแจ้งรายการกระทบและจัดสรรใหม่ตามกฎจอง
- ผ่านแล้วห้ามลบ/แก้ตรง ใช้ reversal อ้างต้นฉบับ
- ปิดเมื่อทุกรายการนับครบ ผลต่างจัดการครบ ไม่มีรออนุมัติ/รอบันทึก

### 59.8 เกณฑ์ตรวจรับจากข้อเสนอ

- [ ] แยกยังไม่นับจากนับได้ศูนย์
- [ ] เทียบจริงกับระบบ ณ เวลาเดียวกัน
- [ ] บล็อก movement ในพื้นที่หยุดนับ
- [ ] เก็บผลครั้งแรกและนับซ้ำครบ
- [ ] ป้องกันอนุมัติตนเองและปรับซ้ำ
- [ ] ฐานวงเงินใช้ค่าสัมบูรณ์
- [ ] สืบจากใบตรวจนับ → ผลต่าง → อนุมัติ → adjustment ได้
- [ ] รายงานจำนวน มูลค่า สาเหตุ สาขา คลัง ผู้รับผิดชอบ

### 59.9 นโยบายที่ต้องยืนยัน

| หัวข้อ | สิ่งที่ต้องกำหนด |
|---|---|
| รอบ | ความถี่ต่อคลัง/กลุ่ม |
| movement | หยุดหรือเปิดแบบควบคุม |
| นับซ้ำ | เกณฑ์จำนวน มูลค่า ประเภทสินค้า |
| อนุมัติ | ผู้มีสิทธิ์ วงเงิน เกณฑ์ส่งต่อ |
| ต้นทุน | วิธีตีราคา หลักฐานต้นทุนปรับเพิ่ม |
| งวด/ปิดรอบ | ผู้เปิดงวด ระยะจัดการผลต่าง เงื่อนไขปิด |

### 59.10 Integration clarifications — ข้อเสนอออกแบบเพิ่มเติม

1. ใช้ขอบเขต Company/Branch/Warehouse/Bin/Item/Condition/Lot/Serial/Ownership และหน่วยฐานเดียวกัน การสร้างรอบและการขยายขอบเขตต้องตรวจ overlap ภายใต้ concurrency ไม่เพียงตรวจหน้า UI นับซ้ำเป็น attempt ของรอบเดิม ไม่เปิดรอบทับซ้อนอิสระ
2. Freeze เป็น business lock ที่ทุกช่องทางต้องตรวจ รวม API, import, POS, GR, transfer, jobs และ stock adjustments ไม่ถือ transaction ฐานข้อมูลยาวตลอดเวลานับ อนุญาต posting ของรอบและการแก้ต้นทางที่จำเป็นผ่านสิทธิ์เฉพาะพร้อม audit และ revalidation เท่านั้น
3. เก็บเวลาเกิด movement จริง เวลาบันทึก และลำดับ commit/cutoff เพื่อพิสูจน์ว่ารายการใดอยู่ในยอดเทียบ การ backdate หลัง snapshot ต้องทำ reconciliation revision ใหม่ หากกระทบผลอนุมัติต้องส่งใหม่ ห้ามพึ่ง timestamp เพียงค่าเดียวโดยไม่จัดการข้อมูลมาช้า
4. การนับเทียบ OnHand ตาม ownership/condition ไม่ใช่ Available ซึ่งหัก Reserved แล้ว ของจองที่ยังอยู่จริงต้องนับ ของกักกันแยก condition แต่ไม่หายจากยอดกายภาพของกิจการ ของฝากและ transit ใช้ ledger ของตนตามหัวข้อ 57–58 ไม่เพิ่มเป็นของพร้อมใช้เพราะพบระหว่างนับ
5. การเคลื่อนไหวหลังนับที่ไม่กระทบ cutoff ไม่ทำให้ผลต่างจำนวนเดิมเปลี่ยนโดยอัตโนมัติ ตัวอย่างระบบตอนนับ 20 จริง 18 ต่าง -2 ต่อมาจ่ายถูกต้อง 3 ปัจจุบัน 17 ต้องปรับ -2 เป็น 15 ไม่ทับเป็น 18 ส่วนต้นทุน ณ posting ต้องตรวจใหม่ตาม 59.7
6. ก่อนปรับลดตรวจยอดปัจจุบันและ usable bucket หากทำให้ stock ติดลบให้พักตรวจ/reconcile ห้ามบังคับผ่าน หากกระทบการจองให้ปลด/ย้าย allocation ที่อนุมัติและลง shortage demand ในธุรกรรมที่รักษา Available ≥ 0 พร้อมแจ้งผลกระทบ ไม่ปล่อยยอดจองเกินของพร้อมใช้และไม่แย่งสิทธิ์งานอื่นเงียบ ๆ
7. ผิด bin/condition/Serial ใช้ reclassification/transfer หรือ correction ที่รักษาที่มา ไม่สร้าง gain และ loss อิสระเพื่อซ่อนข้อผิดพลาด Serial ที่เคยจ่ายไปแล้วต้องพิสูจน์เหตุการณ์ก่อนสร้างกลับมา ของชำรุดยังมีจริงให้แยก quantity change จาก write-down ตามหัวข้อ 53
8. ผูกอนุมัติกับ count attempt, reconciliation revision, cause, cost basis/layers, quantity/value และ policy version เก็บประวัติเดิม ห้ามแบ่งใบต่อรอบเพื่อหลบฐาน gross absolute variance ต้องกำหนด approval aggregation scope ก่อนพัฒนา
9. Posting ต้องรวม adjusted quantity/value, movement, audit และ idempotency outcome แบบ atomic ตามขอบเขตฐานข้อมูลเดียวกัน พร้อมตรวจ period lock และข้อมูลรุ่นปัจจุบัน ณ commit การกลับรายการต้องตรวจธุรกรรมภายหลัง ไม่ย้อนจนจำนวน/มูลค่าติดลบหรือทับเอกสารเดิม
10. เก็บยอด/มูลค่าก่อน–หลัง, countedAt, cutoff, revision, cost source/layers, reason, actor/approver และเอกสารแก้ต้นทาง รายงาน zero variance ได้โดยไม่มี adjustment การปิดรอบและปลด freeze ต้องมีเงื่อนไขชัดและตรวจพร้อมกับ posting เพื่อไม่ปิดก่อนทำครบ

### 59.11 ลำดับออกแบบและแผนทดสอบเพิ่มเติม

กำหนดนโยบาย → ออกแบบ scope/freeze และ cutoff → count attempts/reconciliation → valuation/approval → atomic posting/period check → closure/reversal → UI/report และตรวจรับ

ใช้ Tailwind น้ำเงิน–ขาวโทนสว่าง แสดงยังไม่นับกับศูนย์ต่างกัน ซ่อนยอดระบบในการนับแรกตามสิทธิ์ แสดงผลต่างจำนวน/มูลค่า ฐานอนุมัติแบบค่าสัมบูรณ์ หลักฐาน และรายการจองกระทบ

ทดสอบเพิ่มเติม: รอบทับซ้อนพร้อมกัน, bypass freeze ผ่าน import/GR/POS, การลงย้อนหลังหลังอนุมัติ, movement หลังนับในตัวอย่าง 20→18→จ่าย3→ปรับเป็น15, ต้นทุนเปลี่ยนก่อนโพสต์, ปรับลดแข่งกับเบิก/จอง, งวดปิดระหว่างอนุมัติกับโพสต์, rollback กลาง posting, count null เทียบ zero, source correction ไม่ตามด้วย adjustment ซ้ำ และ cross-company access รายการเหล่านี้เป็นแผนทดสอบ ไม่ใช่ผลผ่าน

```text
Use GarageX Master Prompt v2.17. Mode: DISCOVERY_ONLY.
Design section 59 stock counting and adjustments integrated with sections 49,
51, 53 and 56–58. Preserve unconfirmed policy decisions.
Define non-overlapping count scopes, freeze enforcement, physical movement
cutoffs, recount provenance, variance valuation and gross approval thresholds.
Post approved deltas rather than overwrite balances; reconcile reservations,
late entries, changed costs and locked periods before atomic posting.
Return schema/API/UI proposals, policy decisions and mapped acceptance tests.
Do not modify application code in this design round.
```

## Prompt สำหรับนำไปใช้

```text
Read prompts/business-models/00-shared-core.md and prompts/business-models/13-accounting.md.
Use the preserved GarageX Master Prompt v2.17 requirements.
Mode: [DISCOVERY_ONLY / IMPLEMENT; select one]
Business Model: Accounting
Owning module: Accounting
Feature: [one specific business outcome]
In scope: [authorized feature only]
Out of scope: [explicit exclusions]
Confirmed requirement sources: [documents/code/approved decisions]
Open decisions: [unresolved business policies; never invent approval]
Acceptance criteria: [Given / When / Then]
Inspect existing code and applicable dependencies. Complete section 40.
For configurable accounting, tax, discount, credit or approval policies, read BACKOFFICE-POLICY-CONFIGURATION.md. Implement authorized back-office configuration through owner contracts; preserve approvals, effective revisions and confirmed transaction snapshots.
For production configuration, release or recovery work, read PRODUCTION-OPERATIONS-RULES.md. Record actual owners/configuration/evidence; never invent readiness or deployment authorization.
For master-data administration, read ADMIN-MASTER-DATA-RULES.md and resolve POLICY-15 per owner, required fields, permissions and reference-safe lifecycle.
For model imports, read EXCEL-IMPORT-RULES.md and resolve POLICY-14: exact template columns, duplicate handling, commit unit, revalidation and result evidence.
For membership/earn/redeem/tier/expiry/return/cross-branch points features, read LOYALTY-RULES.md and resolve POLICY-13 without inventing rates or approval.
Read applicable service-flow supplements and record affected decisions in BUSINESS-POLICY-DECISIONS.md; never invent approval.
For branch lifecycle/membership moves/outstanding closure work, read COMPANY-BRANCH-LIFECYCLE-RULES.md and revalidate owner guards and source scope.
For HR/payroll integration, read the relevant parts of HR-BUSINESS-RULES.md; preserve Proposed status and select one authorized feature.
For user-facing errors or notifications, read NOTIFICATION-I18N-DESIGN.md and use matching Thai/English messages for this business model.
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