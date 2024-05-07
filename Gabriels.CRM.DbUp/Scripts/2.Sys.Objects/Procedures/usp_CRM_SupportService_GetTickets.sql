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
	,@SortColumn VARCHAR(100) = 'DateCreated'
	,@SortMode VARCHAR(50) = 'DESC'
	,@SearchKey VARCHAR(100) = NULL
	,@GTSAssignee INT = NULL
	,@TicketStatusType VARCHAR(100) = NULL
AS
BEGIN
	DECLARE @RecordType INT
		,@End INT = 0
		,@IsSupportMember BIT = 0

	IF @Start > 0
	BEGIN
		SET @Count = @Count - 1
		SET @Start = @Start + 1
	END

	SET @End = @Start + @Count

	SELECT @RecordType = RecordType
	FROM vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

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

	SELECT Z.IdTicket
		,Z.Comment
		,Z.DateCreated
		,ISNULL(Y.Firstname, '') + ' ' + ISNULL(Y.LastName, '') AS Author
		,CASE 
			WHEN ISNULL(X.ProfileImageUrl, '') <> ''
				THEN X.ProfileImageUrl
			ELSE W.AgentPhoto
			END AS AuthorLogo
		,ROW_NUMBER() OVER (
			PARTITION BY IdTicket ORDER BY IdComment DESC
			) AS RowNo
	INTO #LatestComments
	FROM SupportService_Ticket_Comments Z WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts Y WITH (NOLOCK) ON Z.Author = Y.IdAppUser
	LEFT JOIN AppUser_ProfileInfo X WITH (NOLOCK) ON Y.IdAppUser = X.IdAppUser
	LEFT JOIN Cache_Agent W WITH (NOLOCK) ON Y.IdAgent = W.IdAgent
		AND Y.IdAccountGroup = W.IdAccountGroup

	SELECT A.IdTicket
		,A.Title
		,A.IdAppUser
		,ISNULL(C.Firstname, '') + ' ' + ISNULL(C.LastName, '') AS UserName
		,C.AuthenticationToken AS Token
		,A.DateCreated
		,A.DateApproved
		,A.DateCompleted
		,A.Amount
		,A.GTSAssignee
		,A.IdProductType
		,A.IdTicketType
		,A.IdTicketStatusType
		,A.IdTicketCostType
	INTO #FilteredTickets
	FROM SupportService_Tickets A WITH (NOLOCK)
	LEFT JOIN vw_AppUser_AppUserContexts C WITH (NOLOCK) ON A.IdAppUser = C.IdAppUser
	WHERE 1 = CASE 
			WHEN @RecordType > 2
				AND ISNULL(@GTSAssignee, 0) > 0
				AND A.GTSAssignee = @GTSAssignee
				THEN 1
			WHEN @RecordType > 2
				AND ISNULL(@GTSAssignee, 0) = 0
				THEN 1
			WHEN @RecordType = 2
				AND @IsSupportMember = 0
				AND A.IdAppUser = @IdAppUser
				THEN 1
			WHEN @RecordType = 2
				AND @IsSupportMember = 1
				AND A.GTSAssignee = @IdAppUser
				THEN 1
			ELSE 0
			END
		AND (
			ISNULL(@TicketStatusType, '') = ''
			OR (
				@TicketStatusType = 'completed'
				AND A.IdTicketStatusType = 2
				)
			OR (
				@TicketStatusType = 'open'
				AND A.IdTicketStatusType IN (
					0
					,1
					,3
					)
				)
			)
		AND (
			ISNULL(@Type, '') = ''
			OR A.IdTicketType = @Type
			)
		AND (
			ISNULL(@SearchKey, '') = ''
			OR A.Title LIKE '%' + @SearchKey + '%'
			OR A.IdTicket LIKE '%' + @SearchKey + '%'
			OR (
				(
					@RecordType > 2
					OR @IsSupportMember = 1
					)
				AND (
					C.FirstName LIKE '%' + @SearchKey + '%'
					OR C.LastName LIKE '%' + @SearchKey + '%'
					)
				)
			)

	SELECT A.IdTicket
		,A.Title
		,A.IdAppUser
		,A.UserName
		,A.Token
		,A.DateCreated
		,A.DateApproved
		,A.DateCompleted
		,A.Amount
		,A.GTSAssignee
		,A.IdProductType
		,A.IdTicketType
		,A.IdTicketStatusType
		,A.IdTicketCostType
		,B.DateCreated AS LastCommentDate
		,B.Comment AS LastComment
		,B.Author AS LastCommentAuthor
		,B.AuthorLogo AS LastCommentAuthorLogo
	INTO #FilteredTicketsNew
	FROM #FilteredTickets A WITH (NOLOCK)
	LEFT JOIN #LatestComments B WITH (NOLOCK) ON A.IdTicket = B.IdTicket
		AND B.RowNo = 1

	SELECT *
		,ROW_NUMBER() OVER (
			ORDER BY CASE 
					WHEN @SortMode = 'desc'
						THEN CASE 
								WHEN @SortColumn = 'DateCreated'
									THEN DateCreated
								WHEN @SortColumn = 'IdProductType'
									THEN IdProductType
								WHEN @SortColumn = 'IdType'
									THEN IdTicketType
								WHEN @SortColumn = 'DateApproved'
									THEN DateApproved
								WHEN @SortColumn = 'DateCompleted'
									THEN DateCompleted
								ELSE LastCommentDate
								END
					END DESC
				,CASE 
					WHEN @SortMode = 'asc'
						THEN CASE 
								WHEN @SortColumn = 'DateCreated'
									THEN DateCreated
								WHEN @SortColumn = 'IdProductType'
									THEN IdProductType
								WHEN @SortColumn = 'IdType'
									THEN IdTicketType
								WHEN @SortColumn = 'DateApproved'
									THEN DateApproved
								WHEN @SortColumn = 'DateCompleted'
									THEN DateCompleted
								ELSE LastCommentDate
								END
					END ASC
			) OrderNo
	INTO #Tickets
	FROM #FilteredTicketsNew WITH (NOLOCK)

	SELECT *
	FROM #Tickets WITH (NOLOCK)
	WHERE OrderNo BETWEEN @Start
			AND @End

	SELECT COUNT(*) AS TotalTicketsFiltered
	FROM #Tickets WITH (NOLOCK)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_GetTickets
	TO [crm]