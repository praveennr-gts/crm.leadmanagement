SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestUpdateContact].[test UpdateContact validate ContactNote_Add]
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
		[IdContact]
		,[Note]
	INTO actual
	FROM Contact_Note;

	SELECT
		[IdContact]
		,[Note]
	INTO expected
	FROM Contact_Note;

	DECLARE @testIdContact INT = 1;		
	
	INSERT INTO contact(IdAgent,IdAccount,IdAccountGroup,DateCreated,Active,SubscribedToEmails,FirstName,LastName,IdContactStatus,AccountHierarchy,Email)
	SELECT '551-Ragul',551,526,GETDATE(),1,1,'Ragul','Balakrishnan',10,'526/526/1/777/12/551','ragul@gabriels.net'

	DECLARE @testContactNotes ContactNoteTVP
	INSERT INTO @testContactNotes([IdContactNote], [Note], [Action])
	SELECT 1, 'Doesn''t seem to be real lead.', 'add'

	INSERT INTO expected
		([IdContact], [Note])
    SELECT
		IdContact	=	1,
		[Note] = [Note]
	FROM @testContactNotes;

	EXECUTE [dbo].[usp_CRM_UpdateContact] 
		@IdContact =@testIdContact
		,@ContactNotes = @testContactNotes;

		INSERT INTO actual
		(IdContact, [Note])
    SELECT
		IdContact, 
		[Note]
    FROM Contact_Note;
	
	--ASSERT
    EXECUTE tSQLt.AssertEqualsTable 
             'expected', 
             'actual';

END
GO
GRANT EXEC
	ON [test UpdateContact validate ContactNote_Add]
	TO CRM