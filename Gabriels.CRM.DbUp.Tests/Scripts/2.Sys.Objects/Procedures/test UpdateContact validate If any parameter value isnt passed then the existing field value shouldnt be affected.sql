SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestUpdateContact].[test UpdateContact validate If any parameter value isnt passed then the existing field value shouldnt be affected]
AS 
BEGIN

	--ARRANGE
	DROP TABLE IF EXISTS actual;
    DROP TABLE IF EXISTS expected;
    
	EXEC tSQLt.FakeTable @TableName = 'Contact', @Identity = 1, @Defaults = 1;	
	EXEC tSQLt.FakeTable @TableName = 'Contact_ExternalSync', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'Contact_Note', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactAddresses', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactChannel', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactClientCustomerType', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactCompanies', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactEmails', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactLifestyle', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactLocation', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactPhones', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactPropertyDescriptionType', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactPropertyType', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactSecondaryOwners', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactTag', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactTypes', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'Lead', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'LeadRecordAssociation', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'RecordLookup', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'LeadActivity', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'BuyerPreference', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'SellerPreference', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'RenterPreference', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'LandlordPreference', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'CalendarEvent', @Identity = 1, @Defaults = 1;	
		
	
	
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_CreateCalendarEvent';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_AddcontactFamilyMember';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_RemoveContactFamilyMember';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_UpdateContactFamilyMember';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_AppendLeadActivity';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_AddUpdateBuyerPreference';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_AddUpdateContactListingPreference';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_ContactListingAddressUpdate';	
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_ReassignLead';	
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_GTS_ConsultantAssignedNotification';

	

	SELECT 
		IdContact,
		FirstName,
		LastName,
		SubscribedToEmails,
		IdAccount,
		IdAgent,
		Consultant,
		Title,
		Birthday,
		Anniversary,
		IdCompany,
		ExtraInfo,
		IdPurchaseType,
		PurchaseDate,
		AdditionalInfo,
		Website,
		OfficeLocation,
		IdAppUserConsultant,
		IdContactStatus,
		Active,
		AccountHierarchy
	INTO actual
	FROM Contact;

	SELECT 
		IdContact,
		FirstName,
		LastName,
		SubscribedToEmails,
		IdAccount,
		IdAgent,
		Consultant,
		Title,
		Birthday,
		Anniversary,
		IdCompany,
		ExtraInfo,
		IdPurchaseType,
		PurchaseDate,
		AdditionalInfo,
		Website,
		OfficeLocation,
		IdAppUserConsultant,
		IdContactStatus,
		Active,
		AccountHierarchy
	INTO expected
	FROM Contact;
										         
	DECLARE  
			
			
	        @testIdContactStatus BIT            = 20
			,@testIdContact INT                  = 1;

			
	DECLARE @testIdAgent1 VARCHAR(50)         = '552-abms'
		,@testIdAccount1 INT                  = 552
		,@testIdAccountGroup1 INT             = 526
		,@testFirstName1 NVARCHAR(100)        = 'Test'
		,@testLastName1 NVARCHAR(100)         = 'John'
		,@testIdContactStatus1 INT            = 10
		,@testAccountHierarchy1 NVARCHAR(200) = '526/526/1/777/12/552'
		,@testEmail VARCHAR(50)               = 'test1@example.com'
		,@testPassword VARCHAR(50)            = '1236abcd';		
		
		
		

	SET IDENTITY_INSERT Contact ON;
	INSERT INTO Contact
		(IdContact, IdAgent, IdAccount, IdAccountGroup, DateCreated, Active, SubscribedToEmails, FirstName, LastName, IdContactStatus, AccountHierarchy,Consultant,Title,Birthday,
		Anniversary, 
		IdCompany, 
		ExtraInfo, IdPurchaseType, PurchaseDate, AdditionalInfo, Website, OfficeLocation, IdAppUserConsultant)
	SELECT
		IdContact			= @testIdContact,
		IdAgent				= @testIdAgent1,
		IdAccount			= @testIdAccount1,
		IdAccountGroup		= @testIdAccountGroup1,
		DateCreated			= GETDATE(),
		Active				= 1,
		SubscribedToEmails	= 1, 
		FirstName			= @testFirstName1, 
		LastName			= @testLastName1, 
		IdContactStatus		= @testIdContactStatus1, 
		AccountHierarchy	= @testAccountHierarchy1,
		Consultant			= NULL,
		Title				= NULL,
		Birthday			= NULL,
		Anniversary			= NULL,
		IdCompany			= 1,
		ExtraInfo			= NULL,
		IdPurchaseType		= NULL,
		PurchaseDate		= NULL,
		AdditionalInfo		= NULL,
		Website				= NULL,
		OfficeLocation		= NULL,
		IdAppUserConsultant = NULL
	SET IDENTITY_INSERT Contact OFF;


	SET IDENTITY_INSERT expected ON;
	INSERT INTO expected
		(IdContact,
		FirstName,
		LastName,
		SubscribedToEmails,
		IdAccount,
		IdAgent,
		Consultant,
		Title,
		Birthday,
		Anniversary,
		IdCompany,
		ExtraInfo,
		IdPurchaseType,
		PurchaseDate,
		AdditionalInfo,
		Website,
		OfficeLocation,
		IdAppUserConsultant,
		IdContactStatus,
		Active,
		AccountHierarchy
		)
    SELECT
		IdContact                  = @testIdContact,
		FirstName                 = @testFirstName1,
		LastName                  = @testLastName1,
		SubscribedToEmails        = 1,
		IdAccount				= @testIdAccount1,
		IdAgent					= @testIdAgent1,
		Consultant				= NULL,
		Title					= NULL,
		Birthday				= NULL,
		Anniversary				= NULL,
		IdCompany				= 0,
		ExtraInfo				= NULL,
		IdPurchaseType			= NULL,
		PurchaseDate			= NULL,
		AdditionalInfo			= NULL,
		Website					= NULL,
		OfficeLocation			= NULL,
		IdAppUserConsultant		= NULL,
		IdContactStatus			= @testIdContactStatus,
		Active					= 1,
		AccountHierarchy		= @testAccountHierarchy1	
		
	SET IDENTITY_INSERT expected OFF;


	--ACT
    EXECUTE [dbo].[usp_CRM_UpdateContact] 
		@IdContact            = @testIdContact
		,@IdAppUserContext    = 36
		,@IdcontactStatus = @testIdContactStatus
		

	SET IDENTITY_INSERT actual ON;
    INSERT INTO actual
		(IdContact,
		FirstName,
		LastName,
		SubscribedToEmails,
		IdAccount,
		IdAgent,
		Consultant,
		Title,
		Birthday,
		Anniversary,
		IdCompany,
		ExtraInfo,
		IdPurchaseType,
		PurchaseDate,
		AdditionalInfo,
		Website,
		OfficeLocation,
		IdAppUserConsultant,
		IdContactStatus,
		Active,
		AccountHierarchy
	)
    SELECT
		IdContact,
		FirstName,
		LastName,
		SubscribedToEmails,
		IdAccount,
		IdAgent,
		Consultant,
		Title,
		Birthday,
		Anniversary,
		IdCompany,
		ExtraInfo,
		IdPurchaseType,
		PurchaseDate,
		AdditionalInfo,
		Website,
		OfficeLocation,
		IdAppUserConsultant,
		IdContactStatus,
		Active,
		AccountHierarchy
			
    FROM Contact;
	SET IDENTITY_INSERT actual OFF;

	--ASSERT
    EXECUTE tSQLt.AssertEqualsTable 
             'expected', 
             'actual';

END
GO
GRANT EXEC
	ON [test UpdateContact validate If any parameter value isnt passed then the existing field value shouldnt be affected]
	TO CRM

