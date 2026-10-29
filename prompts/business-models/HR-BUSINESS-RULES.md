# GarageX — HR Business Rules — Proposal v1.0

วันที่จัดทำเอกสารเสริม: 2026-10-09
Source: ข้อความ HR ที่ผู้ใช้แนบในแชต; ส่วนต้นฉบับด้านล่างคงข้อความเดิม
Status: Proposed — ยังต้องยืนยันก่อนพัฒนาและใช้งานจริง
ขอบเขตเอกสารเสริมรวม Payroll ตามข้อเสนอที่แนบ ไม่เปลี่ยน Master v2.17 และไม่อนุญาตพัฒนาทุก Feature โดยอัตโนมัติ

## ข้อเสนอจากผู้ใช้ — ข้อความต้นฉบับ

GarageX — กฎระบบ HR
- วันที่จัดทำ: 9 ตุลาคม 2026
- สถานะ: ข้อเสนอ Business Rules สำหรับยืนยันก่อนพัฒนาและใช้งานจริง
- ขอบเขต: ข้อมูลพนักงาน การจ้างงาน กะ ลงเวลา ลา OT ค่าตอบแทน Payroll และการพ้นสภาพ
- เอกสารนี้สรุปกฎออกแบบระบบจากบทสนทนา ยังไม่กำหนดอัตราหรือสิทธิตามกฎหมาย ก่อนใช้ Payroll ต้องตรวจสอบข้อกำหนดแรงงาน ภาษี และประกันสังคมที่ใช้จริง
1. หลักการร่วม
- แยกข้อมูลบุคคล รอบการจ้าง และบัญชีผู้ใช้งานออกจากกัน
- ทุกธุรกรรมต้องระบุบริษัทและขอบเขตสาขาที่เกี่ยวข้อง
- เก็บประวัติการเปลี่ยนแปลงพร้อมผู้ดำเนินการ เหตุผล และวันที่มีผล
- กฎและสูตรต้องมีเวอร์ชัน การเปลี่ยนกฎไม่แก้ผลของงวดที่ปิดแล้วโดยอัตโนมัติ
- ป้องกันการสร้างสิทธิ์ การนำเข้า และการจ่ายเงินซ้ำจากรายการต้นทางเดียวกัน
- ข้อมูลที่จ่ายเงินหรือปิดงวดแล้วให้แก้ผ่านรายการปรับปรุงที่อ้างอิงต้นทาง
2. ข้อมูลพนักงานและการจ้าง
- ใช้ EmployeeId ถาวร และรหัสพนักงานไม่ซ้ำภายในบริษัท
- ข้อมูลหลัก: ชื่อ ข้อมูลติดต่อ วันเริ่มงาน ประเภทการจ้าง บริษัท สาขา แผนก ตำแหน่ง และหัวหน้างาน
- รองรับรายเดือน รายวัน และรายชั่วโมงตามนโยบายกิจการ
- ตรวจสอบบุคคลซ้ำก่อนสร้างข้อมูลใหม่ และจำกัดสิทธิ์เข้าถึงข้อมูลระบุตัวตน
- การเปลี่ยนเงินเดือน ตำแหน่ง สาขา หรือหัวหน้างานต้องเก็บประวัติพร้อมวันที่มีผล
- กลับเข้าทำงานใหม่ให้สร้างรอบการจ้างใหม่ภายใต้บุคคลเดิม
- การย้ายข้ามบริษัทต้องผ่านกระบวนการที่กำหนด ไม่เปลี่ยน CompanyId จนประวัติเดิมผิดบริษัท
สถานะ	กฎหลัก
รอเริ่มงาน	เตรียมข้อมูล ยังไม่ถือว่าเริ่มปฏิบัติงาน
ทดลองงาน	ลงเวลาและรับค่าตอบแทนตามเงื่อนไขการจ้าง
ปฏิบัติงาน	ใช้งานตามหน้าที่และสิทธิ์
พักงาน	ระบุช่วงเวลาและเงื่อนไขค่าตอบแทนเป็นรายกรณี
พ้นสภาพ	หยุดจัดกะใหม่และระงับสิทธิ์ตามวันที่มีผล เก็บประวัติเดิม


