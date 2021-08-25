SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestUpdateContact].[test UpdateContact validate ContactPropertyDescriptionType_Add]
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
		,[IdPropertyDescriptionType]
	INTO actual
	FROM ContactPropertyDescriptionType;

	SELECT
		[IdContact]
		,[IdPropertyDescriptionType]
	INTO expected
	FROM ContactPropertyDescriptionType;

	DECLARE @testIdContact INT = 1;		
	
	INSERT INTO contact(IdAgent,IdAccount,IdAccountGroup,DateCreated,Active,SubscribedToEmails,FirstName,LastName,IdContactStatus,AccountHierarchy,Email)
	SELECT '551-Ragul',551,526,GETDATE(),1,1,'Ragul','Balakrishnan',10,'526/526/1/777/12/551','ragul@gabriels.net'

	DECLARE @testContactPropertyDescriptionTypes ContactPropertyDescriptionTypeTVP
	INSERT INTO @testContactPropertyDescriptionTypes([IdPropertyDescriptionType], [Action])
	SELECT 5, 'add'

	INSERT INTO expected
		([IdContact], [IdPropertyDescriptionType])
    SELECT
		IdContact	=	1,
		[IdPropertyDescriptionType] = [IdPropertyDescriptionType]
	FROM @testContactPropertyDescriptionTypes;

	EXECUTE [dbo].[usp_CRM_UpdateContact] 
		@IdContact =@testIdContact
		,@ContactPropertyDescriptionTypes = @testContactPropertyDescriptionTypes;

		INSERT INTO actual
		(IdContact, [IdPropertyDescriptionType])
    SELECT
		IdContact, 
		[IdPropertyDescriptionType]
    FROM ContactPropertyDescriptionType;
	
	--ASSERT
    EXECUTE tSQLt.AssertEqualsTable 
             'expected', 
             'actual';

END
GO
GRANT EXEC
	ON [test UpdateContact validate ContactPropertyDescriptionType_Add]
	TO CRM