START TRANSACTION;
ALTER TABLE `CrmVehicleModelDrafts` ADD CONSTRAINT `AK_CrmVehicleModelDrafts_CompanyId_Id` UNIQUE (`CompanyId`, `Id`);

CREATE TABLE `CrmEnergyTypes` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `CompanyId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Code` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(160) CHARACTER SET utf8mb4 NOT NULL,
    `Version` int NOT NULL,
    `Archived` tinyint(1) NOT NULL,
    `UpdatedUtc` datetime(6) NOT NULL,
    CONSTRAINT `PK_CrmEnergyTypes` PRIMARY KEY (`Id`),
    CONSTRAINT `AK_CrmEnergyTypes_CompanyId_Id` UNIQUE (`CompanyId`, `Id`),
    CONSTRAINT `FK_CrmEnergyTypes_Companies_CompanyId` FOREIGN KEY (`CompanyId`) REFERENCES `Companies` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `CrmVehicleTypes` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `CompanyId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Code` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(160) CHARACTER SET utf8mb4 NOT NULL,
    `Version` int NOT NULL,
    `Archived` tinyint(1) NOT NULL,
    `UpdatedUtc` datetime(6) NOT NULL,
    CONSTRAINT `PK_CrmVehicleTypes` PRIMARY KEY (`Id`),
    CONSTRAINT `AK_CrmVehicleTypes_CompanyId_Id` UNIQUE (`CompanyId`, `Id`),
    CONSTRAINT `FK_CrmVehicleTypes_Companies_CompanyId` FOREIGN KEY (`CompanyId`) REFERENCES `Companies` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `CrmVehicles` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `CompanyId` char(36) COLLATE ascii_general_ci NOT NULL,
    `CustomerId` char(36) COLLATE ascii_general_ci NOT NULL,
    `ModelId` char(36) COLLATE ascii_general_ci NOT NULL,
    `TypeId` char(36) COLLATE ascii_general_ci NOT NULL,
    `EnergyId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Vin` varchar(17) CHARACTER SET utf8mb4 NULL,
    `Plate` varchar(20) CHARACTER SET utf8mb4 NULL,
    `Province` varchar(80) CHARACTER SET utf8mb4 NULL,
    `Name` varchar(330) CHARACTER SET utf8mb4 NOT NULL,
    `CreatedUtc` datetime(6) NOT NULL,
    CONSTRAINT `PK_CrmVehicles` PRIMARY KEY (`Id`),
    CONSTRAINT `AK_CrmVehicles_CompanyId_Id` UNIQUE (`CompanyId`, `Id`),
    CONSTRAINT `FK_CrmVehicles_CrmCustomers_CompanyId_CustomerId` FOREIGN KEY (`CompanyId`, `CustomerId`) REFERENCES `CrmCustomers` (`CompanyId`, `Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_CrmVehicles_CrmEnergyTypes_CompanyId_EnergyId` FOREIGN KEY (`CompanyId`, `EnergyId`) REFERENCES `CrmEnergyTypes` (`CompanyId`, `Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_CrmVehicles_CrmVehicleModelDrafts_CompanyId_ModelId` FOREIGN KEY (`CompanyId`, `ModelId`) REFERENCES `CrmVehicleModelDrafts` (`CompanyId`, `Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_CrmVehicles_CrmVehicleTypes_CompanyId_TypeId` FOREIGN KEY (`CompanyId`, `TypeId`) REFERENCES `CrmVehicleTypes` (`CompanyId`, `Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `WorkOrders` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `CompanyId` char(36) COLLATE ascii_general_ci NOT NULL,
    `BranchId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Number` bigint NOT NULL,
    `Code` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `CreateKey` char(36) COLLATE ascii_general_ci NOT NULL,
    `CreateHash` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `ReceiveKey` char(36) COLLATE ascii_general_ci NULL,
    `VehicleId` char(36) COLLATE ascii_general_ci NOT NULL,
    `CustomerId` char(36) COLLATE ascii_general_ci NOT NULL,
    `CustomerName` varchar(160) CHARACTER SET utf8mb4 NOT NULL,
    `VehicleIdentifier` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `VehicleDescription` varchar(330) CHARACTER SET utf8mb4 NOT NULL,
    `Status` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
    `Complaint` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    `Condition` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    `Odometer` decimal(12,1) NULL,
    `OdometerUnit` varchar(4) CHARACTER SET utf8mb4 NOT NULL,
    `MileageReason` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
    `CreatedBy` char(36) COLLATE ascii_general_ci NOT NULL,
    `CreatedUtc` datetime(6) NOT NULL,
    `ReceivedBy` char(36) COLLATE ascii_general_ci NULL,
    `ReceiverName` varchar(160) CHARACTER SET utf8mb4 NOT NULL,
    `ReceivedUtc` datetime(6) NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_WorkOrders` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_WorkOrders_CompanyBranches_CompanyId_BranchId` FOREIGN KEY (`CompanyId`, `BranchId`) REFERENCES `CompanyBranches` (`CompanyId`, `Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_WorkOrders_CrmCustomers_CompanyId_CustomerId` FOREIGN KEY (`CompanyId`, `CustomerId`) REFERENCES `CrmCustomers` (`CompanyId`, `Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_WorkOrders_CrmVehicles_CompanyId_VehicleId` FOREIGN KEY (`CompanyId`, `VehicleId`) REFERENCES `CrmVehicles` (`CompanyId`, `Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `WorkOrderEvents` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `OrderId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Version` int NOT NULL,
    `Action` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `ActorId` char(36) COLLATE ascii_general_ci NOT NULL,
    `ActorName` varchar(160) CHARACTER SET utf8mb4 NOT NULL,
    `OccurredUtc` datetime(6) NOT NULL,
    CONSTRAINT `PK_WorkOrderEvents` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_WorkOrderEvents_WorkOrders_OrderId` FOREIGN KEY (`OrderId`) REFERENCES `WorkOrders` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `WorkOrderRequestLines` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `OrderId` char(36) COLLATE ascii_general_ci NOT NULL,
    `ServiceId` char(36) COLLATE ascii_general_ci NOT NULL,
    `CatalogVersion` int NOT NULL,
    `Code` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(160) CHARACTER SET utf8mb4 NOT NULL,
    `Unit` varchar(16) CHARACTER SET utf8mb4 NOT NULL,
    `StandardHours` decimal(8,4) NULL,
    CONSTRAINT `PK_WorkOrderRequestLines` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_WorkOrderRequestLines_ServiceDefinitions_ServiceId` FOREIGN KEY (`ServiceId`) REFERENCES `ServiceDefinitions` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_WorkOrderRequestLines_WorkOrders_OrderId` FOREIGN KEY (`OrderId`) REFERENCES `WorkOrders` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE UNIQUE INDEX `IX_CrmEnergyTypes_CompanyId_Code` ON `CrmEnergyTypes` (`CompanyId`, `Code`);

CREATE INDEX `IX_CrmVehicles_CompanyId_CustomerId` ON `CrmVehicles` (`CompanyId`, `CustomerId`);

CREATE INDEX `IX_CrmVehicles_CompanyId_EnergyId` ON `CrmVehicles` (`CompanyId`, `EnergyId`);

CREATE INDEX `IX_CrmVehicles_CompanyId_ModelId` ON `CrmVehicles` (`CompanyId`, `ModelId`);

CREATE UNIQUE INDEX `IX_CrmVehicles_CompanyId_Plate_Province` ON `CrmVehicles` (`CompanyId`, `Plate`, `Province`);

CREATE INDEX `IX_CrmVehicles_CompanyId_TypeId` ON `CrmVehicles` (`CompanyId`, `TypeId`);

CREATE UNIQUE INDEX `IX_CrmVehicles_CompanyId_Vin` ON `CrmVehicles` (`CompanyId`, `Vin`);

CREATE UNIQUE INDEX `IX_CrmVehicleTypes_CompanyId_Code` ON `CrmVehicleTypes` (`CompanyId`, `Code`);

CREATE UNIQUE INDEX `IX_WorkOrderEvents_OrderId_Version` ON `WorkOrderEvents` (`OrderId`, `Version`);

CREATE UNIQUE INDEX `IX_WorkOrderRequestLines_OrderId_ServiceId` ON `WorkOrderRequestLines` (`OrderId`, `ServiceId`);

CREATE INDEX `IX_WorkOrderRequestLines_ServiceId` ON `WorkOrderRequestLines` (`ServiceId`);

CREATE INDEX `IX_WorkOrders_CompanyId_BranchId_CreatedUtc` ON `WorkOrders` (`CompanyId`, `BranchId`, `CreatedUtc`);

CREATE UNIQUE INDEX `IX_WorkOrders_CompanyId_BranchId_CreateKey` ON `WorkOrders` (`CompanyId`, `BranchId`, `CreateKey`);

CREATE INDEX `IX_WorkOrders_CompanyId_CustomerId` ON `WorkOrders` (`CompanyId`, `CustomerId`);

CREATE UNIQUE INDEX `IX_WorkOrders_CompanyId_Number` ON `WorkOrders` (`CompanyId`, `Number`);

CREATE INDEX `IX_WorkOrders_CompanyId_VehicleId_ReceivedUtc` ON `WorkOrders` (`CompanyId`, `VehicleId`, `ReceivedUtc`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261013132633_VehicleIntake', '9.0.20');

COMMIT;