3. สาขาและการอนุมัติ
- กำหนดบริษัทผู้จ้างและสาขาหลักของพนักงานให้ชัดเจน
- การช่วยงานต่างสาขาต้องระบุช่วงเวลาและผู้รับภาระต้นทุน
- ผู้อนุมัติขึ้นกับประเภทคำขอ สาขา แผนก และวงเงินหรือจำนวนชั่วโมง
- ห้ามอนุมัติคำขอของตนเอง ให้ส่งผู้อนุมัติระดับถัดไป
- ผู้อนุมัติแทนต้องมีช่วงวันที่เริ่มต้นและสิ้นสุด
4. เวลาทำงานและกะ
- ตั้งค่ากะ เวลาพัก วันหยุด และเวลาทำงานจากหลังบ้านได้
- พนักงานหนึ่งคนต้องไม่มีกะทับซ้อนกัน
- รองรับกะข้ามวัน และผูกเวลาเข้า–ออกกับกะเดียวกัน
- เปลี่ยนกะที่ประกาศแล้วต้องบันทึกเหตุผล ผู้แก้ไข และแจ้งผู้เกี่ยวข้อง
- แยกเวลาตามกะ เวลาทำจริง และเวลาสำหรับคำนวณค่าตอบแทน
- การจัดช่างลงใบสั่งซ่อมต้องตรวจสอบกะ วันลา ทักษะ และงานเดิม
5. การลงเวลา
- รองรับช่องทางและอุปกรณ์ที่กิจการเปิดใช้
- เก็บข้อมูลลงเวลาดิบแยกจากข้อมูลที่แก้ไขหรืออนุมัติแล้ว
- ใช้รหัสอ้างอิงต้นทางป้องกันนำเข้าซ้ำ
- ลืมลงเวลาต้องยื่นคำขอแก้ไขพร้อมเหตุผลและผู้อนุมัติ
- เวลาไม่ครบให้เป็นรายการรอตรวจสอบ ไม่สรุปขาดงานทันที
- แก้เวลาหลังปิดงวดต้องผ่านรายการปรับปรุงและตรวจผลกระทบต่อเงินเดือน
6. การลา
- กำหนดประเภทลา สิทธิ์ หน่วยลา เอกสาร และผู้อนุมัติได้
- รองรับเต็มวัน ครึ่งวัน และรายชั่วโมงตามประเภทลา
- คำนวณเวลาลาจากกะ โดยคำนึงถึงเวลาพักและวันหยุด
- ห้ามคำขอลาที่มีผลทับซ้อนกัน
- แยกยอดสิทธิ์ทั้งหมด ยอดรออนุมัติ ยอดใช้แล้ว และยอดคงเหลือ
- ตรวจสิทธิ์อีกครั้งขณะอนุมัติ ป้องกันคำขอพร้อมกันใช้สิทธิ์เกิน
- ยกเลิกคำขอที่อนุมัติแล้วต้องคืนสิทธิ์เพียงครั้งเดียวและตรวจผล Payroll
- การยกยอดและหมดอายุสิทธิ์ต้องมีนโยบายและวันที่มีผล
7. การทำงานล่วงเวลา (OT)
- ระบุวันที่ ช่วงเวลา งานที่ทำ และผู้อนุมัติ
- แยกเวลาที่ขอ เวลาที่อนุมัติ และเวลาทำจริง
- ตรวจเวลาซ้ำกับกะปกติ เวลาพัก วันลา และ OT อื่น
- เวลาเกินกะที่ยังไม่อนุมัติต้องรอตรวจสอบ ไม่ตัดทิ้งอัตโนมัติ
- สูตร การปัดเศษ และประเภทวันต้องมีเวอร์ชันตามวันที่มีผล
- OT ที่จ่ายแล้วต้องไม่ถูกจ่ายซ้ำในงวดอื่น
8. เงินเดือนและค่าตอบแทน
รายการ	กฎหลัก
เงินเดือน/ค่าจ้าง	ใช้อัตราตามช่วงวันที่มีผล
OT	ใช้ข้อมูลเวลาที่ผ่านการตรวจสอบ
เบี้ยเลี้ยง/เบี้ยขยัน	กำหนดเงื่อนไขและข้อยกเว้นได้
ค่าคอมมิชชั่น/ค่าผลงานช่าง	อ้างอิงธุรกรรมต้นทางและตรวจสอบย้อนหลังได้
รายการหัก	มีประเภท เหตุผล หลักฐาน และฐานสิทธิที่ตรวจสอบแล้ว
เงินเบิกล่วงหน้า	มีการอนุมัติ ยอดค้าง และประวัติชำระ
รายการปรับปรุง	อ้างอิงรายการและงวดเดิมพร้อมเหตุผล


