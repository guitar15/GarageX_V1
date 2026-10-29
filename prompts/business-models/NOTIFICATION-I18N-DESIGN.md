# GarageX — Notification ภาษาไทย/อังกฤษตาม Business Model — Design v1.0

วันที่: 2026-10-09
แหล่ง: คำขอผู้ใช้ให้ Notification แสดงปัญหาหรือข้อมูลภาษาไทยและอังกฤษที่เข้าใจง่ายตาม Business Model
Confirmed scope: ข้อกำหนดการออกแบบข้อความสองภาษาและบริบทของแต่ละโมเดล
Proposed design: รูปแบบข้อความ recipients/channels/schema/defaults และ event examples
เป็นเอกสารเสริม Master v2.17 ไม่ใช่ implementation หรือผลทดสอบระบบ

## 1. รูปแบบข้อความ

แสดงหัวข้อสั้น ตามด้วย “เกิดอะไร / ผลกระทบ / ทำอะไรต่อ” ไม่เปิดเผย stack trace หรือคำเทคนิคที่ผู้ใช้ไม่ต้องรู้
ใช้ชื่อเอกสาร/งานที่ผู้รับมีสิทธิ์ดู พร้อม action ที่ทำได้จริง ไม่บอกให้กดยืนยันซ้ำเมื่อผลเงินหรือ stock ยังไม่ทราบ

| ส่วน | ข้อมูล |
| --- | --- |
| หัวข้อ | ปัญหาหรือผลลัพธ์หลัก |
| เนื้อหา | ข้อมูลที่ยืนยันแล้วและผลต่อการทำงาน |
| Action | ปุ่มไปหน้าจอที่มีอยู่และผ่านสิทธิ์ หรือคำแนะนำที่ทำได้ |
| ระดับ | Information / Success / Warning / Error แสดง label/icon ร่วมกับสี |
| อ้างอิง | EventCode/เอกสาร/เวลา; correlation ID สำหรับช่วยตรวจสอบเมื่อจำเป็น |

## 2. กฎข้อความและภาษา

| Rule ID | กฎออกแบบ |
| --- | --- |
| NOTIFY-001 | ทุก template ที่เปิดใช้มี th-TH และ en; ทั้งสองภาษาความหมาย ระดับ และ action เท่ากัน |
| NOTIFY-002 | ใช้ภาษาที่ผู้ใช้เลือกและบันทึก preference; ค่าเริ่มต้นไทยเป็นข้อเสนอ ใช้ locale convention เดิมถ้ามี |
| NOTIFY-003 | ไม่บังคับแสดงสองภาษาพร้อมกัน หน้าจอเปลี่ยนภาษาได้; ข้อความอ้าง event เดียวกัน |
| NOTIFY-004 | เปลี่ยนภาษาไม่เปลี่ยน event status, จำนวนเงิน, quantity หรือ snapshot; dates/amounts แสดงตาม locale, business timestamps แปลง Asia/Bangkok ตามกฎกลาง |
| NOTIFY-005 | business code/status canonical ไม่ถูกแปลจนเปลี่ยนตัวตน; UI labels แปลได้ |
| NOTIFY-006 | template parameters เป็น typed data ไม่ต่อข้อความจาก error/raw payload; escape text และไม่ render HTML จากชื่อผู้ใช้/เอกสาร |
| NOTIFY-007 | ตรวจว่าทั้งสองภาษามี placeholder ชุดเดียวกันและค่าครบก่อนเปิดใช้ template |
| NOTIFY-008 | เก็บ template key/version กับ event snapshot ใช้รุ่นนั้นเมื่อดูย้อนหลัง; ไม่ใช้ live business values แทนเหตุการณ์เดิม |
| NOTIFY-009 | คำว่า “สำเร็จ/Success” ใช้เฉพาะผลที่ยืนยันแล้ว Unknown/Pending ไม่แปลเป็น Failed หรือ Success |
| NOTIFY-010 | เนื้อหาบอกข้อเท็จจริงและทางแก้ ไม่กล่าวโทษผู้ใช้ ไม่เดาสาเหตุ และไม่แสดงข้อมูลที่ไม่มีสิทธิ์ |
| NOTIFY-011 | หากแปลหรือค่าขาด แสดงข้อความ fallback แบบกลางในภาษาที่เลือกพร้อมรหัสอ้างอิง ไม่รายงานสำเร็จ; บันทึก template failure เพื่อแก้ไข ไม่ทิ้ง event |
| NOTIFY-012 | unread/read/dismissed เป็นสถานะการอ่าน ไม่เท่ากับอนุมัติ จ่าย คืนเงิน หรือแก้ปัญหาธุรกิจแล้ว |

