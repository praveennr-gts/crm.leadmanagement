SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestUpdateContact].[test UpdateContact validate ContactCompany_Update]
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
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_AddUpdateContactListingPreference';
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_ContactListingAddressUpdate';	
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_ReassignLead';	
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_GTS_ConsultantAssignedNotification';

	SELECT 
		IdWebsite, Name, EmployeeCount
	INTO actual
	FROM ContactCompanies;

	SELECT 
		IdWebsite, Name, EmployeeCount
	INTO expected
	FROM ContactCompanies;

	DECLARE @testIdContact INT = 1,	@testCompanyEmployeeCount INT = 11, @testIdWebsite INT = 526, @testCompanyName VARCHAR(300) = 'Test Test', @testIdCompany INT = 1
	
	INSERT INTO contact(IdAgent,IdAccount,IdAccountGroup,DateCreated,Active,SubscribedToEmails,FirstName,LastName,IdContactStatus,AccountHierarchy)
	SELECT '551-Ragul',551,526,GETDATE(),1,1,'Ragul','Balakrishnan',10,'526/526/1/777/12/551'

	DECLARE @testContactEmails ContactEmailTVP;
	INSERT INTO @testContactEmails(IdContactEmail, Email, Verified, [Primary])
		VALUES(1, 'ragul@gabriels.net', 1, 1), (2, 'ragultest@gabriels.net', 1, 0);

	INSERT INTO Contactcompanies(IdWebsite,Name,EmployeeCount)
	SELECT 526,'Test',10


	INSERT INTO expected
	(IdWebsite, [Name], [EmployeeCount]
	)
	SELECT @testIdWebsite, @testCompanyName, @testCompanyEmployeeCount

	
	EXECUTE [dbo].[usp_CRM_UpdateContact] 
		@IdContact = @testIdContact
		,@ContactEmails			= @testContactEmails
		,@Idcompany = @testIdCompany
		,@CompanyName  = @testCompanyName
		,@CompanyEmployeeCount  = @testCompanyEmployeeCount
		
		
    INSERT INTO actual
		(IdWebsite, [Name], [EmployeeCount])
    SELECT
		IdWebsite, [Name], [EmployeeCount]
    FROM ContactCompanies;
	
	--ASSERT
    EXECUTE tSQLt.AssertEqualsTable 
             'expected', 
             'actual';

END
GO
GRANT EXEC
	ON [test UpdateContact validate ContactCompany_Update]
	TO CRM