- ใช้ decimal สำหรับจำนวนเงินและกำหนดการปัดเศษชัดเจน
- เงินเดือนเปลี่ยนกลางงวดต้องแยกคำนวณตามวันที่มีผล
- สูตรเฉลี่ยค่าจ้างกรณีเข้า–ออกกลางงวดต้องระบุชัด ไม่สมมติว่าหาร 30 ทุกกรณี
- แสดงที่มาของรายได้และรายการหักแต่ละรายการได้
- ข้อมูลและเวอร์ชันกฎเดียวกันต้องให้ผลคำนวณเหมือนกัน
9. ค่าผลงานช่างจากใบสั่งซ่อม
- ระบุช่างและสัดส่วนแบ่งผลงานต่อรายการงาน
- ระบุฐานคำนวณ เช่น ค่าแรงสุทธิ จำนวนงาน หรือคะแนนงาน
- กำหนดจุดเกิดสิทธิ์: ปิดงาน รับเงินครบ หรือครบทั้งสองเงื่อนไข
- หากต้องครบทั้งสองเงื่อนไข ให้สร้างสิทธิ์ครั้งเดียวไม่ว่าเหตุการณ์ใดเกิดก่อน
- สัดส่วนและยอดแบ่งจากกองเดียวกันต้องไม่เกินยอดที่กำหนด
- งานยกเลิก คืนเงิน หรืองานแก้ไข ให้ปรับปรุงโดยอ้างอิงต้นทาง
- เก็บสูตรและสัดส่วนที่ใช้จริง การแก้กฎภายหลังไม่เปลี่ยนยอดที่จ่ายแล้ว
10. Payroll และการปิดงวด
ลำดับหลัก: ร่าง → คำนวณ → ตรวจสอบ → อนุมัติ → รอจ่าย → จ่ายแล้ว → ปิดงวด
- ก่อนอนุมัติต้องตรวจเวลาไม่ครบ อัตราค่าจ้างหาย และรายการซ้ำ
- แก้ข้อมูลกระทบยอดหลังอนุมัติต้องยกเลิกผลอนุมัติและตรวจใหม่ก่อนจ่าย
- รองรับจ่ายบางส่วนหรือโอนไม่สำเร็จเป็นรายพนักงาน
- ส่งคำสั่งจ่ายซ้ำต้องไม่เกิดการจ่ายซ้ำ
- งวดปิดแล้วห้ามแก้ยอดโดยตรง ให้ใช้รายการปรับปรุง
- แยกสถานะการคำนวณ การจ่ายเงิน และการส่งบัญชีออกจากกัน
11. การพ้นสภาพ
- ระบุวันทำงานสุดท้ายและวันที่พ้นสภาพให้ชัดเจน
- ตรวจงานซ่อมค้าง อุปกรณ์ที่ยืม เงินเบิก และรายการค้างจ่าย
- โอนงานและอำนาจอนุมัติให้ผู้รับช่วง
- คำนวณงวดสุดท้ายตามเงื่อนไขการจ้างและข้อกำหนดที่ใช้จริง
- ทรัพย์สินหรือหนี้ค้างให้ติดตามแยก ไม่หักค่าจ้างอัตโนมัติโดยไม่มีฐานสิทธิ
- ระงับบัญชีผู้ใช้ตามวันที่กำหนดโดยไม่ลบประวัติพนักงาน
12. สิทธิ์และการตรวจสอบย้อนหลัง
- พนักงานเห็นข้อมูล เวลา ลา และสลิปของตนเอง
- หัวหน้างานเห็นเฉพาะทีมและข้อมูลจำเป็นต่อการอนุมัติ
- แยกสิทธิ์ HR, Payroll และบัญชีตามหน้าที่
- ผู้ดูแลเทคนิคไม่รับสิทธิ์ดูเงินเดือนโดยอัตโนมัติ
- เก็บผู้ดำเนินการ เวลา เหตุผล และค่าก่อน–หลังของข้อมูลสำคัญ
- จำกัดและบันทึกการส่งออกเงินเดือน เลขบัญชี และเอกสารส่วนบุคคล
13. เงื่อนไขที่กำหนดจากหลังบ้าน
กลุ่ม	ค่าที่ตั้งได้
การทำงาน	กะ เวลาพัก วันหยุด เงื่อนไขมาสาย
การลา	ประเภท สิทธิ์ การยกยอด เอกสาร ผู้อนุมัติ
OT	ขั้นตอนขอ สูตร ช่วงเวลา การปัดเศษ
ค่าตอบแทน	รอบจ่าย รายได้ รายการหัก เบี้ยขยัน
ค่าผลงานช่าง	ฐานคำนวณ จุดเกิดสิทธิ์ สัดส่วนแบ่ง
การอนุมัติ	ลำดับ ผู้อนุมัติแทน ขอบเขตสาขา
การควบคุม	วันตัดรอบ ล็อกงวด สิทธิ์แก้ย้อนหลัง


