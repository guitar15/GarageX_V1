# GarageX — Authentication Lifecycle — Design v1.0

วันที่: 2026-10-09
แหล่ง: คำขอผู้ใช้ให้เติมสร้าง/เชิญผู้ใช้ กู้รหัสผ่าน ปิดบัญชี อายุเซสชัน และล็อกบัญชี
Confirmed scope: ออกแบบ Authentication lifecycle ทั้งหกเรื่อง
Proposed design: states, APIs, token/session policies และ permissions ด้านล่าง
เป็นเอกสารเสริม Master Prompt v2.17 ยังไม่ใช่ implementation

## 1. เจ้าของและหลักร่วม

Auth owns identity/password/security state, invitations, recovery challenges และ sessions
Company owns company/branch memberships; permission grants ใช้ Auth mechanism เดิม
HR owns employment/offboarding source; พนักงานไม่เท่ากับบัญชีผู้ใช้ ไม่ลบ employment เพราะปิด login
ใช้ identity/password/token components ที่โปรเจกต์ใช้อยู่ ไม่สร้าง hashing หรือ cryptography เอง

## 2. สถานะบัญชีและหน้าจอ

แยก AccountStatus: PendingActivation / Active / Disabled / Closed
แยก InvitationStatus: Pending / Accepted / Expired / Revoked
Temporary lock ใช้ LockedUntilUtc และ failed-attempt state ไม่แทน status ของ employment
Session มี Active / Revoked / Expired และ refresh rotation history ของตัวเอง

| หน้าจอ | การทำงาน |
| --- | --- |
| ผู้ใช้ | ค้นหา ดูสถานะ สร้าง/เชิญ จัด memberships และ role grants ตาม permission |
| รับคำเชิญ/เริ่มใช้งาน | ตรวจ invitation, ยืนยัน identity และตั้งรหัสผ่านตาม flow ที่เลือก |
| เข้าสู่ระบบ/ลืมรหัสผ่าน | ข้อความกลางไทย/อังกฤษ ไม่เปิดเผยว่าบัญชีใดมีอยู่ |
| ตั้งรหัสผ่านใหม่ | challenge อายุจำกัด ใช้ได้ครั้งเดียว ไม่ login อัตโนมัติ |
| เซสชันของฉัน | ดูข้อมูล session ของตน logout session นี้/อุปกรณ์อื่นตาม policy |
| ปิดใช้งาน/ปิดบัญชี/ปลดล็อก | action ผู้มีสิทธิ์ พร้อมเหตุผล ผลกระทบ และ audit |

ใช้ Tailwind/accessibility ตาม 45 เก็บข้อมูลที่กรอกเมื่อ recoverable error; ห้ามแสดง password/token ในหน้ารายการ
MFA/SSO/self-registration ไม่เพิ่มอัตโนมัติจาก scope นี้

## 3. สร้างและเชิญผู้ใช้

| Rule ID | กฎออกแบบ |
| --- | --- |
| AUTH-001 | create/invite ต้องมี operation permission และ company/branch authority ที่ตรวจแล้ว ห้าม payload กำหนด tenant/role เกินผู้ดำเนินการ |
| AUTH-002 | ตรวจ normalized identity uniqueness ตาม identity model เดิม; หากยังไม่มี ต้องเลือก global identity vs tenant identity ก่อน schema/API ไม่สมมติ email เดียวทั่วระบบหรือสร้าง global search ที่ข้อมูลรั่ว |
| AUTH-003 | บัญชีใหม่ PendingActivation จนผ่าน flow ที่ยืนยัน ห้ามแจก fixed/shared default password หรือส่งรหัสผ่าน plain text |
| AUTH-004 | invitation ผูก identity ที่เชิญ, scope, proposed grants, inviter, expiry และ random one-time challenge; store token verifier/hash ตาม provider ไม่เก็บ plaintext token ใน log/audit |
| AUTH-005 | accept ตรวจ challenge/expiry/status/identity proof/current inviter authority และ target membership/grants อีกครั้ง; accept พร้อมกันได้ผลธุรกิจครั้งเดียว |
| AUTH-006 | resend/revoke ไม่เพิ่ม membership/grants ซ้ำ และ revoke challenge เดิมตาม resend policy; หมดอายุแล้วไม่ใช้ได้แม้ worker ยังไม่ทำงาน |
| AUTH-007 | เชิญ identity ที่มีอยู่แล้วให้ authenticate/prove identity ก่อนรับ membership เพิ่ม ไม่ reset password หรือผูก account ของคนอื่นจากแค่ email ที่กรอก |

