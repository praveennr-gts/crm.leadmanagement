SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER  PROCEDURE [TestUpdateContact].[test UpdateContact validate ContactSecondaryOwners Data Validation for the DE client]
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
		IdAgent,
		IdAccountGroup,
		IdAccount,
		AccountHierarchy,
		DateAssigned
	INTO actual
	FROM ContactSecondaryOwners;

	SELECT 
		IdContact,
		IdAgent,
		IdAccountGroup,
		IdAccount,
		AccountHierarchy,
		DateAssigned
	INTO expected
	FROM ContactSecondaryOwners;

			
	
	
	DECLARE @testIdAgent VARCHAR(50)         = '552-abms'
		,@testIdAccount INT                  = 552
		,@testIdAccountGroup INT             = 526
		,@testFirstName NVARCHAR(100)        = 'Test'
		,@testLastName NVARCHAR(100)         = 'John'
		,@testIdContactStatus INT            = 10
		,@testAccountHierarchy NVARCHAR(200) = '526/526/1/777/12/552'		
		,@testIdContact INT                  = 1
		,@testEmail  NVARCHAR(50)            ='test1@example.com';
		
		
	
	SET IDENTITY_INSERT Contact ON;
	INSERT INTO Contact
		(IdContact, IdAgent, IdAccount, IdAccountGroup, DateCreated, Active, SubscribedToEmails, FirstName, LastName, IdContactStatus, AccountHierarchy,Email)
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
		AccountHierarchy	= @testAccountHierarchy,
		Email               = @testEmail
	SET IDENTITY_INSERT Contact OFF;
		
		

	DECLARE @testSecondaryOwners SecondaryOwnerTVP 
	INSERT INTO @testSecondaryOwners
	   (IdAgent,
		IdAccountGroup,
		IdAccount,
		AccountHierarchy,
		DateAssigned)
		VALUES(@testIdAgent,@testIdAccountGroup,@testIdAccount,@testAccountHierarchy,GETDATE())

	INSERT INTO expected
		(
		IdContact,
		IdAgent,
		IdAccountGroup,
		IdAccount,
		AccountHierarchy,
		DateAssigned
		)
    SELECT
		IdContact	     =	1,
		IdAgent          = IdAgent,
		IdAccountGroup   = IdAccountGroup,
		IdAccount        = IdAccount,
		AccountHierarchy = AccountHierarchy,
		DateAssigned     =  DateAssigned
	FROM @testSecondaryOwners;

	--ACT
    
	EXECUTE [dbo].[usp_CRM_UpdateContact] 
		@IdContact          = @testIdContact
		,@SecondaryOwners	= @testSecondaryOwners;
		

    INSERT INTO actual
		(
		IdContact,
		IdAgent,
		IdAccountGroup,
		IdAccount,
		AccountHierarchy,
		DateAssigned
		)
    SELECT
		IdContact,
		IdAgent,
		IdAccountGroup,
		IdAccount,
		AccountHierarchy,
		DateAssigned
    FROM ContactSecondaryOwners;
	
	--ASSERT
    EXECUTE tSQLt.AssertEqualsTable 
             'expected', 
             'actual';

END
GO
GRANT EXEC
	ON [test UpdateContact validate ContactSecondaryOwners Data Validation for the DE client]
	TO CRM