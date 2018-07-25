IF Not EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'ContactLocation'
                 AND COLUMN_NAME = 'Region') 
Alter Table ContactLocation add Region varchar(50)

GO
IF OBJECT_ID('usp_CRM_CreateContact') IS NOT NULL
Drop Procedure usp_CRM_CreateContact

GO
IF OBJECT_ID('usp_CRM_UpdateContact') IS NOT NULL
Drop Procedure usp_CRM_UpdateContact

Go

DROP TYPE [dbo].[ContactLocationTVP]
GO

CREATE TYPE [dbo].[ContactLocationTVP] AS TABLE(
	[IdContactLocation] [int] NULL,
	[Name] [varchar](50) NULL,
	[Action] [varchar](20) NULL,
	[Region] [varchar](50) NULL
)
GO

IF TYPE_ID('[dbo].[ContactTagTVP]') IS NOT NULL
	DROP TYPE [dbo].[ContactTagTVP]
GO

/****** Object:  UserDefinedTableType [dbo].[ContactTagTVP]    Script Date: 7/19/2018 4:39:41 PM ******/
CREATE TYPE [dbo].[ContactTagTVP] AS TABLE(
	[IdTag] [int] NULL,
	[Name] [varchar](500) NULL,
	[IsPredefined] [bit] NULL,
	[Action] [varchar](20) NULL
)
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateContact]
	-- @IdContactGroup=0,@IdAgent='495-me2984371',@IdAccount=495,@IdAccountGroup=493,@Name='settu sundaram praveen tr',@Email='settusundarampraveen1@gabriels.net',
	--@Phone='123456',@AllowOverwrite='Y' 
	@IdContactGroup INT
	,@IdAgent VARCHAR(50)
	,@IdAccount INT
	,@IdAccountGroup INT
	,@Name NVARCHAR(100)
	,@ContactEmails CONTACTEMAILTVP readonly
	,@ExtraInfo VARCHAR(max) = '[]'
	,@ContactTag CONTACTTAGTVP readonly
	,@IdParentContact INT = NULL
	,@ShowResult CHAR(1) = 'Y'
	,@AllowOverwrite BIT = 0
	,@Consultant VARCHAR(200) = NULL
	,@Budget DECIMAL(14, 2) = 0
	,@Title VARCHAR(32) = NULL
	,@Birthday DATE = NULL
	,@Anniversary DATE = NULL
	,@IdPurchaseType INT = NULL
	,@PurchaseDate DATE = NULL
	,@SubscribedToEmails BIT = 1
	,@DateModified DATETIME = NULL
	,@ExternalSyncId VARCHAR(200) = NULL
	,@ContactPhones CONTACTPHONETVP readonly
	,@AutoConvertToLead BIT = 0
	,@AdditionalInfo VARCHAR(max) = NULL
	,@Website VARCHAR(255) = NULL
	,@OfficeLocation VARCHAR(255) = NULL
	,@IdWebsite INT = NULL
	,@IdCompany INT = NULL
	,@CompanyName VARCHAR(128) = NULL
	,@CompanyEmployeeCount INT = NULL
	,@ContactAddresses CONTACTADDRESSTVP readonly
	,@ContactListings CONTACTLISTINGTVP readonly
	,@ContactFamilyMembers CONTACTFAMILYMEMBERTVP readonly
	,@ContactTypes CONTACTTYPETVP readonly
	,@Comments NVARCHAR(max) = NULL
	,@IdLeadStatus INT = NULL
	,@IdLeadType INT = NULL
	,@AuthenticationToken VARCHAR(500) = NULL
	,@LeadFlag VARCHAR(max) = NULL
	,@ConvertToLead BIT = 0
	,@ContactLocations CONTACTLOCATIONTVP readonly
	,@ContactAreas CONTACTAREATVP readonly
	,@ContactPropertyTypes CONTACTPROPERTYTYPETVP readonly
	,@ContactLifeStyles CONTACTLIFESTYLETVP readonly
	,@ContactChannels CONTACTCHANNELTVP readonly
	,@ContactClientCustomerTypes CONTACTCLIENTCUSTOMERTYPETVP readonly
	,@ContactPropertyDescriptionTypes CONTACTPROPERTYDESCRIPTIONTYPETVP readonly
	,@Bedrooms INT = NULL
	,@Bathrooms INT = NULL
	,@MinPriceResidential DECIMAL(18, 0) = NULL
	,@MaxPriceResidential DECIMAL(18, 0) = NULL
	,@MinSqFtResidential DECIMAL(18, 0) = NULL
	,@MaxSqFtResidential DECIMAL(18, 0) = NULL
	,@MinPriceCommercial DECIMAL(18, 0) = NULL
	,@MaxPriceCommercial DECIMAL(18, 0) = NULL
	,@MinSqFtCommercial DECIMAL(18, 0) = NULL
	,@MaxSqFtCommercial DECIMAL(18, 0) = NULL
	,@LotAcreage NVARCHAR(25) = NULL
	,@IsDoormanRequired BIT = NULL
	,@PetsAllowed BIT = NULL
	,@IsPrimaryResidence BIT = NULL
	,@IsIncomeProperty BIT = NULL
	,@IsCurrentlyRenting BIT = NULL
	,@MinCeilingHeight DECIMAL(18, 0) = NULL
	,@MaxCeilingHeight DECIMAL(18, 0) = NULL
	,@HasLoadingDock BIT = NULL
	,@MinPercentageOfOffice DECIMAL(18, 0) = NULL
	,@MaxPercentageOfOffice DECIMAL(18, 0) = NULL
	,@MinCapRate NUMERIC(5, 2) = NULL
	,@MaxCapRate NUMERIC(5, 2) = NULL
	,@ContactNotes CONTACTNOTETVP readonly
	,@IdLevelOfInterest INT = NULL
	,@Referral DECIMAL(4, 2) = NULL