ทุกการแก้กฎต้องมีผู้แก้ เหตุผล วันที่เริ่มใช้ และเวอร์ชัน โดยไม่เปลี่ยนงวดปิดแล้วอัตโนมัติ
14. เกณฑ์ตรวจรับสำคัญ
1. นำเข้าเวลารายการเดิมซ้ำแล้วไม่เพิ่มจำนวนรายการ
2. อนุมัติลาพร้อมกันแล้วใช้สิทธิ์รวมไม่เกินสิทธิ์ที่อนุญาต
3. กะข้ามวันจับคู่เวลาเข้า–ออกได้ถูกกะ
4. เปลี่ยนอัตราค่าจ้างกลางงวดแล้วคำนวณตามช่วงวันที่ถูกต้อง
5. ปิดงานก่อนรับเงินครบ หรือรับเงินครบก่อนปิดงาน ให้ค่าผลงานเพียงครั้งเดียว
6. คำนวณ Payroll ซ้ำด้วยข้อมูลและกฎเดิมแล้วได้ผลเดิม
7. ส่งคำสั่งจ่ายซ้ำแล้วไม่จ่ายเงินซ้ำ
8. แก้ข้อมูลกระทบยอดหลังอนุมัติแล้วระบบบังคับตรวจและอนุมัติใหม่
9. แก้กฎใหม่แล้วไม่เปลี่ยนยอดงวดที่ปิดแล้ว
10. พนักงานและผู้ดูแลเทคนิคที่ไม่มีสิทธิ์เข้าถึงเงินเดือนผู้อื่นไม่ได้
15. เรื่องที่กิจการต้องยืนยันก่อนใช้งาน
- ประเภทการจ้าง รอบจ่าย และสูตรเฉลี่ยค่าจ้าง
- กะ วันหยุด ประเภทลา และสิทธิ์ที่ใช้จริง
- สูตร OT และเงื่อนไขเบี้ยขยัน
- ฐานและจุดเกิดสิทธิ์ค่าผลงานช่าง
- ลำดับผู้อนุมัติและผู้มีสิทธิ์แก้ย้อนหลัง
- รายการหักและเงื่อนไขเงินเบิกล่วงหน้า
- การเชื่อมบัญชี ช่องทางจ่ายเงิน และนโยบายเก็บรักษาข้อมูล
- อัตราและข้อกำหนดแรงงาน ภาษี และประกันสังคมที่ตรวจสอบแล้วสำหรับวันเริ่มใช้งาน

