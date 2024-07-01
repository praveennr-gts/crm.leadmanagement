SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GetSupportServiceRequests] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT = 0
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@AssignedIdAppuser INT = NULL
	,@IdProductType INT = NULL
	,@IdTicketStatusType INT = NULL
	,@IdTicketType INT = NULL
AS
BEGIN
	IF (
			@StartDate IS NULL
			OR @EndDate IS NULL
			)
	BEGIN
		SELECT '<span style=''display: block;text-align:center''>Date interval must be added in order to see results</span>' Message

		RETURN
	END

	SELECT ISNULL(B.Firstname, '') + ' ' + ISNULL(B.LastName, '') AS Client
		,C.[Name] AS Product
		,A.IdTicket AS [Ticket ID]
		,A.Title
		,ISNULL(D.Firstname, '') + ' ' + ISNULL(D.LastName, '') AS Assigned
		,CAST(A.DateUpdated AS VARCHAR) AS [Last Updated]
		,E.[Name] AS [Type]
		,CASE 
			WHEN A.IdTicketCostType = 1
				THEN F.[Name]
			WHEN A.Amount = '0.00'
				THEN 'Free Of Charge'
			ELSE CAST(A.Amount AS VARCHAR)
			END AS Cost
		,CASE 
			WHEN ISNULL(A.DateApproved, '') <> ''
				THEN CAST(A.DateApproved AS VARCHAR)
			WHEN A.IdTicketCostType = 4
				THEN F.[Name]
			ELSE ''
			END AS Approved
		,G.[Name] AS [Status]
		,DATEDIFF(HOUR, A.DateCreated, A.DateCompleted) / 24 AS NoOfDays
		,DATEDIFF(HOUR, A.DateCreated, A.DateCompleted) - ((DATEDIFF(HOUR, A.DateCreated, A.DateCompleted) / 24) * 24) AS NoOfHours
	INTO #ReportRecords
	FROM SupportService_Tickets A WITH (NOLOCK)
	LEFT JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.IdAppUser = B.IdAppUser
	LEFT JOIN Configuration_SupportService_ProductTypes C WITH (NOLOCK) ON A.IdProductType = C.IdProductType
	LEFT JOIN vw_AppUser_AppUserContexts D WITH (NOLOCK) ON A.GTSAssignee = D.IdAppUser
		AND D.IdAccountGroup = 493
	LEFT JOIN Configuration_SupportService_TicketTypes E WITH (NOLOCK) ON A.IdTicketType = E.IdTicketType
	LEFT JOIN Configuration_SupportService_TicketCostTypes F WITH (NOLOCK) ON A.IdTicketCostType = F.IdTicketCostType
	LEFT JOIN Configuration_SupportService_TicketStatusTypes G WITH (NOLOCK) ON A.IdTicketStatusType = G.IdTicketStatusType
	WHERE CONVERT(VARCHAR, A.DateCreated, 101) >= @StartDate
		AND CONVERT(VARCHAR, A.DateCreated, 101) <= @EndDate
		AND (
			ISNULL(@AssignedIdAppuser, '') = ''
			OR (
				ISNULL(@AssignedIdAppuser, '') <> ''
				AND A.GTSAssignee = @AssignedIdAppuser
				)
			)
		AND (
			ISNULL(@IdProductType, '') = ''
			OR (
				ISNULL(@IdProductType, '') <> ''
				AND A.IdProductType = @IdProductType
				)
			)
		AND (
			ISNULL(@IdTicketStatusType, '') = ''
			OR (
				ISNULL(@IdTicketStatusType, '') <> ''
				AND A.IdTicketStatusType = @IdTicketStatusType
				)
			)
		AND (
			ISNULL(@IdTicketType, '') = ''
			OR (
				ISNULL(@IdTicketType, '') <> ''
				AND A.IdTicketType = @IdTicketType
				)
			)

	SELECT Client
		,Product
		,[Ticket ID]
		,Title
		,Assigned
		,[Last Updated]
		,[Type]
		,Cost
		,Approved
		,[Status]
		,CASE 
			WHEN ISNULL(NoOfDays, 0) <> 0
				AND ISNULL(NoOfHours, 0) <> 0
				THEN CASE 
						WHEN ISNULL(NoOfDays, 0) > 1
							AND ISNULL(NoOfHours, 0) > 1
							THEN CAST(NoOfDays AS VARCHAR) + ' Days ' + CAST(NoOfHours AS VARCHAR) + ' Hrs'
						WHEN ISNULL(NoOfDays, 0) > 1
							AND ISNULL(NoOfHours, 0) = 1
							THEN CAST(NoOfDays AS VARCHAR) + ' Days ' + CAST(NoOfHours AS VARCHAR) + ' Hr'
						WHEN ISNULL(NoOfDays, 0) = 1
							AND ISNULL(NoOfHours, 0) > 1
							THEN CAST(NoOfDays AS VARCHAR) + ' Day ' + CAST(NoOfHours AS VARCHAR) + ' Hrs'
						WHEN ISNULL(NoOfDays, 0) = 1
							AND ISNULL(NoOfHours, 0) = 1
							THEN CAST(NoOfDays AS VARCHAR) + ' Day ' + CAST(NoOfHours AS VARCHAR) + ' Hr'
						END
			WHEN ISNULL(NoOfDays, 0) <> 0
				AND ISNULL(NoOfHours, 0) = 0
				THEN CASE 
						WHEN ISNULL(NoOfDays, 0) > 1
							THEN CAST(NoOfDays AS VARCHAR) + ' Days'
						WHEN ISNULL(NoOfDays, 0) = 1
							THEN CAST(NoOfDays AS VARCHAR) + ' Day'
						END
			WHEN ISNULL(NoOfDays, 0) = 0
				AND ISNULL(NoOfHours, 0) <> 0
				THEN CASE 
						WHEN ISNULL(NoOfHours, 0) > 1
							THEN CAST(NoOfHours AS VARCHAR) + ' Hrs'
						WHEN ISNULL(NoOfHours, 0) = 1
							THEN CAST(NoOfHours AS VARCHAR) + ' Hr'
						END
			ELSE ''
			END AS [Resolution Time]
	FROM #ReportRecords ORDER BY [Ticket ID] ASC
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetSupportServiceRequests
	TO [crm]