Fallback TH: “ไม่สามารถแสดงรายละเอียดข้อความนี้ได้ กรุณาตรวจสอบสถานะในหน้ารายการที่คุณมีสิทธิ์ หรือแจ้งผู้ดูแลพร้อมรหัส {correlationId}”
Fallback EN: “This message's details are unavailable. Check the status on an authorized page, or contact support with reference {correlationId}.”

## 3. ชนิดการแจ้งและช่องทางเริ่มต้น

1. Inline validation: แจ้งใกล้ช่องที่ผิด รักษาข้อมูลที่กรอก ไม่สร้าง inbox ทุกครั้งที่กรอกผิด
2. Toast/banner: ผล action ปัจจุบัน; ข้อผิดพลาดสำคัญไม่หายก่อนผู้ใช้อ่าน และใช้ accessible announcement ที่เหมาะสม
3. In-app notification inbox: เหตุการณ์ข้ามผู้ใช้ งานรออนุมัติ หรือการเปลี่ยนสถานะที่ต้องติดตาม

เริ่ม in-app ก่อน ไม่เพิ่ม email/SMS/LINE/push หรือ real-time broker โดยอัตโนมัติ
ช่องทางภายนอกและ recipients ที่เป็นลูกค้าต้องได้รับ scope เพิ่มพร้อม consent/preferences และ privacy policy ที่ใช้จริง

## 4. ตัวอย่างข้อความตาม 21 Business Model

ตัวอย่างต่อไปนี้เป็น template proposals ผูกกับ event จริงของ Feature ที่พัฒนาแล้วเท่านั้น ไม่สร้าง workflow ของโมเดลที่ยังไม่มี
ทุก placeholder ต้องเป็นข้อมูลที่ผู้รับมีสิทธิ์เห็น ตัวเลขและ event IDs เดียวกันทั้งสองภาษา

