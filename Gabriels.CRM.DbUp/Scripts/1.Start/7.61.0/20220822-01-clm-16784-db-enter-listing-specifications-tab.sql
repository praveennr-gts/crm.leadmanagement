
IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EL_Specifications_PhoneType'
		)
BEGIN
	CREATE TABLE EL_Specifications_PhoneType (
		[IdPhoneType] INT IDENTITY(1, 1)
		,[Name] NVARCHAR(300)
		)

	INSERT INTO EL_Specifications_PhoneType([Name])
	SELECT 'Mobile'
	UNION ALL
	SELECT 'Phone'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EL_Specifications_OpenhouseType'
		)
BEGIN
	CREATE TABLE EL_Specifications_OpenhouseType (
		[IdOpenhouseType] INT IDENTITY(1, 1)
		,[Name] NVARCHAR(300)
		)

	INSERT INTO EL_Specifications_OpenhouseType([Name])
	SELECT 'Onsite'
	UNION ALL
	SELECT 'Virtual'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EL_Specifications_OpenhouseTime'
		)
BEGIN
	CREATE TABLE EL_Specifications_OpenhouseTime (
		[IdTime] INT IDENTITY(1, 1)
		,[Name] NVARCHAR(300)
		)

	INSERT INTO EL_Specifications_OpenhouseTime([Name])
	SELECT 'By appointment only'
	UNION ALL
	SELECT 'Interval'
	UNION ALL
	SELECT 'Custom'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EL_Specifications_FinancialTimePeriod'
		)
BEGIN
	CREATE TABLE EL_Specifications_FinancialTimePeriod (
		[IdTimePeriod] INT IDENTITY(1, 1)
		,[Name] NVARCHAR(300)
		)

	INSERT INTO EL_Specifications_FinancialTimePeriod([Name])
	SELECT 'Annually'
	UNION ALL
	SELECT 'Monthly'
	UNION ALL
	SELECT 'Weekly'
	UNION ALL
	SELECT 'Daily'
	UNION ALL
	SELECT 'Quarterly'
	UNION ALL
	SELECT 'Season'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_ManuallyEntered'
		)
BEGIN
	CREATE TABLE EnterListings_ManuallyEntered (
		[Id] INT IDENTITY(1, 1)
		,[IdAccountGroup] [int] NOT NULL
		,[IdAccount] [int] NOT NULL
		,[IdListingType] [int] NOT NULL
		,[IdListingStatus] [int] NOT NULL
		,[IdPropertyType] [int] NOT NULL
		,[IdListing] [nvarchar](100) NOT NULL
		,[IdMLS] [nvarchar](100) NOT NULL
		,[IdLanguage] INT NULL
		,[BuiltYear] [nvarchar](16) NULL
		,[BuildingName] [nvarchar](50) NULL
		,[Address] [nvarchar](300) NULL
		,[UnitAptId] [nvarchar](50) NULL
		,[AddrDisplay] [nvarchar](300) NULL
		,[AddrCountry] [nvarchar](200) NULL
		,[AddrCity] [nvarchar](200) NULL
		,[AddrState] [nvarchar](200) NULL
		,[AddrZip] [nvarchar](12) NULL
		,[AddrNeighborhood] [nvarchar](200) NULL
		,[Subdivision] [nvarchar](100) NULL
		,[Price] [money] NULL
		,[RealEstateTaxAnnual] [money] NULL
		,[RealEstateTaxMonthly] [money] NULL
		,[ListedPrice] [money] NULL
		,[SoldPrice] [money] NULL
		,[SoldDate] [datetime] NULL
		,[Bedroom] [int] NULL
		,[BathsFull] [int] NULL
		,[BathsPartial] [int] NULL
		,[SqFootAveragePrice] [money] NULL
		,[LotAcreage] [decimal](18, 4) NULL
		,[LotSize] [nvarchar](50) NULL
		,[RoomsTotal] [decimal](18, 2) NULL
		,[AreaDescription] [nvarchar](4000) NULL
		,[SchoolDistrictId] [nvarchar](50) NULL
		,[SchoolElementary] [nvarchar](100) NULL
		,[SchoolHigh] [nvarchar](100) NULL
		,[SchoolMiddle] [nvarchar](100) NULL
		,[IdFinancialTimePeriod] [int] NULL
		,[ProcessStatus] INT
		,[DateCreated] DATETIME
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_ManuallyEntered_Agents'
		)
BEGIN
CREATE TABLE EnterListings_ManuallyEntered_Agents 
	(
	[IdNo] INT IDENTITY(1, 1)
	,[IdListing] [nvarchar](100) 
	,[IdAgent] [nvarchar](100) 
	,[AgentName] NVARCHAR(300)
	,[Phone1] NVARCHAR(200)
	,[Phone2] NVARCHAR(200)
	,[IdPhone1Type] INT
	,[IdPhone2Type] INT
	,[Email] NVARCHAR(300)
	)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_ManuallyEntered_OpenHouses'
		)
BEGIN
CREATE TABLE EnterListings_ManuallyEntered_OpenHouses
	(
	[IdNo] INT IDENTITY(1, 1)
	,[IdListing] [nvarchar](100) 
	,[OpenHouseDate] [datetime] NULL
	,[IdOpenHouseTime] INT NULL
	,[IdOpenHouseType] INT NULL
	)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_Edited'
		)
