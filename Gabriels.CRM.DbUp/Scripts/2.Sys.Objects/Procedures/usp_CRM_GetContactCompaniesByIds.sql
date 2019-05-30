SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactCompaniesByIds') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactCompaniesByIds
GO

CREATE PROCEDURE usp_CRM_GetContactCompaniesByIds @Ids IntTVP READONLY
AS
BEGIN
	SELECT DISTINCT IdCompany, Name, EmployeeCount
	FROM ContactCompanies WITH (NOLOCK)
	WHERE IdCompany IN (
			SELECT [Value]
			FROM @Ids
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactCompaniesByIds
	TO [crm]