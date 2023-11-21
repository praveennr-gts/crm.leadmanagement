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

	SELECT @RecordType = RecordType
	FROM vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser
		AND DefaultContext = 1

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
		AND @RecordType > 2
		AND C.Name = 'Agent Website'
		AND C.IdAppuser = 0
	
	UNION ALL
	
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
		AND @RecordType > 2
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