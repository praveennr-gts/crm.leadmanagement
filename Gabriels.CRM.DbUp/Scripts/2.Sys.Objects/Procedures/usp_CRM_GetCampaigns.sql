SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCampaigns') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCampaigns
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCampaigns] @IdAppUserContext INT
	,@IdCampaignType INT = 10
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent NVARCHAR(50)
		,@IdWebsite INT
		,@ShowAllCampaigns BIT = 0
		,@ShowInActive BIT = 0
		,@AuthenticationToken VARCHAR(500) = ''
		,@ChildRole VARCHAR(100) = NULL
		,@IdAppUser INT
		,@IdCampaigns_IN NVARCHAR(MAX) = ''
		,@SQL NVARCHAR(MAX) = ''
		,@AccountHierarchy NVARCHAR(255)
		,@IsSecondaryOwners BIT = 0
		,@PartialProcessStatus INT
	DECLARE @ChildRoles TABLE (IdAgent NVARCHAR(50))
	DECLARE @IdCampaigns_OUT TABLE (IdCampaign INT)

	SELECT @IdAccount = AC.IdAccount
		,@IdAccountGroup = AC.IdAccountGroup
		,@AuthenticationToken = A.AuthenticationToken
		,@IdAppUser = A.IdAppUser
		,@IdAgent = CA.IdAgent
		,@AccountHierarchy = A.AccountHierarchy
	FROM AppUser_Contexts AC WITH (NOLOCK)
	INNER JOIN AppUser A WITH (NOLOCK) ON AC.IdAppUser = A.IdAppUser
	LEFT JOIN Cache_Agent CA WITH (NOLOCK) ON CA.IdAgent = AC.IdAgent
		AND CA.IdAccountGroup = AC.IdAccountGroup
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccount = @IdAccount
		AND IdAccountGroup = @IdAccountGroup

	SET @IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

	SELECT @ShowAllCampaigns = ShowAllCampaigns
		,@ShowInActive = CASE 
			WHEN ISNULL(@IdAgent, '') = ''
				THEN ShowInActiveCampaigns
			ELSE 0
			END
	FROM Configuration_Campaigns WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite

	SELECT @PartialProcessStatus = IdEmailProcessStatus
	FROM Configuration_EmailProcessStatus WITH (NOLOCK)
	WHERE [Name] = 'PartiallySent'

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_ContactSecondaryOwners
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SELECT @ChildRole = CASE 
				WHEN dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-clearing-center-manager-behavior') = 1
					THEN 'Clearing Center Consultant'
				ELSE CASE 
						WHEN dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-city-realty-manager-behavior') = 1
							THEN 'City Realty Consultant'
						END
				END

		IF (@ChildRole IS NOT NULL)
		BEGIN
			SET @IsSecondaryOwners = 1

			INSERT INTO @ChildRoles
			SELECT AC.IdAgent
			FROM AppUser_Contexts AC WITH (NOLOCK)
			INNER JOIN Appuser A WITH (NOLOCK) ON AC.IdAppUser = A.IdAppUser
			INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
			INNER JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
			WHERE A.Active = 'Y'
				AND A.IdAccountGroup = @IdAccountGroup
				AND R.IdWebsite = @IdWebsite
				AND R.RoleName = @ChildRole
		END
	END

	----------------------------------------------------------------------------------------------------------------------------
	-- Generate Statistics
	----------------------------------------------------------------------------------------------------------------------------
	CREATE TABLE #T (
		IdCampaign INT
		,ValidationStatus INT
		,CNT INT
		,LastDateValidated DATETIME
		)

	IF @IdCampaignType = 10
	BEGIN
		INSERT INTO #T (
			IdCampaign
			,ValidationStatus
			,CNT
			,LastDateValidated
			)
		SELECT IdCampaign = a.IdCampaign
			,ValidationStatus = a.ValidationStatus
			,CNT = COUNT(*)
			,LastDateValidated = MAX(a.DateValidated)
		FROM dbo.CampaignEmail a WITH (NOLOCK)
		INNER JOIN dbo.Campaign b WITH (NOLOCK) ON a.IdCampaign = b.IdCampaign
		LEFT JOIN dbo.Lead d WITH (NOLOCK) ON b.IdLead = d.IdLead
		LEFT JOIN dbo.Contact e WITH (NOLOCK) ON d.IdContact = e.IdContact
		LEFT JOIN ContactSecondaryOwners CS WITH (NOLOCK) ON CS.IdContact = e.IdContact
			AND @IsSecondaryOwners = 1
		LEFT JOIN @ChildRoles CR ON (
				CS.IdAgent = CR.IdAgent
				OR b.CreatedBy = CR.IdAgent
				)
			AND @IsSecondaryOwners = 1
		WHERE b.IdAccountGroup = @IdAccountGroup
			AND (
				b.IdAccount = @IdAccount
				OR @IdAccount = 0
				OR b.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			AND b.IdCampaignType = 10
			AND (
				(
					(
						b.CreatedBy = ISNULL(@IdAgent, b.CreatedBy)
						OR e.IdAgent = @IdAgent
						)
					AND @IsSecondaryOwners = 0
					)
				OR (CR.IdAgent IS NOT NULL)
				)
		GROUP BY a.IdCampaign
			,a.ValidationStatus

		IF EXISTS (
				SELECT TOP 1 1
				FROM #T
				)
		BEGIN
			SELECT @IdCampaigns_IN = @IdCampaigns_IN + ',' + CAST(IdCampaign AS VARCHAR(100))
			FROM #T

			SET @IdCampaigns_IN = RIGHT(@IdCampaigns_IN, LEN(@IdCampaigns_IN) - 1)
			SET @SQL = 'SELECT IdCampaign FROM OPENQUERY([$ListingsAlertLinkedServer$],''SELECT IdCampaign FROM CRM_ListingAlert.dbo.ListingAlerts WHERE IdCampaign IN(' + @IdCampaigns_IN + ') AND Active = 1'')'

			INSERT INTO @IdCampaigns_OUT
			EXEC sp_executesql @SQL

			DELETE T
			FROM #T T
			LEFT JOIN @IdCampaigns_OUT O ON T.IdCampaign = O.IdCampaign
			WHERE O.IdCampaign IS NULL
		END
	END

	IF @IdCampaignType = 1000
	BEGIN
		IF @IsSecondaryOwners = 0
		BEGIN		
			INSERT INTO #T (
				IdCampaign
				,ValidationStatus
				,CNT
				,LastDateValidated
				)
			SELECT IdCampaign = a.IdCampaign
				,ValidationStatus = a.ValidationStatus
				,CNT = COUNT(*)
				,LastDateValidated = MAX(a.DateValidated)			
			FROM dbo.CampaignEmail a WITH (NOLOCK)
			INNER JOIN dbo.Campaign b WITH (NOLOCK) ON a.IdCampaign = b.IdCampaign
			LEFT JOIN dbo.Queue_DripEmail qde WITH (NOLOCK) ON b.IdCampaign = qde.IdCampaign
			WHERE (
					(b.CreatedBy = ISNULL(@IdAgent, b.CreatedBy))
					OR qde.AuthenticationToken = @AuthenticationToken
					)
				AND b.IdAccountGroup = @IdAccountGroup
				AND b.IdAccount = @IdAccount
				AND b.IdCampaignType = 1000
				AND qde.IdCampaign <> 0
			GROUP BY a.IdCampaign
				,a.ValidationStatus
		END
		ELSE
			INSERT INTO #T (
				IdCampaign
				,ValidationStatus
				,CNT
				,LastDateValidated
				)
			SELECT IdCampaign = a.IdCampaign
				,ValidationStatus = a.ValidationStatus
				,CNT = COUNT(*)
				,LastDateValidated = MAX(a.DateValidated)
			FROM dbo.CampaignEmail a WITH (NOLOCK)
			INNER JOIN dbo.Campaign b WITH (NOLOCK) ON a.IdCampaign = b.IdCampaign
			LEFT JOIN dbo.Queue_DripEmail qde WITH (NOLOCK) ON b.IdCampaign = qde.IdCampaign
			LEFT JOIN @ChildRoles CR ON b.CreatedBy = CR.IdAgent		
			WHERE (					
					 qde.AuthenticationToken = @AuthenticationToken
					OR CR.IdAgent IS NOT NULL						
					)
				AND b.IdAccountGroup = @IdAccountGroup
				AND b.IdCampaignType = 1000
				AND qde.IdCampaign <> 0
			GROUP BY a.IdCampaign
				,a.ValidationStatus
	END

	----------------------------------------------------------------------------------------------------------------------------
	-- Listing Search Campaigns
	----------------------------------------------------------------------------------------------------------------------------
	IF @IdCampaignType = 10
	BEGIN
		SELECT IdCampaign = a.IdCampaign
			,CampaignName = a.Name
			,IdLead = b.IdLead
			,IdContact = ct.IdContact
			,LeadName = ISNULL(ct.Firstname, '') + ' ' + ISNULL(ct.LastName, '')
			,Frequency = a.Frequency
			,SerializedFilters = a.SerializedFilters
			,Active = a.Active
			,DateCreated = a.DateCreated
			,CreatedBy = a.CreatedBy
			,EmailSent = ISNULL(c.CNT, 0) + ISNULL(d.CNT, 0) + ISNULL(e.CNT, 0) + ISNULL(f.CNT, 0)
			,EmailOpened = ISNULL(d.CNT, 0) + ISNULL(e.CNT, 0) + ISNULL(f.CNT, 0)
			,EmailClicked = ISNULL(f.CNT, 0)
			,DateUnsubscribed = e.LastDateValidated
			,EmailBounced = ISNULL(h.CNT, 0)
			,CreatorName = ISNULL(AUP.FirstName + ' ' + AUP.LastName, '')
			,SerializedSearchParameters = a.SerializedSearchParameters
		FROM [$ListingsAlertLinkedServer$].CRM_ListingAlert.dbo.ListingAlerts a WITH (NOLOCK)
		INNER JOIN Campaign cam ON a.idcampaign = cam.IdCampaign
			AND cam.IdAccountGroup = @IdAccountGroup
			AND (
				cam.IdAccount = @IdAccount
				OR @IdAccount = 0
				OR cam.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
		INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
		INNER JOIN dbo.Contact ct WITH (NOLOCK) ON b.IdContact = ct.IdContact
		LEFT JOIN #T c ON a.IdCampaign = c.IdCampaign
			AND c.ValidationStatus = 0
		LEFT JOIN #T d ON a.IdCampaign = d.IdCampaign
			AND d.ValidationStatus = 1
		LEFT JOIN #T e ON a.IdCampaign = e.IdCampaign
			AND e.ValidationStatus = - 1
		LEFT JOIN #T f ON a.IdCampaign = f.IdCampaign
			AND f.ValidationStatus = 10
		LEFT JOIN #T h ON a.IdCampaign = h.IdCampaign
			AND h.ValidationStatus = - 100
		LEFT JOIN dbo.AppUser AUP WITH (NOLOCK) ON a.IdAppUser = AUP.IdAppuser
		LEFT JOIN ContactSecondaryOwners CS WITH (NOLOCK) ON CS.IdContact = ct.IdContact
			AND @IsSecondaryOwners = 1
		LEFT JOIN @ChildRoles CR ON CR.IdAgent = CS.IdAgent
		WHERE (
				(
					ct.IdAgent = ISNULL(@IdAgent, ct.IdAgent)
					AND @IsSecondaryOwners = 0
					)
				OR (CR.IdAgent IS NOT NULL)
				)
			AND (
				ct.IdAccount = ISNULL(@IdAccount, ct.IdAccount)
				OR @IdAccount = 0
				OR ct.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			AND ct.IdAccountGroup = @IdAccountGroup
			AND ct.IdContactStatus > 0
			AND a.IdCampaignType = @IdCampaignType
		ORDER BY a.DateCreated DESC
	END

	----------------------------------------------------------------------------------------------------------------------------
	-- Mass Email Campaigns (One Off)
	----------------------------------------------------------------------------------------------------------------------------
	IF @IdCampaignType = 1000
	BEGIN
	IF @IsSecondaryOwners = 0
	BEGIN
		SELECT a.IdCampaign
			,a.CampaignName
			,a.DateCreated
			,a.CreatedBy
			,a.EmailSent
			,a.EmailOpened
			,a.EmailClicked
			,a.EmailUnsubscribed
			,a.ProcessStatus
			,a.ScheduledDateTime
			,'' AS ScheduleStatus
			,--TO BE DEPRECATED -- ADDED FOR BACKWARD COMPATIBILITY
			ISNULL(b.PublicAccessToken, '') AS PublicAccessToken
			,a.Active
			,CreatorName = ISNULL(AU.FirstName + ' ' + AU.LastName, '')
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
				,ProcessStatus = CASE 
					WHEN qd.ProcessStatus IN (
							- 1
							,2
							)
						AND C.IdCampaign IS NOT NULL
						THEN @PartialProcessStatus
					ELSE qd.ProcessStatus
					END
				,ScheduledDateTime = ISNULL(CONVERT(VARCHAR, qd.ScheduledDateTime, 20), '')
				,Active = a.Active
			FROM dbo.Campaign a WITH (NOLOCK)
			INNER JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
			INNER JOIN dbo.Queue_DripEmail qd WITH (NOLOCK) ON a.IdCampaign = qd.IdCampaign
			LEFT JOIN #T c ON a.IdCampaign = c.IdCampaign
				AND c.ValidationStatus = 0
			LEFT JOIN #T d ON a.IdCampaign = d.IdCampaign
				AND d.ValidationStatus = 1
			LEFT JOIN #T e ON a.IdCampaign = e.IdCampaign
				AND e.ValidationStatus = 10
			LEFT JOIN #T f ON a.IdCampaign = f.IdCampaign
				AND f.ValidationStatus = - 1				
			WHERE (
					
						(
							a.CreatedBy = ISNULL(@IdAgent, a.CreatedBy)
							OR @ShowAllCampaigns = 1
							)
						
					OR qd.AuthenticationToken = @AuthenticationToken					
					)
				AND ISNULL(a.IdAccountGroup, @IdAccountGroup) = @IdAccountGroup
				AND b.IdAccountGroup = @IdAccountGroup
				AND (
					b.IdAccount = @IdAccount
					OR @IdAccount = 0
					OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
					)
				AND a.IdCampaignType = @IdCampaignType
				--AND (a.Active = 'Y' OR @ShowInactive = 1)
			) a
		LEFT JOIN dbo.Campaign_MassEmail b WITH (NOLOCK) ON a.IdCampaign = b.IdCampaign
		LEFT JOIN dbo.AppUser AU WITH (NOLOCK) ON a.IdAppUser = AU.IdAppUser
		ORDER BY a.DateCreated DESC

		END


		ELSE 

		BEGIN
		SELECT a.IdCampaign
			,a.CampaignName
			,a.DateCreated
			,a.CreatedBy
			,a.EmailSent
			,a.EmailOpened
			,a.EmailClicked
			,a.EmailUnsubscribed
			,a.ProcessStatus
			,a.ScheduledDateTime
			,'' AS ScheduleStatus
			,--TO BE DEPRECATED -- ADDED FOR BACKWARD COMPATIBILITY
			ISNULL(b.PublicAccessToken, '') AS PublicAccessToken
			,a.Active
			,CreatorName = ISNULL(AU.FirstName + ' ' + AU.LastName, '')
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
				,ProcessStatus = CASE 
					WHEN qd.ProcessStatus IN (
							- 1
							,2
							)
						AND C.IdCampaign IS NOT NULL
						THEN @PartialProcessStatus
					ELSE qd.ProcessStatus
					END
				,ScheduledDateTime = ISNULL(CONVERT(VARCHAR, qd.ScheduledDateTime, 20), '')
				,Active = a.Active
			FROM dbo.Campaign a WITH (NOLOCK)
			INNER JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
			INNER JOIN dbo.Queue_DripEmail qd WITH (NOLOCK) ON a.IdCampaign = qd.IdCampaign
			LEFT JOIN #T c ON a.IdCampaign = c.IdCampaign
				AND c.ValidationStatus = 0
			LEFT JOIN #T d ON a.IdCampaign = d.IdCampaign
				AND d.ValidationStatus = 1
			LEFT JOIN #T e ON a.IdCampaign = e.IdCampaign
				AND e.ValidationStatus = 10
			LEFT JOIN #T f ON a.IdCampaign = f.IdCampaign
				AND f.ValidationStatus = - 1
			LEFT JOIN @ChildRoles CR ON CR.IdAgent = a.CreatedBy			
			WHERE (
					qd.AuthenticationToken = @AuthenticationToken
					OR CR.IdAgent IS NOT NULL
					)
				AND ISNULL(a.IdAccountGroup, @IdAccountGroup) = @IdAccountGroup
				AND b.IdAccountGroup = @IdAccountGroup
				AND (
					b.IdAccount = @IdAccount
					OR @IdAccount = 0
					OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
					)
				AND a.IdCampaignType = @IdCampaignType
				--AND (a.Active = 'Y' OR @ShowInactive = 1)
			) a
		LEFT JOIN dbo.Campaign_MassEmail b WITH (NOLOCK) ON a.IdCampaign = b.IdCampaign
		LEFT JOIN dbo.AppUser AU WITH (NOLOCK) ON a.IdAppUser = AU.IdAppUser
		ORDER BY a.DateCreated DESC

		END
	END

	----------------------------------------------------------------------------------------------------------------------------
	-- Lead Drip Marketing Workflow
	----------------------------------------------------------------------------------------------------------------------------
	IF @IdCampaignType = 50
	BEGIN
		SELECT a.IdCampaign
			,b.IdDripMarketingWorkflow
			,COUNT(*) AS 'MaxSequence'
		INTO #CampaignReciptient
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
			AND a.Active = 'Y'
			AND a.IdCampaignType = 50
		GROUP BY a.IdCampaign
			,b.IdDripMarketingWorkflow

		SELECT IdCampaign = a.IdCampaign
			,CampaignName = a.Name
			,IdLead = b.IdLead
			,IdContact = c.IdContact
			,LeadName = ISNULL(c.Firstname, '') + ' ' + ISNULL(c.LastName, '')
			,StartDate = g.StartDate
			,--Scheduled start date, no UTC adjustment needed
			Sequence = g.Sequence
			,MaxSequence = i.MaxSequence
			,IdDripMarketingWorkflow = h.IdDripMarketingWorkflow
			,DripMarketingWorkflowName = h.Name
			,DripMarketingWorkflowDescription = h.[Description]
			,DateCreated = a.DateCreated
			,CreatedBy = a.CreatedBy
			,Active = a.Active
			,CreatorName = ISNULL(AUP.FirstName + ' ' + AUP.LastName, '')
		FROM dbo.Campaign a
		INNER JOIN dbo.Lead b ON a.IdLead = b.IdLead
		INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
		INNER JOIN dbo.Campaign_DripMarketing g ON a.IdCampaign = g.IdCampaign
		INNER JOIN dbo.DripMarketingWorkflow h ON g.IdDripMarketingWorkflow = h.IdDripMarketingWorkflow
		INNER JOIN #CampaignReciptient i ON h.IdDripMarketingWorkflow = i.IdDripMarketingWorkflow
			AND i.IdCampaign = a.IdCampaign
		LEFT JOIN dbo.AppUser AUP ON a.IdAppUser = AUP.IdAppuser
		LEFT JOIN ContactSecondaryOwners CS WITH (NOLOCK) ON CS.IdContact = c.IdContact
			AND @IsSecondaryOwners = 1
		LEFT JOIN @ChildRoles CR ON CR.IdAgent = CS.IdAgent
		WHERE (
				(
					c.IdAgent = ISNULL(@IdAgent, c.IdAgent)
					AND @IsSecondaryOwners = 0
					)
				OR (CR.IdAgent IS NOT NULL)
				)
			AND (
				c.IdAccount = ISNULL(@IdAccount, c.IdAccount)
				OR @IdAccount = 0
				OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			AND c.IdAccountGroup = @IdAccountGroup
			AND c.IdContactStatus > 0
			AND a.IdCampaignType = @IdCampaignType
			AND (
				a.Active = 'Y'
				OR @ShowInactive = 1
				)
		ORDER BY a.Name
	END
			----------------------------------------------------------------------------------------------------------------------------
			-- Listing Drip Marketing Workflow
			----------------------------------------------------------------------------------------------------------------------------
			/*
	IF @IdCampaignType = 60	
		BEGIN
			SELECT
				IdCampaign							= a.IdCampaign,
				IdListing							= a.IdListing,
				CampaignName						= a.Name,
				StartDate							= b.StartDate,			--Scheduled start date, no UTC adjustment needed
				Sequence							= b.Sequence,
				MaxSequence							= d.MaxSequence,
				DripMarketingWorkflowName			= c.Name,
				DripMarketingWorkflowDescription	= c.[Description],
				DateCreated							= a.DateCreated,
				CreatedBy							= a.CreatedBy,
				Active								= a.Active
			FROM dbo.Campaign a
				INNER JOIN dbo.Campaign_DripMarketing b
					ON a.IdCampaign = b.IdCampaign
				INNER JOIN dbo.DripMarketingWorkflow c
					ON b.IdDripMarketingWorkflow = c.IdDripMarketingWorkflow
				INNER JOIN (SELECT
								MAX(Sequence) AS MaxSequence, IdDripMarketingWorkflow
							FROM dbo.DripMarketingWorkflowTask 
							GROUP BY IdDripMarketingWorkflow) d
					ON c.IdDripMarketingWorkflow = d.IdDripMarketingWorkflow
			WHERE a.CreatedBy = ISNULL(@IdAgent,a.CreatedBy)
			AND ISNULL(a.IdAccountGroup,@IdAccountGroup)= @IdAccountGroup
				AND EXISTS (SELECT *
							FROM dbo.AppUser
							WHERE IdAccountGroup = @IdAccountGroup
								AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
								AND IdRecord = a.CreatedBy)
				AND a.IdCampaignType = @IdCampaignType
				AND (a.Active = 'Y' OR @ShowInactive = 1)
			ORDER BY a.Name
		END
*/
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCampaigns
	TO [crm]