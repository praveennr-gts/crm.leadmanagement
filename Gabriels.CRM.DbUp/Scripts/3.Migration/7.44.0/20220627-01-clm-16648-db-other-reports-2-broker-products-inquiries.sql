DECLARE @MaxIdLeadtype INT, @IdLeadType INT

SET @MaxIdLeadtype = (
		SELECT MAX(IdLeadType)
		FROM [Configuration_LeadTypes]
		)

SET @IdLeadType = @MaxIdLeadtype + 1

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [Configuration_LeadTypes]
		WHERE [Key] = 'broker-products'
		)
BEGIN
	INSERT INTO [Configuration_LeadTypes] (
		IdLeadType
		,[Key]
		)
	SELECT @IdLeadType
		,'broker-products'

	INSERT INTO Configuration_Website_LeadTypes(IdWebsite,IdLeadType,[Name],[Enabled],AccountHierarchy)
	SELECT 0,@IdLeadType,'Broker Products',1,NULL
	UNION ALL
	SELECT 680,@IdLeadType,'Broker Products',1,'680/680/1'

END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactCompanies'
			AND COLUMN_NAME = 'EmployeeCount'
		)
BEGIN
	ALTER TABLE ContactCompanies

	ALTER COLUMN EmployeeCount NVARCHAR(300)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Report_Configuration
		WHERE ReportName = 'Broker Products Inquiries'
		)
BEGIN
	INSERT INTO Report_Configuration (
		ReportName
		,IdAccountGroup
		,IdAccount
		,StoredProcedureName
		,StoredProcedureParams
		,AllowAgentAccess
		,ReportGroupName
		,Active
		,AutoPopulate
		)
	SELECT 'Broker Products Inquiries'
		,680
		,0
		,'usp_Report_GetBrokerProductsInquiries'
		,'StartDate,EndDate,SearchTerm,Message,CompanyName,Position,AgentCount'
		,'N'
		,'Listing & Buildings'
		,'Y'
		,NULL
END
GO

INSERT INTO Contact_ContactTypes(Name, LeadType, [Key])
SELECT 'Broker/Owner', 'Broker/Owner', 'broker-owner'
UNION ALL
SELECT 'Marketing', 'Marketing', 'marketing'
UNION ALL
SELECT 'Sales', 'Sales', 'sales'
UNION ALL
SELECT 'Technology', 'Technology', 'technology'
GO

INSERT INTO Configuration_Website_ContactTypes(IdWebsite,IdContactType,Name,Enabled)
SELECT 0,IdContactType,Name,1 FROM Contact_ContactTypes
WHERE Name IN('Broker/Owner', 'Marketing', 'Sales', 'Technology')	
GO

INSERT INTO Configuration_Website_ContactTypes(IdWebsite,IdContactType,Name,Enabled)
SELECT 680,IdContactType,Name,1 FROM Contact_ContactTypes
WHERE Name IN('Broker/Owner', 'Marketing', 'Sales', 'Technology')	
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Website_ContactTypes
		WHERE Name = 'Agent'
			AND Enabled = 0
			AND Idwebsite = 680
		)
BEGIN
	UPDATE Configuration_Website_ContactTypes
	SET Enabled = 1
	WHERE Name = 'Agent'
		AND Enabled = 0
		AND Idwebsite = 680
END

	
	
	
	
	
	
	
	