# GarageX — Menu Management และสิทธิ์เข้าถึง — Design v1.0

วันที่: 2026-10-09
แหล่ง: คำขอผู้ใช้ให้เพิ่มการออกแบบ Menu ที่เพิ่ม ลบ แก้ไข และกำหนดสิทธิ์เข้าถึงได้
Confirmed scope: ออกแบบการจัดการเมนูและสิทธิ์เข้าถึง ไม่ใช่คำสั่งพัฒนา application
Proposed design: โครงข้อมูล พฤติกรรมลบ วิธีจัดสิทธิ์ Routes และ API ด้านล่างเป็นแบบออกแบบเริ่มต้น
เอกสารเสริม Master Prompt v2.17; ไม่เปลี่ยน version หรือกฎต้นฉบับ

## 1. ขอบเขตและเจ้าของ

Navigation เป็นเจ้าของเมนู ลำดับ เมนูแม่ สถานะ และการผูกเมนูกับ permission
Auth เป็นเจ้าของผู้ใช้ Role Permission และการให้สิทธิ์; Company เป็นเจ้าของ membership และ Company/Branch scope

ใช้ role/permission mechanism ที่มีอยู่ ไม่สร้างสิทธิ์ผู้ใช้หรือ role grants อีกชุดใน Navigation
เมนูอ้างหน้าจอที่มีอยู่ การเพิ่มเมนูไม่สร้างหน้าจอ API หรือ permission ใหม่อัตโนมัติ

## 2. หน้าจอจัดการเมนู

หน้าเดียวแสดงรายการแบบต้นไม้ พร้อมเพิ่ม แก้ไข ย้ายลำดับ เปิด–ปิด และลบตามสิทธิ์
ใช้ form/dialog แบบเรียบง่าย พร้อม Preview “เมนูของฉัน” ไม่ต้องใช้ลากวาง

| ข้อมูล | การใช้ |
| --- | --- |
| ชื่อเมนู | ข้อความแสดงผล ต้องไม่ว่าง |
| รหัสเมนู | key ไม่ซ้ำในบริษัท คงเดิมหลังสร้าง |
| ประเภท | กลุ่มเมนู / ลิงก์หน้าจอ |
| เมนูแม่ | เลือกกลุ่มในบริษัทเดียวกัน หรือระดับบนสุด |
| หน้าจอ | เลือก RouteKey จากรายการหน้าจอที่ระบบรองรับ |
| ไอคอน | ตัวเลือกจากชุดที่ระบบรองรับ ไม่รับ HTML/script |
| ลำดับ | ตำแหน่งภายในเมนูแม่เดียวกัน |
| เปิดใช้งาน | เปิด–ปิดการแสดงผล |
| สิทธิ์เข้าถึง | ลิงก์หน้าจอเลือก PermissionCode ที่มีจริงหนึ่งรายการ |

หน้าจอเลือกสิทธิ์แสดงรหัส/ชื่อสิทธิ์ และ Role ที่ได้รับสิทธิ์จาก Auth แบบอ่านอย่างเดียว
หากต้องเปลี่ยนว่า Role ใดได้รับ permission ให้ไปหน้าจอจัดสิทธิ์ของ Auth ด้วยสิทธิ์จัดการ role ที่แยกต่างหาก ไม่บันทึก grant ใหม่จาก form เมนู

มี loading/empty/validation/forbidden/conflict/success states; ปุ่มลบยืนยันชื่อเมนูและผลกระทบ
รองรับ Tailwind น้ำเงิน–ขาว มือถือ keyboard/focus และ label ตามหัวข้อ 45

## 3. กฎเพิ่ม แก้ไข และลบ

