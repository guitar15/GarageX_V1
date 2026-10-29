# GarageX — CRM / Vehicle

Source: GarageX Master Prompt v2.17.

อ่าน [Shared Core](00-shared-core.md) ร่วมกับไฟล์นี้เสมอ

Owning module: CRM

ทำเฉพาะ Feature ที่ระบุ ข้อกำหนดข้ามโมเดลใช้ Contract ของ Module เจ้าของ ห้ามเริ่มโมเดลถัดไปอัตโนมัติ

## ข้อกำหนดเพิ่มเติม — Notification ไทย/อังกฤษ

เมื่อ Feature ต้องแสดงปัญหา ผลลัพธ์ หรือแจ้งผู้เกี่ยวข้อง ให้อ่าน [Notification ไทย/อังกฤษตาม Business Model](NOTIFICATION-I18N-DESIGN.md) เลือก template/event ของโมเดลนี้และภาษา UI ผู้ใช้ บอกเกิดอะไร ผลกระทบ และทำอะไรต่อจากข้อมูลที่ตรวจแล้ว

ใช้ stable error/event codes และ matching Thai/English templates ตรวจ scope/permission ของ recipient และ action ไม่ถือว่าอ่านข้อความแล้วเท่ากับทำรายการสำเร็จ ข้อกำหนดภาษาเป็นคำขอผู้ใช้ ส่วน channel/recipients/schema เป็นแบบเสนอ ไม่อนุญาตพัฒนาทุกโมเดลหรือส่งช่องทางภายนอกอัตโนมัติ

## แบบออกแบบเพิ่มเติม — CRM ลูกค้า

อ่าน [CRM ลูกค้า — Design v1.0](CRM-CUSTOMER-RULES.md) ตาม Feature ที่เกี่ยวข้อง ขอบเขตประเภทลูกค้า/ผู้ติดต่อ/ผู้ชำระ/ตรวจซ้ำ-รวม/ความเป็นส่วนตัวมาจากคำขอผู้ใช้ ส่วน schema/API/lifecycle/privacy policies เป็นข้อเสนอออกแบบ

เพิ่ม customer master/contacts/payers/duplicate merge/privacy แยกจาก Vehicle และ vehicle merge เดิม ไม่รวม owner/payer/consent จากการใช้ CustomerId ร่วมเอง

## แบบออกแบบเพิ่มเติม — Loyalty

อ่าน [Loyalty — Design v1.0](LOYALTY-RULES.md) เฉพาะ Feature รับ/แลก/ระดับ/หมดอายุ/คืนแต้ม/ข้ามสาขา ขอบเขตมาจากคำขอผู้ใช้ ส่วนอัตรา สูตร เงื่อนไข และผู้อนุมัติยังต้องเลือก

สมาชิกอ้าง customer identity/authorized linking; customer merge ไม่รวม point lots/tier/consent/grants อัตโนมัติ ต้องมี explicit Loyalty policy

## แบบออกแบบเพิ่มเติม — Excel Import

อ่าน [Excel Import — Design v1.0](EXCEL-IMPORT-RULES.md) เมื่อ Feature นำเข้าข้อมูล ใช้ template/schema/duplicate policy/mode ที่ owner รองรับ แม่แบบและค่า limits เป็นแบบเสนอ ยังไม่ใช่ไฟล์ .xlsx หรือการอนุมัติ financial migration

customer/contact/vehicle template ใช้ scoped declared keys/identity rules; duplicate similarity ไม่ auto-merge และต้องรักษา identifiers0หน้า/field privacy

## ข้อกำหนดจากต้นฉบับ
## 48. Vehicle Master Business Model — Proposal v1.0

Source: user-provided GarageX vehicle recording rules, dated 8 October 2026.
Status: ข้อเสนอสำหรับออกแบบและพัฒนาระบบ (Proposed).

Keep VEH-001–VEH-018 stable for traceability. This section supplements section 47's customer/vehicle relationships and snapshots. Incorporation does not approve VIN exceptions, permissions or other unresolved policies. CRM owns the vehicle master and related histories; WorkOrders owns service intake and issued-document snapshots.

### วัตถุประสงค์

กำหนดให้รถแต่ละคันมีข้อมูลหลักเพียงรายการเดียว และเชื่อมประวัติงานซ่อมทั้งหมดเข้ากับรถคันนั้น เพื่อป้องกันข้อมูลซ้ำและตรวจสอบประวัติย้อนหลังได้

### กฎธุรกิจ