## Integration design — ข้อเสนอเพิ่มเติม ไม่ใช่นโยบายอนุมัติ

### เจ้าของและเอกสารอ้างอิง

| Feature | เจ้าของ/Contract | อ่านเพิ่มเติม |
| --- | --- | --- |
| บุคคล รอบการจ้าง กะ เวลาดิบ เวลาอนุมัติ ลา OT และ Payroll | HR; แยก payroll calculation/payment/accounting dimensions | [HR](07-hr-workforce.md) |
| กำหนดบริษัท สาขาหลัก และช่วยงานต่างสาขา | Company membership/scope กับ HR employment assignment; คนละเรื่องกับ permission grants | [Company / Branch](03-company-branch.md) |
| บัญชีผู้ใช้และพ้นสภาพ | Auth owns sessions/grants; HR ส่ง offboarding effective event | [Authentication](02-authentication.md) |
| จัดช่าง ชั่วโมงจริง และค่าผลงานจากรายการซ่อม | WorkOrders owns job/item state; HR owns entitlement/payroll component | [WorkOrders](08-quotation-work-order.md) — 47/51 |
| รับเงินครบ/คืนเงิน/ยกเลิกมีผลต่อค่าผลงาน | Billing owns verified payment allocations/settlement; HR consumes source events | [Billing](11-billing-payment.md) — 49/53 |
| ต้นทุนแรงงานและปันส่วน | HR supplies effective-dated rate inputs; WorkOrders owns job cost; Accounting owns financial policy | [Accounting](13-accounting.md) — 49/51 |
| ส่งบัญชี Payroll และปิดงวด | HR owns payroll source; Accounting owns journal/period/mapping/reversal | [Accounting](13-accounting.md) — 49/54 |
| นำเข้าเวลาจากอุปกรณ์ | Import upload/preview/confirm; HR validates raw source identity/shift interpretation | [Excel Import](16-excel-import.md) — 39 |
| แจ้งเปลี่ยนกะ/รออนุมัติ/จ่ายไม่ชัดเจน | Notifications owns delivery; HR owns verified facts และ recipient policy | [Notification](19-notification.md), [ข้อความสองภาษา](NOTIFICATION-I18N-DESIGN.md) |
| เมนู HR/Payroll และรายงานบุคคล | Auth controls effective permission; Navigation visibility และ Reporting scoped reads | [Menu](MENU-ACCESS-DESIGN.md), [Reporting](20-dashboard-reporting.md) |

### กฎ integration ที่เสนอ

