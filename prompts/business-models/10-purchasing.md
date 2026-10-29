# GarageX — Purchasing

Source: GarageX Master Prompt v2.17.

อ่าน [Shared Core](00-shared-core.md) ร่วมกับไฟล์นี้เสมอ

Owning module: Purchasing

ทำเฉพาะ Feature ที่ระบุ ข้อกำหนดข้ามโมเดลใช้ Contract ของ Module เจ้าของ ห้ามเริ่มโมเดลถัดไปอัตโนมัติ

## อ้างอิงข้ามโมเดลตาม Feature

อ่านเฉพาะหัวข้อที่เกี่ยวข้องกับ Feature จากไฟล์ที่ลิงก์ด้านล่างร่วมกับ Shared Core ไม่ต้องอ่านหรือพัฒนาทุกโมเดลตามลิงก์ต่อเนื่อง กฎที่เป็นข้อเสนอยังคงต้องยืนยันตามสถานะเดิม

| ใช้เมื่อ | อ่านเพิ่มเติม | ขอบเขตและเจ้าของข้อมูล |
| --- | --- | --- |
| เจ้าหนี้ งวดบัญชี และลงบัญชีจากการรับสินค้า | [Accounting](13-accounting.md) — หัวข้อ 49 | ใช้ contract ของ Accounting ไม่สร้าง journal หรือยอดเจ้าหนี้ซ้ำ |
| ตีราคาสินค้ารับเข้าและจัดสรรต้นทุน | [Accounting](13-accounting.md) — หัวข้อ 51 | Inventory เป็นเจ้าของ quantity/value movements และ cost snapshots |
| คืนผู้ขาย เคลม หรือจัดการของเสีย | [Billing / Payment](11-billing-payment.md) — หัวข้อ 53 | แยก physical return, supplier credit, refund และ write-off |
| เหตุการณ์ภาษีและกฎที่มีวันที่มีผล | [Tax](12-tax.md) — หัวข้อ 54 | ใช้นโยบายที่ยืนยันและหลักฐานของ Tax; ไม่เปิดใช้อัตราตัวอย่าง |
| ของรับเข้าต้องจัดสรรให้ความต้องการที่รออยู่ | [Inventory](09-inventory.md) — หัวข้อ 56 | ใช้คิวจองและ allocation เดียวกับช่องทางอื่น ไม่ถือว่ารับสินค้าเท่ากับจองสำเร็จ |

ใน Feature specification ให้ระบุหัวข้อที่เลือกใช้ Module เจ้าของ Contract และเจ้าของ Transaction; ถ้า dependency ยังไม่มี ให้รายงาน Blocked หรือจำกัดขอบเขตตามคำขอ ไม่ใช้ mock success แทนพฤติกรรมจริง

## ข้อกำหนดเพิ่มเติม — Notification ไทย/อังกฤษ

เมื่อ Feature ต้องแสดงปัญหา ผลลัพธ์ หรือแจ้งผู้เกี่ยวข้อง ให้อ่าน [Notification ไทย/อังกฤษตาม Business Model](NOTIFICATION-I18N-DESIGN.md) เลือก template/event ของโมเดลนี้และภาษา UI ผู้ใช้ บอกเกิดอะไร ผลกระทบ และทำอะไรต่อจากข้อมูลที่ตรวจแล้ว

ใช้ stable error/event codes และ matching Thai/English templates ตรวจ scope/permission ของ recipient และ action ไม่ถือว่าอ่านข้อความแล้วเท่ากับทำรายการสำเร็จ ข้อกำหนดภาษาเป็นคำขอผู้ใช้ ส่วน channel/recipients/schema เป็นแบบเสนอ ไม่อนุญาตพัฒนาทุกโมเดลหรือส่งช่องทางภายนอกอัตโนมัติ

## แบบออกแบบเพิ่มเติม — Company / Branch lifecycle

อ่าน [เปิด–ปิดสาขา ย้ายสมาชิก และเอกสารค้าง — Design v1.0](COMPANY-BRANCH-LIFECYCLE-RULES.md) ตาม Feature ขอบเขตมาจากคำขอผู้ใช้ ส่วน states/closure gates/API/policies เป็นแบบเสนอ

จัด PO/GR/returns/claims ค้างตาม closure plan และ current operation guard; ไม่ยกเลิกค้างรับหรือย้ายเจ้าหนี้เองจากสถานะสาขา

## แบบออกแบบเพิ่มเติม — Service flow ที่เหลือ

อ่านเฉพาะ Feature ที่เกี่ยวข้องตามเอกสารเสริมต่อไปนี้ สูตร/เงื่อนไข/ผู้อนุมัติยังไม่ถือว่า Confirmed:

- [SUPPLIER-RULES.md](SUPPLIER-RULES.md)
- [ITEM-UOM-RULES.md](ITEM-UOM-RULES.md)

ใช้ [แบบบันทึกนโยบาย](BUSINESS-POLICY-DECISIONS.md) ระบุ selected rule/effective version/actual approval evidence ก่อน implementation ที่ได้รับผล ไม่ทำทุกโมเดลจากการอ่านลิงก์

## แบบออกแบบเพิ่มเติม — Excel Import

อ่าน [Excel Import — Design v1.0](EXCEL-IMPORT-RULES.md) เมื่อ Feature นำเข้าข้อมูล ใช้ template/schema/duplicate policy/mode ที่ owner รองรับ แม่แบบและค่า limits เป็นแบบเสนอ ยังไม่ใช่ไฟล์ .xlsx หรือการอนุมัติ financial migration

supplier master template ไม่แก้ bank/PO/GR states โดยทั่วไป; document imports ที่เพิ่มภายหลังต้อง header+lines atomic และ current source guards

## แบบออกแบบเพิ่มเติม — Admin Master Data

อ่าน [Admin Master Data — Design v1.0](ADMIN-MASTER-DATA-RULES.md) ตาม Feature รายการ/fields/lifecycle เป็นแบบเสนอ ใช้ owner contracts และ required permissions ไม่สร้าง CRUD ข้ามตาราง

supplier/terms master ใช้ owner scope/effective snapshots และ restricted bank review ไม่เปิด bank fields เป็น ordinary Admin edit

## ข้อกำหนดจากต้นฉบับ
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

## Prompt สำหรับนำไปใช้

```text
Read prompts/business-models/00-shared-core.md and prompts/business-models/10-purchasing.md.
Use the preserved GarageX Master Prompt v2.17 requirements.
Mode: [DISCOVERY_ONLY / IMPLEMENT; select one]
Business Model: Purchasing
Owning module: Purchasing
Feature: [one specific business outcome]
In scope: [authorized feature only]
Out of scope: [explicit exclusions]
Confirmed requirement sources: [documents/code/approved decisions]
Open decisions: [unresolved business policies; never invent approval]
Acceptance criteria: [Given / When / Then]
Inspect existing code and applicable dependencies. Complete section 40.
For master-data administration, read ADMIN-MASTER-DATA-RULES.md and resolve POLICY-15 per owner, required fields, permissions and reference-safe lifecycle.
For model imports, read EXCEL-IMPORT-RULES.md and resolve POLICY-14: exact template columns, duplicate handling, commit unit, revalidation and result evidence.
Read applicable service-flow supplements and record affected decisions in BUSINESS-POLICY-DECISIONS.md; never invent approval.
For branch lifecycle/membership moves/outstanding closure work, read COMPANY-BRANCH-LIFECYCLE-RULES.md and revalidate owner guards and source scope.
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