| รหัส | กฎธุรกิจ | รายละเอียด |
| --- | --- | --- |
| VEH-001 | รหัสรถไม่ซ้ำ | ระบบสร้าง `VehicleId` อัตโนมัติ และไม่เปลี่ยนตลอดอายุข้อมูล |
| VEH-002 | ข้อมูลขั้นต่ำ | ต้องระบุลูกค้าที่นำรถเข้ารับบริการ ยี่ห้อ รุ่น และข้อมูลระบุตัวรถอย่างน้อยหนึ่งอย่าง ได้แก่ เลขตัวถังหรือทะเบียนพร้อมจังหวัด |
| VEH-003 | เลขตัวถังไม่ซ้ำ | หากระบุ VIN / Chassis No. ต้องตรวจสอบกับรถที่มีอยู่ก่อนบันทึก โดยตัดช่องว่างหัวท้ายและปรับตัวอักษรเป็นรูปแบบเดียวกัน |
| VEH-004 | ตรวจสอบรูปแบบเลขตัวถัง | รถที่ใช้ VIN มาตรฐานต้องมี 17 ตัวอักษร ส่วนรถเก่าหรือรถที่ใช้เลขตัวถังรูปแบบอื่นให้บันทึกได้พร้อมเหตุผล |
| VEH-005 | ตรวจสอบทะเบียน | สำหรับทะเบียนไทย ให้ใช้เลขทะเบียนร่วมกับจังหวัดในการตรวจสอบ หากพบซ้ำกับทะเบียนปัจจุบันของรถอีกคัน ต้องตรวจสอบและแก้ไขก่อนบันทึก |
| VEH-006 | รถยังไม่มีทะเบียน | บันทึกได้หากมีเลขตัวถัง พร้อมระบุสถานะ เช่น ยังไม่จดทะเบียนหรือป้ายแดง ห้ามใช้ทะเบียนสมมติเพื่อให้ผ่านการตรวจสอบ |
| VEH-007 | เปลี่ยนทะเบียนได้ | เมื่อเปลี่ยนทะเบียน ให้แก้ไขรถรายการเดิมและเก็บประวัติทะเบียนเก่า พร้อมวันที่มีผล ไม่สร้างรถใหม่ |
| VEH-008 | แยกเจ้าของกับผู้ติดต่อ | เจ้าของรถ ผู้ขับ ผู้ติดต่อ และผู้ชำระเงินสามารถเป็นคนละคนกันได้ และต้องระบุบทบาทให้ชัดเจน |
| VEH-009 | เปลี่ยนเจ้าของได้ | เก็บประวัติการเปลี่ยนเจ้าของและวันที่มีผล โดยเอกสารงานซ่อมเดิมยังคงอ้างอิงลูกค้าเดิม |
| VEH-010 | บันทึกเลขไมล์ทุกครั้งที่รับรถ | เลขไมล์ต้องไม่ติดลบ พร้อมหน่วยกิโลเมตรหรือไมล์ หากต่ำกว่าครั้งก่อน ต้องระบุเหตุผล เช่น เปลี่ยนมาตรวัดหรือแก้ไขข้อมูลผิด |
| VEH-011 | ใช้ข้อมูลมาตรฐาน | ยี่ห้อ รุ่น ประเภทรถ และประเภทพลังงานเลือกจากข้อมูลหลัก โดยรุ่นต้องสัมพันธ์กับยี่ห้อ |
| VEH-012 | รองรับรถหลายประเภท | รองรับน้ำมัน ดีเซล ไฮบริด และไฟฟ้า โดยไม่บังคับข้อมูลที่ไม่เกี่ยวข้อง เช่น ความจุกระบอกสูบของรถไฟฟ้า |
| VEH-013 | ตรวจสอบก่อนสร้างใหม่ | ค้นหาด้วยเลขตัวถังและทะเบียนก่อนเพิ่มรถ หากพบรถเดิมให้ใช้รายการเดิม |
| VEH-014 | ใช้ข้อมูลรถร่วมกันระหว่างสาขา | ภายในบริษัทเดียวกัน รถหนึ่งคันใช้ข้อมูลหลักเดียวกันทุกสาขา โดยจำกัดการเข้าถึงตามสิทธิ์ |
| VEH-015 | ห้ามลบรถที่มีประวัติใช้งาน | หากมีใบสั่งซ่อมหรือเอกสารอ้างอิงแล้ว ให้เปลี่ยนเป็นสถานะไม่ใช้งานแทนการลบ และยังเรียกดูประวัติได้ |
| VEH-016 | ควบคุมสิทธิ์แก้ไข | การแก้เลขตัวถัง เปลี่ยนเจ้าของ หรือรวมข้อมูลรถซ้ำ ต้องทำโดยผู้มีสิทธิ์และระบุเหตุผล |
| VEH-017 | เก็บประวัติการเปลี่ยนแปลง | บันทึกผู้แก้ไข วันเวลา ค่าเดิม ค่าใหม่ และเหตุผลสำหรับข้อมูลสำคัญ |
| VEH-018 | รักษาข้อมูลในเอกสารเดิม | การเปลี่ยนข้อมูลรถต้องไม่เปลี่ยนทะเบียน ชื่อลูกค้า หรือข้อมูลรถที่บันทึกไว้ในเอกสารที่ออกแล้วโดยอัตโนมัติ |

