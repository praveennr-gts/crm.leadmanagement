SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetLeadsDetailsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetLeadsDetailsQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetLeadsDetailsQuickSearchResults] ---3,'irina',50
	@IdAppUserContext INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@AccountHierarchy NVARCHAR (200)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdAgent
			ELSE NULL
			END
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT TOP (@ResultCount) ISNULL(a.Firstname, '') + ' ' + ISNULL(a.LastName, '') AS Title
		,b.Email AS Subtitle
		,a.IdContact AS Id
	FROM Contact a WITH (NOLOCK)
	INNER JOIN Lead k WITH (NOLOCK) ON a.idcontact = k.IdContact
	LEFT JOIN ContactEmails b WITH (NOLOCK) ON a.Idcontact = b.IdContact
		AND b.[Primary] = 1
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
		AND (
			ISNULL(a.Firstname, '') + ' ' + ISNULL(a.LastName, '') LIKE '%' + @SearchTerm + '%'
			OR b.Email LIKE '%' + @SearchTerm + '%'
			)
		AND Active = 1
		AND NOT EXISTS (
			SELECT 1
			FROM ContactTypes CT WITH (NOLOCK)
			INNER JOIN Contact_ContactTypes CTT WITH (NOLOCK) ON CT.IdContactType = CTT.IdContactType
			WHERE CT.IdContact = A.IdContact
				AND CTT.Name = 'Customer'
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLeadsDetailsQuickSearchResults
	TO [crm]