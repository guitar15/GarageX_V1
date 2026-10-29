# คู่มืออ่านโค้ด GarageX

เอกสารนี้อธิบายโค้ดที่ทีมแก้ไขเองใน `src/GarageX.Api`, `frontend/garagex-web/src`, `tests` และ `scripts` แต่ละไฟล์มีคอมเมนต์ `File role` บอกบทบาท และฟังก์ชันหลักมีคอมเมนต์เหนือ declaration เพื่อดูหน้าที่ขณะเปิดไฟล์ ไฟล์ใน `bin`, `obj`, `node_modules`, Vite assets และ EF migration ที่สร้างอัตโนมัติไม่ควรแก้คอมเมนต์โดยตรง

## เริ่มอ่านจากตรงไหน

```text
Browser UI (main.ts)
  → api.ts แนบ session/สาขา/CSRF
  → Program.cs middleware และ route ของโมดูลเจ้าของ
  → ScopeService ตรวจบริษัท สาขา และสิทธิ์
  → โมดูลตรวจข้อมูลและเปลี่ยนสถานะที่ตนเป็นเจ้าของ
  → AppDbContext บันทึก MariaDB และ AuditEntry
  → UI โหลดข้อมูลใหม่และแสดงผลไทย/อังกฤษ
```

`Program.cs` ลงทะเบียนบริการ ความปลอดภัย middleware, routes และ health checks ส่วน `AppDbContext.OnModelCreating` ประกอบ schema จากแต่ละโมดูลเข้าฐานข้อมูลเดียวกัน การมี draft endpoint หมายถึงจัดการข้อมูลร่างได้ ไม่ได้แปลว่าเผยแพร่หรือใช้ในธุรกรรมเงินจริงแล้ว

## Backend ตามเจ้าของข้อมูล

| โฟลเดอร์ / จุดเริ่ม | หน้าที่และฟังก์ชันที่ควรอ่าน |
| --- | --- |
| `Infrastructure` | `AppDbContext.OnModelCreating` ประกอบ EF model; `DraftEndpoints.MapDraftEndpoints` สร้าง CRUD แบบร่างที่ตรวจ scope; `DraftRecord.ConfigureDraft` ตั้งฟิลด์/ดัชนีร่วม; `MasterValidation` รวมการตรวจค่าที่ใช้ซ้ำ; `ApiError` และ `SafeExceptionHandler` คืนข้อผิดพลาดที่ไม่เปิดเผยข้อมูลภายใน; `DatabaseReadinessCheck` ตรวจฐานข้อมูล |
| `Auth` | `AuthEndpoints.MapAuthEndpoints` ดู login/refresh/logout; `SessionService` สร้าง ตรวจ หมุน token ตั้ง cookie และ audit; `CustomPermissions.Effective` รวมสิทธิ์จาก role; `AuthRegistration.AddGarageXAuth` ลงทะเบียนบริการความปลอดภัย |
| `Company` | `ScopeService.Require` เป็นด่านบังคับบริษัท/สาขา/สิทธิ์; `LockCompany` ช่วย serialize การแก้ข้อมูล; `CompanyEndpoints` จัดการผู้ใช้และสาขา; `CompanyModels` และ `CompanyProfile` กำหนด schema/ข้อมูลโปรไฟล์ |
| `Crm` | `Customer` ตรวจ/บันทึกลูกค้าและหาข้อมูลซ้ำ; `Vehicles.Snapshot` เก็บข้อมูลรถสำหรับงานที่อ้างอิง; `MasterData` ดูยี่ห้อ รุ่น ประเภทพลังงานและผู้ติดต่อ |
| `Service` | `ServiceCatalog.RequestSnapshots` เก็บรายการบริการที่อ้างอิง ณ เวลารับงาน; `ServiceCatalog.Save` ตรวจและบันทึก catalog; `ServicePriceSimulation.Map` คำนวณตัวอย่าง/แสดง blocker แบบอ่านอย่างเดียว |
| `WorkOrders` | `Intake.Save` เปิด/แก้ใบงาน, `SetSnapshots` ตรึงรายการบริการ, `Event` เก็บประวัติ, `Receive` รับรถ; `Estimates` จัดการใบเสนอราคาแบบมีรุ่น; `CustomerAcceptance` บันทึกหลักฐานที่ลูกค้าเลือกรายการ; `WorkReadiness.Read` บอกเงื่อนไขที่ยังขาด |
| `Inventory` | `MasterData` จัดการหน่วย สินค้า คลัง ที่เก็บและอัตราแปลง; `StockCounts` บันทึกผลสังเกตจากการตรวจนับ โดยยังไม่ปรับยอดคงเหลือ |
| `Purchasing` | `MasterData` ดูข้อมูลผู้ขายและเงื่อนไขผู้ขายแบบร่าง |
| `Billing`, `Tax`, `Accounting`, `Pricing`, `Approvals` | `Configure` กำหนด schema draft; `Map` เปิด API เฉพาะส่วนที่มีสัญญาแล้ว; `BillingReadiness` และ approval readiness รายงานเหตุผลที่ยังทำ flow จริงไม่ได้ ค่าภาษี ผังบัญชี วงเงิน และผู้อนุมัติจริงยัง Pending |
| `Hr` | `MasterData` ดูแผนก ตำแหน่ง ทักษะ ปฏิทินและกะ; `Employees` ดูข้อมูลพนักงานและขอบเขตสาขา |
| `Cms`, `Loyalty`, `Navigation` | ดูร่างเนื้อหา/โปรโมชัน ข้อมูลสมาชิก และเมนู; `MenuManagement.AncestorsEnabled` ตรวจสาย parent, `CanOpen` ตรวจปลายทางที่เปิดได้ |
| `Import` | `MasterImport.Map` เปิด download/preview/confirm; `ParseAndValidate` ตรวจไฟล์และข้อมูล; `ValidateRow` ตรวจ rule เจ้าของ; `AddDraft` เตรียมบันทึกทั้งชุด ดู [คู่มือ Import](MASTER-IMPORT-CODE-GUIDE.md) สำหรับทุกฟังก์ชัน |