AS
BEGIN
	SELECT 1;
END

GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateContact] @IdContact INT
	,@SubscribedToEmails BIT = NULL
	,@IdContactGroup INT = NULL
	,@Name NVARCHAR(100) = NULL
	,@ExtraInfo VARCHAR(MAX) = NULL
	,@ContactTag ContactTagTVP READONLY
	,@Active BIT = 1
	,@ExternalSyncId VARCHAR(500) = NULL
	,@IdAgent VARCHAR(500) = NULL
	,@AuthenticationToken VARCHAR(500) = NULL
	,@ContactType VARCHAR(100) = NULL
	,@Consultant VARCHAR(200) = NULL
	,@Budget DECIMAL(14, 2) = NULL
	,@Title VARCHAR(32) = NULL
	,@Birthday DATE = NULL
	,@Anniversary DATE = NULL
	,@IdCompany INT = NULL
	,@IdPurchaseType INT = NULL
	,@PurchaseDate DATE = NULL
	,@DateModified DATETIME = NULL
	,@ContactPhones ContactPhoneTVP READONLY
	,@ContactEmails ContactEmailTVP READONLY
	,@AdditionalInfo VARCHAR(Max) = NULL
	,@Website VARCHAR(255) = NULL
	,@OfficeLocation VARCHAR(255) = NULL
	,@IdWebsite INT = NULL
	,@CompanyName VARCHAR(128) = NULL
	,@CompanyEmployeeCount INT = NULL
	,@ContactAddresses ContactAddressTVP READONLY
	,@ContactListings ContactListingTVP READONLY
	,@ContactFamilyMembers ContactFamilyMemberTVP READONLY
	,@ContactTypes ContactTypeTVP READONLY
	,@Comments NVARCHAR(MAX)
	,@IdLeadStatus INT
	,@IdLeadType INT
	,@LeadFlag VARCHAR(MAX) = NULL
	,@ContactLocations ContactLocationTVP READONLY
	,@ContactAreas ContactAreaTVP READONLY
	,@ContactPropertyTypes ContactPropertyTypeTVP READONLY
	,@ContactLifeStyles ContactLifeStyleTVP READONLY
	,@ContactChannels ContactChannelTVP READONLY
	,@ContactClientCustomerTypes ContactClientCustomerTypeTVP READONLY
	,@ContactPropertyDescriptionTypes ContactPropertyDescriptionTypeTVP READONLY
	,@Bedrooms INT = NULL
	,@Bathrooms INT = NULL
	,@MinPriceResidential DECIMAL(18, 0) = NULL
	,@MaxPriceResidential DECIMAL(18, 0) = NULL
	,@MinSqFtResidential DECIMAL(18, 0) = NULL
	,@MaxSqFtResidential DECIMAL(18, 0) = NULL
	,@MinPriceCommercial DECIMAL(18, 0) = NULL
	,@MaxPriceCommercial DECIMAL(18, 0) = NULL
	,@MinSqFtCommercial DECIMAL(18, 0) = NULL
	,@MaxSqFtCommercial DECIMAL(18, 0) = NULL
	,@LotAcreage NVARCHAR(25) = NULL
	,@IsDoormanRequired BIT = NULL
	,@PetsAllowed BIT = NULL
	,@IsPrimaryResidence BIT = NULL
	,@IsIncomeProperty BIT = NULL
	,@IsCurrentlyRenting BIT = NULL
	,@MinCeilingHeight DECIMAL(18, 0) = NULL
	,@MaxCeilingHeight DECIMAL(18, 0) = NULL
	,@HasLoadingDock BIT = NULL
	,@MinPercentageOfOffice DECIMAL(18, 0) = NULL
	,@MaxPercentageOfOffice DECIMAL(18, 0) = NULL
	,@MinCapRate DECIMAL(18, 0) = NULL
	,@MaxCapRate DECIMAL(18, 0) = NULL
	,@ContactNotes ContactNoteTVP READONLY
	,@IdLevelOfInterest INT = NULL
	,@Referral DECIMAL(4, 2) = NULL
AS
BEGIN
	SELECT 1;
END

GO