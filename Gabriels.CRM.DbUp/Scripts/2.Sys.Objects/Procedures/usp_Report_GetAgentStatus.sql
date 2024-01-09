SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GetAgentStatus] @IdAccountgroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@SearchText NVARCHAR(100) = NULL
	,@NoOfPropertyWebsites NVARCHAR(10) = NULL
	,@NoOfEdits NVARCHAR(10) = NULL
	,@RegistrationDate DATETIME = NULL
	,@CRMDate DATETIME = NULL
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(100)
		,@IdRecordType INT

	IF (
			@StartDate IS NULL
			OR @EndDate IS NULL
			)
	BEGIN
		SELECT '<span style=''display: block;text-align:center''>Date interval must be added in order to see results</span>' Message

		RETURN
	END

	SELECT @IdRecordType = RecordType
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountgroup
		AND IdAccount = @IdAccount

	IF @IdRecordType = 3
	BEGIN
			;

		WITH cte_AgentStatus
		AS (
			SELECT DISTINCT ISNULL(a.Firstname, '') + ' ' + ISNULL(a.LastName, '') AS [Agent Name]
				,s.[Location] AS 'Primary Service Area'
				,(
					SELECT TOP 1 CONVERT(DATE, B.DateCreated)
					FROM Payments_Logs B WITH (NOLOCK)
					INNER JOIN PropertyWebsiteRequest P WITH (NOLOCK) ON P.IdAppUser = B.IdAppUser
						AND P.SubscriptionId = B.SubscriptionId
					WHERE B.IdAppUser = a.IdAppUser
						AND PaymentStatus = 'paid'
						AND B.IdPaymentType = 3
					ORDER BY B.DateCreated ASC
					) AS 'Registration Date'
				,(
					SELECT STUFF((
								SELECT ';  ' + B.DedicatedDomain
								FROM PropertyWebsiteRequest M WITH (NOLOCK)
								INNER JOIN Listing_PropertyWebsite B WITH (NOLOCK) ON M.Idpropertywebsite = B.Idpropertywebsite
									AND B.ProcessStatus = 1
								INNER JOIN Payments_Logs L WITH (NOLOCK) ON L.IDAPPUSER = M.IDAPPUSER
									AND L.SubscriptionId = M.SubscriptionId
								WHERE M.IDAPPUSER = a.IdAppUser
									AND PaymentStatus = 'paid'
									AND L.IdPaymentType = 3
								FOR XML PATH('')
								), 1, 1, '')
					) 'Property Website'
				,(
					SELECT COUNT(DISTINCT IdPropertyWebsite)
					FROM PropertyWebsiteRequest C WITH (NOLOCK)
					WHERE C.IdAppUser = a.IdAppUser
						AND ISNULL(C.SubscriptionId, '') <> ''
						AND C.ProcessStatus = 1
					) 'No of Property Websites'
				,'' AS 'Agent Website'
				,'' AS 'No of Edits'
				,(
					SELECT TOP 1 CONVERT(DATE, DateCreated)
					FROM Payments_Logs B WITH (NOLOCK)
					WHERE B.IdAppUser = a.IdAppUser
						AND PaymentStatus = 'paid'
						AND B.IdPaymentType = 4
					) 'CRM'
			FROM vw_AppUser_AppUserContexts a
			INNER JOIN Payments_Logs c ON c.IdAppUser = a.IdAppUser
				AND PaymentStatus = 'paid'
			LEFT JOIN AppUser_ServiceAreas s ON a.IdAppUser = s.IdAppuser
				AND s.[Priority] = 1
			WHERE a.Active = 'Y'
				AND a.IdAccountGroup = @IdAccountgroup
				AND (
					a.IdAccount = @IdAccount
					OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
					)
				AND CONVERT(VARCHAR, c.DateCreated, 101) >= @StartDate
				AND CONVERT(VARCHAR, c.DateCreated, 101) <= @EndDate
			)
		SELECT [Agent Name]
			,[Primary Service Area]
			,CONVERT(VARCHAR, [Registration Date], 101) AS [Registration Date]
			,[Property Website]
			,[No of Property Websites]
			,[Agent Website]
			,[No of Edits]
			,CONVERT(VARCHAR, [CRM], 101) AS [CRM]
		FROM cte_AgentStatus A
		WHERE (
				(
					ISNULL(@SearchText, '') <> ''
					AND (
						[Agent Name] LIKE '%' + @SearchText + '%'
						OR [Primary Service Area] LIKE '%' + @SearchText + '%'
						OR [Property Website] LIKE '%' + @SearchText + '%'
						)
					)
				OR (
					ISNULL(@NoOfPropertyWebsites, '') <> ''
					AND [No of Property Websites] LIKE '%' + @NoOfPropertyWebsites + '%'
					)
				OR (
					ISNULL(@NoOFEdits, '') <> ''
					AND [No Of Edits] LIKE '%' + @NoOFEdits + '%'
					)
				OR (
				ISNULL(@RegistrationDate,'')<> ''
				AND [Registration Date] >= @RegistrationDate
				)
				OR ( 
				ISNULL(@CRMDate,'')<>''
				AND CRM > = @CRMDate
				)
				OR (
					1 = CASE 
						WHEN (
								ISNULL(@SearchText, '') = ''
								AND ISNULL(@NoOfPropertyWebsites, '') = ''
								AND ISNULL(@NoOFEdits, '') = ''								
								AND ISNULL(@RegistrationDate,'') = ''
								AND ISNULL(@CRMDate,'') = ''
								)
							THEN 1
						END
					)
				)
		ORDER BY [Registration Date]
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetAgentStatus
	TO [crm]