### ข้อมูลที่ควรจัดเก็บ

| กลุ่มข้อมูล | รายการ |
| --- | --- |
| ข้อมูลระบุตัวรถ | รหัสรถ เลขตัวถัง ทะเบียน จังหวัด สถานะทะเบียน |
| รายละเอียดรถ | ยี่ห้อ รุ่น รุ่นย่อย ปีรุ่น สี ประเภทรถ ประเภทพลังงาน |
| ข้อมูลทางเทคนิค | เลขเครื่องยนต์ ความจุเครื่องยนต์ และข้อมูลแบตเตอรี่ตามความเกี่ยวข้อง |
| ความสัมพันธ์กับลูกค้า | เจ้าของรถ ผู้ติดต่อ ผู้ขับ และช่วงวันที่มีผล |
| ข้อมูลเข้ารับบริการ | เลขไมล์ หน่วย วันที่บันทึก และใบสั่งซ่อมที่เกี่ยวข้อง |
| ข้อมูลควบคุม | สถานะใช้งาน ผู้สร้าง วันที่สร้าง ผู้แก้ไข และวันที่แก้ไข |

### เงื่อนไขตรวจรับหลัก

- รถเดิมกลับมาเข้ารับบริการ → ใช้รหัสรถเดิมและเพิ่มใบสั่งซ่อมใหม่
- พบเลขตัวถังซ้ำ → ไม่อนุญาตให้สร้างรถซ้ำ
- รถเปลี่ยนทะเบียนหรือเจ้าของ → ประวัติซ่อมยังอยู่กับรถคันเดิม
- เลขไมล์ลดลง → ต้องระบุเหตุผลก่อนบันทึก
- รถมีประวัติซ่อมแล้ว → ไม่สามารถลบข้อมูลรถออกจากระบบได้

### หมายเหตุก่อนพัฒนา

กฎข้างต้นเป็นข้อเสนอสำหรับออกแบบระบบ โดยเฉพาะข้อยกเว้นเลขตัวถังและสิทธิ์แก้ไข ควรยืนยันให้ตรงกับการทำงานของศูนย์บริการก่อนพัฒนา

### Design implications and open decisions

The following are implementation proposals derived from the rules, not additional approved business policies:

1. **Company scope:** model Vehicle as company-scoped, not a separate master per branch. Branch service history remains permission-scoped. A creating-branch field may be metadata, not the vehicle identity. Default the proposed duplicate-check boundary to CompanyId; confirm it before schema implementation. Do not introduce a cross-company vehicle registry or expose another company's customers/history without an explicit requirement.
2. **Database duplicate protection:** a pre-save lookup alone is not concurrency-safe. Design a unique constraint on the confirmed scope plus normalized non-empty chassis identifier, and a database-enforced representation for current registration uniqueness. Preserve original display values. Empty identifiers become null rather than fake placeholder strings. Validate the nullable/index design against the pinned MariaDB version.
3. **Normalization:** trim chassis input and use one consistent case as requested. Do not silently remove significant internal characters or reinterpret nonstandard identifiers. Define plate normalization, province keys, collation and any country/registration-type discriminator before implementation. Standard VIN length validation is not proof of vehicle authenticity; additional character/checksum rules need an explicit supported policy.
4. **Duplicate resolution:** matching chassis and plate to different records requires authorized investigation, not automatic merging. A match that the caller cannot view must route to an authorized resolution process without exposing restricted information. Inactive or merged records must be considered during duplicate detection; deactivation must not silently free an identity for reuse.
5. **Registration history:** keep effective dates and distinguish current registration from historical assignments. Changing a plate updates the same VehicleId atomically and preserves earlier registrations. Confirm retrospective changes, plate reuse by a different vehicle, temporary/red plates, future-dated changes and foreign registrations. Do not invent a current unique plate for an unregistered vehicle.
6. **Relationships:** use role-labelled customer relationships with effective dates; do not collapse owner, driver, contact, service customer and payer into one CustomerId. Confirm ownership-overlap/co-ownership policy. The service customer and payer on an issued document remain its own snapshots even after an ownership transfer.
7. **Odometer:** record original reading, unit, observation date, source job and actor. Compare equivalent units using a documented conversion before detecting a decrease; changing miles to kilometres must not create a false decrease. Define handling of backdated readings, meter replacement, corrected entries and simultaneous intake records. Require the stated reason for a genuine decrease and preserve correction history.
8. **Merge workflow:** authorized merge must preserve both original identifiers through a canonical-reference/alias strategy and audit. Do not overwrite issued-document snapshots, erase the source record, or silently reassign financial history. Define survivor selection, conflicting VIN/plate/ownership histories, reference handling, concurrency and recovery before implementing merge. VEH-001's stable identity must remain traceable.
9. **Deletion and access:** restrict referenced-record deletion at database and service levels. Inactive vehicles remain historically readable according to permissions. Confirm whether inactive vehicles can be selected for a new job and who may reactivate them. Vehicle visibility does not grant access to every branch's jobs or previous owners' personal information.
10. **MVP integration:** include vehicle search/reuse and authorized master creation before job intake. Once accepted, VEH-002 and BR-004 govern different operations: master creation versus service intake. An electric vehicle must not need an engine-capacity placeholder. Do not auto-populate odometer or approval evidence merely to satisfy validation.

