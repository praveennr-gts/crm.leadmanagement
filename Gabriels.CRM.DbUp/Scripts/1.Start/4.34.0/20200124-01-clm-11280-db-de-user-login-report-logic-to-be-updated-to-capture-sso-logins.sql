IF OBJECT_ID('Log_IdentityProviderLoginRequest') IS NULL
BEGIN
	CREATE TABLE Log_IdentityProviderLoginRequest (
		IdAppUser INT NOT NULL
		,IdIdentityProvider INT NOT NULL
		,DateCreated DATETIME CONSTRAINT DF_Log_IdentityProviderLoginRequest_DateCreated DEFAULT GETDATE()
		)

	ALTER TABLE Log_IdentityProviderLoginRequest ADD CONSTRAINT FK_Log_IdentityProviderLoginRequest FOREIGN KEY (IdIdentityProvider) REFERENCES Configuration_SAML_IdentityProviders (IdIdentityProvider)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Report_Configuration
		WHERE IdAccountGroup = 526
			AND ReportName = 'User Login Report'
			AND Active = 'Y'
		)
	INSERT INTO Report_Configuration (
		ReportName
		,IdAccountGroup
		,IdAccount
		,AllowAgentAccess
		,StoredProcedureName
		,StoredProcedureParams
		,ReportGroupName
		,Active
		)
	SELECT 'User Login Report'
		,526
		,0
		,'N'
		,'usp_Report_GetUserSSOLoginStats'
		,'StartDate,EndDate'
		,'User Management'
		,'Y'
GO

IF OBJECT_ID('Configuration_DefaultReports') IS NULL
BEGIN
	CREATE TABLE Configuration_DefaultReports (
		IdWebsite INT NOT NULL
		,IdReport INT NOT NULL
		,HideReport BIT
		)

	ALTER TABLE Configuration_DefaultReports ADD CONSTRAINT FK_Configuration_DefaultReports FOREIGN KEY (IdReport) REFERENCES Report_Configuration (IdReport)
END
GO

DECLARE @IdReport INT = NULL

SELECT @IdReport = IdReport
FROM Report_Configuration
WHERE IdAccountGroup = 0
	AND IdAccount = 0
	AND ReportName = 'User Login Report'

IF @IdReport IS NOT NULL
BEGIN
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_DefaultReports
			WHERE IdWebsite = 526
				AND IdReport = @IdReport
			)
		INSERT INTO Configuration_DefaultReports (
			IdWebsite
			,IdReport
			,HideReport
			)
		SELECT 526
			,@IdReport
			,1
END
GO