| Rule ID | ข้อกำหนดออกแบบเพิ่มเติม |
| --- | --- |
| HR-DESIGN-001 | EmployeeId/EmployeeCode อยู่กับบริษัทตาม ownership ที่เลือก การกลับมาทำงานเพิ่ม EmploymentPeriod ไม่เขียนทับช่วงเดิม; cross-company transfer ต้องคงบริษัทเดิมของธุรกรรม ไม่รวมบุคคลข้ามบริษัทจากข้อมูลส่วนตัวโดยไร้สิทธิ์ |
| HR-DESIGN-002 | Rates/policies มี effective dates และ revision ตรวจช่วงซ้อนและ split กลางงวดอย่าง deterministic; ฐานวันที่ จำนวนวัน ชั่วโมง rounding และกรณี rate หายเป็น Decision ไม่ใช้ศูนย์แทน |
| HR-DESIGN-003 | เก็บ clock events ดิบ UTC/source/device identity แยก approved interpretation; shift ข้ามวันมี shift/business-date reference และใช้ Bangkok boundaries ที่ตกลง |
| HR-DESIGN-004 | การตรวจ overlap ของกะ ลา OT และ same-technician work intervals ทำภายใต้ concurrency และ scope; กฎแบ่ง normal/break/paid time ต้องไม่คิดเวลาเดียวซ้ำเป็น OT |
| HR-DESIGN-005 | leave ledger แยก granted/pending/used/expired/reversed ตามนโยบาย; approval/cancel ใช้ atomic balance/source controls ไม่สร้างหรือคืนสิทธิ์ซ้ำ |
| HR-DESIGN-006 | แยกค่าผลงานช่างที่จ่ายจริงจาก planned labor cost/management allocation ของหัวข้อ 51 ไม่คิด component ซ้ำกับต้นทุนที่รวมใน hourly rate แล้ว |
| HR-DESIGN-007 | ถ้าค่าผลงานต้องทั้งปิดงานและรับเงินครบ ให้ serialize/recheck source state แล้วสร้าง entitlement ด้วย unique Company + source work line + component + eligible event/version ที่กำหนด; ไม่ผูก unique แค่ JobOrderId จนบล็อกงานหลายรายการ |
| HR-DESIGN-008 | การคืน/ยกเลิก/งานแก้หลังเกิด entitlement ใช้ linked adjustment ตาม policy ไม่ลบยอดจ่ายหรือคำนวณใหม่ทับ closed payroll; entitlement event replay ไม่จ่ายซ้ำ |
| HR-DESIGN-009 | payroll input snapshot + rule version + calculation revision ให้ผลเดิมเมื่อคำนวณซ้ำ; เปลี่ยนข้อมูลก่อนจ่าย invalidates applicability ของ approval เดิมโดยคง audit และให้ตรวจ/อนุมัติใหม่ |
| HR-DESIGN-010 | payment attempts มี durable identity, provider idempotency/evidence และ Pending/Unknown/Failed/Succeeded แยก payroll state; timeout ไม่ยืนยันว่าจ่ายล้มเหลว ต้อง reconcile attempt เดิมก่อนสั่งใหม่; ไม่ rollback เงินภายนอกด้วย DB rollback |
| HR-DESIGN-011 | payroll component/OT entitlement/source uniqueness ป้องกันข้ามงวด; partial payment และการโพสต์บัญชีติดตามรายคน/รายการ ไม่ตีความว่า payroll ทั้งงวดสำเร็จจากการจ่ายคนเดียว |
| HR-DESIGN-012 | แก้หลังปิดงวดใช้ adjustment/reversal ที่อ้าง original source พร้อมงวดที่อนุญาต HR payroll lock ไม่แทน Accounting period lock; คุม posting/close แข่งกันและห้าม posting ซ้ำ |
| HR-DESIGN-013 | termination action มี effective timestamp/offboarding workflow ที่ idempotent ส่ง Auth revoke/งานโอน/approval delegation ตาม scope ไม่ลบ employee/user history; recheck พ้นสภาพก่อนจัดกะหรือใช้สิทธิ์ ไม่รอ worker อย่างเดียว |
| HR-DESIGN-014 | self-service จำกัด own employee/employment mapping; supervisor team scope มีช่วงมีผล; export salary/bank/identity ต้อง permission เฉพาะ audit และลิงก์ส่วนตัวมีอายุที่ออกแบบ ไม่ให้ technical admin อ่านอัตโนมัติ |
| HR-DESIGN-015 | ทุก mutation ที่ต้อง atomic รวม business source, balances/entitlement, audit, idempotency และ outbox ใน transaction เจ้าของ use case; external payment/delivery ไม่อยู่ใน distributed transaction ที่สมมติเอง |
| HR-DESIGN-016 | ห้าม self-approval และ delegation หมดอายุ/นอก scope; ถ้าไม่มีผู้อนุมัติที่เหมาะสมให้รอ/Blocked ไม่ auto-approve จาก owner role |

Unique key ที่เสนอข้างต้นต้องแยก real business source identity จาก calculation revision: การคำนวณซ้ำหรือ policy version ใหม่ไม่สร้างสิทธิ์ใหม่ของต้นทางเดิม ส่วน adjustment ที่อนุมัติเป็นรายการใหม่มี lineage ของตน

### Traceability ของเกณฑ์ผู้ใช้ — แผน ยังไม่ทดสอบ

