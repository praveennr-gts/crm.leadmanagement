
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GetContactTypesByIdContact') IS NOT NULL
	DROP PROCEDURE usp_GetContactTypesByIdContact
GO

CREATE PROCEDURE [dbo].[usp_GetContactTypesByIdContact] @IdContact INT
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts cp
	INNER JOIN Contact c ON cp.IdAccountGroup = c.IdAccountGroup
		AND cp.IdAccount = c.IdAccount
	WHERE c.IdContact = @IdContact

	SELECT DISTINCT ISNULL(cwc.Name, cct.Name) AS 'Name'
		,cct.IdContactType
		,cct.LeadType
		,cct.[Key]
	FROM ContactTypes ct
	INNER JOIN Contact_ContactTypes cct ON ct.IdContactType = cct.IdContactType
	INNER JOIN Configuration_Website_ContactTypes cwc ON cct.IdContactType = cwc.IdContactType
	WHERE (
			cwc.IdWebsite = @IdWebsite
			OR cwc.IdWebsite = 0
			)
		AND ct.IdContact = @IdContact
	ORDER BY [NAME]
END
GO

GRANT EXEC
	ON [dbo].usp_GetContactTypesByIdContact
	TO [crm]