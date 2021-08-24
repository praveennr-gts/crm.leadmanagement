SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestUpdateContact].[test UpdateContact validate BuyerPreference_Delete]
AS 
BEGIN

	--ARRANGE
	DROP TABLE IF EXISTS actual;
    DROP TABLE IF EXISTS expected;
    
	EXEC tSQLt.FakeTable @TableName = 'Contact', @Identity = 1, @Defaults = 1;	
	EXEC tSQLt.FakeTable @TableName = 'ContactTag', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactSecondaryOwners', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactPhones', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactEmails', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactCompanies', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactAddresses', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactTypes', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactLocation', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactPropertyType', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactLifestyle', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactChannel', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactClientCustomerType', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactPropertyDescriptionType', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'Contact_Note', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'Contact_ExternalSync', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'BuyerPreference', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'Lead', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'RecordLookup', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'LeadRecordAssociation', @Identity = 1, @Defaults = 1;

	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_CreateCalendarEvent';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_AddcontactFamilyMember';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_RemoveContactFamilyMember';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_UpdateContactFamilyMember';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_AppendLeadActivity';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_AddUpdateContactListingPreference';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_ContactListingAddressUpdate';	
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_ReassignLead';	
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_GTS_ConsultantAssignedNotification';

	SELECT 
		IdContact,
		Bedrooms,
		Bathrooms,
		MinPriceResidential,
		MaxPriceResidential,
		MinSqFtResidential,
		MaxSqFtResidential,
		LotAcreage,
		IsDoormanRequired,
		PetsAllowed,
		IsPrimaryResidence,
		IsIncomeProperty,
		IsCurrentlyRenting,
		MinCeilingHeight,
		MaxCeilingHeight,
		HasLoadingDock,
		MinPercentageOfOffice,
		MaxPercentageOfOffice,
		MinCapRate,
		MaxCapRate,
		MinPriceCommercial,
		MaxPriceCommercial,
		MinSqFtCommercial,
		MaxSqFtCommercial,
		IdLevelOfInterest,		
		ResidentialBudget,
		CommercialBudget,
		IdPropertyPurpose
	INTO actual
	FROM BuyerPreference;

	SELECT 
		IdContact,
		Bedrooms,
		Bathrooms,
		MinPriceResidential,
		MaxPriceResidential,
		MinSqFtResidential,
		MaxSqFtResidential,
		LotAcreage,
		IsDoormanRequired,
		PetsAllowed,
		IsPrimaryResidence,
		IsIncomeProperty,
		IsCurrentlyRenting,
		MinCeilingHeight,
		MaxCeilingHeight,
		HasLoadingDock,
		MinPercentageOfOffice,
		MaxPercentageOfOffice,
		MinCapRate,
		MaxCapRate,
		MinPriceCommercial,
		MaxPriceCommercial,
		MinSqFtCommercial,
		MaxSqFtCommercial,
		IdLevelOfInterest,		
		ResidentialBudget,
		CommercialBudget,
		IdPropertyPurpose
	INTO expected
	FROM BuyerPreference;

	DECLARE @testIdContact INT = 1;		
	
	INSERT INTO contact(IdAgent,IdAccount,IdAccountGroup,DateCreated,Active,SubscribedToEmails,FirstName,LastName,IdContactStatus,AccountHierarchy)
	SELECT '551-Ragul',551,526,GETDATE(),1,1,'Ragul','Balakrishnan',10,'526/526/1/777/12/551'

	DECLARE @testContactEmails ContactEmailTVP;
	INSERT INTO @testContactEmails(IdContactEmail, Email, Verified, [Primary])
		VALUES(1, 'ragul@gabriels.net', 1, 1), (2, 'ragultest@gabriels.net', 1, 0);

	DECLARE @testContactTypes ContactTypeTVP 
	INSERT INTO @testContactTypes
		(IdContactType, Name)
	SELECT
		IdContactType,
		Name
	FROM Contact_ContactTypes
	WHERE LeadType = 'Sellar';

	INSERT INTO ContactTypes(IdContact,IdContactType)
	SELECT 1 , 9

	INSERT INTO BuyerPreference([IdContact]
      ,[Bedrooms]
      ,[Bathrooms]
      ,[MinPriceResidential]
      ,[MaxPriceResidential]
      ,[MinSqFtResidential]
      ,[MaxSqFtResidential]
      ,[LotAcreage]
      ,[IsDoormanRequired]
      ,[PetsAllowed]
      ,[IsPrimaryResidence]
      ,[IsIncomeProperty]
      ,[IsCurrentlyRenting]
      ,[MinCeilingHeight]
      ,[MaxCeilingHeight]
      ,[HasLoadingDock]
      ,[MinPercentageOfOffice]
      ,[MaxPercentageOfOffice]
      ,[MinCapRate]
      ,[MaxCapRate]
      ,[MinPriceCommercial]
      ,[MaxPriceCommercial]
      ,[MinSqFtCommercial]
      ,[MaxSqFtCommercial]
      ,[IdLevelOfInterest]
      ,[ResidentialBudget]
      ,[CommercialBudget]
      ,[IdPropertyPurpose])

	  SELECT 1,3,3,250000,350000,3000,3500,'1/4 Acre +',1,1,1,1,1,10,20,1,0,0,0,0,0,0,0,0,0,'350000.00','0.00',1

	DECLARE @testBedrooms INT = 3,
		@testBathrooms INT = 3,
		@testMinPriceResidential DECIMAL(18, 0) = 2500000,
		@testMaxPriceResidential DECIMAL(18, 0) = 3500000,
		@testMinSqFtResidential DECIMAL(18, 0) = 3000,
		@testMaxSqFtResidential DECIMAL(18, 0) = 3500,
		@testLotAcreage NVARCHAR(25) = '1/4 Acre +',
		@testIsDoormanRequired BIT = 1,
		@testPetsAllowed BIT = 1,
		@testIsPrimaryResidence BIT = 1,
		@testIsIncomeProperty BIT = 1,
		@testIsCurrentlyRenting BIT = 1,
		@testMinCeilingHeight DECIMAL(18, 0) = 10,
		@testMaxCeilingHeight DECIMAL(18, 0) = 20,
		@testHasLoadingDock BIT = 1,
		@testMinPercentageOfOffice DECIMAL(18, 0) = 0,
		@testMaxPercentageOfOffice DECIMAL(18, 0) = 0,
		@testMinCapRate DECIMAL(18, 0) = 0,
		@testMaxCapRate DECIMAL(18, 0) = 0,
		@testMinPriceCommercial DECIMAL(18, 0) = 0,
		@testMaxPriceCommercial DECIMAL(18, 0) = 0,
		@testMinSqFtCommercial DECIMAL(18, 0) = 0,
		@testMaxSqFtCommercial DECIMAL(18, 0) = 0,
		@testIdLevelOfInterest INT = 0,
		@testResidentialBudget DECIMAL(14, 2) = 350000.00,
		@testCommercialBudget DECIMAL(14, 2) = 0.00,
		@testIdPropertyPurpose INT = (SELECT IdPropertyPurpose FROM Configuration_PropertyPurposes WHERE IdWebsite = 0 AND [Key] = 'Primary-1')

	--INSERT INTO expected
	--	(IdContact, Bedrooms, Bathrooms, MinPriceResidential, MaxPriceResidential, MinSqFtResidential, MaxSqFtResidential, LotAcreage,
	--	 IsDoormanRequired, PetsAllowed, IsPrimaryResidence, IsIncomeProperty, IsCurrentlyRenting, MinCeilingHeight, MaxCeilingHeight,
	--	 HasLoadingDock, MinPercentageOfOffice, MaxPercentageOfOffice, MinCapRate, MaxCapRate, MinPriceCommercial, MaxPriceCommercial,
	--	 MinSqFtCommercial, MaxSqFtCommercial, IdLevelOfInterest, ResidentialBudget, CommercialBudget, IdPropertyPurpose)
 --   SELECT
	--	IdContact			=	1,
	--	Bedrooms			=	@testBedrooms,
	--	Bathrooms			=	@testBathrooms,
	--	MinPriceResidential	=	@testMinPriceResidential,
	--	MaxPriceResidential	=	@testMaxPriceResidential,
	--	MinSqFtResidential	=	@testMinSqFtResidential,
	--	MaxSqFtResidential	=	@testMaxSqFtResidential,
	--	LotAcreage			=	@testLotAcreage,
	--	IsDoormanRequired	=	@testIsDoormanRequired,
	--	PetsAllowed			=	@testPetsAllowed,
	--	IsPrimaryResidence	=	@testIsPrimaryResidence,
	--	IsIncomeProperty	=	@testIsIncomeProperty,
	--	IsCurrentlyRenting	=	@testIsCurrentlyRenting,
	--	MinCeilingHeight	=	@testMinCeilingHeight,
	--	MaxCeilingHeight	=	@testMaxCeilingHeight,
	--	HasLoadingDock		=	@testHasLoadingDock,
	--	MinPercentageOfOffice	=	@testMinPercentageOfOffice,
	--	MaxPercentageOfOffice	=	@testMaxPercentageOfOffice,
	--	MinCapRate			=	@testMinCapRate,
	--	MaxCapRate			=	@testMaxCapRate,
	--	MinPriceCommercial	=	@testMinPriceCommercial,
	--	MaxPriceCommercial	=	@testMaxPriceCommercial,
	--	MinSqFtCommercial	=	@testMinSqFtCommercial,
	--	MaxSqFtCommercial	=	@testMaxSqFtCommercial,
	--	IdLevelOfInterest	=	@testIdLevelOfInterest,		
	--	ResidentialBudget	=	@testResidentialBudget,
	--	CommercialBudget	=	@testCommercialBudget,
	--	IdPropertyPurpose	=	@testIdPropertyPurpose;

	EXECUTE [dbo].[usp_CRM_UpdateContact] 
		@IdContact = @testIdContact
		,@ContactEmails			= @testContactEmails
		,@ContactTypes = @testContactTypes
		,@Bedrooms =	@testBedrooms
	,@Bathrooms = @testBathrooms
	,@MinPriceResidential = @testMinPriceResidential
	,@MaxPriceResidential = @testMaxPriceResidential
	,@MinSqFtResidential = @testMinSqFtResidential
	,@MaxSqFtResidential = @testMaxSqFtResidential
	,@MinPriceCommercial = @testMinPriceCommercial
	,@MaxPriceCommercial = @testMaxPriceCommercial
	,@MinSqFtCommercial = @testMinSqFtCommercial
	,@MaxSqFtCommercial = @testMaxSqFtCommercial
	,@LotAcreage = @testLotAcreage
	,@IsDoormanRequired = @testIsDoormanRequired
	,@PetsAllowed = @testPetsAllowed
	,@IsPrimaryResidence = @testIsPrimaryResidence
	,@IsIncomeProperty = @testIsIncomeProperty
	,@IsCurrentlyRenting = @testIsCurrentlyRenting
	,@MinCeilingHeight = @testMinCeilingHeight
	,@MaxCeilingHeight = @testMaxCeilingHeight
	,@HasLoadingDock = @testHasLoadingDock
	,@MinPercentageOfOffice = @testMinPercentageOfOffice
	,@MaxPercentageOfOffice = @testMaxPercentageOfOffice
	,@MinCapRate = @testMinCapRate
	,@MaxCapRate = @testMaxCapRate
	,@IdLevelOfInterest = @testIdLevelOfInterest
	,@ResidentialBudget = @testResidentialBudget
	,@CommercialBudget = @testCommercialBudget
	,@IdPropertyPurpose = @testIdPropertyPurpose
	

		
    INSERT INTO actual
		(IdContact, Bedrooms, Bathrooms, MinPriceResidential, MaxPriceResidential, MinSqFtResidential, MaxSqFtResidential, LotAcreage,
		 IsDoormanRequired, PetsAllowed, IsPrimaryResidence, IsIncomeProperty, IsCurrentlyRenting, MinCeilingHeight, MaxCeilingHeight,
		 HasLoadingDock, MinPercentageOfOffice, MaxPercentageOfOffice, MinCapRate, MaxCapRate, MinPriceCommercial, MaxPriceCommercial,
		 MinSqFtCommercial, MaxSqFtCommercial, IdLevelOfInterest, ResidentialBudget, CommercialBudget, IdPropertyPurpose)
    SELECT
		IdContact,
		Bedrooms,
		Bathrooms,
		MinPriceResidential,
		MaxPriceResidential,
		MinSqFtResidential,
		MaxSqFtResidential,
		LotAcreage,
		IsDoormanRequired,
		PetsAllowed,
		IsPrimaryResidence,
		IsIncomeProperty,
		IsCurrentlyRenting,
		MinCeilingHeight,
		MaxCeilingHeight,
		HasLoadingDock,
		MinPercentageOfOffice,
		MaxPercentageOfOffice,
		MinCapRate,
		MaxCapRate,
		MinPriceCommercial,
		MaxPriceCommercial,
		MinSqFtCommercial,
		MaxSqFtCommercial,
		IdLevelOfInterest,		
		ResidentialBudget,
		CommercialBudget,
		IdPropertyPurpose
    FROM BuyerPreference;
	
	--ASSERT
    EXECUTE tSQLt.AssertEqualsTable 
             'expected', 
             'actual';

END
GO
GRANT EXEC
	ON [test UpdateContact validate BuyerPreference_Delete]
	TO CRM