การส่งลิงก์คำเชิญ/กู้รหัสผ่านเป็น transactional security delivery เฉพาะช่องทางที่ implementation ได้รับอนุญาตและมี provider จริง ออกแบบ transport/protection/expiry โดยไม่เก็บ secret URL ใน notification inbox หรือ outbox/log ที่อ่านได้ทั่วไป ไม่ส่งข้อความจริงในรอบเอกสารนี้

## 4. กู้รหัสผ่านและเปลี่ยนรหัสผ่าน

| Rule ID | กฎออกแบบ |
| --- | --- |
| AUTH-008 | recovery request ใช้ response กลางไม่ว่าพบบัญชีหรือไม่/ถูกปิด และออกแบบ timing/rate limits ให้ลด identity enumeration |
| AUTH-009 | challenge มี purpose/user/version binding อายุจำกัดและใช้ครั้งเดียว; ตรวจ issuer/purpose/expiry ก่อน consume ไม่รับ redirect URL นอก allowlist |
| AUTH-010 | confirm reset คุม concurrent use และเปลี่ยน password/consume challenge/security version/revoke sessions แบบ atomic ตาม provider; reset สำเร็จแล้ว token เดิมใช้ซ้ำไม่ได้ |
| AUTH-011 | reset password ไม่เพิ่ม role ไม่เปิดบัญชี Disabled/Closed และไม่แก้ employment status; password recovery ไม่ bypass suspension หรือ administrative closure |
| AUTH-012 | เปลี่ยน password จาก session ปัจจุบันต้อง reauthenticate ตาม threat model; reset ไม่ login อัตโนมัติ ให้ sign in ใหม่ |
| AUTH-013 | แจ้ง password/security change ผ่านข้อความที่ไม่เผย password/token ไปช่องทางที่ยืนยันแล้วตาม scope; delivery failure ไม่ rollback password หรือทำ reset ซ้ำ |

## 5. ปิดใช้งาน ปิดบัญชี และพ้นสภาพ

| Rule ID | กฎออกแบบ |
| --- | --- |
| AUTH-014 | Disabled ใช้ระงับชั่วคราว Closed ใช้หยุด login ถาวรตาม lifecycle ที่เลือก; ทุก action มี reason/actor/effective time และไม่ลบ business/audit history |
| AUTH-015 | ปิดบัญชีหรือระงับสิทธิ์ต้อง revoke sessions/refresh families และเพิ่ม security revision; request/refresh หลังมีผลต้องไม่ผ่านเพียง JWT ยังไม่หมดอายุ |
| AUTH-016 | การถอน membership บริษัทหนึ่งไม่ปิด account ทั้งระบบหาก identity model รองรับหลายบริษัท; revoke scope/access ที่เกี่ยวข้องและ revalidate memberships ทุกครั้งที่เลือก scope |
| AUTH-017 | HR offboarding ส่ง source/effective event ที่ idempotent; Auth ไม่พึ่ง background worker อย่างเดียวเมื่อมีผลแล้ว ต้องใช้ guard ที่เห็น source/effective status ตาม contract |
| AUTH-018 | reactivation/rehire ไม่คืน role grants หรือ sessions เก่าโดยอัตโนมัติ ต้องใช้ authorization และ effective membership ที่ยืนยันใหม่ |
| AUTH-019 | ป้องกันตัดผู้ดูแลที่รับผิดชอบคนสุดท้ายใน scope โดยไม่มี recovery plan ที่กำหนด ตรวจ concurrent disable/revoke ไม่ใช้ system-wide admin bypass |

Closed/reopen/retention เป็นนโยบายที่ต้องเลือก ไม่ตีความ Closed ว่าต้องลบข้อมูลส่วนบุคคลทั้งหมด
ขั้นตอน account recovery สำหรับผู้ดูแลใช้ผู้รับผิดชอบและ audit ที่ชัดเจน ไม่เพิ่ม backdoor หรือ universal password

## 6. อายุเซสชัน อุปกรณ์ และ token