ชื่อฟังก์ชันที่ซ้ำกันในแต่ละโมดูลมีความหมายคงที่: `Configure` กำหนด EF schema, `Map` ลงทะเบียน API, `Find` ค้น record ใน scope, `Save` ตรวจและบันทึกพร้อม version/audit ตาม owner ส่วน handler ที่อยู่ภายใน `Map` จะเป็นจุดตรวจ HTTP input และคืน response

## Frontend

| ไฟล์ / ฟังก์ชัน | หน้าที่ |
| --- | --- |
| `main.ts` | `start` ตั้ง event handlers, `loadMe` โหลดตัวตน, `loadPage` โหลดข้อมูลตาม route, `render` วาด shell, `content` เลือกหน้าจอ, `navigation` วาดเมนู, `canRead/canWrite` คุมการแสดง UI ตามสิทธิ์, `resetPage` ล้าง state เมื่อเปลี่ยนหน้า |
| `api.ts` | `request` ส่ง JSON API พร้อมสาขา/CSRF และจัดการ refresh/error; `importRequest` รองรับ multipart และดาวน์โหลดไฟล์; `setBranch` เปลี่ยน scope ของคำขอถัดไป |
| `design.ts`, `style.css`, `navigation-groups.ts` | ไอคอน/wordmark, รูปแบบ responsive และการจัดเมนูชั้นแรกตามสิทธิ์ |
| `i18n.ts`, `master-i18n.ts`, `intake-i18n.ts` | ข้อความภาษาไทย/อังกฤษของ shell และฟอร์ม |
| `owner-masters.ts`, `management.ts`, `reference-picker.ts` | นิยามฟิลด์ตาม owner, หน้าบริหารจัดการ และ dialog ค้นข้อมูลอ้างอิง |
| `intake.ts`, `estimates.ts`, `work-readiness.ts` | รับรถ/ใบงาน บันทึกใบเสนอราคา หลักฐานลูกค้า และแสดง readiness ของงาน |
| `master-import.ts` | เลือกแม่แบบ/ไฟล์ แสดงผลตรวจ และยืนยันนำเข้า ดู [คู่มือ Import](MASTER-IMPORT-CODE-GUIDE.md) |
| `stock-counts.ts`, `service-price-simulation.ts` | บันทึก observation ตรวจนับ และดูผลจำลองราคาบริการ |
| `billing-flow.ts`, `approval-readiness.ts`, `cms-workspace.ts` | แสดงขั้นตอนที่ยังติด blocker และลิงก์ draft ที่มีสิทธิ์ ไม่เปิดปุ่มธุรกรรมจริง |
| `dashboard.ts` | การ์ดและทางลัดที่กรองตามสิทธิ์ พร้อมสถานะข้อมูลที่ยังไม่มี |
| `demo-engine.ts`, `demo-workspace.ts`, `pos-keypad.ts` | flow และ POS ข้อมูลสมมติในหน่วยความจำ รีโหลดหรือเปลี่ยน scope แล้วเริ่มใหม่ ไม่ส่งธุรกรรมจริงไป API |

ฟังก์ชันหน้าจอชื่อ `*Content` มีหน้าที่สร้าง HTML จาก state ที่มีอยู่; `load*` ดึงข้อมูลจาก API; `reset*` ล้าง state ของหน้า; `*Action`, `*Click`, `*Submit` รับการกระทำของผู้ใช้และตรวจเงื่อนไขก่อนเรียก API ค่าแสดงผลจากผู้ใช้ถูก escape ก่อนแทรก HTML

## Tests และสคริปต์

`tests/GarageX.UnitTests` ตรวจ logic ที่ไม่ต้องใช้ฐานข้อมูล ส่วน `tests/GarageX.IntegrationTests/SecurityApp.cs` เป็น test host และฐานข้อมูล MariaDB ที่สร้างชื่อ `garagex_test_*` บน loopback เท่านั้น ชุด integration ตรวจ scope, security, draft, import, work order และ gate ที่ยังปิดการทำธุรกรรมจริง `tests/frontend/*.test.cjs` ตรวจการแสดงผลและ demo state โดยไม่ใช่ browser acceptance test

`scripts/Verify.ps1` รัน restore แบบ locked, Release build, backend tests, frontend assertions และ TypeScript/Vite build; ใช้ `-RequireDatabase` เมื่อกำหนด `GARAGEX_TEST_CONNECTION` แล้ว `Start-LocalDatabase.ps1` จัดฐานข้อมูล local, `Update-LocalDatabase.ps1` เป็นขั้นตอน migration แบบตั้งใจ, `Build-App.ps1` สร้าง artifact และ `Start-App.ps1`/`Start-Api.ps1` ใช้เปิดระบบ local ดูคำสั่งและผลรอบล่าสุดใน [PROGRESS.md](PROGRESS.md)

คอมเมนต์อธิบายสิ่งที่โค้ดทำอยู่ในปัจจุบัน ไม่ใช่การยืนยันว่าข้อเสนอใน prompt ได้รับอนุมัติหรือว่าระบบพร้อม production
