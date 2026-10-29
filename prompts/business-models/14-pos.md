# GarageX — POS

Source: GarageX Master Prompt v2.17.

อ่าน [Shared Core](00-shared-core.md) ร่วมกับไฟล์นี้เสมอ

Owning module: POS

ทำเฉพาะ Feature ที่ระบุ ข้อกำหนดข้ามโมเดลใช้ Contract ของ Module เจ้าของ ห้ามเริ่มโมเดลถัดไปอัตโนมัติ

## อ้างอิงข้ามโมเดลตาม Feature

อ่านเฉพาะหัวข้อที่เกี่ยวข้องกับ Feature จากไฟล์ที่ลิงก์ด้านล่างร่วมกับ Shared Core ไม่ต้องอ่านหรือพัฒนาทุกโมเดลตามลิงก์ต่อเนื่อง กฎที่เป็นข้อเสนอยังคงต้องยืนยันตามสถานะเดิม

| ใช้เมื่อ | อ่านเพิ่มเติม | ขอบเขตและเจ้าของข้อมูล |
| --- | --- | --- |
| ยืนยันขายจากยอดจอง หรือรับชำระใบงานซ่อม | [Inventory](09-inventory.md) — หัวข้อ 46 | ใช้ reservation-safe issue invariant; รับชำระงานซ่อมไม่ตัดอะไหล่ซ้ำ |
| จอง พักบิล หมดอายุ หรือรับเงินสำเร็จหลังหมดอายุ | [Inventory](09-inventory.md) — หัวข้อ 56 | ตรวจสิทธิ์จองปัจจุบันและแยก payment recovery จาก fulfillment |
| ขาย คืน หรือเคลื่อนสต็อกระหว่างตรวจนับ | [Inventory](09-inventory.md) — หัวข้อ 59 | ตรวจ freeze/cutoff ทุกช่องทาง; POS ห้าม bypass business lock |

ใน Feature specification ให้ระบุหัวข้อที่เลือกใช้ Module เจ้าของ Contract และเจ้าของ Transaction; ถ้า dependency ยังไม่มี ให้รายงาน Blocked หรือจำกัดขอบเขตตามคำขอ ไม่ใช้ mock success แทนพฤติกรรมจริง

## ข้อเสนอเพิ่มเติม — CMS และโปรโมชัน

อ่าน [CMS และโปรโมชัน — Proposal v1.0](CMS-PROMOTION-RULES.md) ตาม Feature ที่เกี่ยวข้อง แหล่งคือข้อเสนอของผู้ใช้วันที่ 2026-10-09 เป็นเอกสารเสริม ไม่ใช่ข้อกำหนดที่คัดจาก Master v2.17 และยังไม่ใช่นโยบายที่ยืนยัน

ใช้เมื่อเลือกโปรโมชันจาก CMS ที่ POS: publicity ไม่ลดราคาเอง; ตรวจ branch/time/revision/quota ตอนยืนยันและเก็บ bill/line snapshots ใช้ commercial calculation ของ Billing

ใช้ [CMS](17-cms-branding-media.md), [POS](14-pos.md), [Billing](11-billing-payment.md) และ [Reporting](20-dashboard-reporting.md) เฉพาะ dependency ของ Feature การอ่านลิงก์ไม่อนุญาตให้เริ่มพัฒนาทุกโมเดล

## ข้อกำหนดเพิ่มเติม — Notification ไทย/อังกฤษ

เมื่อ Feature ต้องแสดงปัญหา ผลลัพธ์ หรือแจ้งผู้เกี่ยวข้อง ให้อ่าน [Notification ไทย/อังกฤษตาม Business Model](NOTIFICATION-I18N-DESIGN.md) เลือก template/event ของโมเดลนี้และภาษา UI ผู้ใช้ บอกเกิดอะไร ผลกระทบ และทำอะไรต่อจากข้อมูลที่ตรวจแล้ว

ใช้ stable error/event codes และ matching Thai/English templates ตรวจ scope/permission ของ recipient และ action ไม่ถือว่าอ่านข้อความแล้วเท่ากับทำรายการสำเร็จ ข้อกำหนดภาษาเป็นคำขอผู้ใช้ ส่วน channel/recipients/schema เป็นแบบเสนอ ไม่อนุญาตพัฒนาทุกโมเดลหรือส่งช่องทางภายนอกอัตโนมัติ

