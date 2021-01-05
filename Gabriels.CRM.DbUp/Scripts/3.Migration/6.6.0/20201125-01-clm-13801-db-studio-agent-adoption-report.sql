INSERT INTO UserActivateDeactivateLogs (
	IdAppuser
	,Active
	,LoggedDate
	)
SELECT A.IdAppuser
	,'Y'
	,A.DateCreated
FROM AppUser A
LEFT JOIN UserActivateDeactivateLogs B ON A.IdAppuser = B.IdAppuser
	AND B.Active = 'Y'
WHERE A.Active = 'Y'
	AND B.IdAppuser IS NULL
GO

INSERT INTO UserActivateDeactivateLogs (
	IdAppuser
	,Active
	,LoggedDate
	)
SELECT A.IdAppuser
	,'N'
	,A.DeactivatedDate
FROM AppUser A
LEFT JOIN UserActivateDeactivateLogs B ON A.IdAppuser = B.IdAppuser
	AND B.Active = 'N'
WHERE A.Active = 'N'
	AND ISNULL(A.DeactivatedDate, '') <> ''
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Report_Configuration
		WHERE ReportName = 'Studio Adoption Report'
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
	SELECT 'Studio Adoption Report'
		,526
		,0
		,'usp_Report_GetStudioAdoption'
		,'StartDate,EndDate,IdAgent,IdOffice,IdRegion,IdRole'
		,'N'
		,''
		,'Y'
		,1
END
GO