BEGIN
	CREATE TABLE EnterListings_Edited (
		[Id] INT IDENTITY(1, 1)
		,[IdAccountGroup] [int] NOT NULL
		,[IdAccount] [int] NOT NULL
		,[IdListingType] [int] NOT NULL
		,[IdListingStatus] [int] NOT NULL
		,[IdPropertyType] [int] NOT NULL
		,[IdListing] [nvarchar](100) NULL
		,[IdMLS] [nvarchar](100) NOT NULL
		,[IdLanguage] INT NULL
		,[BuiltYear] [nvarchar](16) NULL
		,[BuildingName] [nvarchar](50) NULL
		,[Address] [nvarchar](300) NULL
		,[UnitAptId] [nvarchar](50) NULL
		,[AddrDisplay] [nvarchar](300) NULL
		,[AddrCountry] [nvarchar](200) NULL
		,[AddrCity] [nvarchar](200) NULL
		,[AddrState] [nvarchar](200) NULL
		,[AddrZip] [nvarchar](12) NULL
		,[AddrNeighborhood] [nvarchar](200) NULL
		,[Subdivision] [nvarchar](100) NULL
		,[Price] [money] NULL
		,[RealEstateTaxAnnual] [money] NULL
		,[RealEstateTaxMonthly] [money] NULL
		,[ListedPrice] [money] NULL
		,[SoldPrice] [money] NULL
		,[SoldDate] [datetime] NULL
		,[Bedroom] [int] NULL
		,[BathsFull] [int] NULL
		,[BathsPartial] [int] NULL
		,[SqFootAveragePrice] [money] NULL
		,[LotAcreage] [decimal](18, 4) NULL
		,[LotSize] [nvarchar](50) NULL
		,[RoomsTotal] [decimal](18, 2) NULL
		,[AreaDescription] [nvarchar](4000) NULL
		,[SchoolDistrictId] [nvarchar](50) NULL
		,[SchoolElementary] [nvarchar](100) NULL
		,[SchoolHigh] [nvarchar](100) NULL
		,[SchoolMiddle] [nvarchar](100) NULL
		,[IdFinancialTimePeriod] [int] NULL
		,[ProcessStatus] INT
		,[DateCreated] DATETIME
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_Edited_Agents'
		)
BEGIN
CREATE TABLE EnterListings_Edited_Agents 
	(
	[IdNo] INT IDENTITY(1, 1)
	,[IdListing] [nvarchar](100)
	,[IdAgent] [nvarchar](100) 
	,[AgentName] NVARCHAR(300)
	,[Phone1] NVARCHAR(200)
	,[Phone2] NVARCHAR(200)
	,[IdPhone1Type] INT
	,[IdPhone2Type] INT
	,[Email] NVARCHAR(300)
	)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_Edited_OpenHouses'
		)
BEGIN
CREATE TABLE EnterListings_Edited_OpenHouses
	(
	[IdNo] INT IDENTITY(1, 1)
	,[IdListing] [nvarchar](100)
	,[OpenHouseDate] [datetime] NULL
	,[IdOpenHouseTime] INT NULL
	,[IdOpenHouseType] INT NULL
	)
END
GO

IF type_id('[dbo].[EnterListingsAgentsTVP]') IS NOT NULL
	DROP TYPE [dbo].[EnterListingsAgentsTVP];

CREATE TYPE [dbo].[EnterListingsAgentsTVP] AS TABLE (
	[IdNo] INT NULL
	,[IdAgent] [nvarchar](100) 
	,[AgentName] NVARCHAR(300) NULL
	,[Phone1] NVARCHAR(200) NULL
	,[Phone2] NVARCHAR(200) NULL
	,[IdPhone1Type] INT NULL
	,[IdPhone2Type] INT NULL
	,[Email] NVARCHAR(300) NULL
	)
GO

IF type_id('[dbo].[EnterListingsOpenHousesTVP]') IS NOT NULL
	DROP TYPE [dbo].[EnterListingsOpenHousesTVP];

CREATE TYPE [dbo].[EnterListingsOpenHousesTVP] AS TABLE (
	[IdNo] INT NULL
	,[OpenHouseDate] [datetime] NULL
	,[IdOpenHouseTime] INT NULL
	,[IdOpenHouseType] INT NULL
	)
GO

DECLARE @IdRole1 INT
	,@IdRole2 INT
	,@IdPermission INT

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [Permissions]
		WHERE [Key] = 'manage-enter-listing'
		)
BEGIN
	INSERT INTO [Permissions] (
		[Key]
		,[PermissionName]
		,[Category]
		,[IsRoleSpecific]
		)
	SELECT 'manage-enter-listing'
		,'Manage Enter Listing'
		,'Listings'
		,0

	SET @IdPermission = SCOPE_IDENTITY()
	SET @IdRole1 = (
			SELECT IdRole
			FROM Roles
			WHERE IdWebsite = 680
				AND RoleName LIKE '%AgentWebsite%'
			)
	SET @IdRole2 = (
			SELECT IdRole
			FROM Roles
			WHERE IdWebsite = 680
				AND RoleName LIKE '%FullVelocity%'
			)

	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT @IdRole1
		,@IdPermission
	
	UNION ALL
	
	SELECT @IdRole2
		,@IdPermission
END
GO

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableEnterListing', 'true')
FROM Configuration_Feature A
WHERE IdAccountgroup = 680
GO
