--TODO remove this script when CLM-12208 is finalized

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GetContactCompaniesByIdWebsite') IS NOT NULL
	DROP PROCEDURE usp_GetContactCompaniesByIdWebsite
GO

CREATE PROCEDURE [dbo].[usp_GetContactCompaniesByIdWebsite] @IdWebsite INT
AS
BEGIN
	SELECT IdCompany
		,Name
		,EmployeeCount
	FROM ContactCompanies
	WHERE IdWebsite = @IdWebsite
	ORDER BY Name
END
GO

GRANT EXEC
	ON [dbo].usp_GetContactCompaniesByIdWebsite
	TO [crm]
