SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCampaignsByIdListing') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCampaignsByIdListing
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCampaignsByIdListing] @IdListing VARCHAR(100)
	,@IdCampaignType INT = 60
	,@AuthenticationToken VARCHAR(500) = NULL
AS
BEGIN
	-----------------------------------------------------------------------
	-- Temporary Variables
	-----------------------------------------------------------------------
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)
		,@EmailServiceUrl VARCHAR(500)
		,@IdAccountHierarchy NVARCHAR(200)

	-----------------------------------------------------------------------
	-- User & Account Details
	-----------------------------------------------------------------------
	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
		,@IdAccountHierarchy = IdAccountHierarchy
	FROM dbo.AppUser
	WHERE AuthenticationToken = @AuthenticationToken

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	-----------------------------------------------------------------------
	-- Campaign Details
	-----------------------------------------------------------------------
	IF @IdAccount IS NOT NULL
	BEGIN
		----------------------------------------
		-- Drip Marketing Campaigns
		----------------------------------------
		--Note: Only return campaigns that are live and have active tasks
		IF @IdCampaignType = 60
		BEGIN
			SELECT IdCampaign = a.IdCampaign
				,IdListing = a.IdListing
				,CampaignName = a.Name
				,StartDate = g.StartDate
				,--Scheduled start date, no need for UTC adjustment
				Sequence = g.Sequence
				,IdDripMarketingWorkflow = g.IdDripMarketingWorkflow
				,MaxSequence = i.MaxSequence
				,DripMarketingWorkflowName = h.Name
				,DripMarketingWorkflowDescription = h.[Description]
				,DateCreated = a.DateCreated
				,CreatedBy = a.CreatedBy
				,IdAppuser = ISNULL(a.IdAppuser, '')
				,Active = a.Active
			FROM dbo.Campaign a
			INNER JOIN dbo.Campaign_DripMarketing g ON a.IdCampaign = g.IdCampaign
			INNER JOIN dbo.DripMarketingWorkflow h ON g.IdDripMarketingWorkflow = h.IdDripMarketingWorkflow
			INNER JOIN (
				SELECT a.IdCampaign
					,b.IdDripMarketingWorkflow
					,COUNT(*) AS 'MaxSequence'
				FROM dbo.Campaign a
				INNER JOIN dbo.Campaign_DripMarketing b ON a.IdCampaign = b.idcampaign
				INNER JOIN dbo.DripMarketingWorkflow c ON b.IdDripMarketingWorkflow = c.IdDripMarketingWorkflow
				INNER JOIN dbo.DripMarketingWorkflowtask d ON c.IdDripMarketingWorkflow = d.IdDripMarketingWorkflow
				WHERE EXISTS (
						SELECT *
						FROM dbo.Calendarevent ca
						WHERE idcampaign = a.IdCampaign
							AND d.IdDripMarketingWorkflowTask = ca.IdDripMarketingWorkflowTask
						)
					OR EXISTS (
						SELECT *
						FROM dbo.Queue_DripEmail qd
						WHERE idcampaign = a.IdCampaign
							AND d.IdDripMarketingWorkflowTask = qd.IdDripMarketingWorkflowTask
						)
				--AND d.Active='Y'
				GROUP BY a.IdCampaign
					,b.IdDripMarketingWorkflow
				) i ON h.IdDripMarketingWorkflow = i.IdDripMarketingWorkflow
				AND i.IdCampaign = a.IdCampaign
			WHERE a.IdListing = @IdListing
				AND a.CreatedBy = ISNULL(@IdAgent, a.CreatedBy)
				AND a.IdCampaignType = @IdCampaignType
				AND EXISTS (
					SELECT *
					FROM dbo.AppUser
					WHERE IdAccountGroup = @IdAccountGroup
						AND (
							dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
							OR IdAccountHierarchy LIKE @IdAccountHierarchy + '%'
							)
						AND IdRecord = a.CreatedBy
					)
				AND a.Active = 'Y'
				AND (
					EXISTS (
						SELECT *
						FROM dbo.CalendarEvent
						WHERE IdCampaign = a.IdCampaign
							AND IdEventStatus = 10
						)
					OR EXISTS (
						SELECT *
						FROM dbo.Queue_DripEmail
						WHERE IdCampaign = a.IdCampaign
							AND ProcessStatus = (
								SELECT IdEmailProcessStatus
								FROM Configuration_EmailProcessStatus
								WHERE [NAME] = 'Scheduled'
								)
						)
					)
			ORDER BY a.Name
		END

		---------------------------------------------------------------------------------------------------------	
		-- Generate Statistics
		--------------------------------------------------------------------------------------------------------
		SELECT IdCampaign = a.IdCampaign
			,ValidationStatus = a.ValidationStatus
			,CNT = COUNT(*)
			,LastDateValidated = MAX(a.DateValidated)
		INTO #T
		FROM [CRM].dbo.CampaignEmail a
		INNER JOIN [CRM].dbo.Campaign b ON a.IdCampaign = b.IdCampaign
		LEFT JOIN [CRM].dbo.Campaign_ListingSearch c ON a.IdCampaign = c.IdCampaign
		WHERE a.DateCreated > ISNULL(c.DateReset, '1900/1/1')
		GROUP BY a.IdCampaign
			,a.ValidationStatus

		SELECT @EmailServiceUrl = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')

		IF @IdCampaignType = 1000
		BEGIN
			SELECT a.IdCampaign
				,a.CampaignName
				,a.DateCreated
				,a.CreatedBy
				,a.IdAppuser
				,a.EmailSent
				,a.EmailOpened
				,a.EmailClicked
				,a.EmailUnsubscribed
				,a.ProcessStatus
				,a.ScheduledDateTime
				,'' AS ScheduleStatus
				,--TO BE DEPRECATED -- ADDED FOR BACKWARD COMPATIBILITY
				@EmailServiceUrl + '/viewInBrowser?accesstoken=' + b.PublicAccessToken AS PublicAccessToken
				,ET.IdEmailTemplate
				,ET.IdEmailTemplateType
				,ET.Name AS EmailTemplateName
				,a.Active
			FROM (
				SELECT DISTINCT IdCampaign = a.IdCampaign
					,CampaignName = a.Name
					,DateCreated = a.DateCreated
					,CreatedBy = a.CreatedBy
					,IdAppuser = ISNULL(a.IdAppuser, '')
					,EmailSent = ISNULL(c.CNT, 0) + ISNULL(d.CNT, 0) + ISNULL(e.CNT, 0) + ISNULL(f.CNT, 0)
					,EmailOpened = ISNULL(d.CNT, 0) + ISNULL(e.CNT, 0) + ISNULL(f.CNT, 0)
					,EmailClicked = ISNULL(e.CNT, 0)
					,EmailUnsubscribed = ISNULL(f.CNT, 0)
					,ProcessStatus = qd.ProcessStatus
					,ScheduledDateTime = ISNULL(CONVERT(VARCHAR, qd.ScheduledDateTime, 20), '')
					,Active = a.Active
				FROM [CRM].dbo.Campaign a
				INNER JOIN dbo.AppUser b ON a.CreatedBy = b.IdRecord
				INNER JOIN [CRM].dbo.Queue_DripEmail qd ON a.IdCampaign = qd.IdCampaign
				LEFT JOIN #T c ON a.IdCampaign = c.IdCampaign
					AND c.ValidationStatus = 0
				LEFT JOIN #T d ON a.IdCampaign = d.IdCampaign
					AND d.ValidationStatus = 1
				LEFT JOIN #T e ON a.IdCampaign = e.IdCampaign
					AND e.ValidationStatus = 10
				LEFT JOIN #T f ON a.IdCampaign = f.IdCampaign
					AND f.ValidationStatus = - 1
				WHERE a.CreatedBy = ISNULL(@IdAgent, a.CreatedBy)
					AND ISNULL(a.IdAccountGroup, @IdAccountGroup) = @IdAccountGroup
					AND b.IdAccountGroup = @IdAccountGroup
					AND (
						[dbo].[udf_CRM_GetPrimaryAccount](b.IdAccountGroup, b.IdAccount) = @IdAccount
						OR IdAccountHierarchy LIKE @IdAccountHierarchy + '%'
						)
					AND a.IdCampaignType = @IdCampaignType
					AND a.Active = 'Y'
				) a
			INNER JOIN [CRM].dbo.Campaign_MassEmail b ON a.IdCampaign = b.IdCampaign
			INNER JOIN [CRM].dbo.EmailTemplate ET ON b.IdEmailTemplate = ET.IdEmailTemplate
			WHERE IdListing = @IdListing
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCampaignsByIdListing
	TO [crm]