| Business Model / Template key | ผู้รับ/จังหวะที่เสนอ | ไทย | English |
| --- | --- | --- | --- |
| Foundation / foundation.database_unavailable | ผู้ดูแลระบบ เมื่อ readiness ตรวจพบ DB ไม่พร้อม | เชื่อมต่อฐานข้อมูลไม่ได้ — ระบบยังไม่พร้อมรับรายการใหม่ ผู้ดูแลควรตรวจสอบการเชื่อมต่อ | Database unavailable — The system is not ready for new transactions. An administrator should check the connection. |
| Authentication / auth.session_expired | ผู้ใช้ session หมดอายุ | เซสชันหมดอายุ — กรุณาเข้าสู่ระบบใหม่ก่อนทำรายการต่อ | Session expired — Sign in again before continuing. |
| Company / Branch / company.scope_unavailable | ผู้ใช้เลือก scope ที่ใช้ไม่ได้ | ไม่สามารถใช้บริษัทหรือสาขานี้ได้ — เลือกจากรายการที่คุณมีสิทธิ์ หรือแจ้งผู้ดูแล | Company or branch unavailable — Select an authorized option or contact an administrator. |
| Admin Master Data / admin.record_in_use | ผู้จัดการ master เมื่อปฏิเสธลบข้อมูลที่อ้างแล้ว | ลบข้อมูลนี้ไม่ได้ — มีรายการอ้างอิงอยู่ กรุณาปิดใช้งานหากต้องการหยุดใช้ | Cannot delete this record — Other records reference it. Deactivate it to stop future use. |
| CRM / Vehicle / crm.vehicle_duplicate | เจ้าหน้าที่รับรถ เมื่อมีรถซ้ำใน scope | พบข้อมูลรถที่อาจซ้ำ — ตรวจสอบรถเดิมก่อนสร้างรายการใหม่ | Possible duplicate vehicle — Check the existing vehicle before creating a new record. |
| Service Center / service.catalog_changed | ผู้เสนอราคาเมื่อรุ่น catalog เปลี่ยนก่อนยืนยัน | ข้อมูลบริการเปลี่ยนแล้ว — ตรวจสอบราคาและรายละเอียดล่าสุดก่อนยืนยัน | Service details changed — Review the current price and details before confirming. |
| HR / Workforce / hr.work_time_overlap | ผู้บันทึกเวลา เมื่อมี interval ทับซ้อน | เวลางานของช่างทับซ้อน — ตรวจสอบช่วงเวลาเดิมก่อนบันทึก | Technician work times overlap — Check the existing time entry before saving. |
| Quotation / Work Order / workorders.approval_required | ผู้อนุมัติที่มีสิทธิ์ เมื่อส่ง version ให้อนุมัติ | ใบงาน {documentNo} รออนุมัติ — ตรวจสอบรายการและยอดที่ขอ ก่อนอนุมัติรุ่นนี้ | Work order {documentNo} needs approval — Review the requested items and amount before approving this revision. |
| Inventory / inventory.insufficient_available | ผู้เบิกเมื่อ stock check ปฏิเสธ | อะไหล่พร้อมเบิกไม่พอ — ขอ {requestedQty} {unit} พร้อมเบิก {availableQty} {unit} กรุณาปรับจำนวนหรือรอสินค้า | Insufficient available parts — Requested: {requestedQty} {unit}; available: {availableQty} {unit}. Adjust the quantity or wait for stock. |
| Purchasing / purchasing.partial_receipt | ผู้ซื้อ/คลังเมื่อยืนยัน partial receipt | รับสินค้า PO {documentNo} ผ่านแล้ว {acceptedQty} {unit} ยังรอ {outstandingQty} {unit} — ตรวจสอบยอดค้างรับ | PO {documentNo}: {acceptedQty} {unit} accepted; {outstandingQty} {unit} outstanding — Review the remaining receipt quantity. |
| Billing / Payment / billing.payment_unknown | ผู้รับชำระ/ผู้ตรวจสอบ เมื่อผล provider ยังไม่ชัด | ยังยืนยันผลชำระไม่ได้ — กรุณาตรวจสอบรายการเดิม ห้ามรับชำระใหม่จนทราบผล | Payment outcome unknown — Check the original payment. Do not start a new payment until the outcome is known. |
| Tax / tax.rule_unconfirmed | ผู้ดูแลภาษี เมื่อเอกสารต้องใช้กฎที่ยังไม่ยืนยัน | ยังออกเอกสารภาษีไม่ได้ — กฎที่เกี่ยวข้องยังไม่ยืนยัน กรุณาให้ผู้มีอำนาจตรวจสอบ | Tax document blocked — The applicable rule is not confirmed. Ask an authorized reviewer to check it. |
| Accounting / accounting.period_closed | ผู้ลงบัญชีเมื่อ posting ถูกปฏิเสธ | งวดบัญชีปิดแล้ว — ลงรายการนี้ไม่ได้ กรุณาตรวจวันที่หรือขอผู้มีสิทธิ์ตรวจสอบงวด | Accounting period closed — This entry cannot be posted. Check the date or ask an authorized reviewer to review the period. |
| POS / pos.sale_confirmed | พนักงานขายหลัง local commit ผ่านตาม policy | ยืนยันบิล {documentNo} แล้ว — ยอดสุทธิ {netAmount} {currency} หากพิมพ์ไม่สำเร็จให้พิมพ์ซ้ำจากบิลเดิม | Sale {documentNo} confirmed — Net total: {netAmount} {currency}. If printing fails, reprint the original receipt. |
| Loyalty / loyalty.points_unavailable | ผู้ใช้แต้มเมื่อ validation ไม่ผ่าน | แต้มที่ใช้ได้ไม่พอ — ต้องใช้ {requiredPoints} แต้ม มี {availablePoints} แต้ม กรุณาปรับการแลก | Insufficient available points — Required: {requiredPoints}; available: {availablePoints}. Adjust the redemption. |
| Excel Import / import.validation_issues | ผู้ import หลัง preview | พบข้อมูลที่ต้องแก้ไข {errorRowCount} แถว — ดาวน์โหลดรายการปัญหาและแก้ไขก่อนยืนยัน | {errorRowCount} rows need correction — Download the error report and fix them before confirming. |
| CMS / Branding / Media / cms.promotion_scheduled | ผู้เผยแพร่หลัง publish ก่อน start | ตั้งเวลาโปรโมชัน {promotionName} แล้ว — เริ่ม {startsAt} สิทธิ์ส่วนลดจะใช้ได้เมื่อผ่านเงื่อนไข | Promotion {promotionName} scheduled — Starts at {startsAt}. Discount entitlement applies only when its conditions are met. |
| Menu Management / navigation.menu_access_denied | ผู้ใช้เปิด screen โดยไม่มีสิทธิ์ | คุณไม่มีสิทธิ์เข้าหน้านี้ — ติดต่อผู้ดูแลหากจำเป็นต้องใช้งาน | You do not have access to this page — Contact an administrator if you need access. |
| Notification / notifications.delivery_delayed | ผู้ดูแล delivery queue เมื่อเกินเกณฑ์ที่ตกลง | การส่งแจ้งเตือนล่าช้า — กรุณาตรวจสอบคิวส่ง รายการธุรกิจเดิมยังคงสถานะเดิม | Notification delivery delayed — Check the delivery queue. The original business status has not changed. |
| Dashboard / Reporting / reporting.data_cutoff | ผู้ดูรายงานที่มี cutoff | รายงานใช้ข้อมูลถึง {dataAsOf} — รายการหลังเวลานี้ยังไม่รวม | Report data is current through {dataAsOf} — Later transactions are not included. |
| Production Hardening / operations.backup_failed | ผู้ดูแล backup เมื่อ job ยืนยันล้มเหลว | สำรองข้อมูลไม่สำเร็จ — ตรวจสอบงานสำรองล่าสุดและดำเนินการตามคู่มือกู้คืน | Backup failed — Check the latest backup job and follow the recovery runbook. |