## แบบออกแบบเพิ่มเติม — CRM ลูกค้า

อ่าน [CRM ลูกค้า — Design v1.0](CRM-CUSTOMER-RULES.md) ตาม Feature ที่เกี่ยวข้อง ขอบเขตประเภทลูกค้า/ผู้ติดต่อ/ผู้ชำระ/ตรวจซ้ำ-รวม/ความเป็นส่วนตัวมาจากคำขอผู้ใช้ ส่วน schema/API/lifecycle/privacy policies เป็นข้อเสนอออกแบบ

ใช้เมื่อเลือก customer/payer: resolve canonical customer ตาม scope แต่คง source bills/payment/refund snapshots และไม่ให้ payer ได้สิทธิ์ customer records เอง

## แบบออกแบบเพิ่มเติม — Service Catalog

อ่าน [Service Catalog — Design v1.0](SERVICE-CATALOG-RULES.md) ตาม Feature ขอบเขตรหัส/หน่วย/ชั่วโมงมาตรฐาน/รุ่นราคา/เปิด–ปิดมาจากคำขอผู้ใช้ ส่วน effective pricing/lifecycle/API/policy values เป็นแบบเสนอ

revalidate service status/branch/unit/price version ตอน confirm และแจ้ง repricing; repair settlement ไม่สร้าง service revenue/cost ซ้ำ

## แบบออกแบบเพิ่มเติม — Company / Branch lifecycle

อ่าน [เปิด–ปิดสาขา ย้ายสมาชิก และเอกสารค้าง — Design v1.0](COMPANY-BRANCH-LIFECYCLE-RULES.md) ตาม Feature ขอบเขตมาจากคำขอผู้ใช้ ส่วน states/closure gates/API/policies เป็นแบบเสนอ

new sale/import/held-bill confirmation ต้อง branch guard; shift/cash/payment recovery และ approved refunds แยก closure actions ไม่ charge ซ้ำเพื่อให้ close ผ่าน

## แบบออกแบบเพิ่มเติม — Service flow ที่เหลือ

อ่านเฉพาะ Feature ที่เกี่ยวข้องตามเอกสารเสริมต่อไปนี้ สูตร/เงื่อนไข/ผู้อนุมัติยังไม่ถือว่า Confirmed:

- [ITEM-UOM-RULES.md](ITEM-UOM-RULES.md)
- [WORKORDER-LIFECYCLE-RULES.md](WORKORDER-LIFECYCLE-RULES.md)

ใช้ [แบบบันทึกนโยบาย](BUSINESS-POLICY-DECISIONS.md) ระบุ selected rule/effective version/actual approval evidence ก่อน implementation ที่ได้รับผล ไม่ทำทุกโมเดลจากการอ่านลิงก์

## แบบออกแบบเพิ่มเติม — Loyalty

อ่าน [Loyalty — Design v1.0](LOYALTY-RULES.md) เฉพาะ Feature รับ/แลก/ระดับ/หมดอายุ/คืนแต้ม/ข้ามสาขา ขอบเขตมาจากคำขอผู้ใช้ ส่วนอัตรา สูตร เงื่อนไข และผู้อนุมัติยังต้องเลือก

POS confirm revalidates member/available nonexpired lots/branch/policy; redeem mutation กับ sale snapshots atomic และ payment Unknown เข้า recovery

## ข้อกำหนดเพิ่มเติม — นโยบายตั้งค่าจากหลังบ้าน

อ่าน [Back-office Policy Configuration](BACKOFFICE-POLICY-CONFIGURATION.md) เมื่อ Feature กระทบสูตรบัญชี ภาษี ส่วนลด เครดิต หรือสายอนุมัติ ให้ผู้มีสิทธิ์ตั้งค่าผ่าน owner contracts พร้อม revision/effective dates/approval/snapshot; ค่าจริงและ authority ยังต้องยืนยัน

## ข้อกำหนดจากต้นฉบับ
## 50. POS Business Model — Proposal v1.0

Source: user-provided GarageX POS rules, dated 8 October 2026.
Status: ข้อเสนอสำหรับออกแบบและพัฒนาระบบ (Proposed).
Scope: การขายหน้าร้านและรับชำระงานซ่อม.

