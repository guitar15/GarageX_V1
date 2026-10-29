# GarageX — Data Dictionary ปัจจุบัน

วันที่จัดทำ: 20 ตุลาคม 2026 (Asia/Bangkok)

แหล่งข้อมูล: EF Core Model Snapshot ใน repository ไม่ใช่การตรวจ schema ของฐานข้อมูลที่กำลังรัน ไม่มีการอ่านข้อมูลลูกค้าหรือ credentials

Migration ล่าสุดใน source: `20261018054608_InventoryCountObservations`

รวม **56 ตาราง** (ไม่รวมตารางระบบ EF migrations history)
รวม 569 คอลัมน์ และ 95 ความสัมพันธ์ FK


## ขอบเขต

- ชื่อคอลัมน์ ชนิด SQL, NULL, PK, alternate keys, indexes และ FK ด้านล่างมาจาก snapshot โดยตรง
- Draft เป็นข้อมูลร่าง ไม่หมายความว่ามีวงจรอนุมัติหรือการลงรายการจริงแล้ว
- Demo workspace ใช้หน่วยความจำใน browser ไม่มีตารางเพิ่มเติม และไม่ใช่หลักฐานว่ามี operational ledger
- เอกสารนี้เป็นพจนานุกรมเชิงโครงสร้าง; เงื่อนไขธุรกิจและ enum ที่อนุญาตต้องอ่าน owner contracts และ validation ของแต่ละโมดูล
- Nullable ของ string อ้าง IsRequired; value types อ้าง nullable CLR type. ไม่รวมรายละเอียด default SQL/collation และ validation ฝั่ง API

## สารบัญตาราง