### Suggested data responsibilities

| Record | Owner / responsibility |
| --- | --- |
| Vehicle | CRM: stable identity, CompanyId, technical attributes, active state and concurrency version |
| VehicleRegistrationHistory | CRM: current/historical registrations and effective periods |
| VehicleCustomerRelationship | CRM: role-labelled relationships and effective periods |
| VehicleIdentityAlias / MergeRecord | CRM: traceable duplicate consolidation, only after policy acceptance |
| ServiceIntake / OdometerObservation | WorkOrders: service observation linked to VehicleId, with CRM read contract as needed |
| Job vehicle/customer snapshot | WorkOrders: preserve issued-document historical values |
| Vehicle audit | Shared audit infrastructure with CRM-owned business event semantics |

These are proposed logical records, not mandatory table names or permission grants. Define referential constraints, tenant keys, indexes and history retention during design.

### Acceptance coverage after rule acceptance

| Rules | Scenario and expected result |
| --- | --- |
| VEH-001, 013, 014 | Same vehicle visits two authorized branches in one company: same VehicleId, separate branch-scoped jobs |
| VEH-002, 006 | Missing both chassis and complete plate/province is rejected; chassis-only unregistered vehicle is accepted without a fake plate |
| VEH-003 | Concurrent creates using equivalent normalized chassis: one master is created; the other receives a safe duplicate result |
| VEH-004, 016 | Nonstandard chassis follows the accepted exception/reason/permission policy; no silent bypass |
| VEH-005, 007 | Duplicate current plate/province is blocked; accepted plate change preserves VehicleId and dated history |
| VEH-008, 009, 018 | Owner, driver and payer may differ; ownership change does not rewrite old job/invoice snapshots |
| VEH-010 | Negative reading rejected; equivalent mile/km comparison is correct; actual decrease requires reason |
| VEH-011, 012 | Model from wrong brand is rejected; electric vehicle does not require irrelevant engine data |
| VEH-015 | Referenced vehicle cannot be deleted; deactivation retains authorized history access |
| VEH-016, 017 | Unauthorized identity edit/merge rejected; authorized change records old/new values, actor, timestamp and reason |
| VEH-014, 018 | Cross-company and unauthorized branch history remain inaccessible; master edits leave issued documents unchanged |

Also test transaction rollback for plate/owner changes, duplicate request handling, conflicting identifiers and relevant stale-version edits. Record unresolved policy-dependent cases as Blocked rather than fabricate a pass.

### Frontend scope

Use the Tailwind blue/white light theme from section 45. Provide search-before-create, vehicle detail, conditional fields by registration/energy type, owner/contact/driver/payer roles, dated registration and ownership history, odometer history with units and decrease reason, and authorized sensitive-edit actions. Limit displayed duplicate candidates and history to the caller's permissions. Do not display a merge action as functional until its policy and backend workflow are implemented.

### Ready-to-use discovery prompt

```text
Use GarageX Master Prompt v2.17. Mode: DISCOVERY_ONLY.
Analyze proposed VEH-001–VEH-018 in section 48 together with section 47.
Preserve proposal status and map accepted requirements to CRM/WorkOrders.
Design company-shared vehicle identity, concurrency-safe duplicate checks,
registration/ownership histories, service snapshots and unit-aware odometer
validation. Keep branch service-history permissions and company isolation.
Return schema/constraints, API/UI changes, acceptance tests by VEH ID and
open policies, especially VIN exceptions, merge and registration reuse.
Do not change application code or treat unresolved policies as approved.
```

