SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SupportService_GetTickets] @IdAppUser INT
	,@Start INT = 0
	,@Count INT = 25
	,@Type INT = NULL
	,@SortColumn VARCHAR(100) = 'CreationDate'
	,@SortMode VARCHAR(50) = 'DESC'
	,@SearchKey VARCHAR(100) = NULL
AS
BEGIN
	DECLARE @RecordType INT

	SELECT @RecordType = RecordType
	FROM vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

	SELECT A.IdTicket
		,A.Title
		,CASE 
			WHEN @RecordType > 2
				THEN A.IdAppUser
			ELSE ''
			END AS IdAppUser
		,CASE 
			WHEN @RecordType > 2
				THEN ISNULL(C.Firstname, '') + ' ' + ISNULL(C.LastName, '')
			ELSE ''
			END AS UserName
		,CASE 
			WHEN @RecordType > 2
				THEN C.AuthenticationToken
			ELSE ''
			END AS Token
		,A.DateCreated
		,A.DateApproved
		,A.DateCompleted
		,A.Amount
		,A.GTSAssignee
		,A.IdProductType
		,A.IdTicketType
		,A.IdTicketStatusType
		,A.IdTicketCostType
		,B.DateUpdated AS LastCommentDate
		,B.Comment AS LastComment
		,B.Author AS LastCommentAuthor
		,B.AuthorLogo AS LastCommentAuthorLogo
	INTO #FilteredTickets
	FROM SupportService_Tickets A WITH (NOLOCK)
	LEFT JOIN (
		SELECT Z.IdTicket
			,Z.Comment
			,Z.DateUpdated
			,ISNULL(Y.Firstname, '') + ' ' + ISNULL(Y.LastName, '') AS Author
			,CASE 
				WHEN ISNULL(X.ProfileImageUrl, '') <> ''
					THEN X.ProfileImageUrl
				ELSE W.AgentPhoto
				END AS AuthorLogo
			,ROW_NUMBER() OVER (
				PARTITION BY IdTicket ORDER BY IdComment DESC
				) AS RowNo
		FROM SupportService_Ticket_Comments Z WITH (NOLOCK)
		INNER JOIN vw_AppUser_AppUserContexts Y WITH (NOLOCK) ON Z.Author = Y.IdAppUser
		LEFT JOIN AppUser_ProfileInfo X WITH (NOLOCK) ON Y.IdAppUser = X.IdAppUser
		LEFT JOIN Cache_Agent W WITH (NOLOCK) ON Y.IdAgent = W.IdAgent
		) B ON A.IdTicket = B.IdTicket
		AND RowNo = 1
	LEFT JOIN vw_AppUser_AppUserContexts C WITH (NOLOCK) ON A.IdAppUser = C.IdAppUser
	WHERE 1 = CASE 
			WHEN @RecordType > 2
				THEN 1
			WHEN @RecordType = 2
				AND A.IdAppUser = @IdAppUser
				THEN 1
			ELSE 0
			END
		AND (
			ISNULL(@Type, '') = ''
			OR A.IdTicketType = @Type
			)
		AND (
			ISNULL(@SearchKey, '') = ''
			OR A.Title LIKE '%' + @SearchKey + '%'
			OR A.IdTicket LIKE '%' + @SearchKey + '%'
			OR (
				@RecordType > 2
				AND (
					C.FirstName LIKE '%' + @SearchKey + '%'
					OR C.LastName LIKE '%' + @SearchKey + '%'
					)
				)
			)

	SELECT *
		,ROW_NUMBER() OVER (
			ORDER BY CASE 
					WHEN @SortMode = 'desc'
						THEN CASE 
								WHEN @SortColumn = 'CreationDate'
									THEN DateCreated
								ELSE LastCommentDate
								END
					END DESC
				,CASE 
					WHEN @SortMode = 'asc'
						THEN CASE 
								WHEN @SortColumn = 'CreationDate'
									THEN DateCreated
								ELSE LastCommentDate
								END
					END ASC
			) OrderNo
	INTO #Tickets
	FROM #FilteredTickets

	SELECT *
	FROM #Tickets
	WHERE OrderNo BETWEEN @Start
			AND @Count
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_GetTickets
	TO [crm]