| Rule ID | กฎออกแบบ |
| --- | --- |
| AUTH-020 | กำหนด access-token lifetime, refresh/session absolute expiry และ idle timeout แยกกัน มี policy version ไม่ใส่ค่า default ที่ยังไม่ยืนยัน |
| AUTH-021 | refresh rotate แบบ atomic ใช้ current valid token ครั้งเดียว เก็บ hashed verifier และ family linkage; replay/reuse จัดการ revoke/recovery ตาม policy โดยไม่ออก session เพิ่ม |
| AUTH-022 | idle activity นิยามจาก authorized user activity ที่เลือก ไม่ต่อ session จาก polling/refresh เงียบโดยอัตโนมัติ และ absolute expiry ไม่ขยายด้วย activity |
| AUTH-023 | logout session ปัจจุบัน revoke เฉพาะ session; logout all revoke ทุก session ของ user; รายการ session ของ user อื่นดูได้เฉพาะ security admin permission |
| AUTH-024 | validate issuer/audience/signature/expiry และ current account/session/security revision ตาม strategy ที่พิสูจน์ได้; private API ต้องไม่มี stale JWT bypass หลัง disable/revoke |
| AUTH-025 | frontend refresh single-flight จัดการหลาย tab/requests เพื่อไม่ตีความ legitimate race เป็นการ login เพิ่ม; backend คง rotation/replay protection ไม่อ่อนลงเพื่อแก้ race |
| AUTH-026 | session storage/CSRF/CORS ใช้ threat model ของ frontend integration ตาม 45 ไม่ default persistent JS-readable token storage; secrets/cookies ไม่อยู่ใน URL/log |
| AUTH-027 | ระบุ max concurrent sessions/device limit และพฤติกรรมเมื่อเต็มถ้า feature ต้องใช้; device labels เป็นข้อมูลช่วยผู้ใช้ ไม่เป็น identity proof |

สำหรับ revoke ที่ต้องมีผลทันที API guard ต้องตรวจ state/revision ที่เป็นปัจจุบันบน authoritative path รวม account disabled, session revoked และ applicable memberships ไม่อาศัย menu-cache clear หรือรอ JWT expire อย่างเดียว
หากใช้ cache ต้องกำหนด freshness/failure policy ที่ไม่เปิดทางให้ stale allow ผ่าน security requirement; ต้องทดสอบ revocation latency จริง

## 7. ล็อกบัญชีและป้องกันการเดารหัส

| Rule ID | กฎออกแบบ |
| --- | --- |
| AUTH-028 | password failure counters/lockout updates atomic ภายใต้ concurrent login; threshold/window/duration เป็นค่ารอยืนยัน |
| AUTH-029 | ใช้ทั้ง account และ request-source rate controls ตาม scope ไม่สร้าง lock state ให้ nonexistent identity แล้วเปิดเผยข้อมูลนั้น; ข้อความ login failure เป็นกลาง |
| AUTH-030 | temporary lock หมดเวลาได้ตาม policy แต่ไม่เปลี่ยน Disabled/Closed เป็น Active และไม่ปลด admin suspension |
| AUTH-031 | authorized manual unlock ต้อง permission/reason/audit และไม่คืน sessions หรือ reset password อัตโนมัติ; reset ผ่าน verified recovery จะปลด temporary lock หรือไม่ต้องตัดสินใจ |
| AUTH-032 | lockout/recovery limits ไม่ถูก bypass ด้วยการเปลี่ยนสาขา หรือ resend/reset endpoint; ไม่ล็อกผู้ใช้เพียง rate limit ของ IP ร่วมโดยไม่มี policy ที่พิจารณา shared network |
| AUTH-033 | ชัดเจนว่าล็อกเพราะผิดรหัสหยุดเฉพาะ new login หรือ revoke active sessions ด้วย; suspected compromise เป็น security response แยก ไม่เหมารวมทุก failure ว่า account ถูกยึด |

## 8. Permissions, audit และ ownership

Proposed codes — reuse ของเดิมถ้ามี:
auth.users.read/create/invite/update/disable/close/reactivate
auth.memberships.manage, auth.roles.assign, auth.sessions.revoke, auth.accounts.unlock
self-service change/reset/session actions ใช้ own user identity หรือ verified challenge ไม่ต้องให้ admin permissions แก่พนักงาน

ผู้จัดการ user ไม่ได้สิทธิ์ assign privileged roles โดยอัตโนมัติ; role delegation ceilings กำหนดแยก
session metadata/identity lookup ต้องไม่เปิดข้อมูลข้ามบริษัท โดยเฉพาะ identity แบบ global
log events create/invite/accept/reset/disable/revoke/unlock/permission changes แบบ redacted
security-denial logs ต้องอยู่รอด business rollback ตามหัวข้อ 38
Auth mutation/audit/idempotency/outbox ที่จำเป็น commit ด้วยกัน ไม่มี network provider call ค้างใน DB transaction

## 9. API outline — Proposed

