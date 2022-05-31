IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_DefaultReports
		WHERE IdWebsite = 680
		)
BEGIN
	INSERT INTO dbo.Configuration_DefaultReports (
		IdWebsite
		,IdReport
		,HideReport
		)
	SELECT 680
		,IdReport
		,1
	FROM Report_Configuration
	WHERE (
			(
				Idaccountgroup = 0
				AND idaccount = 0
				)
			OR (IdAccountGroup = 680)
			)
		AND Active = 'Y'
END
GO

INSERT INTO Report_Configuration(ReportName,IdAccountgroup,IdAccount,StoredProcedureName,StoredProcedureParams,AllowAgentAccess,ReportGroupName,Active,AutoPopulate)
SELECT '',680,0,'','','Y','Listings & Buildings','Y',NULL
UNION ALL
SELECT '',680,0,'','','Y','Agents','Y',NULL
UNION ALL
SELECT '',680,0,'','','Y','Other','Y',NULL