Preserve the proposal status. Integration notes below are design proposals, not automatic approval of payment, credit, refund or tax policies. Reuse sections 46–49 through owning-module contracts. Tax calculation and financial document issuance use the accepted Accounting/Tax configuration; this section does not introduce tax rates or legal conclusions.

### 1. วัตถุประสงค์และขอบเขต

ควบคุมการขายสินค้า อะไหล่ และบริการหน้าร้าน ตั้งแต่เปิดบิล รับชำระ ตัดสต็อก คืนสินค้า จนถึงปิดกะ พร้อมตรวจสอบย้อนหลังและเชื่อมต่อระบบงานซ่อม สต็อก และบัญชี

รองรับลูกค้าทั่วไปและสมาชิก ทุกบิลต้องระบุบริษัท สาขา จุดขาย ผู้ขาย และเวลาทำรายการ โดยหนึ่งบิลเป็นของบริษัทและสาขาเดียว หากมีการรับรถ ตรวจสภาพ มอบหมายช่าง หรือรับประกันงานซ่อม ให้เปิดใบสั่งซ่อมและนำยอดมารับชำระผ่าน POS

กฎเป็นข้อเสนอควบคุมระบบ การออกเอกสารและคำนวณภาษีต้องใช้การตั้งค่าจากโมดูลบัญชีและภาษีที่กิจการยืนยันก่อนใช้งานจริง

### 2. ขั้นตอนหลัก

1. เปิดกะและบันทึกเงินสดเริ่มต้น
2. สร้างบิล เลือกลูกค้า และประเภทการขาย
3. เพิ่มสินค้า หรือดึงยอดเรียกเก็บจากใบสั่งซ่อม
4. ตรวจสอบราคา ส่วนลด ภาษี และยอดพร้อมขาย
5. รับชำระและตรวจสอบผลการชำระ
6. ยืนยันบิล บันทึกผลต่อสต็อกและบัญชี
7. ออกใบเสร็จและเอกสารที่เกี่ยวข้อง
8. กระทบยอดและปิดกะ

### 3. สถานะเอกสาร

| สถานะบิล | ความหมายและกฎ |
| --- | --- |
| Draft | จัดทำบิลและแก้ไขได้ ยังไม่ตัดสต็อก |
| Held | พักบิลเพื่อทำต่อ ยังไม่ถือเป็นยอดขาย |
| Pending Payment | รอผลชำระเงิน ต้องป้องกันรับชำระซ้ำ |
| Completed | ยืนยันสำเร็จ ล็อกรายการ ห้ามแก้โดยตรง |
| Cancelled | ยกเลิกก่อนขายสำเร็จ ระบุเหตุผลและคืนยอดจอง |
| Partially Returned | คืนบางส่วน เก็บบิลต้นฉบับและประวัติการคืน |
| Returned | คืนครบทั้งหมด เก็บเอกสารต้นฉบับไว้ |

แยกสถานะชำระเงินจากสถานะบิล ได้แก่ Unpaid, Partially Paid, Paid, Partially Refunded และ Refunded

### 4. สินค้า ราคา และส่วนลด

- ขายเฉพาะรายการที่เปิดใช้งาน โดยมีรหัส ชื่อ หน่วยขาย ราคา และประเภทภาษี
- สินค้าควบคุมสต็อกต้องระบุคลังและอัตราแปลงหน่วย เช่น 1 กล่อง = 12 ชิ้น
- เลือกราคาตามสาขา กลุ่มลูกค้า และวันที่มีผล
- เก็บราคา ส่วนลด และเงื่อนไขภาษี ณ เวลาขายไว้ในรายการ ไม่ให้ข้อมูลหลักที่เปลี่ยนภายหลังแก้ประวัติ
- รองรับส่วนลดรายรายการและท้ายบิล ทั้งจำนวนเงินและเปอร์เซ็นต์ โดยไม่เกินมูลค่าที่ใช้คำนวณ
- กำหนดลำดับโปรโมชั่นและเงื่อนไขใช้ส่วนลดร่วมกันอย่างชัดเจน
- กระจายส่วนลดท้ายบิลลงรายการ เพื่อรองรับภาษีและการคืนสินค้า
- การแก้ราคาต่ำกว่าขั้นต่ำหรือให้ส่วนลดเกินสิทธิ์ต้องมีเหตุผลและผู้อนุมัติ
- ใช้ decimal สำหรับจำนวนเงิน และกำหนดหลักการปัดเศษตรงกันทุกโมดูล