## 55. ข้อยกเว้นเลขตัวถังและการรวมรถซ้ำ

วันที่จัดทำ: 8 ตุลาคม 2026
สถานะ: ข้อกำหนดการออกแบบระบบที่เสนอ เพื่อใช้เป็น Business Rules
ขอบเขต: ข้อมูลรถ เลขตัวถัง การตรวจรถซ้ำ และการรวมประวัติรถภายในกิจการ

หัวข้อนี้ขยายหัวข้อ 48 โดยยังไม่ถือว่าข้อยกเว้นและสิทธิ์รายกิจการได้รับอนุมัติให้ใช้งานจริง อ้างอิงกฎเดิมด้วย `48/VEH-xxx` และกฎเพิ่มเติมด้วย `55/VM-xxx` ไม่เปลี่ยนรหัสกฎเดิม

### 55.1 หลักการระบุตัวรถ

- `55/VM-001`: ใช้ `VehicleId` เป็นรหัสภายในที่คงเดิมเมื่อแก้ทะเบียนหรือเลขตัวถัง ทะเบียนไม่ใช่รหัสหลักและไม่ใช่หลักฐานเพียงอย่างเดียวสำหรับรวมรถ
- `55/VM-002`: เก็บ `ChassisNoRaw` ตามที่กรอก และ `ChassisNoNormalized` สำหรับค้นหา การเปลี่ยนเจ้าของต้องเก็บประวัติ ไม่สร้างรถใหม่อัตโนมัติ
- `55/VM-003`: การรวมรถไม่ใช่การรวมลูกค้า เจ้าของ ผู้ส่งซ่อม ผู้รับเอกสาร และผู้ชำระเงินยังอ้างอิงตามรายการเดิม

### 55.2 ข้อยกเว้นเลขตัวถัง

| กรณี | การทำงาน | เงื่อนไขควบคุม |
|---|---|---|
| VIN มาตรฐาน | ตรวจรูปแบบตามชุดกฎที่กำหนด | ไม่ผ่านต้องแก้ไขหรือส่งตรวจข้อยกเว้น |
| รถเก่าหรือรูปแบบอื่น | รองรับความยาวต่างจากมาตรฐาน | ระบุประเภท เหตุผล และหลักฐานเมื่อมี |
| ยังไม่ทราบ | ใช้ NULL และสถานะรอตรวจสอบ | ห้ามใช้ UNKNOWN, 0000 หรือ - แทนข้อมูล |
| อ่านไม่ชัดหรือชำรุด | ข้อมูลชั่วคราวพร้อมภาพหรือหมายเหตุ | ห้ามใช้เลขที่คาดเดายืนยันตัวรถ |
| เลขบนรถไม่ตรงเอกสาร | สถานะข้อมูลขัดแย้ง | ผู้มีสิทธิ์ตรวจสอบก่อนยืนยัน |
| แก้เลขภายหลัง | ผ่านกระบวนการตรวจสอบ | เก็บค่าเดิม ค่าใหม่ เหตุผล ผู้แก้ และผู้อนุมัติ |
| ตรงกับรถอื่น | แจ้งเตือนและแสดงเปรียบเทียบ | ห้ามสร้างรถยืนยันแล้วซ้ำหรือรวมอัตโนมัติ |

`55/VM-004`: ตัดช่องว่างหัวท้ายและปรับตัวพิมพ์ใหญ่ ส่วนช่องว่างภายในและเครื่องหมายให้กำหนดตามประเภทเลขตัวถัง ห้ามแทน O ด้วย 0 หรือ I ด้วย 1 อัตโนมัติ และต้องเก็บข้อมูลดิบไว้

`55/VM-005`: NULL ไม่ได้ยกเลิกข้อมูลขั้นต่ำของ `48/VEH-002` รถที่ไม่มีเลขตัวถังแต่มีทะเบียนและจังหวัดครบใช้เกณฑ์เดิมได้ ส่วนรถที่ไม่มีทั้งสองอย่างเป็นข้อมูลชั่วคราวที่ต้องกำหนดสิทธิ์และขอบเขตการใช้งานก่อนพัฒนา ห้ามเลื่อนเป็นข้อมูลยืนยันแล้วโดยเงียบ หรือใช้ทะเบียนสมมติหลบ `48/VEH-006`

### 55.3 การตรวจรถซ้ำ

