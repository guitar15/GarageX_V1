# GarageX — Back-office Policy Configuration — Design v1.0

วันที่: 2026-10-09
Confirmed requirement: ผู้ใช้เพิ่ม/แก้ไขการตั้งค่านโยบายบัญชี ภาษี ส่วนลด เครดิต และผู้อนุมัติจาก Master Data ของ Back office ได้
Design Requirements: contracts/lifecycle/validation ด้านล่าง ส่วนค่าจริง สูตรที่เลือก และผู้มีอำนาจยัง Pending ตาม [Decision register](BUSINESS-POLICY-DECISIONS.md)
เอกสารนี้เพิ่ม requirement สำหรับ implementation; workspace ปัจจุบันมีเอกสาร ยังไม่มี application/backend ที่นำไปใช้งานจริง
อ่าน [Admin Master Data](ADMIN-MASTER-DATA-RULES.md) และ [Shared Core](00-shared-core.md) ร่วมกัน

## ขอบเขตและเมนูหลังบ้าน

Master Data → นโยบายธุรกิจ → บัญชี / ภาษี / ส่วนลด / เครดิต / สายอนุมัติ
แต่ละหน้ามีรายการ ค้นหา scope/status/effective date, เพิ่มแบบร่าง, แก้ไข, ดูตัวอย่างผลคำนวณ, ตรวจความพร้อม, ส่งอนุมัติ, ตั้งเวลาเปิดใช้, ปิดใช้ และประวัติ
ซ่อน technical identifiers จาก flow หลัก ใช้ชื่อที่เข้าใจง่ายและแสดงเหตุผลเมื่อเผยแพร่ไม่ได้
Admin ประสาน UI ผ่าน owning module APIs ไม่เขียนตารางบัญชี/ภาษี/เครดิตข้ามโมเดลโดยตรง

| ประเภท | เจ้าของ | ข้อมูลที่เพิ่ม/กำหนดได้ |
| --- | --- | --- |
| บัญชี | Accounting | ผังบัญชี, business-event → debit/credit mappings, dimension, rounding, recognition/period controls และ supported costing/WIP strategy พร้อม parameters |
| ภาษี | Tax | ประเภท/เขตที่ใช้, tax rule reference, rates, inclusive/exclusive, effective dates, calculation/rounding, document applicability และหลักฐานผู้ตรวจสอบ |
| ส่วนลด | Pricing/Promotion owner ตาม contract ของระบบ | บาท/เปอร์เซ็นต์/ราคาพิเศษ, eligible items/branches, basis/caps/minimum/margin/stacking และ approval threshold; ใช้ owner เดียวกับ POS/CMS |
| เครดิต | Billing/Receivables | payment terms, credit limit/currency, exposure basis, aging/hold rules, exceptions และ delegation; overrides รายลูกค้าต้องมี scope/precedence ชัดเจน |
| ผู้อนุมัติ | Authorization/Approval owner ตาม architecture | event/type/amount range/currency/scope, approval steps, eligible users/roles, quorum/order, delegation window, fallback และ self-approval policy |

รูปแบบราคา/สูตรที่ engine รองรับเลือกจากรายการที่ validation ได้ พร้อม field สำหรับ parameters ไม่ให้กรอก SQL, JavaScript, C# หรือ expression ที่รันอิสระ
สูตรใหม่ที่ engine ยังไม่รองรับเป็น implementation change ไม่อ้างว่าเพิ่มทุกสูตรได้จาก Master Data โดยไม่แก้ code

## กฎควบคุม

