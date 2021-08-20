SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestUpdateContact].[test UpdateContact validate CalendarEvent if Birthday is passed]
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
	EXEC tSQLt.FakeTable @TableName = 'LandlordListingPreference',@Identity = 1, @Defaults = 1;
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
	EXEC tSQLt.FakeTable @TableName = 'CalendarEvent', @Identity = 1, @Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'Calendar_ExternalSync', @Identity = 1, @Defaults = 1;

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
		IdEventType,
		IsPrivate,
		IsAllDay,
		IdContact,
		IdLead
	INTO actual
	FROM CalendarEvent;

	SELECT 
		IdEventType,
		IsPrivate,
		IsAllDay,
		IdContact,
		IdLead
	INTO expected
	FROM CalendarEvent;

	DECLARE @testIdAgent VARCHAR(50) = '552-abms'
		,@testIdAccount INT = 552
		,@testIdAccountGroup INT = 526
		,@testFirstName NVARCHAR(100) = 'Test'
		,@testLastName NVARCHAR(100) = 'John'
		,@testIdContactStatus INT = 10
		,@testAccountHierarchy NVARCHAR(200) = '526/526/1/777/12/552'
		,@testBirthday DATE = '2000-01-01'
		,@testIdContact INT = 1;

	DECLARE @testContactEmails ContactEmailTVP;
	INSERT INTO @testContactEmails(IdContactEmail, Email, Verified, [Primary])
		VALUES(1, 'test1@example.com', 1, 1), (2, 'test2@example.com', 1, 0);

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

	SET IDENTITY_INSERT Lead ON;
	INSERT INTO Lead
		(IdLead, IdLeadType, IdContact)
	SELECT
		IdLead		= 1, 
		IdLeadType	= 10, 
		IdContact	= 1;
	SET IDENTITY_INSERT Lead OFF;
	
	INSERT INTO expected
		(IdEventType, IsPrivate, IsAllDay, IdContact, IdLead)
    SELECT
		IdEventType	=	10,
		IsPrivate	=	'Y',
		IsAllDay	=	'N',
		IdContact	=	1,
		IdLead		=	1;
    
	--ACT
      EXECUTE [dbo].[usp_CRM_UpdateContact] 
		@IdContact	= @testIdContact,
		@Birthday	= @testBirthday;
	
    INSERT INTO actual
		(IdEventType, IsPrivate, IsAllDay, IdContact, IdLead)
    SELECT
		IdEventType,
		IsPrivate,
		IsAllDay,
		IdContact,
		IdLead
	FROM CalendarEvent;
	
	--ASSERT
    EXECUTE tSQLt.AssertEqualsTable 
             'expected', 
             'actual';

END
GO
GRANT EXEC
	ON [test UpdateContact validate CalendarEvent if Birthday is passed]
	TO CRM