| AC | ข้อผู้ใช้ | Scenario | Rules/source |
| --- | --- | --- | --- |
| HR-AC01 | 14.1 | import เวลาต้นทางเดิมซ้ำ ไม่เพิ่ม raw event | ข้อ 5, HR-DESIGN-003/015 |
| HR-AC02 | 14.2 | approve leave พร้อมกันไม่เกิน balance | ข้อ 6, HR-DESIGN-004/005 |
| HR-AC03 | 14.3 | shift ข้ามวันจับ clock-in/out ถูก shift | ข้อ 4–5, HR-DESIGN-003 |
| HR-AC04 | 14.4 | rate เปลี่ยนกลางงวดใช้ช่วงวันที่ตรง | ข้อ 8, HR-DESIGN-002 |
| HR-AC05 | 14.5 | close-first/pay-first/duplicate events ได้ technician entitlement ครั้งเดียว | ข้อ 9, HR-DESIGN-007/008 |
| HR-AC06 | 14.6 | input snapshot/policy เดิมคำนวณซ้ำผลเดิม | ข้อ 8/10, HR-DESIGN-009 |
| HR-AC07 | 14.7 | payment resubmit ไม่จ่ายซ้ำ | ข้อ 10, HR-DESIGN-010/011 |
| HR-AC08 | 14.8 | input เปลี่ยนหลัง approval บังคับ reapprove ก่อนจ่าย | ข้อ 10, HR-DESIGN-009 |
| HR-AC09 | 14.9 | policy ใหม่ไม่เปลี่ยน closed period | ข้อ 1/10/13, HR-DESIGN-002/012 |
| HR-AC10 | 14.10 | own employee/technical admin ไม่มี grant ดู salary ผู้อื่น | ข้อ 12, HR-DESIGN-014 |

### แผนทดสอบเพิ่มเติมที่เสนอ

| AC | Scenario |
| --- | --- |
| HR-AC11 | rehire/new employment period และ cross-company transfer ไม่ย้ายประวัติเดิมผิดบริษัท |
| HR-AC12 | concurrent overlapping shifts/leave/OT/work logs และ delegation expiry/self-approval ถูกป้องกัน |
| HR-AC13 | cancel approved leave สองครั้งคืน balance ครั้งเดียว; adjustment after payroll มี lineage |
| HR-AC14 | จ่ายบางส่วน/บางคน fail/ผล Unknown แสดงต่างกัน; reconcile ไม่เริ่ม payout ใหม่ |
| HR-AC15 | refund/cancel งานหลังค่าผลงานจ่ายแล้วสร้าง adjustment ไม่ลบ paid history หรือหักค่าจ้างอัตโนมัติ |
| HR-AC16 | offboarding หมดเวลาจ้างระหว่างจัดกะ/approval/session refresh และ duplicate event ไม่คืนสิทธิ์ |
| HR-AC17 | fault ก่อน commit rollback payroll/entitlement/audit/outbox; provider success/local fail เข้า recovery |
| HR-AC18 | period close แข่ง posting, OT นำไปจ่ายสองงวด และ posting retry ไม่เกิดเงิน/journal ซ้ำ |
| HR-AC19 | export/payslip/notification/link ข้าม employee/company/team scope ถูกปฏิเสธ ไม่เผยยอดเงิน |
| HR-AC20 | cost allocation กับ technician commission ไม่รวม component เดียวซ้ำ และ snapshots กระทบยอดได้ |

ตัวอย่าง numeric fixtures ต้องเติมหลังยืนยัน rate/base/rounding/formula ไม่ใส่อัตรากฎหมายหรือค่าจ้างที่เดาในแผนนี้
Database/concurrency tests ใช้ pinned MariaDB/independent connections ตาม Shared Core; provider ใช้ sandbox/fault injection ที่ scope อนุญาต ไม่ส่งเงินจริง

### Notification HR ภาษาไทย/อังกฤษ — Template proposals เพิ่มเติม

ใช้ NOTIFICATION-I18N-DESIGN.md ร่วมกัน ไม่ส่ง salary/net pay/bank data ใน preview

