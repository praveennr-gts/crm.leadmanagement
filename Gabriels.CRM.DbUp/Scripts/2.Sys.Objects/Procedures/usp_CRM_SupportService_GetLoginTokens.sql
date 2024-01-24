SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SupportService_GetLoginTokens] @IdAppUser INT
	,@SearchKey VARCHAR(200)
AS
BEGIN
	DECLARE @RecordType INT
	,@IsSupportMember BIT = 0

	SELECT @RecordType = RecordType
	FROM vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser
		AND DefaultContext = 1

	IF EXISTS (
			SELECT TOP 1 1
			FROM vw_AppUser_AppUserContexts A WITH (NOLOCK)
			INNER JOIN AppUser_Context_Roles B WITH (NOLOCK) ON A.IdAppUserContext = B.IdAppUserContext
				AND A.ActiveContext = 1
			INNER JOIN Roles C WITH (NOLOCK) ON C.IdRole = B.IdRole
				AND C.IdWebsite = 493
			WHERE A.IdAppUser = @IdAppUser
				AND A.IdAccountGroup = 493
				AND C.RoleName = 'Support Team Member'
			)
	BEGIN
		SET @IsSupportMember = 1
	END

	SELECT A.IdAppUser
		,ISNULL(B.Firstname, '') + ' ' + ISNULL(B.LastName, '') + ' (' + B.Email + ')' AS Title
		,'Agent' AS Category
		,B.AuthenticationToken AS Token
	INTO #SearchedValue
	FROM SupportService_Tickets A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.IdAppUser = B.IdAppUser
	INNER JOIN Configuration_SupportService_ProductTypes C WITH (NOLOCK) ON A.IdProductType = C.IdProductType
	WHERE (
			B.FirstName LIKE '%' + @SearchKey + '%'
			OR B.LastName LIKE '%' + @SearchKey + '%'
			)
		AND (
			@RecordType > 2
			OR @IsSupportMember = 1
			)
		AND C.Name = 'Agent Website'
		AND C.IdAppuser = 0
	
	UNION
	
	SELECT A.IdAppUser
		,ISNULL(B.Firstname, '') + ' ' + ISNULL(B.LastName, '') + ' (' + B.Email + ')' AS Title
		,'Broker' AS Category
		,B.AuthenticationToken AS Token
	FROM SupportService_Tickets A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.IdAppUser = B.IdAppUser
	INNER JOIN Configuration_SupportService_ProductTypes C WITH (NOLOCK) ON A.IdProductType = C.IdProductType
	WHERE (
			B.FirstName LIKE '%' + @SearchKey + '%'
			OR B.LastName LIKE '%' + @SearchKey + '%'
			)
		AND (
			@RecordType > 2
			OR @IsSupportMember = 1
			)
		AND C.Name = 'Broker Website'
		AND C.IdAppuser = 0

	SELECT IdAppUser
		,Title
		,Category
		,Token
	FROM #SearchedValue
	ORDER BY Category
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_GetLoginTokens
	TO [crm]