```text
มูลค่าก่อนส่วนลด = จำนวน × ราคาต่อหน่วย
มูลค่าหลังส่วนลด = มูลค่าก่อนส่วนลด
                  − ส่วนลดรายรายการ
                  − ส่วนลดท้ายบิลที่จัดสรรให้รายการ
```

คำนวณยอดสุดท้ายตามการตั้งค่าราคารวมภาษีหรือแยกภาษีของรายการ

### 5. การรับชำระเงิน

- รองรับเงินสด เงินโอน QR บัตร และหลายช่องทางในบิลเดียว
- การขายเงินสดต้องมียอดชำระที่นำมาตัดบิลรวมตรงกับยอดที่ต้องชำระก่อนปิดการขาย
- แยกเงินสดรับ เงินทอน และยอดที่นำมาตัดบิล โดยเงินทอนเกิดจากส่วนเงินสดที่รับเกิน
- เงินโอน QR และบัตรต้องมีเลขอ้างอิงและผลตรวจสอบ
- หากผลชำระยังไม่ชัดเจน ให้คงสถานะรอตรวจสอบ ห้ามรับซ้ำโดยอัตโนมัติ
- ขายเชื่อได้เฉพาะลูกค้าที่อนุมัติ พร้อมควบคุมวงเงินและวันครบกำหนด
- ห้ามลบรายการรับชำระที่ยืนยันแล้ว ให้กลับรายการหรือคืนเงินพร้อมเหตุผล

### 6. สต็อก

- Draft และ Held ไม่ตัดสต็อก หากจองสินค้าต้องมีเวลาหมดอายุและคืนยอดจองเมื่อยกเลิก
- ตรวจยอดพร้อมขายอีกครั้งขณะยืนยันบิล เพื่อป้องกันการขายพร้อมกันเกินจำนวน
- ค่าเริ่มต้นไม่อนุญาตให้ขายเกินยอดพร้อมขาย
- ตัดสินค้าจากคลังของสาขาที่ขาย และอ้างอิงบิลกับรายการขายทุกครั้ง
- สินค้าที่ควบคุม Serial/Lot ต้องระบุข้อมูลก่อนยืนยัน
- การคืนหรือยกเลิกใช้รายการเคลื่อนไหวกลับตามผลที่เกิดจริง ห้ามลบประวัติเดิม

### 7. การเชื่อมใบสั่งซ่อม

- รับชำระเฉพาะยอดงานซ่อมที่ผ่านเงื่อนไขอนุมัติเรียกเก็บ
- ดึงยอดจากเอกสารเรียกเก็บและเก็บเลขอ้างอิงใบสั่งซ่อม
- อะไหล่ที่ตัดสต็อกจากการเบิกงานซ่อมแล้ว ห้ามตัดซ้ำที่ POS
- ยอดที่รับรู้รายได้จากโมดูลต้นทางแล้ว ห้ามบันทึกรายได้ซ้ำเมื่อรับชำระ
- เงินมัดจำที่นำมาใช้ต้องเป็นยอดคงเหลือที่ใช้ได้ และห้ามใช้ซ้ำ
- การแก้ค่าบริการหรืออะไหล่งานซ่อมต้องผ่านเอกสารต้นทาง

### 8. ยกเลิก คืนสินค้า และคืนเงิน

- ก่อน Completed ยกเลิกได้ตามสิทธิ์ หลัง Completed ต้องสร้างเอกสารคืนหรือปรับปรุงอ้างอิงบิลเดิม
- จำนวนคืนสะสมต้องไม่เกินจำนวนขายหักจำนวนที่คืนไปแล้ว
- คำนวณยอดคืนจากราคาขายจริงและส่วนลดที่จัดสรรในบิลเดิม
- ตรวจรับและแยกสินค้าคืนเป็นขายได้ ชำรุด หรือรอตรวจสอบ
- ห้ามเพิ่มยอดพร้อมขายก่อนผ่านการตรวจรับ
- แยกสถานะการคืนสินค้ากับการคืนเงิน
- ยอดคืนเงินสะสมต้องไม่เกินเงินรับจริงหลังหักยอดคืนก่อนหน้า
- บันทึกเหตุผล ผู้ทำรายการ ผู้อนุมัติ และช่องทางคืนเงิน

### 9. เปิดและปิดกะ