ตัวอย่าง Inventory/Import ไม่ใช้แทนสาเหตุอื่น เช่น stock ที่ไม่อยู่ใน scope ไม่แสดง quantity ว่าไม่พอ; import partial-success ต้องแสดง accepted/failed จริงตาม policy ไม่บอกว่าต้องแก้ทุกแถวถ้าบางแถว commit แล้ว
CMS schedule message ใช้ข้อมูล publication จริง แต่ไม่ยืนยันว่า publicity promotion มี discount entitlement

## 5. recipients, scope และ access

| Rule ID | กฎออกแบบ |
| --- | --- |
| NOTIFY-013 | โมเดลต้นทางกำหนด event และผู้รับตาม contract; Notifications ตรวจ Company/Branch และ permission ก่อนให้เนื้อหาหรือ link |
| NOTIFY-014 | ตรวจสิทธิ์ทั้งตอน enqueue/send และตอน list/read/open; หากสิทธิ์ถูกถอน ไม่แสดง payload เก่าหรือข้อมูลบริษัทก่อนหน้า |
| NOTIFY-015 | Action ใช้ route key/authorized IDs ไม่รับ URL จาก raw error; click แล้วยังตรวจ screen และ API permission จริงตาม MENU-ACCESS-DESIGN |
| NOTIFY-016 | แยก notify audience จากผู้มีอำนาจทำ action: ได้แจ้งรออนุมัติไม่เท่ากับได้ permission อนุมัติ |
| NOTIFY-017 | ข้อความสิทธิ์/not-found ใช้ถ้อยคำกลาง ไม่บอกว่าบริษัทอื่นมีเอกสารใดหรือข้อมูลของผู้อื่น |
| NOTIFY-018 | ไม่ส่ง secrets/token ข้อมูลเงินเดือน/ต้นทุน หรือข้อมูลลูกค้าที่ไม่จำเป็นใน title/preview; ข้อมูลละเอียดอยู่หน้าที่มีสิทธิ์ |

## 6. reliability และ ownership

| Rule ID | กฎออกแบบ |
| --- | --- |
| NOTIFY-019 | business events ที่ต้องส่ง commit outbox กับธุรกรรมต้นทาง; consumer deduplicate ด้วย source event + recipient + channel ไม่ใช่ภาษา |
| NOTIFY-020 | rollback ธุรกิจไม่ส่ง notification สำเร็จ; synchronous validation/security denial ใช้ response หรือ reliable security log แยก ไม่สร้าง success outbox |
| NOTIFY-021 | retry การส่งมีขอบเขต ไม่ rerun payment/stock/posting; Failed/Delayed delivery ไม่เปลี่ยนสถานะธุรกิจต้นทาง |
| NOTIFY-022 | ไม่ทำ recursive notifications.delivery_failed ส่งกลับคิวเดิมที่เสีย; operational alert/log ใช้เส้นทางที่ไม่วนและไม่สร้าง storm |
| NOTIFY-023 | inbox read/dismiss เป็นของ recipient เท่านั้น; group recipients บันทึกการอ่านแยกแต่ละคน |
| NOTIFY-024 | เปลี่ยน locale ไม่ส่งซ้ำ ไม่ใช้สิทธิ์เพิ่ม และไม่เปลี่ยน dedup key; template version เดิมต้องมีสองภาษา |
| NOTIFY-025 | อัปเดต retry/dead-letter state และช่องทาง redelivery ด้วย permission/audit; ส่งซ้ำไม่สร้างธุรกรรมต้นทางใหม่ |
| NOTIFY-026 | แจ้งตามเหตุการณ์เปลี่ยนหรือ actionable threshold ที่กำหนด ไม่ส่งซ้ำทุก refresh/poll หรือแจ้งปัญหาเดิมจนรบกวน |