- CONFIG-001: ผู้มีสิทธิ์สร้าง/แก้ draft ได้ แยก permission View/Create/Edit/Submit/Approve/Activate/Deactivate/Audit ตามชนิดและ Company/Branch scope; backend ตรวจทุก action
- CONFIG-002: การเลือก approver/role ไม่ทำให้ได้สิทธิ์เพิ่ม ผู้เลือกต้องมีอำนาจจัดการภายใน scope และผู้ถูกเลือกต้อง active/eligible ตาม Auth
- CONFIG-003: policy มี stable identity, revision, status, effective start/end, scope, supported strategy/parameters, author และ approval/audit references
- CONFIG-004: lifecycle Draft → Pending approval → Approved/Scheduled → Active → Superseded/Inactive; Reject กลับ draft พร้อมเหตุผล แก้หลัง submit ต้องทำให้ approval เดิมใช้ไม่ได้
- CONFIG-005: Active เป็น revision ที่ immutable การแก้สร้าง revision ใหม่; การเผยแพร่ต้องผ่าน validation และผู้มีอำนาจที่ตั้งไว้จริง
- CONFIG-006: ห้ามลดเกณฑ์อนุมัติ/เปลี่ยนสายอนุมัติแล้วอนุมัติตัวเองเพื่อ bypass; ใช้นโยบายควบคุมที่มีผลก่อนการเปลี่ยน พร้อม separation-of-duties ตาม policy ที่ยืนยัน
- CONFIG-007: การตั้ง approver ครั้งแรกต้องใช้ bootstrap authority ที่ได้รับมอบหมายจากผู้มีอำนาจจริง มี audit และ credential identity; AI ห้ามสมมติชื่อผู้อนุมัติหรือเปิดสิทธิ์ให้ผู้ใช้ทุกคน
- CONFIG-008: selection ต้อง deterministic ตาม company/branch/type/currency/effective time; ปฏิเสธ overlapping/ambiguous policies และแสดง policy ที่ชนะเมื่อมี customer/branch override
- CONFIG-009: วันมีผลเลือกตาม business event ของ owner ที่ยืนยัน เช่น sale confirmation หรือ tax point ไม่ใช้วันที่ปัจจุบันแทนทุกธุรกรรม; UI แสดง Asia/Bangkok พร้อม timestamp convention ที่ยืนยัน
- CONFIG-010: ถ้าไม่มี valid policy หรือ required approver ให้หยุดเฉพาะธุรกรรมที่ต้องใช้พร้อมข้อความแก้ไขได้ ห้าม fallback เป็นภาษี0/ส่วนลดอิสระ/เครดิตไม่จำกัด/auto approve
- CONFIG-011: simulator แสดง input, scope/date, selected revision, calculation steps/rounding และ output พร้อม worked examples; ไม่โพสต์บัญชี ตัดสต็อก หรือบันทึกขายจริง
- CONFIG-012: server ตรวจ field types/ranges/currency/precision, required evidence, references และ conditions ก่อน save/approve/activate; tax rates และ formulas เป็นค่าที่ผู้มีอำนาจตรวจแล้ว ไม่ใส่ default ที่ AI รับรองเอง
- CONFIG-013: mapping บัญชีต้องอ้างบัญชีที่อนุญาตและตรวจ debit=credit ตาม currency/rounding; ห้ามเปิดใช้ mapping ที่ขาด event/บัญชีบังคับหรือแทรก expression ที่ไม่รองรับ
- CONFIG-014: เมื่อยืนยันธุรกรรม ตรวจ policy eligibility/version อีกครั้งใน consistency boundary ของ owner พร้อมบันทึก policy ID/revision/calculation snapshot; stale preview ต้อง revalidate และแจ้งผลต่าง
- CONFIG-015: เอกสารที่ confirmed/posted แล้วคง snapshot เดิม การเปลี่ยน policy ไม่คำนวณย้อนหลังอัตโนมัติ; correction/reversal/return ใช้ owner rules และ linkage ของต้นทาง
- CONFIG-016: request อนุมัติบันทึก route/policy revision และ eligible authority evidence; คนถูกถอนสิทธิ์ไม่อนุมัติต่อด้วย snapshot เก่า งานค้างเปลี่ยนผู้อนุมัติผ่าน audited reassignment ไม่ silently migrate
- CONFIG-017: publish/activate ใช้ optimistic concurrency และ idempotency ป้องกัน double activation; cache invalidation ต้องไม่ทำให้ confirm ใช้ policy เก่าที่หมดสิทธิ์
- CONFIG-018: ปิดใช้แยกจาก revoke ตามเหตุ/เวลาและผลต่องานค้าง; policy ที่ถูกอ้างอิงห้ามลบถาวร รักษาประวัติและป้องกัน cascade ลบธุรกรรม
- CONFIG-019: audit เก็บ actor/time/reason/before-after/approval/source evidence โดยไม่เปิดเผยข้อมูลลับ; export/import policy ผ่าน owner validation ไม่ bypass approval
- CONFIG-020: UI มี TH/EN errors ตาม Notification design เช่น POLICY_MISSING, POLICY_CONFLICT, APPROVER_UNAVAILABLE, POLICY_CHANGED; บอกสิ่งที่ต้องแก้และไม่เปิดเผยข้อมูลนอก scope