- จุดขายหนึ่งจุดเปิดได้ครั้งละหนึ่งกะ พร้อมผู้รับผิดชอบและเงินทอนเริ่มต้น
- เงินสดนำเข้า–ออกระหว่างกะต้องระบุประเภท เหตุผล และผู้ทำรายการ
- ปิดกะด้วยการนับเงินจริง เปรียบเทียบยอดระบบ และบันทึกเงินขาด/เกิน

```text
เงินสดที่ควรมี = เงินสดเริ่มต้น
               + เงินสดรับจากลูกค้า
               − เงินทอน
               − เงินสดคืนลูกค้า
               + เงินสดนำเข้า
               − เงินสดนำออก
เงินขาด/เกิน = เงินสดนับจริง − เงินสดที่ควรมี
```

- กระทบยอดเงินโอนและบัตรแยกจากลิ้นชักเงินสด
- เมื่อปิดกะแล้วห้ามแก้ยอดเดิมโดยตรง การปรับปรุงต้องมีผู้อนุมัติและประวัติ

### 10. สิทธิ์และประวัติการทำรายการ

| บทบาท | สิทธิ์หลัก |
| --- | --- |
| พนักงานขาย | สร้างและพักบิล รับชำระ พิมพ์เอกสาร |
| หัวหน้าสาขา | อนุมัติส่วนลด ยกเลิก คืนสินค้า และผลต่างเงินสดตามวงเงิน |
| เจ้าหน้าที่คลัง | ตรวจรับสินค้าคืนและกำหนดคลังรับคืน |
| บัญชี | ตรวจรับชำระ กระทบยอด และจัดการเอกสารบัญชี/ภาษี |
| ผู้ดูแลระบบ | ตั้งค่าระบบและสิทธิ์ พร้อมบันทึกประวัติการเปลี่ยนแปลง |

การแก้ราคา ส่วนลด คืนเงิน และปรับปรุงหลังปิดกะ ต้องเก็บผู้ทำรายการ เวลา เหตุผล และข้อมูลก่อน–หลัง

### 11. ความถูกต้องและการกู้คืน

- เลขเอกสารไม่ซ้ำภายในบริษัท สาขา ประเภทเอกสาร และชุดเลขที่กำหนด
- คำขอซ้ำต้องได้ผลเดิม ไม่สร้างบิล รับเงิน หรือตัดสต็อกซ้ำ (Idempotency)
- การยืนยันบิลและสต็อกภายในฐานข้อมูลต้องสำเร็จครบหรือย้อนกลับทั้งหมด
- มีขั้นตอนตรวจสอบและกู้คืนกรณีบริการภายนอกรับเงินสำเร็จ แต่ระบบบันทึกบิลไม่สำเร็จ
- เอกสารที่ยืนยันแล้วห้ามลบถาวร
- พิมพ์ซ้ำใช้เลขเอกสารเดิมและระบุสำเนา
- รายงานแยกยอดขาย ยอดคืน ส่วนลด ภาษี เงินรับ และลูกหนี้

### 12. เกณฑ์ยอมรับหลัก

- [ ] ขายพร้อมกันหลายจุดแล้วสต็อกไม่ติดลบ
- [ ] ส่งคำขอยืนยันซ้ำแล้วเกิดบิล รับเงิน และตัดสต็อกเพียงครั้งเดียว
- [ ] รับเงินหลายช่องทางแล้วรวมยอดและเงินทอนถูกต้อง
- [ ] คืนบางส่วนแล้วส่วนลด ภาษี และยอดคืนตรงกับบิลต้นฉบับ
- [ ] รับชำระงานซ่อมโดยไม่ตัดสต็อกหรือรับรู้รายได้ซ้ำ
- [ ] ไม่สามารถใช้เงินมัดจำเดียวกันเกินยอดคงเหลือ
- [ ] รับเงินภายนอกสำเร็จแต่บันทึกบิลล้มเหลวแล้วตรวจสอบและกู้คืนได้โดยไม่รับเงินซ้ำ
- [ ] ปิดกะแล้วเงินสดตามระบบตรงกับรายการรับ–จ่าย และแสดงผลต่างจากยอดนับจริงได้
- [ ] ผู้ไม่มีสิทธิ์ไม่สามารถแก้ราคา อนุมัติส่วนลด หรือคืนเงินเกินวงเงิน
- [ ] ตรวจสอบย้อนหลังถึงบิล รายการสต็อก การชำระ การคืน และผู้อนุมัติได้