ปรับให้ตรง conventions/identity model ของ repository ไม่สร้าง endpoint ซ้ำถ้ามีของเดิม

| Method / route | Action |
| --- | --- |
| POST /api/v1/auth/users | สร้าง PendingActivation ภายใต้ scope |
| POST /api/v1/auth/invitations | เชิญผู้ใช้พร้อม scope/grants ที่อนุญาต |
| POST /api/v1/auth/invitations/{id}/resend | ส่งใหม่ตาม rate/expiry policy |
| POST /api/v1/auth/invitations/{id}/revoke | เพิกถอน |
| POST /api/v1/auth/invitations/accept | ยืนยัน challenge และ proof ของ identity |
| POST /api/v1/auth/password/forgot | ขอ recovery ด้วย generic response |
| POST /api/v1/auth/password/reset | consume challenge และ reset |
| POST /api/v1/auth/password/change | เปลี่ยนจาก authenticated flow |
| POST /api/v1/auth/login, /refresh, /logout | flow เดิมพร้อม lifecycle guards |
| GET /api/v1/auth/sessions/me | sessions ของตน ข้อมูล redacted |
| POST /api/v1/auth/sessions/{id}/revoke | revoke own หรือ authorized admin |
| POST /api/v1/auth/sessions/revoke-all | revoke own sessions; admin-target action ต้อง permission แยก |
| POST /api/v1/auth/users/{id}/disable, /close, /reactivate, /unlock | administrative action พร้อม version/reason |

forgot response ไม่ถือว่า failed operation สำเร็จทางธุรกิจ: เป็น generic acknowledgement ของ recovery request ตาม security contract ไม่ยืนยันว่าบัญชีมีอยู่หรือส่งสำเร็จ
failures อื่นใช้ error contract/HTTP status ที่เหมาะสมตาม 39 ไม่ส่ง stack trace

## 10. Notification ไทย/อังกฤษ — Template proposals

ใช้ NOTIFICATION-I18N-DESIGN และ authorized delivery เท่านั้น ไม่มี token/password ใน template variables

| Key | ไทย | English |
| --- | --- | --- |
| auth.invitation_pending | คำเชิญพร้อมดำเนินการ — ผู้รับต้องยืนยันตัวตนก่อนเริ่มใช้งาน | Invitation ready — The recipient must verify their identity before using the account. |
| auth.challenge_unavailable | ลิงก์นี้ใช้ไม่ได้หรือหมดอายุ — กรุณาขอรายการใหม่ผ่านช่องทางที่อนุญาต | This link is invalid or expired — Request a new one through an authorized channel. |
| auth.recovery_requested | รับคำขอแล้ว — หากข้อมูลตรงกับบัญชีที่ดำเนินการได้ ระบบจะส่งขั้นตอนให้ตามช่องทางที่กำหนด | Request received — If the details match an eligible account, instructions will be sent through the configured channel. |
| auth.login_failed | เข้าสู่ระบบไม่ได้ — ตรวจสอบข้อมูลหรือใช้ช่องทางกู้บัญชีที่กำหนด | Unable to sign in — Check your details or use the configured account recovery process. |
| auth.password_changed | เปลี่ยนรหัสผ่านแล้ว — กรุณาเข้าสู่ระบบใหม่ หากคุณไม่ได้ทำรายการนี้ให้แจ้งผู้ดูแล | Password changed — Sign in again. If you did not make this change, contact an administrator. |
| auth.session_revoked | เซสชันนี้สิ้นสุดแล้ว — กรุณาเข้าสู่ระบบใหม่เพื่อดำเนินการต่อ | This session has ended — Sign in again to continue. |

public login failure ไม่แยก unknown/locked/disabled ให้ผู้ไม่ authenticated รู้ account state
รายละเอียดล็อกแสดงเฉพาะ own/authorized admin view ที่ไม่ขัด enumeration policy

## 11. Acceptance plan — ยังไม่รันทดสอบ

