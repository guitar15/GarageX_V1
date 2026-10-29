START TRANSACTION;
CREATE TABLE `InventoryWorkOrderTrialStock` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `CompanyId` char(36) COLLATE ascii_general_ci NOT NULL,
    `BranchId` char(36) COLLATE ascii_general_ci NOT NULL,
    `WarehouseId` char(36) COLLATE ascii_general_ci NOT NULL,
    `ItemId` char(36) COLLATE ascii_general_ci NOT NULL,
    `OnHand` decimal(18,4) NOT NULL,
    `Reserved` decimal(18,4) NOT NULL,
    `Value` decimal(24,8) NOT NULL,
    CONSTRAINT `PK_InventoryWorkOrderTrialStock` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_InventoryWorkOrderTrialStock_InventoryItemDrafts_CompanyId_I~` FOREIGN KEY (`CompanyId`, `ItemId`) REFERENCES `InventoryItemDrafts` (`CompanyId`, `Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_InventoryWorkOrderTrialStock_InventoryWarehouseDrafts_Compan~` FOREIGN KEY (`CompanyId`, `BranchId`, `WarehouseId`) REFERENCES `InventoryWarehouseDrafts` (`CompanyId`, `BranchId`, `Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `WorkOrderTrialEvents` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `OrderId` char(36) COLLATE ascii_general_ci NOT NULL,
    `RequestId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Version` int NOT NULL,
    `Action` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `BeforeState` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `AfterState` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `ActorId` char(36) COLLATE ascii_general_ci NOT NULL,
    `OccurredUtc` datetime(6) NOT NULL,
    `Reason` varchar(1000) CHARACTER SET utf8mb4 NOT NULL,
    `Hash` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `ResultId` char(36) COLLATE ascii_general_ci NULL,
    CONSTRAINT `PK_WorkOrderTrialEvents` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_WorkOrderTrialEvents_WorkOrders_OrderId` FOREIGN KEY (`OrderId`) REFERENCES `WorkOrders` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `WorkOrderTrialExecutions` (
    `OrderId` char(36) COLLATE ascii_general_ci NOT NULL,
    `State` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `ResumeState` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `EstimateId` char(36) COLLATE ascii_general_ci NOT NULL,
    `SubmittedBy` char(36) COLLATE ascii_general_ci NOT NULL,
    `ApprovedBy` char(36) COLLATE ascii_general_ci NULL,
    `PolicyReference` varchar(160) CHARACTER SET utf8mb4 NOT NULL,
    `EffectiveFromUtc` datetime(6) NOT NULL,
    `EffectiveToUtc` datetime(6) NOT NULL,
    `Checklist` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    `WarrantyDays` int NOT NULL,
    `WarrantyDistance` decimal(12,1) NOT NULL,
    `WarrantyTerms` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    `HourlyCost` decimal(18,4) NOT NULL,
    `SourceOrderId` char(36) COLLATE ascii_general_ci NULL,
    `Recipient` varchar(160) CHARACTER SET utf8mb4 NOT NULL,
    `DeliveryEvidence` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    `ClearanceReference` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    `ClearanceKind` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `Outstanding` decimal(18,4) NOT NULL,
    `DueUtc` datetime(6) NULL,
    `DeliveredUtc` datetime(6) NULL,
    `DeliveryOdometer` decimal(12,1) NULL,
    `ReviewedCost` decimal(24,8) NULL,
    CONSTRAINT `PK_WorkOrderTrialExecutions` PRIMARY KEY (`OrderId`),
    CONSTRAINT `FK_WorkOrderTrialExecutions_WorkOrderEstimateDrafts_EstimateId` FOREIGN KEY (`EstimateId`) REFERENCES `WorkOrderEstimateDrafts` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_WorkOrderTrialExecutions_WorkOrders_OrderId` FOREIGN KEY (`OrderId`) REFERENCES `WorkOrders` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `WorkOrderTrialTasks` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `OrderId` char(36) COLLATE ascii_general_ci NOT NULL,
    `EstimateLineId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Name` varchar(160) CHARACTER SET utf8mb4 NOT NULL,
    `Revision` int NOT NULL,
    `Result` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    `Complete` tinyint(1) NOT NULL,
    CONSTRAINT `PK_WorkOrderTrialTasks` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_WorkOrderTrialTasks_WorkOrderEstimateDraftLines_EstimateLine~` FOREIGN KEY (`EstimateLineId`) REFERENCES `WorkOrderEstimateDraftLines` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_WorkOrderTrialTasks_WorkOrderTrialExecutions_OrderId` FOREIGN KEY (`OrderId`) REFERENCES `WorkOrderTrialExecutions` (`OrderId`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `WorkOrderTrialAssignments` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `TaskId` char(36) COLLATE ascii_general_ci NOT NULL,
    `EmployeeId` char(36) COLLATE ascii_general_ci NOT NULL,
    `UserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Name` varchar(160) CHARACTER SET utf8mb4 NOT NULL,
    `Primary` tinyint(1) NOT NULL,
    `Active` tinyint(1) NOT NULL,
    `FromUtc` datetime(6) NOT NULL,
    `ToUtc` datetime(6) NOT NULL,
    `AcceptedUtc` datetime(6) NULL,
    `QualificationEvidence` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_WorkOrderTrialAssignments` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_WorkOrderTrialAssignments_HrEmployees_EmployeeId` FOREIGN KEY (`EmployeeId`) REFERENCES `HrEmployees` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_WorkOrderTrialAssignments_WorkOrderTrialTasks_TaskId` FOREIGN KEY (`TaskId`) REFERENCES `WorkOrderTrialTasks` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `WorkOrderTrialParts` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `TaskId` char(36) COLLATE ascii_general_ci NOT NULL,
    `RequestId` char(36) COLLATE ascii_general_ci NOT NULL,
    `WarehouseId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Approved` decimal(18,4) NOT NULL,
    `Reserved` decimal(18,4) NOT NULL,
    `Cancelled` tinyint(1) NOT NULL,
    CONSTRAINT `PK_WorkOrderTrialParts` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_WorkOrderTrialParts_InventoryWarehouseDrafts_WarehouseId` FOREIGN KEY (`WarehouseId`) REFERENCES `InventoryWarehouseDrafts` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_WorkOrderTrialParts_WorkOrderPartsRequests_RequestId` FOREIGN KEY (`RequestId`) REFERENCES `WorkOrderPartsRequests` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_WorkOrderTrialParts_WorkOrderTrialTasks_TaskId` FOREIGN KEY (`TaskId`) REFERENCES `WorkOrderTrialTasks` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `WorkOrderTrialQuality` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `TaskId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Revision` int NOT NULL,
    `InspectorId` char(36) COLLATE ascii_general_ci NOT NULL,
    `OccurredUtc` datetime(6) NOT NULL,
    `Passed` tinyint(1) NOT NULL,
    `SafetyDefect` tinyint(1) NOT NULL,
    `Checklist` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    `Evidence` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    `ResponsibleUserId` char(36) COLLATE ascii_general_ci NULL,
    CONSTRAINT `PK_WorkOrderTrialQuality` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_WorkOrderTrialQuality_WorkOrderTrialTasks_TaskId` FOREIGN KEY (`TaskId`) REFERENCES `WorkOrderTrialTasks` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `WorkOrderTrialWarrantyCases` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `SourceOrderId` char(36) COLLATE ascii_general_ci NOT NULL,
    `SourceTaskId` char(36) COLLATE ascii_general_ci NOT NULL,
    `NewOrderId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Terms` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    `Diagnosis` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    `CostBearer` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `OpenedUtc` datetime(6) NOT NULL,
    CONSTRAINT `PK_WorkOrderTrialWarrantyCases` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_WorkOrderTrialWarrantyCases_WorkOrderTrialTasks_SourceTaskId` FOREIGN KEY (`SourceTaskId`) REFERENCES `WorkOrderTrialTasks` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_WorkOrderTrialWarrantyCases_WorkOrders_NewOrderId` FOREIGN KEY (`NewOrderId`) REFERENCES `WorkOrders` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_WorkOrderTrialWarrantyCases_WorkOrders_SourceOrderId` FOREIGN KEY (`SourceOrderId`) REFERENCES `WorkOrders` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `WorkOrderTrialIntervals` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `AssignmentId` char(36) COLLATE ascii_general_ci NOT NULL,
    `UserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `StartUtc` datetime(6) NOT NULL,
    `EndUtc` datetime(6) NULL,
    `StopReason` varchar(1000) CHARACTER SET utf8mb4 NOT NULL,
    `HourlyCost` decimal(18,4) NOT NULL,
    CONSTRAINT `PK_WorkOrderTrialIntervals` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_WorkOrderTrialIntervals_WorkOrderTrialAssignments_Assignment~` FOREIGN KEY (`AssignmentId`) REFERENCES `WorkOrderTrialAssignments` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `InventoryWorkOrderTrialMovements` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `StockId` char(36) COLLATE ascii_general_ci NOT NULL,
    `PartId` char(36) COLLATE ascii_general_ci NOT NULL,
    `SourceId` char(36) COLLATE ascii_general_ci NULL,
    `Kind` varchar(24) CHARACTER SET utf8mb4 NOT NULL,
    `Quantity` decimal(18,4) NOT NULL,
    `UnitCost` decimal(18,8) NOT NULL,
    `TotalCost` decimal(24,8) NOT NULL,
    `ActorId` char(36) COLLATE ascii_general_ci NOT NULL,
    `OccurredUtc` datetime(6) NOT NULL,
    CONSTRAINT `PK_InventoryWorkOrderTrialMovements` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_InventoryWorkOrderTrialMovements_InventoryWorkOrderTrialMove~` FOREIGN KEY (`SourceId`) REFERENCES `InventoryWorkOrderTrialMovements` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_InventoryWorkOrderTrialMovements_InventoryWorkOrderTrialStoc~` FOREIGN KEY (`StockId`) REFERENCES `InventoryWorkOrderTrialStock` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_InventoryWorkOrderTrialMovements_WorkOrderTrialParts_PartId` FOREIGN KEY (`PartId`) REFERENCES `WorkOrderTrialParts` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE INDEX `IX_InventoryWorkOrderTrialMovements_PartId_Kind` ON `InventoryWorkOrderTrialMovements` (`PartId`, `Kind`);

CREATE INDEX `IX_InventoryWorkOrderTrialMovements_SourceId` ON `InventoryWorkOrderTrialMovements` (`SourceId`);

CREATE INDEX `IX_InventoryWorkOrderTrialMovements_StockId` ON `InventoryWorkOrderTrialMovements` (`StockId`);

CREATE INDEX `IX_InventoryWorkOrderTrialStock_CompanyId_BranchId_WarehouseId` ON `InventoryWorkOrderTrialStock` (`CompanyId`, `BranchId`, `WarehouseId`);

CREATE INDEX `IX_InventoryWorkOrderTrialStock_CompanyId_ItemId` ON `InventoryWorkOrderTrialStock` (`CompanyId`, `ItemId`);

CREATE UNIQUE INDEX `IX_InventoryWorkOrderTrialStock_CompanyId_WarehouseId_ItemId` ON `InventoryWorkOrderTrialStock` (`CompanyId`, `WarehouseId`, `ItemId`);

CREATE INDEX `IX_WorkOrderTrialAssignments_EmployeeId` ON `WorkOrderTrialAssignments` (`EmployeeId`);

CREATE INDEX `IX_WorkOrderTrialAssignments_TaskId` ON `WorkOrderTrialAssignments` (`TaskId`);

CREATE INDEX `IX_WorkOrderTrialAssignments_UserId_Active_FromUtc_ToUtc` ON `WorkOrderTrialAssignments` (`UserId`, `Active`, `FromUtc`, `ToUtc`);

CREATE UNIQUE INDEX `IX_WorkOrderTrialEvents_OrderId_RequestId` ON `WorkOrderTrialEvents` (`OrderId`, `RequestId`);

CREATE UNIQUE INDEX `IX_WorkOrderTrialEvents_OrderId_Version` ON `WorkOrderTrialEvents` (`OrderId`, `Version`);

CREATE INDEX `IX_WorkOrderTrialExecutions_EstimateId` ON `WorkOrderTrialExecutions` (`EstimateId`);

CREATE INDEX `IX_WorkOrderTrialIntervals_AssignmentId` ON `WorkOrderTrialIntervals` (`AssignmentId`);

CREATE INDEX `IX_WorkOrderTrialIntervals_UserId_EndUtc` ON `WorkOrderTrialIntervals` (`UserId`, `EndUtc`);

CREATE UNIQUE INDEX `IX_WorkOrderTrialParts_RequestId` ON `WorkOrderTrialParts` (`RequestId`);

CREATE INDEX `IX_WorkOrderTrialParts_TaskId` ON `WorkOrderTrialParts` (`TaskId`);

CREATE INDEX `IX_WorkOrderTrialParts_WarehouseId` ON `WorkOrderTrialParts` (`WarehouseId`);

CREATE INDEX `IX_WorkOrderTrialQuality_TaskId_Revision_OccurredUtc` ON `WorkOrderTrialQuality` (`TaskId`, `Revision`, `OccurredUtc`);

CREATE INDEX `IX_WorkOrderTrialTasks_EstimateLineId` ON `WorkOrderTrialTasks` (`EstimateLineId`);

CREATE UNIQUE INDEX `IX_WorkOrderTrialTasks_OrderId_EstimateLineId` ON `WorkOrderTrialTasks` (`OrderId`, `EstimateLineId`);

CREATE UNIQUE INDEX `IX_WorkOrderTrialWarrantyCases_NewOrderId` ON `WorkOrderTrialWarrantyCases` (`NewOrderId`);

CREATE INDEX `IX_WorkOrderTrialWarrantyCases_SourceOrderId` ON `WorkOrderTrialWarrantyCases` (`SourceOrderId`);

CREATE INDEX `IX_WorkOrderTrialWarrantyCases_SourceTaskId` ON `WorkOrderTrialWarrantyCases` (`SourceTaskId`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261023081350_WorkOrderTrialExecution', '9.0.20');

CREATE TABLE `WorkOrderTrialQualityChecks` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `AttemptId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Position` int NOT NULL,
    `Label` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    `Passed` tinyint(1) NOT NULL,
    `Evidence` varchar(1000) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_WorkOrderTrialQualityChecks` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_WorkOrderTrialQualityChecks_WorkOrderTrialQuality_AttemptId` FOREIGN KEY (`AttemptId`) REFERENCES `WorkOrderTrialQuality` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE UNIQUE INDEX `IX_WorkOrderTrialQualityChecks_AttemptId_Position` ON `WorkOrderTrialQualityChecks` (`AttemptId`, `Position`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261023132416_WorkOrderTrialQualityResults', '9.0.20');

COMMIT;