| Rule ID | กฎออกแบบ |
| --- | --- |
| MENU-001 | เพิ่ม/แก้/ลบเฉพาะผู้มี permission ของ action และ company scope ที่ถูกต้อง |
| MENU-002 | MenuCode ไม่ซ้ำใน CompanyId รวมรายการที่ถูก soft-delete; แก้ชื่อได้แต่ไม่เปลี่ยน identity/code หลังสร้าง |
| MENU-003 | ParentId ต้องเป็นกลุ่มเมนูในบริษัทเดียวกันและไม่ถูกลบ ห้าม parent เป็นตัวเอง วนกลับ หรือเป็นลูกหลานตน |
| MENU-004 | ลิงก์เลือก RouteKey จาก registry ของหน้าจอจริง ไม่รับ arbitrary URL, javascript URL หรือ HTML; หน้าจอที่ยังไม่พร้อมไม่แสดงเป็นลิงก์พร้อมใช้ |
| MENU-005 | กลุ่มไม่มี RouteKey/RequiredPermissionCode; ลิงก์ต้องมีทั้งสองอย่าง และ PermissionCode ต้องมีจริงตาม Auth contract |
| MENU-006 | เปลี่ยนเมนูแม่/ลำดับทำใน transaction เดียว ตรวจ cycle อีกครั้งภายใต้ concurrency; ลำดับเสมอกันแสดงด้วย stable MenuId |
| MENU-007 | เปิด–ปิดเมนูเปลี่ยนการแสดงผล ไม่เปลี่ยน business authorization หรือข้อมูลของโมเดลปลายทาง |
| MENU-008 | ลบแบบ soft-delete และเก็บ audit; กลุ่มที่มีลูกซึ่งยังไม่ถูกลบให้ reject ต้องย้ายหรือลบลูกก่อน ไม่ cascade ลบโดยเงียบ |
| MENU-009 | edit/delete/reorder ใช้ version check ป้องกันทับข้อมูลที่คนอื่นแก้ และคืน conflict ให้ผู้ใช้ reload |
| MENU-010 | การเปลี่ยนแปลงเก็บ actor, เวลา UTC, CompanyId, before/after และเหตุผลการลบ; scope มาจาก authenticated membership ไม่เชื่อ payload |
| MENU-011 | ลบ/ปิดเมนูไม่ลบ role/permission, route, business data หรือประวัติการใช้งาน |

การป้องกัน parent cycle ต้องครอบคลุมการย้ายพร้อมกัน เช่น A ใต้ B กับ B ใต้ A ไม่ใช่เพียงตรวจ tree ในหน้า UI

## 4. การแสดงผลและสิทธิ์เข้าถึง

| Rule ID | กฎออกแบบ |
| --- | --- |
| MENU-012 | ใช้ effective permissions จาก Auth หลังตรวจ membership และ branch context ของผู้ใช้จริง ห้ามเชื่อรายการ permission ที่ client ส่ง |
| MENU-013 | แสดงลิงก์เมื่อเมนู/บรรพบุรุษเปิด ไม่ถูกลบ มีหน้าจอ และผู้ใช้ผ่านทั้ง permission พื้นฐานของหน้าจอและ RequiredPermissionCode ของเมนู |
| MENU-014 | กลุ่มแสดงเมื่อมีลูกที่มองเห็นอย่างน้อยหนึ่งรายการ กลุ่มว่างซ่อน; การซ่อนลิงก์ไม่ให้มี action เปิดหน้าจอผ่านกลุ่มแทน |
| MENU-015 | เมื่อเปลี่ยนบริษัท/สาขาให้โหลดเมนูใหม่และ clear scoped client state; menu cache ต้องมี scope และ permission/menu revision หรือ invalidation ที่เหมาะสม |
| MENU-016 | เปลี่ยน role grants/menu bindings แล้ว invalidate menu cache หลัง commit และใช้ session/permission freshness policy ของ Auth |
| MENU-017 | การตั้งเมนูไม่เพิ่มสิทธิ์ที่ผู้ใช้ไม่มี และไม่ลด permission พื้นฐานของหน้าจอ; RequiredPermissionCode เป็นเงื่อนไขเพิ่มเติม |
| MENU-018 | เข้าผ่าน URL โดยตรงยังต้องผ่าน page/route guard และ backend API permission/scope; ไม่อาศัยการซ่อนเมนูเป็น security boundary |

แยก menu visibility จากการเพิกถอนสิทธิ์:
- ซ่อน/ลบเมนูทำให้ทางลัดหาย ผู้ใช้ที่ยังมีสิทธิ์หน้าจอและ API อาจเปิด route โดยตรงได้ตาม policy ของหน้าจอ
- ถ้าต้องห้ามเข้าหน้าจอจริง ให้เพิกถอน permission ใน Auth หรือแก้ authorization policy ของหน้าจอ ไม่ใช้ IsEnabled ของเมนูแทน
- ทุก API ที่หน้าจอใช้ต้องตรวจ action permission ของโมเดลตน เช่น ดูเมนูได้ไม่เท่ากับอนุมัติคืนเงินได้
- ห้าม privileged role มี implicit all-company bypass จากการตั้ง Menu

## 5. สิทธิ์จัดการ — Proposed permission codes

ใช้รหัสจริงของโปรเจกต์ถ้ามี ไม่สร้างชุดใหม่ซ้ำ

| Permission | Action |
| --- | --- |
| navigation.menus.read | ดู configuration/tree และแบบฟอร์ม |
| navigation.menus.create | เพิ่มเมนู |
| navigation.menus.update | แก้ไขชื่อ route permission parent ลำดับ และเปิด–ปิด |
| navigation.menus.delete | ลบเมนูแบบ soft-delete |