| AC | Scenario |
| --- | --- |
| AUTH-AC01 | create/invite โดยผู้มีสิทธิ์กับข้าม company/branch/grant ceiling: สำเร็จเฉพาะ scope ที่อนุญาต |
| AUTH-AC02 | concurrent normalized duplicate create ไม่สร้าง identity/member ซ้ำตาม selected identity model |
| AUTH-AC03 | invitation expired/revoked/resend old token และ simultaneous acceptance: ใช้ไม่ได้หรือ consume ครั้งเดียว |
| AUTH-AC04 | invitation existing identity หรือ inviter authority ถูกถอน: ไม่ takeover/password reset/grant เกินสิทธิ์ |
| AUTH-AC05 | forgot unknown/active/closed accounts: response กลาง ไม่มี identity enumeration ผ่าน payload และทดสอบ timing/rate controls |
| AUTH-AC06 | reset invalid/purpose mismatch/expired/used/concurrent tokens: ไม่มี password/session partial changes |
| AUTH-AC07 | reset สำเร็จ: old challenge/session/refresh ใช้ต่อไม่ได้ password ใหม่ login ตาม status ไม่ auto-activate closed |
| AUTH-AC08 | disable/close กับ login/refresh/API request แข่งกัน: หลัง effective commit ไม่มี stale-token bypass |
| AUTH-AC09 | expiry/idle/absolute boundaries และ polling: ไม่ต่อ session เกิน policy |
| AUTH-AC10 | concurrent refresh/multiple tabs/replay: rotate/revoke ตาม policy ไม่สร้าง duplicate sessions |
| AUTH-AC11 | logout one/all และ user A revoke user B: scope ถูกต้อง ไม่กระทบ session คนอื่นโดยไร้สิทธิ์ |
| AUTH-AC12 | concurrent failed attempts/lock expiry/manual unlock: counter ถูกต้อง ไม่เปิด Disabled/Closed |
| AUTH-AC13 | rate limits หลาย endpoint/branch/shared IP: ไม่ bypass และไม่เปิดเผยว่าบัญชีมีอยู่ |
| AUTH-AC14 | HR offboard duplicate/effective time/rehire: revoke ตาม scope ไม่ลบประวัติหรือคืน grant เก่าเอง |
| AUTH-AC15 | last-admin close พร้อมกัน: ไม่ตัด recovery ที่จำเป็นหรือสร้าง bypass |
| AUTH-AC16 | fault ก่อน commit และ security delivery failed: identity/challenge/audit consistency ไม่มี secret log หรือ reset ซ้ำ |
| AUTH-AC17 | menu/client caches หลัง role/membership change: โหลด scope ใหม่และ API ตรวจสิทธิ์จริง |
| AUTH-AC18 | notification ไทย/อังกฤษ, accessibility และ raw secret/redirect injection: safe message/action ไม่มี enumeration |

ใช้ provider-supported identity tests และ pinned MariaDB สำหรับ uniqueness/transaction/concurrency ที่ต้องพิสูจน์; token/security guards ต้องทดสอบ actual API ไม่ทดสอบแค่ UI visibility

## 12. Decisions ก่อน implementation ที่ได้รับผล

- global identity vs tenant identity, normalization/uniqueness และ proof ของ invitation existing account
- password policy/verified contact/recovery channel และ security challenge provider/lifetimes
- access/refresh/session absolute/idle durations, active-activity definition, clock skew และ concurrent-device policy
- failure threshold/window/lock duration, auto/manual unlock และผลต่อ active sessions
- revoke freshness strategy/latency/fail-closed behavior, token storage/CSRF และ multi-tab refresh behavior
- actual user-management/privileged-role delegation permissions และ last-admin recovery ownership
- disabled vs closed/reactivate, effective offboard/membership scope และ retention
- transactional delivery provisioning และ redaction/secret protection; รอบนี้ไม่เพิ่ม email/SMS provider หรือส่งข้อความจริง
- MFA/SSO เป็นขอบเขตเพิ่มเมื่อร้องขอ ไม่สร้างอัตโนมัติ

## 13. Integration และ Prompt

อ่าน [Shared Core](00-shared-core.md) — 37/38/39/45
[Company / Branch](03-company-branch.md), [HR](HR-BUSINESS-RULES.md), [Menu](MENU-ACCESS-DESIGN.md), [Notification](NOTIFICATION-I18N-DESIGN.md)

Mode: DISCOVERY_ONLY
Feature: [one authentication lifecycle outcome].
Read 02-authentication.md and AUTHENTICATION-LIFECYCLE-RULES.md with Shared Core.
Inspect actual identity/provider/session conventions and relevant Company/HR contracts.
Preserve confirmed scope and proposed policy values separately; complete section 40.
Define account/invitation/session state transitions, grant ceilings and effective revocation.
Prevent identity enumeration, token reuse, stale-session bypass and cross-company account access.
Use actual verification evidence; map relevant AUTH rules and acceptance cases to tests.
Return schema/API/UI, bilingual messages and unresolved decisions.
Do not implement application code, create actual user accounts or send security messages.