โมเดลต้นทางเป็นเจ้าของเหตุการณ์/สถานะ/ข้อมูลธุรกิจ Notifications เป็นเจ้าของ templates/language preference/delivery/inbox
Notification ของตัว Notification module เป็น operational signal ไปผู้ดูแลที่ได้รับอนุญาต ไม่ enqueue ซ้อนตัวเอง
frontend แปล synchronous API errors จาก stable machine-readable codes ไม่ใช้การแปล raw exception
ตัวข้อความ state snapshot อาจเก่ากว่าสถานะปัจจุบัน ให้แสดงเวลาเหตุการณ์และไปตรวจสถานะปัจจุบันที่เจ้าของโมเดล

## 7. ข้อมูลขั้นต่ำ — Proposed schema/contracts

NotificationEvent: EventId, SourceModule, EventCode, SourceId, CompanyId, BranchId ตาม scope,
TemplateKey, TemplateVersion, Severity, OccurredAtUtc, TypedPayload, ActionRouteKey
RecipientDelivery: EventId, RecipientUserId, Channel, DeliveryState, Attempts, LastAttemptAtUtc, DeliveredAtUtc
RecipientInbox: EventId, RecipientUserId, ReadAtUtc, DismissedAtUtc
Template catalog: Key, Version, ThaiTitle/Body/Action, EnglishTitle/Body/Action, RequiredParameters
Locale preference: ใช้ profile/settings เดิมถ้ามี ไม่สร้างคู่แข่ง

unique delivery EventId + RecipientUserId + Channel; ลักษณะ Inbox และ Delivery อาจอยู่ตารางเดียวได้ถ้าโครงเดิมรองรับ
payload audit/event metadata ใช้ JSON ได้ตาม Master; ไม่ใช้แทน invoice/payment/permission relations
เก็บค่าดิบ decimal/date/quantity ไม่เก็บ localized numeric strings เป็นแหล่งคำนวณ
เก็บ retention/PII policy ตามที่กิจการยืนยัน ไม่กำหนดระยะเก็บแทนผู้มีอำนาจ

## 8. หน้าจอและ API outline — Proposed

- settings เลือกไทย/English
- toast/inline messages ของ action ปัจจุบัน
- notification center แสดงหัวข้อ เนื้อหา severity เวลา อ่านแล้ว/ยังไม่อ่าน และ action ที่อนุญาต
- แสดงตาม permission; ไม่ต้องเพิ่ม template editor/admin UI ในรุ่นแรก ใช้ template catalog ที่ versioned ในโค้ดเดิม

GET /api/v1/notifications/me: paginated recipient inbox พร้อมข้อความ locale และ authorized action
PATCH /api/v1/notifications/{id}/read: mark read ของ recipient ปัจจุบัน ไม่เปลี่ยนธุรกิจ
PATCH /api/v1/notifications/{id}/dismiss: ซ่อนจาก view ตาม policy ไม่ลบ event/audit
locale update ใช้ endpoint profile/settings เดิมถ้ามี
API contracts ต้องปรับตาม conventions จริง และตรวจ scope/ownership ทุกคำขอ

## 9. Acceptance plan — ยังไม่รันทดสอบ