Endpoint เมนูของผู้ใช้ปัจจุบันใช้ authenticated membership และ effective permissions ไม่ต้องให้สิทธิ์อ่าน configuration แก่ทุกพนักงาน
form จัดการเมนูต้องมี read และ action permission ที่เกี่ยวข้อง; ตัว API ตรวจ action ของตน
การ assign role/permission grants ใช้ Auth administration permission เดิม ไม่ได้รวมอยู่ใน navigation.menus.update

ยังไม่กำหนดว่า Role ใดได้สิทธิ์จัดการจริง ต้องบันทึกใน Decision Log ตามผู้มีอำนาจ ไม่สร้าง admin bypass
ผู้มีสิทธิ์จัดการยังมีทางเข้าหน้าจอ management ผ่าน route ที่ถูกป้องกัน แม้ลิงก์เมนูถูกปิด; ไม่ใช้ special bypass เพื่อแก้ lockout

## 6. โครงข้อมูลขั้นต่ำ — Proposed schema

Menu:
MenuId, CompanyId, MenuCode, Name, Kind, ParentId,
RouteKey, IconKey, SortOrder, IsEnabled, RequiredPermissionCode,
Version, DeletedAtUtc, CreatedAtUtc, UpdatedAtUtc

- unique CompanyId + MenuCode; Parent FK ต้องรักษา company ownership
- index CompanyId + ParentId + IsEnabled + DeletedAtUtc + SortOrder ตาม query ที่ใช้จริง
- Version เป็น MariaDB-compatible concurrency strategy ไม่ใช้ SQL Server rowversion
- type/route/permission invariants ตรวจใน Application และ relational constraints ที่ทำได้
- company-scoped menu configuration สำหรับแบบเริ่มต้น; branch permissions ใช้บริบทปัจจุบันจาก Auth/Company
- ไม่เพิ่มตาราง user-menu grants; audit ใช้ shared append-only mechanism

Route registry ต้องแยก canonical screen permissions จาก Menu.RequiredPermissionCode ใช้ metadata ของระบบเดิมถ้ามี ไม่มี endpoint ให้ผู้ใช้แก้ permission พื้นฐานของ screen ผ่าน menu form

## 7. API outline — Proposed contracts

ปรับ route/error conventions ให้ตรงโปรเจกต์ที่มีอยู่

| Method / route | การทำงาน | Authorization |
| --- | --- | --- |
| GET /api/v1/navigation/me | tree ที่ผู้ใช้ปัจจุบันมองเห็น | authenticated membership + effective permissions |
| GET /api/v1/navigation/menus | configuration tree | navigation.menus.read + scope |
| GET /api/v1/navigation/menu-options | group parents, route/icon/permission catalog ที่อนุญาตใช้ | navigation.menus.read + scope; ข้อมูล grants อ่านผ่าน Auth contract |
| POST /api/v1/navigation/menus | เพิ่ม | navigation.menus.create + scope |
| PUT /api/v1/navigation/menus/{id} | แก้ property/parent/order/enabled/permission พร้อม Version | navigation.menus.update + scope |
| DELETE /api/v1/navigation/menus/{id} | soft-delete พร้อม Version และเหตุผล | navigation.menus.delete + scope |

ไม่เพิ่ม endpoint reorder แยกหาก update contract ครอบคลุมการย้ายแล้ว
ปฏิเสธ malformed/unknown permission/route, forbidden scope, duplicate code, parent cycle, group with children และ stale version ด้วย documented ProblemDetails error codes ตาม Shared Core
soft-delete ซ้ำไม่สร้าง business deletion event ซ้ำ; การตรวจ permission/scope ยังคงทำทุกครั้ง
related IDs ที่มาจากบริษัทอื่นไม่เปิดเผยรายละเอียดบริษัทนั้น

## 8. Integration references

| ใช้เมื่อ | อ่านเพิ่มเติม |
| --- | --- |
| session, effective permissions, revoke/refresh/cache | [Authentication](02-authentication.md) — หัวข้อ 37 และ [Shared Core](00-shared-core.md) — หัวข้อ 45 |
| membership และบริษัท/สาขาที่เลือก | [Company / Branch](03-company-branch.md) — หัวข้อ 15/37 |
| Navigation ownership และ cross-module contracts | [Menu Management](18-menu-management.md) — หัวข้อ 35 |
| UI scope/cache, responsive และ accessibility | [Shared Core](00-shared-core.md) — หัวข้อ 45 |

Navigation อ่าน Auth/Company ผ่าน contract ไม่เขียน role grants หรือ membership tables ข้าม Module
transaction สำหรับ mutation, audit และ revision อยู่ที่ Navigation use case; invalidation หลัง commit ใช้ recovery ที่เหมาะสมตามหัวข้อ 38

## 9. Acceptance plan — ยังไม่รันทดสอบ

