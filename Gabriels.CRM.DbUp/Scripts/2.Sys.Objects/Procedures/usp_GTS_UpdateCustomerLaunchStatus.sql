SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GTS_UpdateCustomerLaunchStatus') IS NOT NULL
	DROP PROCEDURE usp_GTS_UpdateCustomerLaunchStatus
GO

CREATE PROCEDURE [dbo].[usp_GTS_UpdateCustomerLaunchStatus] @IdLead INT
	,@IdLaunchStatus INT
	,@DateCreated DATETIME
	,@TriggerDripCampaign INT = 0
	,@CreatedBy VARCHAR(50) = 'CRM Auto Create'
AS
BEGIN
	--@TriggerDripCampaign should be set to 0 when Launch Status or higher level Launch Status exists
	--@TriggerDripCampaign should be set to 1 when a Customer proceeds from a lower to a higher Launch Status
	--@CreatedBy is usually the IdAgent/IdRecord of whomever is logged into the CRM tool
	DECLARE @IdAppUserContext INT = NULL
		,@IdContact INT

	SELECT @IdAppUserContext = IdAppUserContext
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAgent = @CreatedBy

	----GTS Specific
	IF ISNULL(@IdAppUserContext, '') = ''
		SET @IdAppUserContext = 1

	--------------------------------------------------------------
	-- Check Existing Launch Status
	--------------------------------------------------------------
	IF EXISTS (
			SELECT *
			FROM GTS_CustomerLaunch
			WHERE IdLead = @IdLead
				AND IdLaunchStatus >= @IdLaunchStatus
			)
	BEGIN
		SET @TriggerDripCampaign = 0
	END

	--------------------------------------------------------------
	-- Remove Old Launch Status
	--------------------------------------------------------------
	DELETE
	FROM dbo.GTS_CustomerLaunch
	WHERE IdLead = @IdLead
		AND IdLaunchStatus = @IdLaunchStatus

	-----------------------------------------------------------------------------
	-- Insert Updated Launch Status
	-----------------------------------------------------------------------------
	IF @DateCreated IS NOT NULL
		INSERT INTO dbo.GTS_CustomerLaunch (
			IdLead
			,IdLaunchStatus
			,DateCreated
			)
		VALUES (
			@IdLead
			,-- IdLead - int
			@IdLaunchStatus
			,-- IdLaunchStatus - int
			@DateCreated -- DateCreated - datetime
			)

	-----------------------------------------------------------------------------
	-- Trigger Campaign
	-----------------------------------------------------------------------------
	IF @TriggerDripCampaign = 1
	BEGIN
		---------------------------------------------
		-- Disable Previous Launch Campaigns
		---------------------------------------------
		DECLARE @IdCampaignOld INT

		SELECT DISTINCT a.IdCampaign
		INTO #OldCampaigns
		FROM Campaign a
		INNER JOIN Campaign_DripMarketing b ON a.IdCampaign = b.IdCampaign
		INNER JOIN GTS_CustomerLaunchStatus c ON b.IdDripMarketingWorkflow = c.IdDripMarketingWorkflow
		WHERE a.Active = 'Y'
			AND a.IdCampaignType = 50
			AND a.IdLead = @IdLead
			AND c.IdLaunchStatus < @IdLaunchStatus

		SELECT @IdCampaignOld = MIN(IdCampaign)
		FROM #OldCampaigns

		WHILE @IdCampaignOld IS NOT NULL
		BEGIN
			EXEC usp_CRM_UpdateCampaign @IdCampaign = @IdCampaignOld
				,@Active = 'N'

			SELECT @IdCampaignOld = MIN(IdCampaign)
			FROM #OldCampaigns
			WHERE IdCampaign > @IdCampaignOld
		END

		---------------------------------------------
		-- Create New Launch Campaign
		---------------------------------------------
		DECLARE @IdDripMarketingWorkflow INT

		SELECT @IdDripMarketingWorkflow = IdDripMarketingWorkflow
		FROM GTS_CustomerLaunchStatus
		WHERE IdLaunchStatus = @IdLaunchStatus

		SELECT @IdContact = IdContact
		FROM Lead
		WHERE IdLead = @IdLead

		IF EXISTS (
				SELECT *
				FROM dbo.DripMarketingWorkflow
				WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
				)
		BEGIN
			EXEC usp_CRM_CreateCampaign_DripMarketing @IdContact = @IdContact
				,@IdDripMarketingWorkflow = @IdDripMarketingWorkflow
				,@CreatedBy = @CreatedBy
				,@DripIncludeChildrenContactsOnly = 'Y'
				,@IdAppUserContext = @IdAppUserContext
		END

		------------------------------------------
		--- Customer Launch Email Notice Logic ---
		------------------------------------------
		-- Site Implementation Deliverables Received
		-- Soft Launch			
		IF @IdLaunchStatus IN (
				300
				,500
				) --, 1100)			
		BEGIN
			DECLARE @Subject VARCHAR(200)
				,@Body VARCHAR(MAX)
				,@DefaultCC VARCHAR(1000)
				,@DefaultBCC VARCHAR(1000)
				,@ActivityComments VARCHAR(200)
				,@AuthenticationToken VARCHAR(MAX)

			--------------------------------------------
			-- Email Template Details
			--------------------------------------------
			SELECT @Subject = [Subject]
				,@Body = Body
				,@DefaultCC = DefaultCC
				,@DefaultBCC = DefaultBCC
			FROM dbo.EmailTemplate
			WHERE IdEmailTemplate = CASE 
					WHEN @IdLaunchStatus = 300
						THEN 131
					ELSE 132
					END

			SELECT @AuthenticationToken = AuthenticationToken
			FROM dbo.vw_AppUser_AppUserContexts
			WHERE IdAccount = 435
				AND IdAccountGroup = 434
				AND RecordType = 3
				AND Active = 'Y'

			SELECT @IdContact = IdContact
			FROM dbo.Lead
			WHERE IdLead = @IdLead

			DECLARE @IdContacts VARCHAR(MAX)

			SET @IdContacts = CONVERT(VARCHAR, @IdContact)
			SET @ActivityComments = '[Site Implementation Notice] - ' + @Subject

			EXEC dbo.usp_Utility_PushDripCampaignQueue @IdContacts = @IdContacts
				,-- varchar(max)
				@IdStatusGroups = ''
				,-- varchar(max)
				@IdTagGroups = ''
				,-- varchar(max)
				@IdLeadTypeGroups = ''
				,-- varchar(max)
				@IncludeChildrenContactsOnly = 'Y'
				,-- char(1)
				@AuthenticationToken = @AuthenticationToken
				,-- varchar(500)
				@IdCampaign = 0
				,--Identity of Campaign , -- int
				@ActivityComments = @ActivityComments
				,-- varchar(max)
				@Subject = @Subject
				,-- varchar(200)
				@Body = @Body
				,-- varchar(max)
				@CCAddress = @DefaultCC
				,-- varchar(4000)
				@BCCAddress = @DefaultBCC -- varchar(4000)			
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_GTS_UpdateCustomerLaunchStatus
	TO [crm]