- [AuditEntries](#auditentries)
- [AccountingAccounts](#accountingaccounts)
- [AccountingAccountMappingDrafts](#accountingaccountmappingdrafts)
- [AccountingAccountingPeriodDrafts](#accountingaccountingperioddrafts)
- [ApprovalRouteDrafts](#approvalroutedrafts)
- [AuthUsers](#authusers)
- [AuthCustomRoles](#authcustomroles)
- [AuthSessions](#authsessions)
- [AuthRefreshCredentials](#authrefreshcredentials)
- [AuthRolePermissions](#authrolepermissions)
- [AuthSetupState](#authsetupstate)
- [AuthUserCustomRoles](#authusercustomroles)
- [BillingCreditDrafts](#billingcreditdrafts)
- [BillingPaymentChannelDrafts](#billingpaymentchanneldrafts)
- [CmsContentEntryDrafts](#cmscontententrydrafts)
- [CmsPromotionDraftDrafts](#cmspromotiondraftdrafts)
- [CompanyMemberships](#companymemberships)
- [CompanyBranches](#companybranches)
- [Companies](#companies)
- [CrmCustomers](#crmcustomers)
- [CrmCustomerContactDrafts](#crmcustomercontactdrafts)
- [CrmEnergyTypes](#crmenergytypes)
- [CrmVehicles](#crmvehicles)
- [CrmVehicleBrandDrafts](#crmvehiclebranddrafts)
- [CrmVehicleModelDrafts](#crmvehiclemodeldrafts)
- [CrmVehicleTypes](#crmvehicletypes)
- [HrCalendarDayDrafts](#hrcalendardaydrafts)
- [HrCompensationRuleDrafts](#hrcompensationruledrafts)
- [HrDepartmentDrafts](#hrdepartmentdrafts)
- [HrEmployees](#hremployees)
- [HrJobPositionDrafts](#hrjobpositiondrafts)
- [HrLeaveTypeDrafts](#hrleavetypedrafts)
- [HrOvertimeRuleDrafts](#hrovertimeruledrafts)
- [HrWorkCalendarDrafts](#hrworkcalendardrafts)
- [HrWorkShiftDrafts](#hrworkshiftdrafts)
- [HrWorkSkillDrafts](#hrworkskilldrafts)
- [InventoryItemDrafts](#inventoryitemdrafts)
- [InventoryItemUnitConversionDrafts](#inventoryitemunitconversiondrafts)
- [InventoryStockCountObservations](#inventorystockcountobservations)
- [InventoryStorageBinDrafts](#inventorystoragebindrafts)
- [InventoryUnitOfMeasureDrafts](#inventoryunitofmeasuredrafts)
- [InventoryWarehouseDrafts](#inventorywarehousedrafts)
- [LoyaltyMemberTierDrafts](#loyaltymembertierdrafts)
- [NavigationMenus](#navigationmenus)
- [PricingDiscountDrafts](#pricingdiscountdrafts)
- [PurchasingSupplierDrafts](#purchasingsupplierdrafts)
- [PurchasingSupplierTermDrafts](#purchasingsuppliertermdrafts)
- [ServiceDefinitions](#servicedefinitions)
- [ServicePriceDrafts](#servicepricedrafts)
- [TaxPolicyDrafts](#taxpolicydrafts)
- [WorkOrderCustomerAcceptanceEvidence](#workordercustomeracceptanceevidence)
- [WorkOrderEstimateDrafts](#workorderestimatedrafts)
- [WorkOrderEstimateDraftLines](#workorderestimatedraftlines)
- [WorkOrderEvents](#workorderevents)
- [WorkOrders](#workorders)
- [WorkOrderRequestLines](#workorderrequestlines)

## AuditEntries

Entity: `GarageX.Api.Infrastructure.AuditEntry`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Action | varchar(80) | NO |  |
| ActorId | char(36) | NO |  |
| BranchId | char(36) | YES |  |
| Changes | longtext | NO |  |
| CompanyId | char(36) | NO |  |
| EntityId | varchar(80) | NO |  |
| OccurredUtc | datetime(6) | NO |  |

**Keys / Indexes**

- Primary key: `Id`
- Index: `CompanyId, BranchId, OccurredUtc`

## AccountingAccounts

Entity: `GarageX.Api.Modules.Accounting.Account`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| AccountType | varchar(16) | NO |  |
| Archived | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Name | varchar(160) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## AccountingAccountMappingDrafts

Entity: `GarageX.Api.Modules.Accounting.AccountMapping`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| CreditAccountId | char(36) | NO |  |
| DebitAccountId | char(36) | NO |  |
| EffectiveFrom | date | NO |  |
| EffectiveTo | date | NO |  |
| Name | varchar(160) | NO |  |
| SourceEvent | varchar(32) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`
- Index: `CompanyId, CreditAccountId`
- Index: `CompanyId, DebitAccountId`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, CreditAccountId` → `AccountingAccounts (CompanyId, Id)`; delete: Restrict
- `CompanyId, DebitAccountId` → `AccountingAccounts (CompanyId, Id)`; delete: Restrict

## AccountingAccountingPeriodDrafts

Entity: `GarageX.Api.Modules.Accounting.AccountingPeriod`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| EndDate | date | NO |  |
| Name | varchar(160) | NO |  |
| StartDate | date | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## ApprovalRouteDrafts

Entity: `GarageX.Api.Modules.Approvals.ApprovalRoute`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| ApproverId | char(36) | NO |  |
| Archived | tinyint(1) | NO |  |
| BranchId | char(36) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Name | varchar(160) | NO |  |
| Operation | varchar(32) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Index: `CompanyId, ApproverId`
- Unique index: `CompanyId, BranchId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, ApproverId` → `AuthUsers (CompanyId, Id)`; delete: Restrict
- `CompanyId, BranchId` → `CompanyBranches (CompanyId, Id)`; delete: Restrict

## AuthUsers

Entity: `GarageX.Api.Modules.Auth.AppUser`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| CompanyId | char(36) | NO |  |
| Disabled | tinyint(1) | NO |  |
| DisplayName | varchar(160) | NO |  |
| FailedAttempts | int | NO |  |
| IsCompanyAdmin | tinyint(1) | NO |  |
| LockedUntilUtc | datetime(6) | YES |  |
| MustChangePassword | tinyint(1) | NO |  |
| NormalizedUserName | varchar(80) | NO |  |
| PasswordHash | varchar(512) | NO |  |
| SecurityStamp | char(36) | NO |  |
| UserName | varchar(80) | NO |  |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, NormalizedUserName`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## AuthCustomRoles

Entity: `GarageX.Api.Modules.Auth.CustomRole`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Active | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Name | varchar(160) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## AuthSessions

Entity: `GarageX.Api.Modules.Auth.LoginSession`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| CreatedUtc | datetime(6) | NO |  |
| ExpiresUtc | datetime(6) | NO |  |
| LastSeenUtc | datetime(6) | NO |  |
| Revoked | tinyint(1) | NO |  |
| SecurityStamp | char(36) | NO |  |
| UserId | char(36) | NO |  |

**Keys / Indexes**

- Primary key: `Id`
- Index: `UserId`

**Foreign keys**

- `UserId` → `AuthUsers (Id)`; delete: Restrict

## AuthRefreshCredentials

Entity: `GarageX.Api.Modules.Auth.RefreshCredential`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| TokenHash | varchar(64) | YES | PK |
| ConsumedUtc | datetime(6) | YES |  |
| SessionId | char(36) | NO |  |

**Keys / Indexes**

- Primary key: `TokenHash`
- Index: `SessionId`

**Foreign keys**

- `SessionId` → `AuthSessions (Id)`; delete: Restrict

## AuthRolePermissions

Entity: `GarageX.Api.Modules.Auth.RolePermission`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| RoleId | char(36) | NO | PK |
| Permission | varchar(80) | YES | PK |

**Keys / Indexes**

- Primary key: `RoleId, Permission`

**Foreign keys**

- `RoleId` → `AuthCustomRoles (Id)`; delete: Cascade

## AuthSetupState

Entity: `GarageX.Api.Modules.Auth.SetupState`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | int | NO | PK; Generated on add (EF) |
| Id | int | NO | PK |
| Completed | tinyint(1) | NO |  |

**Keys / Indexes**

- Primary key: `Id`

## AuthUserCustomRoles

Entity: `GarageX.Api.Modules.Auth.UserCustomRole`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| UserId | char(36) | NO | PK |
| BranchId | char(36) | NO | PK |
| RoleId | char(36) | NO | PK |
| CompanyId | char(36) | NO |  |

**Keys / Indexes**

- Primary key: `UserId, BranchId, RoleId`
- Index: `CompanyId, BranchId`
- Index: `CompanyId, RoleId`
- Index: `CompanyId, UserId`

**Foreign keys**

- `CompanyId, BranchId` → `CompanyBranches (CompanyId, Id)`; delete: Restrict
- `CompanyId, RoleId` → `AuthCustomRoles (CompanyId, Id)`; delete: Restrict
- `CompanyId, UserId` → `AuthUsers (CompanyId, Id)`; delete: Restrict

## BillingCreditDrafts

Entity: `GarageX.Api.Modules.Billing.CreditPolicy`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| BranchId | char(36) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Currency | varchar(3) | NO |  |
| LimitAmount | decimal(18,4) | NO |  |
| Name | varchar(160) | NO |  |
| TermDays | int | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, BranchId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, BranchId` → `CompanyBranches (CompanyId, Id)`; delete: Restrict

## BillingPaymentChannelDrafts

Entity: `GarageX.Api.Modules.Billing.PaymentChannel`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| ChannelType | varchar(32) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Name | varchar(160) | NO |  |
| ProviderReference | varchar(160) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Verification | varchar(32) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## CmsContentEntryDrafts

Entity: `GarageX.Api.Modules.Cms.ContentEntry`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Body | varchar(4000) | NO |  |
| Channel | varchar(32) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| ContentKind | varchar(32) | NO |  |
| DisplayOrder | int | NO |  |
| ImageUrl | varchar(500) | NO |  |
| LinkUrl | varchar(500) | NO |  |
| Name | varchar(160) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## CmsPromotionDraftDrafts

Entity: `GarageX.Api.Modules.Cms.PromotionDraft`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Body | varchar(2000) | NO |  |
| BranchId | char(36) | NO |  |
| Channel | varchar(32) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| DiscountCap | decimal(18,4) | NO |  |
| EffectiveFrom | datetime(6) | NO |  |
| EffectiveTo | datetime(6) | NO |  |
| EligibleKind | varchar(32) | NO |  |
| ItemId | char(36) | YES |  |
| MemberQuota | int | NO |  |
| MinimumSpend | decimal(18,4) | NO |  |
| Name | varchar(160) | NO |  |
| PromotionType | varchar(32) | NO |  |
| ServiceId | char(36) | YES |  |
| TotalQuota | int | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Value | decimal(18,4) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Index: `CompanyId, ItemId`
- Index: `CompanyId, ServiceId`
- Unique index: `CompanyId, BranchId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, BranchId` → `CompanyBranches (CompanyId, Id)`; delete: Restrict
- `CompanyId, ItemId` → `InventoryItemDrafts (CompanyId, Id)`; delete: Restrict
- `CompanyId, ServiceId` → `ServiceDefinitions (CompanyId, Id)`; delete: Restrict

## CompanyMemberships

Entity: `GarageX.Api.Modules.Company.BranchMembership`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| UserId | char(36) | NO | PK |
| BranchId | char(36) | NO | PK |
| CompanyId | char(36) | NO |  |
| Role | varchar(16) | NO |  |

**Keys / Indexes**

- Primary key: `UserId, BranchId`
- Index: `CompanyId, BranchId`
- Index: `CompanyId, UserId`

**Foreign keys**

- `CompanyId, BranchId` → `CompanyBranches (CompanyId, Id)`; delete: Restrict
- `CompanyId, UserId` → `AuthUsers (CompanyId, Id)`; delete: Restrict

## CompanyBranches

Entity: `GarageX.Api.Modules.Company.BranchRecord`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Active | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Name | varchar(160) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## Companies

Entity: `GarageX.Api.Modules.Company.CompanyRecord`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Address | varchar(500) | NO |  |
| Code | varchar(32) | NO |  |
| Email | varchar(254) | NO |  |
| LogoUrl | varchar(500) | NO |  |
| Name | varchar(160) | NO |  |
| OpeningHours | varchar(500) | NO |  |
| Phone | varchar(32) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `Code`

## CrmCustomers

Entity: `GarageX.Api.Modules.Crm.Customer`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Active | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| CustomerType | varchar(16) | NO |  |
| Email | varchar(254) | NO |  |
| LegalName | varchar(160) | NO |  |
| Name | varchar(160) | NO |  |
| NormalizedEmail | varchar(254) | NO |  |
| NormalizedName | varchar(160) | NO |  |
| NormalizedPhone | varchar(32) | NO |  |
| Phone | varchar(32) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`
- Index: `CompanyId, NormalizedEmail`
- Index: `CompanyId, NormalizedName`
- Index: `CompanyId, NormalizedPhone`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## CrmCustomerContactDrafts

Entity: `GarageX.Api.Modules.Crm.CustomerContact`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| CustomerId | char(36) | NO |  |
| Email | varchar(254) | NO |  |
| Name | varchar(160) | NO |  |
| Phone | varchar(32) | NO |  |
| Purpose | varchar(160) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| ValidFrom | date | NO |  |
| ValidTo | date | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`
- Index: `CompanyId, CustomerId`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, CustomerId` → `CrmCustomers (CompanyId, Id)`; delete: Restrict

## CrmEnergyTypes

Entity: `GarageX.Api.Modules.Crm.EnergyType`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Name | varchar(160) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## CrmVehicles

Entity: `GarageX.Api.Modules.Crm.Vehicle`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| CompanyId | char(36) | NO |  |
| CreatedUtc | datetime(6) | NO |  |
| CustomerId | char(36) | NO |  |
| EnergyId | char(36) | NO |  |
| ModelId | char(36) | NO |  |
| Name | varchar(330) | NO |  |
| Plate | varchar(20) | YES |  |
| Province | varchar(80) | YES |  |
| TypeId | char(36) | NO |  |
| Vin | varchar(17) | YES |  |

**Keys / Indexes**

- Primary key: `Id`
- Index: `CompanyId, CustomerId`
- Index: `CompanyId, EnergyId`
- Index: `CompanyId, ModelId`
- Index: `CompanyId, TypeId`
- Unique index: `CompanyId, Vin`
- Unique index: `CompanyId, Plate, Province`

**Foreign keys**

- `CompanyId, CustomerId` → `CrmCustomers (CompanyId, Id)`; delete: Restrict
- `CompanyId, EnergyId` → `CrmEnergyTypes (CompanyId, Id)`; delete: Restrict
- `CompanyId, ModelId` → `CrmVehicleModelDrafts (CompanyId, Id)`; delete: Restrict
- `CompanyId, TypeId` → `CrmVehicleTypes (CompanyId, Id)`; delete: Restrict

## CrmVehicleBrandDrafts

Entity: `GarageX.Api.Modules.Crm.VehicleBrand`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Name | varchar(160) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## CrmVehicleModelDrafts

Entity: `GarageX.Api.Modules.Crm.VehicleModel`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| BrandId | char(36) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Name | varchar(160) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Index: `CompanyId, BrandId`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, BrandId` → `CrmVehicleBrandDrafts (CompanyId, Id)`; delete: Restrict

## CrmVehicleTypes

Entity: `GarageX.Api.Modules.Crm.VehicleType`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Name | varchar(160) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## HrCalendarDayDrafts

Entity: `GarageX.Api.Modules.Hr.CalendarDay`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| CalendarId | char(36) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Day | date | NO |  |
| DayKind | varchar(32) | NO |  |
| Name | varchar(160) | NO |  |
| Reason | varchar(500) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`
- Unique index: `CompanyId, CalendarId, Day`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, CalendarId` → `HrWorkCalendarDrafts (CompanyId, Id)`; delete: Restrict

## HrCompensationRuleDrafts

Entity: `GarageX.Api.Modules.Hr.CompensationRule`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Calculation | varchar(32) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Currency | varchar(32) | NO |  |
| EffectiveFrom | date | NO |  |
| EffectiveTo | date | NO |  |
| Kind | varchar(32) | NO |  |
| Name | varchar(160) | NO |  |
| Rate | decimal(18,4) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## HrDepartmentDrafts

Entity: `GarageX.Api.Modules.Hr.Department`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Name | varchar(160) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## HrEmployees

Entity: `GarageX.Api.Modules.Hr.Employee`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| DepartmentId | char(36) | YES |  |
| Email | varchar(254) | NO |  |
| EmployeeStartDate | date | YES |  |
| EmploymentType | varchar(16) | NO |  |
| Name | varchar(160) | NO |  |
| Phone | varchar(32) | NO |  |
| PositionId | char(36) | YES |  |
| PrimaryBranchId | char(36) | YES |  |
| SupervisorId | char(36) | YES |  |
| UpdatedUtc | datetime(6) | NO |  |
| UserId | char(36) | YES |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`
- Index: `CompanyId, DepartmentId`
- Index: `CompanyId, PositionId`
- Index: `CompanyId, PrimaryBranchId`
- Index: `CompanyId, SupervisorId`
- Unique index: `CompanyId, UserId`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, DepartmentId` → `HrDepartmentDrafts (CompanyId, Id)`; delete: Restrict
- `CompanyId, PositionId` → `HrJobPositionDrafts (CompanyId, Id)`; delete: Restrict
- `CompanyId, PrimaryBranchId` → `CompanyBranches (CompanyId, Id)`; delete: Restrict
- `CompanyId, SupervisorId` → `HrEmployees (CompanyId, Id)`; delete: Restrict
- `CompanyId, UserId` → `AuthUsers (CompanyId, Id)`; delete: Restrict

## HrJobPositionDrafts

Entity: `GarageX.Api.Modules.Hr.JobPosition`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| DepartmentId | char(36) | NO |  |
| Name | varchar(160) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`
- Index: `CompanyId, DepartmentId`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, DepartmentId` → `HrDepartmentDrafts (CompanyId, Id)`; delete: Restrict

## HrLeaveTypeDrafts

Entity: `GarageX.Api.Modules.Hr.LeaveType`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| EffectiveFrom | date | NO |  |
| EffectiveTo | date | NO |  |
| Entitlement | decimal(18,4) | NO |  |
| Name | varchar(160) | NO |  |
| PayTreatment | varchar(32) | NO |  |
| Unit | varchar(32) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## HrOvertimeRuleDrafts

Entity: `GarageX.Api.Modules.Hr.OvertimeRule`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Basis | varchar(32) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| EffectiveFrom | date | NO |  |
| EffectiveTo | date | NO |  |
| Multiplier | decimal(18,4) | NO |  |
| Name | varchar(160) | NO |  |
| RoundingMinutes | int | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## HrWorkCalendarDrafts

Entity: `GarageX.Api.Modules.Hr.WorkCalendar`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| EffectiveFrom | date | NO |  |
| EffectiveTo | date | NO |  |
| Name | varchar(160) | NO |  |
| TimeZone | varchar(32) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## HrWorkShiftDrafts

Entity: `GarageX.Api.Modules.Hr.WorkShift`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| BreakMinutes | int | NO |  |
| CalendarId | char(36) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| EndTime | varchar(5) | NO |  |
| Name | varchar(160) | NO |  |
| StartTime | varchar(5) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Index: `CompanyId, CalendarId`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, CalendarId` → `HrWorkCalendarDrafts (CompanyId, Id)`; delete: Restrict

## HrWorkSkillDrafts

Entity: `GarageX.Api.Modules.Hr.WorkSkill`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Description | varchar(500) | NO |  |
| Name | varchar(160) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## InventoryItemDrafts

Entity: `GarageX.Api.Modules.Inventory.Item`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| BaseUnitId | char(36) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Name | varchar(160) | NO |  |
| QuantityScale | int | NO |  |
| TrackingMode | varchar(32) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Index: `CompanyId, BaseUnitId`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, BaseUnitId` → `InventoryUnitOfMeasureDrafts (CompanyId, Id)`; delete: Restrict

## InventoryItemUnitConversionDrafts

Entity: `GarageX.Api.Modules.Inventory.ItemUnitConversion`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| BaseUnitId | char(36) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| EffectiveFrom | date | NO |  |
| EffectiveTo | date | NO |  |
| Factor | decimal(18,4) | NO |  |
| FromUnitId | char(36) | NO |  |
| ItemId | char(36) | NO |  |
| Name | varchar(160) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Index: `CompanyId, BaseUnitId`
- Unique index: `CompanyId, Code`
- Index: `CompanyId, FromUnitId`
- Index: `CompanyId, ItemId`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, BaseUnitId` → `InventoryUnitOfMeasureDrafts (CompanyId, Id)`; delete: Restrict
- `CompanyId, FromUnitId` → `InventoryUnitOfMeasureDrafts (CompanyId, Id)`; delete: Restrict
- `CompanyId, ItemId` → `InventoryItemDrafts (CompanyId, Id)`; delete: Restrict

## InventoryStockCountObservations

Entity: `GarageX.Api.Modules.Inventory.StockCountObservation`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| BaseUnitId | char(36) | NO |  |
| BinId | char(36) | NO |  |
| BinName | varchar(160) | NO |  |
| BranchId | char(36) | NO |  |
| CompanyId | char(36) | NO |  |
| CountedUtc | datetime(6) | NO |  |
| ItemCode | varchar(32) | NO |  |
| ItemId | char(36) | NO |  |
| ItemName | varchar(160) | NO |  |
| ItemVersion | int | NO |  |
| Note | varchar(1000) | NO |  |
| Quantity | decimal(18,4) | NO |  |
| RecordedBy | char(36) | NO |  |
| RecordedUtc | datetime(6) | NO |  |
| RecorderName | varchar(160) | NO |  |
| Reference | varchar(160) | NO |  |
| RequestHash | varchar(64) | NO |  |
| RequestId | char(36) | NO |  |
| UnitName | varchar(160) | NO |  |
| WarehouseId | char(36) | NO |  |
| WarehouseName | varchar(160) | NO |  |

**Keys / Indexes**

- Primary key: `Id`
- Index: `CompanyId, BaseUnitId`
- Index: `CompanyId, ItemId`
- Index: `CompanyId, BranchId, BinId`
- Index: `CompanyId, BranchId, RecordedUtc`
- Unique index: `CompanyId, BranchId, RequestId`
- Index: `CompanyId, BranchId, WarehouseId`

**Foreign keys**

- `CompanyId, BaseUnitId` → `InventoryUnitOfMeasureDrafts (CompanyId, Id)`; delete: Restrict
- `CompanyId, ItemId` → `InventoryItemDrafts (CompanyId, Id)`; delete: Restrict
- `CompanyId, BranchId, BinId` → `InventoryStorageBinDrafts (CompanyId, BranchId, Id)`; delete: Restrict
- `CompanyId, BranchId, WarehouseId` → `InventoryWarehouseDrafts (CompanyId, BranchId, Id)`; delete: Restrict

## InventoryStorageBinDrafts

Entity: `GarageX.Api.Modules.Inventory.StorageBin`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| BranchId | char(36) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Name | varchar(160) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |
| WarehouseId | char(36) | NO |  |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, BranchId, Code`
- Index: `CompanyId, BranchId, WarehouseId`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, BranchId` → `CompanyBranches (CompanyId, Id)`; delete: Restrict
- `CompanyId, BranchId, WarehouseId` → `InventoryWarehouseDrafts (CompanyId, BranchId, Id)`; delete: Restrict

## InventoryUnitOfMeasureDrafts

Entity: `GarageX.Api.Modules.Inventory.UnitOfMeasure`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| DecimalPlaces | int | NO |  |
| Name | varchar(160) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## InventoryWarehouseDrafts

Entity: `GarageX.Api.Modules.Inventory.Warehouse`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| BranchId | char(36) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Location | varchar(300) | NO |  |
| Name | varchar(160) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, BranchId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, BranchId` → `CompanyBranches (CompanyId, Id)`; delete: Restrict

## LoyaltyMemberTierDrafts

Entity: `GarageX.Api.Modules.Loyalty.MemberTier`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Benefits | varchar(500) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| EffectiveFrom | date | NO |  |
| EffectiveTo | date | NO |  |
| Name | varchar(160) | NO |  |
| Qualification | varchar(32) | NO |  |
| Threshold | decimal(18,4) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |
| WindowDays | int | NO |  |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## NavigationMenus

Entity: `GarageX.Api.Modules.Navigation.MenuEntry`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Deleted | tinyint(1) | NO |  |
| Enabled | tinyint(1) | NO |  |
| EnglishName | varchar(160) | NO |  |
| Icon | varchar(32) | NO |  |
| Kind | varchar(16) | NO |  |
| Name | varchar(160) | NO |  |
| ParentId | char(36) | YES |  |
| PermissionCode | varchar(80) | NO |  |
| RouteKey | varchar(80) | NO |  |
| SortOrder | int | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`
- Index: `CompanyId, ParentId`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, ParentId` → `NavigationMenus (CompanyId, Id)`; delete: Restrict

## PricingDiscountDrafts

Entity: `GarageX.Api.Modules.Pricing.DiscountPolicy`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| BranchId | char(36) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Currency | varchar(3) | NO |  |
| DiscountType | varchar(16) | NO |  |
| Name | varchar(160) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Value | decimal(18,4) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, BranchId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, BranchId` → `CompanyBranches (CompanyId, Id)`; delete: Restrict

## PurchasingSupplierDrafts

Entity: `GarageX.Api.Modules.Purchasing.Supplier`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Address | varchar(500) | NO |  |
| Archived | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| ContactName | varchar(160) | NO |  |
| Email | varchar(254) | NO |  |
| Name | varchar(160) | NO |  |
| PartyType | varchar(32) | NO |  |
| Phone | varchar(32) | NO |  |
| TermId | char(36) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`
- Index: `CompanyId, TermId`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, TermId` → `PurchasingSupplierTermDrafts (CompanyId, Id)`; delete: Restrict

## PurchasingSupplierTermDrafts

Entity: `GarageX.Api.Modules.Purchasing.SupplierTerm`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Currency | varchar(32) | NO |  |
| DueDays | int | NO |  |
| EffectiveFrom | date | NO |  |
| EffectiveTo | date | NO |  |
| Name | varchar(160) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## ServiceDefinitions

Entity: `GarageX.Api.Modules.Service.ServiceDefinition`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Description | varchar(1000) | NO |  |
| Enabled | tinyint(1) | NO |  |
| Name | varchar(160) | NO |  |
| StandardHours | decimal(8,4) | YES |  |
| UnitCode | varchar(16) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict

## ServicePriceDrafts

Entity: `GarageX.Api.Modules.Service.ServicePriceDraft`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Amount | decimal(18,4) | NO |  |
| CompanyId | char(36) | NO |  |
| CreatedBy | char(36) | NO |  |
| CreatedUtc | datetime(6) | NO |  |
| Currency | varchar(3) | NO |  |
| EffectiveFromUtc | datetime(6) | NO |  |
| EffectiveToUtc | datetime(6) | YES |  |
| Reason | varchar(500) | NO |  |
| Revision | int | NO |  |
| ServiceId | char(36) | NO |  |
| UnitCode | varchar(16) | NO |  |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, ServiceId, Revision`

**Foreign keys**

- `CompanyId, ServiceId` → `ServiceDefinitions (CompanyId, Id)`; delete: Restrict

## TaxPolicyDrafts

Entity: `GarageX.Api.Modules.Tax.TaxPolicy`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Archived | tinyint(1) | NO |  |
| BranchId | char(36) | NO |  |
| Code | varchar(32) | NO |  |
| CompanyId | char(36) | NO |  |
| Name | varchar(160) | NO |  |
| Rate | decimal(7,4) | NO |  |
| Reference | varchar(500) | NO |  |
| UpdatedUtc | datetime(6) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `CompanyId, BranchId, Code`

**Foreign keys**

- `CompanyId` → `Companies (Id)`; delete: Restrict
- `CompanyId, BranchId` → `CompanyBranches (CompanyId, Id)`; delete: Restrict

## WorkOrderCustomerAcceptanceEvidence

Entity: `GarageX.Api.Modules.WorkOrders.CustomerAcceptanceEvidence`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| AcceptedUtc | datetime(6) | NO |  |
| AuthorityReference | varchar(500) | NO |  |
| Channel | varchar(24) | NO |  |
| CustomerName | varchar(160) | NO |  |
| EstimateId | char(36) | NO |  |
| EvidenceReference | varchar(1000) | NO |  |
| RecordedBy | char(36) | NO |  |
| RecordedUtc | datetime(6) | NO |  |
| RecorderName | varchar(160) | NO |  |
| RequestHash | varchar(64) | NO |  |
| RequestId | char(36) | NO |  |
| SelectedLineIds | varchar(1200) | NO |  |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `EstimateId`

**Foreign keys**

- `EstimateId` → `WorkOrderEstimateDrafts (Id)`; delete: Restrict

## WorkOrderEstimateDrafts

Entity: `GarageX.Api.Modules.WorkOrders.EstimateDraft`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| CreatedBy | char(36) | NO |  |
| CreatedUtc | datetime(6) | NO |  |
| Currency | varchar(3) | NO |  |
| OrderId | char(36) | NO |  |
| Reason | varchar(1000) | NO |  |
| RequestHash | varchar(64) | NO |  |
| RequestId | char(36) | NO |  |
| Revision | int | NO |  |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `OrderId, RequestId`
- Unique index: `OrderId, Revision`

**Foreign keys**

- `OrderId` → `WorkOrders (Id)`; delete: Restrict

## WorkOrderEstimateDraftLines

Entity: `GarageX.Api.Modules.WorkOrders.EstimateDraftLine`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| CatalogVersion | int | NO |  |
| Code | varchar(32) | NO |  |
| EstimateId | char(36) | NO |  |
| Name | varchar(160) | NO |  |
| ProposedUnitPrice | decimal(18,4) | YES |  |
| Quantity | decimal(11,4) | NO |  |
| ServiceId | char(36) | NO |  |
| Unit | varchar(16) | NO |  |

**Keys / Indexes**

- Primary key: `Id`
- Index: `ServiceId`
- Unique index: `EstimateId, ServiceId`

**Foreign keys**

- `EstimateId` → `WorkOrderEstimateDrafts (Id)`; delete: Restrict
- `ServiceId` → `ServiceDefinitions (Id)`; delete: Restrict

## WorkOrderEvents

Entity: `GarageX.Api.Modules.WorkOrders.RepairEvent`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| Action | varchar(32) | NO |  |
| ActorId | char(36) | NO |  |
| ActorName | varchar(160) | NO |  |
| OccurredUtc | datetime(6) | NO |  |
| OrderId | char(36) | NO |  |
| Version | int | NO |  |

**Keys / Indexes**

- Primary key: `Id`
- Unique index: `OrderId, Version`

**Foreign keys**

- `OrderId` → `WorkOrders (Id)`; delete: Restrict

## WorkOrders

Entity: `GarageX.Api.Modules.WorkOrders.RepairOrder`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| BranchId | char(36) | NO |  |
| Code | varchar(40) | NO |  |
| CompanyId | char(36) | NO |  |
| Complaint | varchar(2000) | NO |  |
| Condition | varchar(2000) | NO |  |
| CreateHash | varchar(64) | NO |  |
| CreateKey | char(36) | NO |  |
| CreatedBy | char(36) | NO |  |
| CreatedUtc | datetime(6) | NO |  |
| CustomerId | char(36) | NO |  |
| CustomerName | varchar(160) | NO |  |
| MileageReason | varchar(500) | NO |  |
| Number | bigint | NO |  |
| Odometer | decimal(12,1) | YES |  |
| OdometerUnit | varchar(4) | NO |  |
| ReceiveKey | char(36) | YES |  |
| ReceivedBy | char(36) | YES |  |
| ReceivedUtc | datetime(6) | YES |  |
| ReceiverName | varchar(160) | NO |  |
| Status | varchar(20) | NO |  |
| VehicleDescription | varchar(330) | NO |  |
| VehicleId | char(36) | NO |  |
| VehicleIdentifier | varchar(120) | NO |  |
| Version | int | NO | Concurrency token |

**Keys / Indexes**

- Primary key: `Id`
- Index: `CompanyId, CustomerId`
- Unique index: `CompanyId, Number`
- Unique index: `CompanyId, BranchId, CreateKey`
- Index: `CompanyId, BranchId, CreatedUtc`
- Index: `CompanyId, VehicleId, ReceivedUtc`

**Foreign keys**

- `CompanyId, BranchId` → `CompanyBranches (CompanyId, Id)`; delete: Restrict
- `CompanyId, CustomerId` → `CrmCustomers (CompanyId, Id)`; delete: Restrict
- `CompanyId, VehicleId` → `CrmVehicles (CompanyId, Id)`; delete: Restrict

## WorkOrderRequestLines

Entity: `GarageX.Api.Modules.WorkOrders.RepairRequestLine`

| Column | SQL type | NULL | หมายเหตุ |
|---|---|---|---|
| Id | char(36) | NO | PK; Generated on add (EF) |
| CatalogVersion | int | NO |  |
| Code | varchar(32) | NO |  |
| Name | varchar(160) | NO |  |
| OrderId | char(36) | NO |  |
| ServiceId | char(36) | NO |  |
| StandardHours | decimal(8,4) | YES |  |
| Unit | varchar(16) | NO |  |

**Keys / Indexes**

- Primary key: `Id`
- Index: `ServiceId`
- Unique index: `OrderId, ServiceId`

**Foreign keys**

- `OrderId` → `WorkOrders (Id)`; delete: Restrict
- `ServiceId` → `ServiceDefinitions (Id)`; delete: Restrict
