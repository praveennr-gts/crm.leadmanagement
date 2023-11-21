SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SupportService_SearchTicket] @IdAppUser INT
	,@SearchKey VARCHAR(200)
AS
BEGIN
	DECLARE @RecordType INT

	SELECT @RecordType = RecordType
	FROM vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser
		AND DefaultContext = 1

	SELECT A.IdTicket
		,A.IdAppUser
		,ISNULL(B.Firstname, '') + ' ' + ISNULL(B.LastName, '') + ' (' + B.Email + ')' AS Title
		,'Client' AS Category
	INTO #SearchedValue
	FROM SupportService_Tickets A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.IdAppUser = B.IdAppUser
	WHERE (
			B.FirstName LIKE '%' + @SearchKey + '%'
			OR B.LastName LIKE '%' + @SearchKey + '%'
			)
		AND @RecordType > 2
	
	UNION ALL
	
	SELECT IdTicket
		,IdAppUser
		,Title
		,'Title' AS Category
	FROM SupportService_Tickets WITH (NOLOCK)
	WHERE (
			IdAppUser = @IdAppUser
			OR @RecordType > 2
			)
		AND Title LIKE '%' + @SearchKey + '%'
	
	UNION ALL
	
	SELECT IdTicket
		,IdAppUser
		,Title
		,'Request Id' AS Category
	FROM SupportService_Tickets WITH (NOLOCK)
	WHERE (
			IdAppUser = @IdAppUser
			OR @RecordType > 2
			)
		AND CAST(IdTicket AS VARCHAR) LIKE '%' + @SearchKey + '%'

	SELECT IdTicket
		,IdAppUser
		,Title
		,Category 
	FROM #SearchedValue
	ORDER BY Category,IdAppUser, IdTicket
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_SearchTicket
	TO [crm]