| Template | Thai | English |
| --- | --- | --- |
| hr.shift_changed | กะงาน {shiftDate} เปลี่ยนแล้ว — ตรวจสอบเวลาใหม่ก่อนเริ่มงาน | Your shift on {shiftDate} changed — Review the new times before starting work. |
| hr.attendance_review | ข้อมูลลงเวลายังไม่ครบ — กรุณาตรวจสอบหรือยื่นคำขอแก้ไข ยังไม่สรุปว่าขาดงาน | Attendance details are incomplete — Review them or request a correction. No absence has been confirmed. |
| hr.leave_approval_required | คำขอลา {requestNo} รออนุมัติ — ผู้มีสิทธิ์ควรตรวจช่วงเวลาและยอดสิทธิ์ | Leave request {requestNo} needs approval — An authorized reviewer should check its dates and available entitlement. |
| hr.payroll_reapproval_required | ข้อมูลคำนวณเปลี่ยนหลังอนุมัติ — ต้องตรวจและอนุมัติใหม่ก่อนจ่าย | Payroll inputs changed after approval — Review and approve the calculation again before payment. |
| hr.payout_unknown | ยังยืนยันผลจ่ายค่าตอบแทนไม่ได้ — ตรวจรายการเดิมก่อนส่งคำสั่งจ่ายใหม่ | Payroll payment outcome unknown — Check the original payment before submitting another payout. |
| hr.payslip_available | สลิปงวด {periodLabel} พร้อมดูแล้ว — เปิดจากหน้าข้อมูลของคุณ | Your payslip for {periodLabel} is available — Open it from your personal page. |

แสดง payslip available เฉพาะเมื่อมี payslip ที่อนุญาตให้เผยตามสถานะจริง ไม่แปลว่าจ่ายแล้วจากคำว่า available
link/detail ต้องตรวจ permission/team/company ใหม่แม้ notification เคยส่งแล้ว

### จุดตัดสินใจสำคัญที่ยังเปิด

คงรายการข้อ 15 จากผู้ใช้ครบ โดยเพิ่มคำถามออกแบบ:
- ขอบเขต Person/Employee/EmploymentPeriod และการค้นบุคคลซ้ำข้ามกิจการที่ได้รับอนุญาต
- day/hour proration, shift/break/day boundaries, payroll cutoff และ input rate version gaps
- leave pending reservation, entitlement accrual/carry/expiry, grant reversal และ OT corrections
- commission net basis/tax/discount/refund effect และเกณฑ์ paid-in-full จาก Billing ที่ยืนยัน
- payroll batch approval vs employee payment states; ยอดสุทธิติดลบ/partial payout/payment failure/recovery
- rate/cost/commission classification เพื่อไม่รวมต้นทุนซ้ำ; account mapping/posting source/effective periods
- offboarding dates/session revoke/duty handover และพนักงานกลับเข้าทำงาน
- privacy/export/retention, team-scope access และ recipients ของข้อความ HR
- ข้อกำหนดแรงงาน/ภาษี/ประกันสังคมต้องยืนยันจากแหล่งที่ใช้จริงก่อน implementation ทางกฎหมาย ไม่มีผลการตรวจแหล่งดังกล่าวในรอบเอกสารนี้

### Prompt สำหรับออกแบบ HR Feature

Mode: DISCOVERY_ONLY
Feature: [one specific HR / payroll / technician entitlement outcome].
Read 00-shared-core.md, 07-hr-workforce.md and HR-BUSINESS-RULES.md.
Preserve the supplied proposal verbatim and do not activate its policies implicitly.
Payroll is included in the proposal roadmap, not automatically authorized for implementation.
Inspect only relevant Auth/Company/WorkOrders/Billing/Accounting/Import contracts.
Complete section 40; resolve affected effective-dated policy, payment and legal decisions.
Separate person/employment/user, raw/approved time, calculation/payment/accounting states.
Define atomic leave/entitlement/payroll source controls and external payout recovery.
Map the user's ten acceptance cases to HR-AC01–10 and select applicable additional tests.
Provide clear Thai/English messages without salary or cross-company data leakage.
Return decisions, schema/API/UI and tests; do not change application code or make real payments.