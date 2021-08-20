SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestUpdateContact].[test UpdateContact validate LandlordPreference_UpdateLandlordListingPreference]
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
	EXEC tSQLt.FakeTable @TableName = 'SellerPreference', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'SellerListingPreference', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'LandlordListingPreference', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'RenterListingPreference', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'Lead', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'RecordLookup', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'LeadRecordAssociation', @Identity = 1, @Defaults = 1;

	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_CreateCalendarEvent';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_AddcontactFamilyMember';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_RemoveContactFamilyMember';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_UpdateContactFamilyMember';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_AppendLeadActivity';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_AddUpdateBuyerPreference';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_ContactListingAddressUpdate';	
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_ReassignLead';	
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_GTS_ConsultantAssignedNotification';

	SELECT 
		IdContact,IdListing,Address1,Address2,Country,State,City,Zip,Bedrooms,Bathrooms,MinPrice,MaxPrice
	INTO actual
	FROM LandlordListingPreference;

	SELECT 
		IdContact,IdListing,Address1,Address2,Country,State,City,Zip,Bedrooms,Bathrooms,MinPrice,MaxPrice
	INTO expected
	FROM LandlordListingPreference;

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
	WHERE LeadType = 'Landlord';

	DECLARE @testLandlordListingPreference ContactListingPreferenceTVP
	INSERT INTO @testLandlordListingPreference(
	[IdListingPreference],
	[IdListing],
	[Address1],
	[Address2],
	[Country],
	[State],
	[City],
	[Zip],
	[Bedrooms],
	[Bathrooms],
	[MinPrice],
	[MaxPrice]
	)
	SELECT 1,'258-l-913-qlwt3t','111 Via Romaa',NULL,'USA','GA','Woodstocck','30188',4,2,371120,556680


	INSERT INTO ContactTypes(IdContact,IdContactType)
	SELECT 1 , 7

	INSERT INTO LandlordListingPreference(IdContact,IdListing,Address1,Address2,Country,State,City,Zip,Bedrooms,Bathrooms,MinPrice,MaxPrice)
	SELECT 1, '258-l-913-qlwt3t','111 Via Roma',NULL,'USA','GA','Woodstock','30188',4,2,371120,556680

	INSERT INTO expected
	(IdContact,
	[IdListing],
	[Address1],
	[Address2],
	[Country],
	[State],
	[City],
	[Zip],
	[Bedrooms],
	[Bathrooms],
	[MinPrice],
	[MaxPrice]
	)
	SELECT IdContact = 1,
	[IdListing] = [IdListing],
	[Address1] = [Address1],
	[Address2] = [Address2],
	[Country] = [Country],
	[State] = [State],
	[City] = [City],
	[Zip] = [Zip],
	[Bedrooms] = [Bedrooms],
	[Bathrooms] = [Bathrooms],
	[MinPrice] = [MinPrice],
	[MaxPrice] = [MaxPrice]
	FROM @testLandlordListingPreference

	
	EXECUTE [dbo].[usp_CRM_UpdateContact] 
		@IdContact = @testIdContact
		,@ContactEmails			= @testContactEmails
		,@ContactTypes = @testContactTypes
		,@LandlordListingPreference = @testLandlordListingPreference
		
		
    INSERT INTO actual
		(IdContact,IdListing,Address1,Address2,Country,State,City,Zip,Bedrooms,Bathrooms,MinPrice,MaxPrice)
    SELECT
		IdContact,IdListing,Address1,Address2,Country,State,City,Zip,Bedrooms,Bathrooms,MinPrice,MaxPrice
    FROM LandlordListingPreference;
	
	--ASSERT
    EXECUTE tSQLt.AssertEqualsTable 
             'expected', 
             'actual';

END
GO
GRANT EXEC
	ON [test UpdateContact validate LandlordPreference_UpdateLandlordListingPreference]
	TO CRM