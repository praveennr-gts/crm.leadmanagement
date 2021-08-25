SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER  PROCEDURE [dbo].[usp_CRM_GetCampaignByIdContact] @IdContact INT
	,@IdCampaignType INT = 10
	,@IdAppUserContext INT = NULL
AS
BEGIN
	--08/25/15: Adjust dates with UTC offset for display
	-----------------------------------------------------------------------
	-- Temporary Variables
	-----------------------------------------------------------------------
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)
		,@AccountHierarchy NVARCHAR(200)
		,@IdLead INT 

	SELECT @IdLead = IdLead FROM dbo.[Lead] WHERE IdContact = @IdContact

	-----------------------------------------------------------------------
	-- User & Account Details
	-----------------------------------------------------------------------
	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	-----------------------------------------------------------------------
	-- Campaign Details
	-----------------------------------------------------------------------
		SELECT IdCampaign,
				Name,
				IdLead,
				Active,
				DateCreated,
				CreatedBy,
				IdCampaignType
		INTO #Campaign
		FROM Campaign WITH(NOLOCK)
		WHERE IdLead = @IdLead
			AND IdCampaignType = @IdCampaignType
			AND Active = 'Y'
	----------------------------------------
	-- Campaign Email Stats
	----------------------------------------
	IF @IdCampaignType <> 10
		SELECT a.IdCampaign
			,a.ValidationStatus
			,CNT = COUNT(*)
			,LastDateValidated = MAX(a.DateValidated)
		INTO #T
		FROM dbo.CampaignEmail a
		INNER JOIN #Campaign b ON a.IdCampaign = b.IdCampaign
		LEFT JOIN dbo.Campaign_ListingSearch c ON a.IdCampaign = c.IdCampaign
		WHERE a.DateCreated > ISNULL(c.DateReset, '1/1/1900')
			AND b.IdLead = @IdLead
		GROUP BY a.IdCampaign
			,ValidationStatus

	----------------------------------------
	-- Listing Campaigns
	----------------------------------------
	IF @IdCampaignType = 10
	BEGIN
		--select 1
		SELECT a.IdCampaign
			,a.ValidationStatus
			,CNT = COUNT(*)
			,LastDateValidated = MAX(a.DateValidated)
		INTO #T1
		FROM dbo.CampaignEmail a
		INNER JOIN [ext].[vw_ListingAlerts] b ON a.IdCampaign = b.IdCampaign
		INNER JOIN [ext].[vw_Campaign_Leads] c ON b.IdCampaign = c.IdCampaign
		WHERE a.DateCreated > ISNULL(b.DateReset, '1/1/1900')
			AND c.IdLead = @IdLead
		GROUP BY a.IdCampaign
			,ValidationStatus

		---select 2
		SELECT IdCampaign = a.IdCampaign
			,CampaignName = a.Name
			,IdLead = b.IdLead
			,IdContact = c.IdContact
			,LeadName = ISNULL(c.FirstName, '') + ' ' + ISNULL(c.LastName, '')
			,Frequency = a.Frequency
			,SerializedFilters = a.SerializedFilters
			,Active = CASE 
				WHEN (a.Active = 1)
					THEN 'Y'
				ELSE 'N'
				END
			,DateCreated = a.DateCreated
			,CreatedBy = a.CreatedBy
			,EmailSent = ISNULL(d.CNT, 0) + ISNULL(e.CNT, 0) + ISNULL(f.CNT, 0) + ISNULL(g.CNT, 0)
			,EmailOpened = ISNULL(e.CNT, 0) + ISNULL(f.CNT, 0) + ISNULL(g.CNT, 0)
			,EmailClicked = ISNULL(g.CNT, 0)
			,DateUnsubscribed = f.LastDateValidated
			,EmailBounced = ISNULL(i.CNT, 0)
			,SerializedSearchParameters = a.SerializedSearchParameters
		FROM [ext].[vw_ListingAlerts] a
		INNER JOIN [ext].[vw_Campaign_Leads] CL ON a.IdCampaign = CL.IdCampaign
		INNER JOIN dbo.Lead b ON CL.IdLead = b.IdLead
		INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
		LEFT JOIN #T1 d ON a.IdCampaign = d.IdCampaign
			AND d.ValidationStatus = 0
		LEFT JOIN #T1 e ON a.IdCampaign = e.IdCampaign
			AND e.ValidationStatus = 1
		LEFT JOIN #T1 f ON a.IdCampaign = f.IdCampaign
			AND f.ValidationStatus = - 1
		LEFT JOIN #T1 g ON a.IdCampaign = g.IdCampaign
			AND g.ValidationStatus = 10
		LEFT JOIN #T1 i ON a.IdCampaign = i.IdCampaign
			AND i.ValidationStatus = - 100
		WHERE CL.IdLead = @IdLead
			AND a.IdCampaignType = @IdCampaignType
			AND (
				c.IdAccount = @IdAccount
				OR @IdAccount = 0
				OR c.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			AND c.IdAccountGroup = @IdAccountGroup
			AND c.IdAgent = ISNULL(@IdAgent, c.IdAgent)
		ORDER BY a.Name
	END

	----------------------------------------
	-- Drip Marketing Campaigns
	----------------------------------------
	--Note: Only return campaigns that are live and have active tasks
	IF @IdCampaignType = 50
	BEGIN

		SELECT IdCampaign,
				Name,
				IdLead,
				Active,
				DateCreated,
				CreatedBy,
				IdCampaignType
		INTO #DripCampaign
		FROM Campaign WITH(NOLOCK)
		WHERE IdLead = @IdLead
			AND IdCampaignType = @IdCampaignType
			AND Active = 'Y'

		SELECT IdCampaign,
				IdEventStatus	
		INTO #CalendarEvent
		FROM CalendarEvent
		WHERE IdEventStatus = 100

		SELECT DISTINCT IdCampaign = a.IdCampaign
			,CampaignName = a.Name
			,IdLead = b.IdLead
			,IdContact = c.IdContact
			,LeadName = ISNULL(c.FirstName, '') + ' ' + ISNULL(c.LastName, '')
			,StartDate = g.StartDate
			,--Scheduled start date, no need for UTC adjustment
			Sequence = g.Sequence
			,IdDripMarketingWorkflow = g.IdDripMarketingWorkflow
			,MaxSequence = 0
			,DripMarketingWorkflowName = h.Name
			,DripMarketingWorkflowDescription = h.[Description]
			,DateCreated = a.DateCreated
			,CreatedBy = a.CreatedBy
			,Active = a.Active
		INTO #TMP_Campaign
		FROM #DripCampaign a
		INNER JOIN dbo.Lead b ON a.IdLead = b.IdLead
		INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
		INNER JOIN dbo.Campaign_DripMarketing g ON a.IdCampaign = g.IdCampaign
		INNER JOIN dbo.DripMarketingWorkflow h ON g.IdDripMarketingWorkflow = h.IdDripMarketingWorkflow
		LEFT JOIN #CalendarEvent i ON a.IdCampaign = i.IdCampaign
		LEFT JOIN dbo.Queue_DripEmail j ON a.IdCampaign = j.IdCampaign
		WHERE a.IdLead = @IdLead
			AND a.IdCampaignType = @IdCampaignType
			AND (
				c.IdAccount = @IdAccount
				OR @IdAccount = 0
				OR c.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			AND c.IdAccountGroup = @IdAccountGroup
			AND c.IdAgent = ISNULL(@IdAgent, c.IdAgent)
			AND a.Active = 'Y'
			AND (
				i.IdEventStatus = 100
				OR j.ProcessStatus = (
					SELECT IdEmailProcessStatus
					FROM Configuration_EmailProcessStatus
					WHERE [NAME] = 'Scheduled'
					)
				)
		ORDER BY a.Name

		SELECT IdCampaign,IdDripMarketingWorkflowTask
		INTO #DripCalendarEvent
		FROM CalendarEvent WITH(NOLOCK)
		WHERE ISNULL(IdDripMarketingWorkflowTask,'') <> ''

		SELECT a.IdCampaign
			,b.IdDripMarketingWorkflow
			,COUNT(*) AS 'MaxSequence'
		INTO #TMP_Sequence
		FROM dbo.#TMP_Campaign a
		INNER JOIN dbo.DripMarketingWorkflow b ON a.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
		INNER JOIN dbo.DripMarketingWorkflowtask c ON c.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
		LEFT JOIN #DripCalendarEvent d ON a.IdCampaign = d.IdCampaign
			AND d.IdDripMarketingWorkflowTask = c.IdDripMarketingWorkflowTask
		LEFT JOIN dbo.Queue_DripEmail e ON a.IdCampaign = e.IdCampaign
			AND e.IdDripMarketingWorkflowTask = c.IdDripMarketingWorkflowTask
		WHERE (
				d.IdCampaign IS NOT NULL
				OR e.IdCampaign IS NOT NULL
				)
		GROUP BY a.IdCampaign
			,b.IdDripMarketingWorkflow

		UPDATE A
		SET A.MaxSequence = B.MaxSequence
		FROM #TMP_Campaign A
		INNER JOIN #TMP_Sequence B ON A.IdCampaign = B.IdCampaign
			AND A.IdDripMarketingWorkflow = B.IdDripMarketingWorkflow

		SELECT *
		FROM #TMP_Campaign
		ORDER BY CampaignName
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCampaignByIdContact
	TO [crm]