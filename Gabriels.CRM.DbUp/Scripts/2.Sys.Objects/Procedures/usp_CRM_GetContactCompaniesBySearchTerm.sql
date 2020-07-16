SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactCompaniesBySearchTerm') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactCompaniesBySearchTerm
GO

CREATE PROCEDURE usp_CRM_GetContactCompaniesBySearchTerm @IdWebsite INT
	,@Name VARCHAR(128) = NULL
	,@Count INT = 20
AS
BEGIN
	SELECT TOP (@Count) C.IdCompany
		,C.[Name]
		,C.EmployeeCount
	FROM dbo.ContactCompanies C
	LEFT JOIN dbo.Configuration_CorpRegionWebsiteMapping CR ON C.IdWebsite = CR.RegionIdWebsite
	WHERE (
			C.IdWebsite = @IdWebsite
			OR CR.CorpIdWebsite = @IdWebsite
			)
		AND (
			[Name] LIKE '%' + @Name + '%'
			OR ISNULL(@Name, '') = ''
			)
	ORDER BY C.[Name]
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactCompaniesBySearchTerm
	TO [crm]