### Integration clarifications — proposed implementation contracts

1. **Ownership and sale type:** POS orchestrates checkout and shifts; Inventory owns movements/reservations, Billing owns receivables/payment allocation, Tax owns tax rules/documents, Accounting owns posting, and WorkOrders owns repair scope. Persist an explicit transaction/line origin such as retail sale or repair settlement. A repair settlement references the existing billing line and creates neither another stock issue nor another revenue event. Decide whether mixed retail/repair baskets are supported before implementation.
2. **Amounts and credit:** distinguish gross cash tendered, change, cash applied, verified non-cash applied, advance applied and approved remaining credit. The payable balance after eligible applications is zero for a non-credit sale; an approved credit sale may complete with an unpaid balance. Validate credit limits atomically across concurrent sales. Do not count advances or existing receivable settlement as fresh retail revenue.
3. **Return/refund wording:** for each new return quantity q, enforce q ≤ sold quantity − previously accepted returns − active pending return allocations, with a documented treatment of reversals. The equivalent cumulative check is previous returns + q ≤ sold quantity. Do not subtract previous returns twice. For a new refund f, require f ≤ eligible captured/received payment − successful prior refunds − other active refund allocations; equivalently total successful refunds cannot exceed eligible received payment. The user's cumulative wording must be interpreted without a double deduction. Define treatment of customer advances, withholding, credit balances and provider limits separately.
4. **Return versus money:** inspection acceptance, usable-stock restoration, billing adjustment and refund are separate tracked outcomes. Returning an unpaid credit sale can reduce the receivable without creating a cash refund. A damaged return cannot immediately become sellable inventory. Repair-part returns follow section 46 through source documents, not an independent retail return that restores stock a second time.
5. **Discounts and precision:** define deterministic allocation of bill discounts and rounding remainders. Snapshot unit conversions, final price, tax basis and allocated discounts per line. Repeated partial returns must not cumulatively refund more than the original eligible net amount; specify remainder handling for the final eligible return. Revalidate a Held bill's price/promotion policy before payment; never silently change an already committed sale.
6. **Reservations and serials:** consume only eligible reservations belonging to the checkout, using the reservation-safe invariant in section 46. Recheck expiry, stock, lot/serial and branch warehouse under concurrency. Serial reuse must be blocked. A timed-out payment may still succeed: do not blindly release reservations and assume the external charge failed. Define a recovery policy for success arriving after reservation expiry.
7. **External payment safety:** persist a durable checkout/payment-attempt identity before contacting a provider. Use provider idempotency where supported, verify provider result/signature/account/amount/currency, deduplicate callbacks and handle out-of-order events. A screenshot, reference string or client success redirect alone is not proof of verified payment. Manual bank verification requires a recorded authorized workflow.
8. **Unknown outcomes and recovery:** persist Pending/Unknown outcomes and query/reconcile the original provider reference instead of initiating a fresh charge automatically. If external capture succeeds but local commit fails, retry local finalization idempotently after checking stock and source balances. If finalization cannot safely complete, record an explicit recovery case and use an authorized void/refund process. Local rollback cannot roll back an external capture. Network calls must not be held inside a long database transaction as if distributed atomicity existed.
9. **Cancellation and refunds:** pre-Completed cancellation can still require resolving a successful or unknown payment. Do not equate Cancelled with money already returned. Refund attempts require durable identities, cumulative limits and reconciliation before retries. Keep sale, payment attempt, return inspection and refund status separate; retain the user's sale/payment states and add operational sub-states only through documented design.
10. **Shift integrity:** enforce one open shift per company/branch/terminal under concurrent opens. Define business date, shift ownership and timezone separately from UTC audit timestamps. Serialize cash movement versus closing; freeze a closed shift's snapshot. Late callbacks and refunds of earlier sales must link the original sale but record the actual settlement/cash movement in the appropriate current reconciliation period, without rewriting an old closed shift.
11. **Cash equation:** the user's cash formula uses gross tendered cash and subtracts change once. If an implementation stores net cash applied instead, do not subtract change again. Card/transfer amounts and unapplied previous advances do not add cash to today's drawer. Drawer transfers need traceable paired movements to avoid counting money twice.
12. **Atomic database unit:** eligible sale confirmation, stock movement, payment allocation, required business audit, idempotency result and required local posting/outbox records commit together. If accounting is asynchronous, show its actual pending status and use durable outbox/recovery; do not claim posting passed before it exists. Receipt printing failure after commit permits reprint, never another sale/payment.

