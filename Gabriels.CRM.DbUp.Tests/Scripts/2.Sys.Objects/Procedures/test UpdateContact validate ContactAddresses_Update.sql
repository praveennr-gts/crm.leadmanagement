SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestUpdateContact].[test UpdateContact validate ContactAddresses_Update]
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
	EXEC tSQLt.FakeTable @TableName = 'Lead', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'RecordLookup', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'LeadRecordAssociation', @Identity = 1, @Defaults = 1;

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
		Address1,
		Address2,
		City,
		State,
		Zip,
		Country
	INTO actual
	FROM ContactAddresses;

	SELECT 
		IdContact,
		Address1,
		Address2,
		City,
		State,
		Zip,
		Country
	INTO expected
	FROM ContactAddresses;

	DECLARE @testIdAgent VARCHAR(50)         = '552-abms'
		,@testIdAccount INT                  = 552
		,@testIdAccountGroup INT             = 526
		,@testFirstName NVARCHAR(100)        = 'Test'
		,@testLastName NVARCHAR(100)         = 'John'
		,@testIdContactStatus INT            = 10
		,@testAccountHierarchy NVARCHAR(200) = '526/526/1/777/12/552'		
		,@testIdContact INT                  = 1;
		
		
	SET IDENTITY_INSERT Contact ON;
	INSERT INTO Contact
		(IdContact, IdAgent, IdAccount, IdAccountGroup, DateCreated, Active, SubscribedToEmails, FirstName, LastName, IdContactStatus, AccountHierarchy)
	SELECT
		IdContact			= @testIdContact,
		IdAgent				= @testIdAgent,
		IdAccount			= @testIdAccount,
		IdAccountGroup		= @testIdAccountGroup,
		DateCreated			= GETDATE(),
		Active				= 1,
		SubscribedToEmails	= 1, 
		FirstName			= @testFirstName, 
		LastName			= @testLastName, 
		IdContactStatus		= @testIdContactStatus, 
		AccountHierarchy	= @testAccountHierarchy
	SET IDENTITY_INSERT Contact OFF;
	
	
	INSERT INTO ContactAddresses(IdContact,	Address1,Address2,City,State,Zip,Country)
	VALUES(1, '1 Test 1', '5nd Lane', 'New Jersy', 'NJ', '10005', 'USA')


	DECLARE @testContactAddresses ContactAddressTVP 
	INSERT INTO @testContactAddresses(IdContactAddress, Address1, Address2, City, State, Zip, Country,[Action])
		VALUES(1, '123 Test Ave', '2nd Lane', 'New York', 'NY', '10001', 'USA','update')

	INSERT INTO expected
		(IdContact, Address1, Address2, City, State, Zip, Country)
    SELECT
		IdContact	=	1,
		Address1	=	Address1,
		Address2	=	Address2,		
		City		=	City,
		State		=	State,
		Zip			=	Zip,
		Country		=	Country
	FROM @testContactAddresses;

	--ACT
    
	EXECUTE [dbo].[usp_CRM_UpdateContact] 
		@IdContact =@testIdContact
		,@ContactAddresses	= @testContactAddresses;
		

    INSERT INTO actual
		(IdContact, Address1, Address2, City, State, Zip, Country)
    SELECT
		IdContact, 
		Address1, 
		Address2, 
		City, 
		State, 
		Zip, 
		Country
    FROM ContactAddresses;
	
	--ASSERT
    EXECUTE tSQLt.AssertEqualsTable 
             'expected', 
             'actual';

END
GO
GRANT EXEC
	ON [test UpdateContact validate ContactAddresses_Update]
	TO CRM