| ข้อมูลตรงกัน | ผลตรวจ | การดำเนินการ |
|---|---|---|
| เลขตัวถังยืนยันแล้ว | มีโอกาสสูงว่าเป็นคันเดียวกัน | ตรวจหลักฐานและประวัติก่อนรวม |
| ทะเบียนและจังหวัด | รายการต้องสงสัย | ตรวจช่วงเวลาใช้ทะเบียนและเลขตัวถัง |
| เลขเครื่องยนต์ | ข้อมูลประกอบ | ตรวจประวัติเปลี่ยนเครื่องยนต์ |
| เจ้าของ ยี่ห้อ รุ่น สี | หลักฐานไม่เพียงพอ | เตือนแต่ไม่บังคับรวม |
| ทะเบียนตรงแต่เลขตัวถังยืนยันแล้วต่าง | ขัดแย้งหรือคนละคัน | หยุดรวมจนตรวจสอบและแก้ข้อขัดแย้ง |

`55/VM-006`: ตรวจทุกสาขาภายในกิจการเดียวกัน รวมข้อมูลไม่ใช้งานและรหัสที่เคยรวมแล้ว ห้ามรวมข้ามกิจการ การแสดงรายละเอียดรถที่พบต้องตรวจสิทธิ์สาขา ไม่เปิดเผยประวัติทั้งหมดเพียงเพราะค้นพบข้อมูลซ้ำ

### 55.4 ขั้นตอนรวมรถซ้ำ

1. เลือก `TargetVehicleId` ที่คงไว้และ `SourceVehicleId` ที่จะรวม
2. แสดงเลขตัวถัง ทะเบียน เจ้าของ เลขไมล์ งานซ่อม ประวัติบริการ แพ็กเกจ รับประกัน และจำนวนรายการที่ได้รับผลกระทบ
3. แก้ข้อขัดแย้งเป็นรายช่องตามหลักฐาน ห้ามใช้ค่าล่าสุดทับทุกช่อง
4. ตรวจเงื่อนไขและอนุมัติพร้อมเหตุผล ผู้ดำเนินการและผู้อนุมัติ เลขตัวถังยืนยันแล้วต่างกันต้องแก้ข้อขัดแย้งก่อน
5. รวมในธุรกรรมฐานข้อมูลเดียว ล็อกรายการ ป้องกันการรวมซ้อน และย้อนกลับทั้งหมดเมื่อผิดพลาด
6. เก็บต้นทางเป็น `Merged` พร้อม `MergedIntoVehicleId` ห้ามลบถาวร เปิดรหัสเดิมแล้วแสดงรถหลักและประวัติการรวมตามสิทธิ์

`55/VM-007`: ห้ามรวมเข้าตัวเอง อ้างอิงวนกลับ หรือรวมพร้อมกันจนปลายทางไม่แน่นอน ตรวจซ้ำภายในธุรกรรมก่อนยืนยัน การส่งคำสั่งซ้ำต้องได้ผลเดิม ไม่ย้ายประวัติหรือเพิ่มสิทธิ์ซ้ำ

### 55.5 การรักษาประวัติ

| ข้อมูล | กฎหลังรวม |
|---|---|
| งานซ่อมและบริการ | ค้นดูผ่านรถหลักได้และรักษาที่มาจากรหัสเดิม |
| เอกสารบัญชีและภาษีที่ออกแล้ว | คงเลขเอกสารและภาพข้อมูล ณ วันออก การแก้ใช้กระบวนการเอกสารแยก |
| เงินและการรับชำระ | ไม่คำนวณใหม่หรือสร้างธุรกรรมจากการรวม |
| เจ้าของ | คงช่วงเวลาที่มีผล ไม่แทนเจ้าของเอกสารเก่าด้วยเจ้าของปัจจุบัน |
| ทะเบียน | คงทะเบียน จังหวัด และช่วงเวลา |
| เลขไมล์ | คงทุกเหตุการณ์ตามวันที่ ไม่เลือกค่าสูงสุดเป็นค่าปัจจุบันอัตโนมัติ |
| แพ็กเกจและรับประกัน | ตรวจสิทธิ์ซ้ำจากที่มา ห้ามบวกสิทธิ์อัตโนมัติ |
| นัดหมายและงานเปิด | แจ้งรายการชนกันให้ผู้รับผิดชอบจัดการ ไม่ยกเลิกเอง |

`55/VM-008`: รถ Merged ไม่รับงานใหม่โดยตรง ระบบต้องตรวจสิทธิ์และใช้รถหลัก โดยยังรักษารหัสต้นทางในประวัติ การรวมไม่เปลี่ยน snapshot ตาม `48/VEH-018`