### Open decisions before affected implementation

- Promotion precedence, price floor, discount permissions and deterministic rounding/allocation.
- Credit eligibility, available-limit calculation, due dates and overpayment handling.
- Supported providers, manual transfer verification, payment timeout and recovery ownership.
- Reservation duration and expiry behavior while payment is Pending/Unknown.
- Return window, nonreturnable items, inspection authority, refund method and exception approvals.
- Advance/withholding/credit treatment in refunds and repair settlement; align with section 49.
- Mixed retail/repair checkout support, cross-branch returns and current-shift adjustments.
- Shift closing with unresolved payments, cash discrepancy thresholds and approval process.
- Printer/scanner integration and receipt layout. Offline selling is not implicitly authorized; require a separate accepted design before allowing disconnected stock/payment finalization.

### Verification examples and frontend

In addition to the ten unchecked acceptance criteria above, test concurrent partial refunds, two shift opens, sale-versus-shift-close, expired reservation with delayed successful payment, duplicate/out-of-order callbacks, and printer failure after successful commit. Use provider sandbox or controlled fault injection and mark unexecuted checks honestly.

Illustrative cash fixture, without tax assumptions: bill payable 1,000; verified transfer applied 400; cash tendered 1,000; change 400; cash applied 600. Total applied = 1,000 and drawer increase = 600. With opening cash 2,000, later cash refund 100, cash-in 200 and cash-out 300, expected closing cash = 2,400. Counted cash 2,390 gives shortage −10. This fixture tests mechanics, not a business price/tax policy.

Follow section 45's Tailwind blue/white light theme. Proposed screens: open shift, product search/cart, held bills, customer/repair billing selection, split-payment panel with distinct cash/change/applied fields, payment verification/recovery queue, receipt/reprint, referenced returns/inspection/refunds, cash movements and shift reconciliation. Show unknown payment clearly and prevent a retry action from creating a new charge unintentionally. Display actual permission and source-document restrictions.

```text
Use GarageX Master Prompt v2.17. Mode: DISCOVERY_ONLY.
Analyze section 50's proposed POS workflow against sections 46–49 and actual code.
Design retail versus repair settlement ownership, independent sale/payment/return
states, split tender, reservations, discount allocation, refund limits and shifts.
Specify the local atomic transaction and the external-payment recovery workflow.
Map all ten acceptance criteria to meaningful concurrency and fault tests.
Preserve proposal status and list unresolved operational policies.
Do not add offline selling, hardcode tax rates, approve policy or edit application code.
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
Read prompts/business-models/00-shared-core.md and prompts/business-models/14-pos.md.
Use the preserved GarageX Master Prompt v2.17 requirements.
Mode: [DISCOVERY_ONLY / IMPLEMENT; select one]
Business Model: POS
Owning module: POS
Feature: [one specific business outcome]
In scope: [authorized feature only]
Out of scope: [explicit exclusions]
Confirmed requirement sources: [documents/code/approved decisions]
Open decisions: [unresolved business policies; never invent approval]
Acceptance criteria: [Given / When / Then]
Inspect existing code and applicable dependencies. Complete section 40.
For configurable accounting, tax, discount, credit or approval policies, read BACKOFFICE-POLICY-CONFIGURATION.md. Implement authorized back-office configuration through owner contracts; preserve approvals, effective revisions and confirmed transaction snapshots.
For membership/earn/redeem/tier/expiry/return/cross-branch points features, read LOYALTY-RULES.md and resolve POLICY-13 without inventing rates or approval.
Read applicable service-flow supplements and record affected decisions in BUSINESS-POLICY-DECISIONS.md; never invent approval.
For branch lifecycle/membership moves/outstanding closure work, read COMPANY-BRANCH-LIFECYCLE-RULES.md and revalidate owner guards and source scope.
For service codes/units/standard hours/effective prices/activation, read SERVICE-CATALOG-RULES.md and preserve document snapshots.
For customer/contact/payer/duplicate-merge/privacy features, read CRM-CUSTOMER-RULES.md and preserve owner-module history and scope.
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