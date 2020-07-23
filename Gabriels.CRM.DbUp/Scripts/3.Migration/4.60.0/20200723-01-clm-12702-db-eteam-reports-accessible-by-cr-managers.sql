INSERT INTO dbo.Configuration_Report_Role (
	IdRole
	,IdReport
	)
SELECT A.IdRole
	,B.IdReport
FROM dbo.Roles A
INNER JOIN dbo.[Report_Configuration] B ON B.ReportName IN (
		'E-Team Broker Stats Report'
		,'E-Team Referral Report'
		,'E-Team Summary Report'
		,'ETeam Company Lead Report'
		)
	AND Active = 'Y'
LEFT JOIN dbo.Configuration_Report_Role C ON A.IdRole = C.IdRole
	AND B.IdReport = C.IdReport
WHERE A.IdWebsite = 526
	AND A.RoleName = 'City Realty Manager'
	AND C.IdRole IS NULL
GO

UPDATE Report_Configuration SET StoredProcedureParams='StartDate,EndDate,IdAgent,IdAppUserCityRealtyMember,IdRegion'
WHERE ReportName='E-Team Broker Stats Report' AND Active='Y'
GO

UPDATE Report_Configuration SET StoredProcedureParams='IdOffice,IdAgent,IdLeadType,IdContactType,IdPropertyType,Country,HasDeals,IdContactStatus,StartDate,EndDate,IdAppUserCityRealtyMember,IdDealStatus,IdRegion'
WHERE ReportName='E-Team Referral Report' AND Active='Y'
GO

UPDATE Report_Configuration SET StoredProcedureParams='StartDate,EndDate,IdAgent,IdRegion,IdOffice,IdAppUserCityRealtyMember'
WHERE ReportName='ETeam Company Lead Report' AND Active='Y'
GO

UPDATE Report_Configuration SET StoredProcedureParams='IdLeadType,IdContactType,IdPropertyType,Country,HasDeals,IdContactStatus,StartDate,EndDate,IdAppUserCityRealtyMember,IdDealStatus'
WHERE ReportName='E-Team Summary Report' AND Active='Y'
GO

IF OBJECT_ID('usp_CRM_GetETeamMembers') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetETeamMembers
GO