### 55.6 สิทธิ์และการย้อนรวม

- พนักงานสร้างข้อมูลชั่วคราวและเสนอรถซ้ำได้ตามสิทธิ์ ผู้ตรวจสอบที่ได้รับสิทธิ์ยืนยันเลขตัวถังและข้อยกเว้น
- การรวมจำกัดเฉพาะผู้ได้รับสิทธิ์ ต้องบันทึกเหตุผล ผู้ดำเนินการ ผู้อนุมัติ เวลา และข้อมูลก่อน–หลัง
- `55/VM-009`: การย้อนรวมเป็นกระบวนการแยกที่ต้องตรวจรายการเกิดภายหลัง หากระบุที่มาไม่ได้ ห้ามแยกคืนอัตโนมัติ ต้องแสดงรายการที่ต้องตรวจสอบก่อนอนุมัติ

### 55.7 ข้อมูลสำคัญ

| ฟิลด์ | ความหมาย |
|---|---|
| VehicleId | รหัสรถคงเดิม |
| ChassisNoRaw / ChassisNoNormalized | ค่าดิบและค่าค้นหา |
| ChassisType / VerificationStatus | ประเภทเลขและสถานะตรวจสอบ |
| ExceptionReason | เหตุผลข้อยกเว้น |
| VerifiedBy / VerifiedAt | ผู้ยืนยันและเวลา |
| SourceVehicleId / TargetVehicleId | ต้นทางและรถหลักในการรวม |
| MergedIntoVehicleId | รถหลักที่รายการเดิมอ้างอิง |
| MergeBatchId | ชุดการรวมสำหรับตรวจสอบย้อนหลัง |

แยกสถานะการยืนยันเลขตัวถังออกจากสถานะวงจรข้อมูลรถ เช่น Active, Inactive, Merged ชื่อสถานะเป็นข้อเสนอ ต้องออกแบบ transition และสิทธิ์ก่อนพัฒนา

### 55.8 ข้อกำหนดออกแบบและลำดับดำเนินงาน

1. ทำ Rule Traceability ของ VM-001–009 กับ VEH-001–018 และกำหนดนโยบายข้อมูลชั่วคราว ข้อยกเว้น ผู้อนุมัติ และการย้อนรวม โดยคงสถานะเป็นข้อเสนอจนได้รับยืนยัน
2. ออกแบบ uniqueness ระดับกิจการสำหรับตัวตนรถที่ยืนยันแล้ว พร้อม concurrency control ในฐานข้อมูล การคงเลขเดิมบนรายการ Merged ต้องใช้การอ้างอิงตัวตนรถหลักหรือวิธีเทียบเท่า ไม่ลบค่าดิบเพื่อหลบข้อบังคับ และไม่ปล่อยให้ยืนยันรถอิสระซ้ำได้
3. ออกแบบ preview และ approval ผูกกับรุ่นข้อมูล หากข้อมูลหรือรายการเกี่ยวข้องเปลี่ยนก่อนยืนยัน ต้องตรวจผลกระทบและอนุมัติใหม่ตามนโยบาย ไม่ใช้ preview เก่ารวมทันที
4. ออกแบบ alias/canonical resolution ที่คงที่มาของรายการและ snapshot เอกสารเดิม ไม่จำเป็นต้องเขียนทับ foreign key ทุกเอกสารเพื่อรวมประวัติ ตรวจสิทธิ์ก่อนอ่านและก่อนสร้างธุรกรรมเสมอ
5. ออกแบบ transaction สำหรับ source, target, alias, ผลแก้ข้อขัดแย้ง และ audit ใช้ลำดับล็อกที่แน่นอน ตรวจวงจรและข้อมูลรุ่นปัจจุบันซ้ำ ป้องกันการสร้างงานใหม่กับ source ระหว่างรวม
6. ใช้ idempotency ที่ผูกกิจการและคำขอ พร้อมตรวจ payload คำขอเดิมที่เปลี่ยนปลายทางต้องไม่ถูกถือว่าสำเร็จแบบเดิม การแจ้งเตือนหรืออัปเดตดัชนีภายนอกใช้กลไกหลัง commit ที่ส่งซ้ำได้โดยไม่เกิดผลซ้ำ
7. ออกแบบหน้าเปรียบเทียบและอนุมัติด้วย Tailwind ธีมน้ำเงิน–ขาว โทนสว่าง แสดงข้อขัดแย้ง ที่มา หลักฐาน และผลกระทบอย่างชัดเจน ไม่มีปุ่มรวมอัตโนมัติจากทะเบียนอย่างเดียว
8. จัดทำ migration และการตรวจข้อมูลเดิมก่อนบังคับ uniqueness ห้ามรวมข้อมูลจริงอัตโนมัติใน migration; จัดทำแบบทดสอบตามเกณฑ์ด้านล่างและรายงานผลก่อนประกาศพร้อมใช้งาน