## Contract ที่ implementation ต้องกำหนด

ใช้ existing APIs หากมี operation เทียบเท่า ไม่สร้าง endpoint ซ้ำโดยไม่จำเป็น
Owner รองรับ List/Get revisions, CreateDraft, UpdateDraft(expectedVersion), Validate/Simulate, Submit, Approve/Reject, Activate/Schedule และ Deactivate ตาม permission
runtime consumers ใช้ ResolveApplicablePolicy(scope, businessEvent, effectiveTime, context) และ owner-authorized Confirm operation พร้อม revision/snapshot/idempotency ไม่รับ policy payload จาก client แล้วเชื่อทันที
API route/schema จริงต้องออกแบบจาก codebase ที่มี ไม่ถือว่าชื่อ operation ในเอกสารเป็น API ที่สร้างแล้ว

## Decision ที่ยังต้องยืนยัน

POLICY-01..05: actual supported strategies/parameters, mapping/rates/limits/rounding และ applicability ตาม owner
POLICY-17: actual approver identities/authority, self-approval/quorum/delegation, override precedence, pending-request reassignment, bootstrap และ effective-date semantics
ผู้ใช้ยืนยันความสามารถในการตั้งค่าจากหลังบ้านแล้ว ไม่เท่ากับยืนยันค่าเริ่มต้นทางการเงิน/ภาษีหรือให้ใครมีอำนาจอนุมัติ

## Acceptance plan — ยังไม่ได้รัน

- CONFIG-AC01: ผู้มีสิทธิ์เพิ่ม draft และจำลองผลได้โดยไม่มี business side effects
- CONFIG-AC02: ผู้ไม่มี permission หรืออยู่นอก Company/Branch เรียก API ตรงแล้วถูกปฏิเสธ
- CONFIG-AC03: invalid rate/strategy/reference/unbalanced mapping หรือ overlapping scope/time เปิดใช้ไม่ได้
- CONFIG-AC04: ผู้เขียนเปลี่ยน approver แล้วอนุมัติตัวเองข้าม governing policy ไม่ได้
- CONFIG-AC05: approved revision ที่ถูกแก้ต้องผ่าน approval ใหม่ ไม่ใช้หลักฐานอนุมัติเดิม
- CONFIG-AC06: activation ตามเวลาทำให้ transaction ใหม่ใช้ revision ใหม่ ขณะที่ bill/journal เก่าคง snapshot
- CONFIG-AC07: policy เปลี่ยนระหว่าง preview/confirm ต้อง revalidate และไม่ silently เปลี่ยนยอดยืนยัน
- CONFIG-AC08: missing policy/approver ทำรายการที่ต้องพึ่งพาไม่ได้ พร้อม TH/EN action message
- CONFIG-AC09: double publish/concurrent activation ไม่สร้าง active revisions ที่ขัดกัน
- CONFIG-AC10: revoked approver ใช้ pending request เก่าอนุมัติไม่ได้ และ reassignment มี audit
- CONFIG-AC11: refund/reversal อ้าง original policy ตาม owner rules และไม่มี automatic historic recompute
- CONFIG-AC12: referenced policy ลบถาวรไม่ได้; source-validated import ไม่ bypass approval
- CONFIG-AC13: scope/customer override resolution deterministic พร้อม evidence และ currency ที่ถูกต้อง
- CONFIG-AC14: unsupported executable formula ถูกปฏิเสธ ไม่รัน code จากช่อง Master Data