| AC | กรณี | ผลคาดหวัง | Rules |
| --- | --- | --- | --- |
| MENU-AC01 | ผู้มีสิทธิ์เพิ่ม แก้ เปิด–ปิด และลบลิงก์ | tree และ preview เปลี่ยนตาม configuration/audit | 001,007–011 |
| MENU-AC02 | ไม่มี create/update/delete permission | UI actions และ direct API ปฏิเสธ ไม่เปลี่ยนข้อมูล | 001,018 |
| MENU-AC03 | ชื่อว่าง/route หรือ permission ไม่รู้จัก/URL script | ปฏิเสธและแสดง validation error | 004–005 |
| MENU-AC04 | menu code ซ้ำ หรือ company/parent คนละบริษัท | ปฏิเสธ ไม่รั่วข้อมูลข้ามบริษัท | 002–003,010 |
| MENU-AC05 | parent ตัวเอง/ลูกหลาน หรือสองคำสั่งย้ายทำ cycle พร้อมกัน | reject/conflict และ tree ไม่เป็นวง | 003,006 |
| MENU-AC06 | ผู้ใช้มีสิทธิ์เพียงบางหน้าจอ | me tree มีเฉพาะ eligible links/groups ไม่เห็นกลุ่มว่าง | 012–014 |
| MENU-AC07 | ปิด parent แต่ลูกเปิด หรือ parent ถูกลบ | descendant ไม่แสดง; delete group ที่ยังมีลูกต้องถูกบล็อก | 008,013 |
| MENU-AC08 | ลด required menu permission ให้คนทั่วไป | ยังเข้าไม่ได้ถ้า canonical screen/API permission ไม่ผ่าน | 017–018 |
| MENU-AC09 | เปิด route/API โดย URL ตรงโดยไม่มีสิทธิ์ | ถูกปฏิเสธที่ route/API ไม่ใช่แค่ไม่มีเมนู | 018 |
| MENU-AC10 | edit/delete/reorder พร้อมกันด้วย version เก่า | conflict ไม่ทับ mutation ของคนอื่น | 009 |
| MENU-AC11 | เปลี่ยน company/branch, grants หรือเมนู | ไม่ค้างเมนูบริษัทก่อนหน้า cache invalidate ตาม policy | 015–016 |
| MENU-AC12 | fault ก่อน commit หรือ delete ซ้ำ | mutation/audit rollback พร้อมกัน; ไม่สร้าง deletion event ซ้ำ | 010,หัวข้อ 7–8 |
| MENU-AC13 | ลบเมนูที่เคยแสดงอยู่ | role grants, route และ business data คงเดิม; audit สืบได้ | 011 |
| MENU-AC14 | หน้าจอจัดการบนมือถือ/keyboard | form/tree ใช้งานได้ มี focus, labels, error และ conflict states | หัวข้อ 2 |

Concurrency/FK/persistence tests ใช้ pinned MariaDB ตามกฎกลาง; ACL/route/API tests ต้องทดสอบ actual authorization ไม่ใช่เพียง snapshot เมนู

## 10. Decisions และขอบเขตที่ยังเปิด

- Role จริงที่จัดการได้ และผู้มีอำนาจ assign screen permission; ใช้สิทธิ์เดิมถ้ามี
- company-wide configuration เป็นแบบเริ่มต้นที่เสนอ; branch-specific menu overrides เพิ่มเมื่อขอบเขตต้องการ
- Auth freshness/session revoke timing ต้องมีหลักฐาน ไม่รับประกัน immediate revocation จากการเคลียร์ menu cache เพียงอย่างเดียว
- จำกัดจำนวน/ความลึก/ความยาวชื่อจาก UI และ query ที่ต้องรองรับก่อน implementation
- ชื่อหลายภาษา/restore deleted menu เป็นส่วนเพิ่มเติม ไม่สร้างโดยอัตโนมัติ

Out of scope: สร้างหน้าจอหรือ API ใหม่จากการเพิ่มเมนู, arbitrary external links, menu ACL แยกต่อผู้ใช้, page builder และ admin bypass

## 11. Prompt สำหรับออกแบบ

Mode: DISCOVERY_ONLY
Feature: Navigation menu CRUD and permission-controlled access.
Read 00-shared-core.md, 18-menu-management.md and MENU-ACCESS-DESIGN.md.
Read relevant Auth/Company contracts; reuse existing role/permission and route metadata.
User-confirmed scope is menu design; schema, API and deletion behavior remain design proposals.
Complete section 40; define company-scoped tree, lifecycle, cycle-safe mutation and concurrency.
Design create/edit/delete and permission selection in one management screen.
Keep effective grants in Auth and canonical screen/API authorization authoritative.
Map MENU-001–018 and MENU-AC01–14 to tests and record unresolved decisions.
Return schema/API/UI and test design; do not implement application code without an implementation request.