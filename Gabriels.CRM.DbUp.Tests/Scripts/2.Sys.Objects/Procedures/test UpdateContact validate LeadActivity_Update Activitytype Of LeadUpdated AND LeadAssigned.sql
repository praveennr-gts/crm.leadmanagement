SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestUpdateContact].[test UpdateContact validate LeadActivity_Update Activitytype Of LeadUpdated AND LeadAssigned]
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
	EXEC tSQLt.FakeTable @TableName = 'LeadActivity', @Identity = 1, @Defaults = 1;

	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_CreateCalendarEvent';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_AddcontactFamilyMember';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_RemoveContactFamilyMember';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_UpdateContactFamilyMember';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_AddUpdateBuyerPreference';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_AddUpdateContactListingPreference';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_ContactListingAddressUpdate';	
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_ReassignLead';	
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_GTS_ConsultantAssignedNotification';

	SELECT 
		IdLead,ActivityType,IdAgent,Idcontact
	INTO actual
	FROM LeadActivity;

	SELECT 
		IdLead,ActivityType,IdAgent,Idcontact
	INTO expected
	FROM LeadActivity;

	DECLARE @testIdContact INT = 1,	@testIdagent VARCHAR(300) = 'df18080106085265482', @testComments VARCHAR(300) = 'Test', @testIdlead INT = 1,@testIdContactStatus INT = 10
	
	INSERT INTO contact(IdAgent,IdAccount,IdAccountGroup,DateCreated,Active,SubscribedToEmails,FirstName,LastName,IdContactStatus,AccountHierarchy)
	SELECT '548-test',548,526,GETDATE(),1,1,'Ragul','Balakrishnan',10,'526/526/1/2/548'

	DECLARE @testContactEmails ContactEmailTVP;
	INSERT INTO @testContactEmails(IdContactEmail, Email, Verified, [Primary])
		VALUES(1, 'ragul@gabriels.net', 1, 1), (2, 'ragultest@gabriels.net', 1, 0);

	INSERT INTO ContactTypes(IdContact,IdContactType)VALUES(1,5)

	INSERT INTO expected(IdLead,ActivityType,IdAgent,Idcontact)
	
	SELECT
		IdLead		= 1,
		ActivityType= 1,
		IdAgent		= @testIdAgent,
		IdContact	= 1
	UNION
	    SELECT
		IdLead		= 1,
		ActivityType= 1010,
		IdAgent		= @testIdAgent,
		IdContact	= 1
	
	EXECUTE [dbo].[usp_CRM_UpdateContact] 
		@IdContact = @testIdContact
		,@ContactEmails			= @testContactEmails
		,@IdAgent = @testIdagent
		,@IdContactStatus	= @testIdContactStatus
		,@comments = @testComments
		
    INSERT INTO actual
		(IdLead,IdAgent,Idcontact,ActivityType)
    SELECT
		IdLead,IdAgent,Idcontact,ActivityType
    FROM LeadActivity;
	
	--ASSERT
    EXECUTE tSQLt.AssertEqualsTable 
             'expected', 
             'actual';

END
GO
GRANT EXEC
	ON [test UpdateContact validate LeadActivity_Update Activitytype Of LeadUpdated AND LeadAssigned]
	TO CRM