| AC | กรณี | ผลคาดหวัง |
| --- | --- | --- |
| NOTIFY-AC01 | template examples ทั้ง 21 โมเดล | Thai/English semantics, severity และ action เท่ากัน |
| NOTIFY-AC02 | เปลี่ยนภาษา | ข้อความเปลี่ยน EventId/จำนวนเงิน/สถานะ/read state ไม่เปลี่ยนและไม่ส่งซ้ำ |
| NOTIFY-AC03 | ภาษา/placeholder ขาด | template activation ถูกบล็อก; runtime fallback ภาษาเลือก ไม่รายงานสำเร็จ |
| NOTIFY-AC04 | amount/date/quantity คนละ locale | ค่าธุรกิจเดิม precision เดิม เวลาแสดง Bangkok และ formatting สอดคล้อง |
| NOTIFY-AC05 | payment Pending/Unknown | ไม่แสดง Success/Failure ที่ยังไม่พิสูจน์และไม่ชวน charge ใหม่ |
| NOTIFY-AC06 | outbox event ซ้ำ/concurrent consumers | recipient/channel ได้รายการเดียว ไม่ส่งซ้ำเพราะ locale |
| NOTIFY-AC07 | fault ก่อน commit | ไม่มี success notification ที่ธุรกิจ rollback |
| NOTIFY-AC08 | เปลี่ยนสาขา/บริษัทหรือถอนสิทธิ์ | list/read/link/preview ไม่รั่วข้อมูลเดิม |
| NOTIFY-AC09 | recipient A mark read ของ B | ปฏิเสธและไม่แก้ read state ของ B |
| NOTIFY-AC10 | attacker name/HTML/URL/secrets ใน payload | escape/validate/redact ไม่ execute หรือ leak |
| NOTIFY-AC11 | delivery failure/retry exhaustion | สถานะส่งถูกต้อง retry มีขอบเขต business mutation ไม่เกิดอีก |
| NOTIFY-AC12 | queue เสียและส่ง operational alert | ไม่เกิด recursion/notification storm |
| NOTIFY-AC13 | click action โดยไม่มี permission | page/API ปฏิเสธ แม้มี notification เดิม |
| NOTIFY-AC14 | keyboard/screen reader/mobile | labels/focus/severity เข้าใจได้ ไม่พึ่งสี และ critical message อ่านได้ |
| NOTIFY-AC15 | refresh/poll เหตุการณ์เดิม | ไม่สร้าง event ซ้ำ ไม่ spam toast |
| NOTIFY-AC16 | report/business event ภายหลังเปลี่ยน | event snapshot/version เดิมคงเดิมและแสดงเวลาที่เกิด ไม่อ้างเป็น live status |

ใช้ MariaDB/outbox concurrency checks และ UI locale/accessibility checks ที่เหมาะกับ Feature จริง การมี template/test plan ไม่เท่ากับทดสอบผ่าน

## 10. Dependencies และ Decisions

อ่าน [Shared Core](00-shared-core.md) — 37/38/39/45 และ [Menu access design](MENU-ACCESS-DESIGN.md) — route/API authorization
อ่าน [Authentication](02-authentication.md), [Company / Branch](03-company-branch.md) และไฟล์ source Business Model ของ event เท่านั้น

ต้องกำหนดก่อนทำ Feature:
- event-recipient matrix ที่อนุมัติจริง, thresholds, severity, allowed actions และ recipient permissions
- ภาษาเริ่มต้นและ fallback เมื่อ locale ไม่รองรับ การเลือกภาษาของ external delivery ถ้ามีภายหลัง
- retry limits/backoff/dead-letter owner, retention/PII, grouped inbox/dismiss policy
- mandatory operational vs optional marketing notifications และ opt-in/out หากเพิ่มช่องทางภายนอก
- event snapshot visibility เมื่อ recipient ถูกถอนสิทธิ์ ตาม data retention และ authorization policy จริง
- published template translations ต้องผ่าน review ของผู้รับผิดชอบ ห้ามเปลี่ยนข้อความทางธุรกิจจนสัญญาว่า payment/stock ผ่านแล้ว

Out of scope: runtime AI translation, external notification channels, template page builder, automatic workflow approvals และ feature development ของทั้ง 21 โมเดล

## 11. Prompt สำหรับออกแบบ

Mode: DISCOVERY_ONLY
Feature: Thai/English business notifications for [one authorized business event].
Read 00-shared-core.md, 19-notification.md and NOTIFICATION-I18N-DESIGN.md.
Read only the source business model, relevant Auth/Company contracts and menu access rules.
Preserve confirmed user scope and proposed delivery/template defaults separately.
Complete section 40; define EventCode, verified facts, recipient scope and actionable messages.
Provide matching th-TH/en title/body/action without leaking secrets or cross-company data.
Distinguish synchronous errors, committed business events and operational delivery failures.
Design versioned typed templates, current authorization, atomic outbox and duplicate-safe delivery.
Map affected NOTIFY rules and acceptance scenarios to tests; do not claim unrun tests passed.
Return schema/API/UI, Thai/English samples and decisions; do not implement application code.