### 55.9 เกณฑ์ยอมรับระบบ

- [ ] บันทึกเลขตัวถังที่ยังไม่ทราบเป็น NULL และสถานะรอตรวจสอบได้ ภายใต้กฎข้อมูลขั้นต่ำและข้อมูลชั่วคราว
- [ ] รองรับเลขตัวถังรูปแบบอื่นผ่านข้อยกเว้นที่ตรวจสอบได้
- [ ] ไม่แทนตัวอักษรที่คล้ายตัวเลขอัตโนมัติ
- [ ] ตรวจและแจ้งเลขตัวถังซ้ำภายในกิจการรวมทุกสาขา
- [ ] ไม่รวมรถจากทะเบียนเพียงอย่างเดียว
- [ ] ไม่รวมเมื่อเลขตัวถังที่ยืนยันแล้วยังมีข้อขัดแย้ง
- [ ] แสดงข้อมูลเปรียบเทียบและผลกระทบก่อนรวม
- [ ] ส่งคำสั่งรวมซ้ำแล้วไม่ย้ายข้อมูลหรือเพิ่มสิทธิ์ซ้ำ
- [ ] ป้องกันรวมเข้าตัวเองและการอ้างอิงวนกลับ
- [ ] รวมล้มเหลวแล้วข้อมูลทั้งหมดกลับสู่สถานะก่อนดำเนินการ
- [ ] รถ Merged ไม่รับงานใหม่โดยตรง ระบบใช้รถหลัก
- [ ] ประวัติบริการค้นดูได้และเอกสารเดิมไม่เปลี่ยนย้อนหลัง
- [ ] การรวมไม่สร้างยอดเงิน การชำระ หรือสิทธิ์แพ็กเกจเพิ่มอัตโนมัติ
- [ ] ตรวจเหตุผล ผู้ดำเนินการ ผู้อนุมัติ และข้อมูลก่อน–หลังได้
- [ ] การย้อนรวมที่ระบุที่มาของรายการภายหลังไม่ได้ต้องไม่ทำอัตโนมัติ

ทดสอบเพิ่มเติมในการพัฒนา: ยืนยันเลขตัวถังเดียวกันพร้อมกันสองสาขา, รวม A→B พร้อม B→A, รวม A→B พร้อม B→C, สร้างงานขณะรวม, แก้ข้อมูลหลัง preview, และคำขอข้ามกิจการ ต้องคงข้อบังคับและสิทธิ์ครบถ้วน

### 55.10 คำสั่งสำหรับรอบออกแบบ

```text
Design section 55 vehicle identity exceptions and duplicate-vehicle merging.
Map 55/VM-001–009 to section 48; preserve proposed-policy status.
Resolve temporary identity eligibility, confirmed uniqueness, canonical aliases,
version-bound approvals, transactional concurrency, idempotency and audit.
Preserve document snapshots, customer roles and original record provenance.
Never infer identity from registration alone or add financial/package value.
Return schema and workflow proposals, unresolved policy decisions, UI design,
migration approach and acceptance-test specifications before implementation.
Do not modify application code in this design round.
```

## Prompt สำหรับนำไปใช้

```text
Read prompts/business-models/00-shared-core.md and prompts/business-models/05-crm-vehicle.md.
Use the preserved GarageX Master Prompt v2.17 requirements.
Mode: [DISCOVERY_ONLY / IMPLEMENT; select one]
Business Model: CRM / Vehicle
Owning module: CRM
Feature: [one specific business outcome]
In scope: [authorized feature only]
Out of scope: [explicit exclusions]
Confirmed requirement sources: [documents/code/approved decisions]
Open decisions: [unresolved business policies; never invent approval]
Acceptance criteria: [Given / When / Then]
Inspect existing code and applicable dependencies. Complete section 40.
For model imports, read EXCEL-IMPORT-RULES.md and resolve POLICY-14: exact template columns, duplicate handling, commit unit, revalidation and result evidence.
For membership/earn/redeem/tier/expiry/return/cross-branch points features, read LOYALTY-RULES.md and resolve POLICY-13 without inventing rates or approval.
For customer/contact/payer/duplicate-merge/privacy features, read CRM-CUSTOMER-RULES.md and preserve owner-module history and scope.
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