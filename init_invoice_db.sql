DROP DATABASE IF EXISTS Invoice_DB;
CREATE DATABASE Invoice_DB;
GO

USE Invoice_DB;
GO

CREATE TABLE Tenants (
	TenantId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
	CompanyName NVARCHAR(150) NOT NULL,
	CreatedAt DATETIME2 DEFAULT GETDATE(),
	IsActive BIT DEFAULT 1
);

CREATE TABLE Users (
	UserId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
	TenantId UNIQUEIDENTIFIER NOT NULL,
	Email NVARCHAR(256) NOT NULL,
	PasswordHash NVARCHAR(MAX) NOT NULL,
	UserRole NVARCHAR(50) NOT NULL,
	FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

CREATE TABLE Projects (
	ProjectId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
	TenantId UNIQUEIDENTIFIER NOT NULL,
	ProjectName NVARCHAR(200) NOT NULL,
	AllocatedBudget DECIMAL(18, 2) NOT NULL,
	FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

CREATE TABLE TimeLogs (
	LogId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
	TenantId UNIQUEIDENTIFIER NOT NULL,
	ProjectId UNIQUEIDENTIFIER NOT NULL,
	UserId UNIQUEIDENTIFIER NOT NULL,
	HoursWorked DECIMAL(4, 2) NOT NULL,
	LogDate DATE NOT NULL,
	IsInvoiced BIT DEFAULT 0,
	FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId),
	FOREIGN KEY (ProjectId) REFERENCES Projects(ProjectId),
	FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
GO

-- Mock Data

DECLARE @TenantAlpha UNIQUEIDENTIFIER = NEWID();
DECLARE @TenantApex UNIQUEIDENTIFIER = NEWID();

DECLARE @UserAlphaAdmin UNIQUEIDENTIFIER = NEWID();
DECLARE @UserAlphaContractor UNIQUEIDENTIFIER = NEWID();
DECLARE @UserApexAdmin UNIQUEIDENTIFIER = NEWID();
DECLARE @UserApexContractor UNIQUEIDENTIFIER = NEWID();

DECLARE @ProjAlphaWebDev UNIQUEIDENTIFIER = NEWID();
DECLARE @ProjApexBuildShed UNIQUEIDENTIFIER = NEWID();

INSERT INTO Tenants (TenantId, CompanyName) VALUES
(@TenantAlpha, 'Alpha Tech Solutions'),
(@TenantApex, 'Apex Construction Group');

INSERT INTO Users (UserId, TenantId, Email, PasswordHash, UserRole) VALUES
(@UserAlphaAdmin, @TenantAlpha, 'admin@alphatech.com', 'hashed_password_1', 'Admin'),
(@UserAlphaContractor, @TenantAlpha, 'dev1@alphatech.com', 'hashed_password_2', 'Contractor'),
(@UserApexAdmin, @TenantApex, 'ops@apexconstruction.com', 'hashed_password_3', 'Admin'),
(@UserApexContractor, @TenantApex, 'carpenter1@apexconstruction.com', 'hashed_password_4', 'Contractor');

INSERT INTO Projects (ProjectId, TenantId, ProjectName, AllocatedBudget) VALUES
(@ProjAlphaWebDev, @TenantAlpha, 'E-Commerce Backend Refactor', 15000.00),
(@ProjApexBuildShed, @TenantApex, 'Commercial Warehouse Framings', 45000.00);

INSERT INTO TimeLogs (LogId, TenantId, ProjectId, UserId, HoursWorked, LogDate, IsInvoiced) VALUES
(NEWID(), @TenantAlpha, @ProjAlphaWebDev, @UserAlphaContractor, 8.00, '2026-05-25', 0),
(NEWID(), @TenantAlpha, @ProjAlphaWebDev, @UserAlphaContractor, 6.50, '2026-05-26', 0),
(NEWID(), @TenantApex, @ProjApexBuildShed, @UserApexContractor, 10.00, '2026-05-27', 0);
GO