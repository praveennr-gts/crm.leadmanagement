SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetCampaigns] @IdAppUserContext INT
	,@IdCampaignType INT = 10
	,@RecordsFrom INT = 0
	,@RecordsTo INT = NULL
	,@ShowActive CHAR(1) = NULL
	,@SearchTerm VARCHAR(128) = NULL
	,@OrderBy NVARCHAR(64) = NULL
	,@OrderAscending BIT = 0
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent NVARCHAR(50)
		,@IdWebsite INT
		,@AuthenticationToken VARCHAR(500) = ''
		,@ChildRole VARCHAR(100) = NULL
		,@IdAppUser INT
		,@IdCampaigns_IN NVARCHAR(MAX) = ''
		,@SQL NVARCHAR(MAX) = ''
		,@AccountHierarchy NVARCHAR(255)
		,@IsSecondaryOwners BIT = 0
		,@PartialProcessStatus INT
		,@InProgressStatus INT
		,@MaxAllowedRecords INT = 100
		,@TotalCount INT
		,@RecordType INT
		,@ParentRole INT = 0
		,@SentStatus INT
	DECLARE @ChildRoles TABLE (IdAgent NVARCHAR(50))
	DECLARE @IdCampaigns_OUT TABLE (IdCampaign INT)

	SET @RecordsTo = ISNULL(@RecordsTo, @RecordsFrom + @MaxAllowedRecords - 1);

	SELECT @IdAccount = A.IdAccount
		,@IdAccountGroup = A.IdAccountGroup
		,@AuthenticationToken = A.AuthenticationToken
		,@IdAppUser = A.IdAppUser
		,@IdAgent = CASE WHEN A.RecordType=2 THEN ISNULL(CA.IdAgent,A.IdAppUserContext) ELSE CA.IdAgent END
		,@AccountHierarchy = A.AccountHierarchy
		,@RecordType = A.RecordType
	FROM vw_AppUser_AppUserContexts A
	LEFT JOIN Cache_Agent CA WITH (NOLOCK) ON CA.IdAgent = A.IdAgent
		AND CA.IdAccountGroup = A.IdAccountGroup
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccount = @IdAccount
		AND IdAccountGroup = @IdAccountGroup

	SET @IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

	SELECT @PartialProcessStatus = IdEmailProcessStatus
	FROM Configuration_EmailProcessStatus WITH (NOLOCK)
	WHERE [Name] = 'PartiallySent'

	SELECT @InProgressStatus = IdEmailProcessStatus
	FROM Configuration_EmailProcessStatus WITH (NOLOCK)
	WHERE [Name] = 'InProgress'

	SELECT @SentStatus = IdEmailProcessStatus
	FROM Configuration_EmailProcessStatus WITH (NOLOCK)
	WHERE [Name] = 'Sent'

	IF @IdAccountGroup = 526
	BEGIN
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

			IF (@ChildRole = 'Clearing Center Consultant')
			BEGIN
				SET @ParentRole = 1
			END

			IF (@ChildRole IS NOT NULL)
			BEGIN
				SET @IsSecondaryOwners = 1

				INSERT INTO @ChildRoles
				SELECT AC.IdAgent
				FROM vw_AppUser_AppUserContexts AC WITH (NOLOCK)
				INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
				INNER JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
				WHERE AC.Active = 'Y'
					AND AC.IdAccountGroup = @IdAccountGroup
					AND R.IdWebsite = @IdWebsite
					AND R.RoleName = @ChildRole
				
				UNION ALL
				
				SELECT AC.IdAgent
				FROM vw_AppUser_AppUserContexts AC WITH (NOLOCK)
				INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
				INNER JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
				WHERE AC.Active = 'Y'
					AND AC.IdAccountGroup = @IdAccountGroup
					AND R.IdWebsite = @IdWebsite
					AND R.RoleName = 'City Realty Consultant'
					AND @ParentRole = 1
			END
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
		,DateSent DATETIME
		)

	IF @IdCampaignType = 10
	BEGIN
		SELECT a.IdCampaign
		INTO #T1
		FROM [ext].[vw_ListingAlerts] a
		INNER JOIN Campaign b ON a.IdCampaign = b.IdCampaign
		WHERE (
				(
					@IdAccountGroup = 10
					AND a.Idaccountgroup = @IdAccountGroup
					AND a.Active = 1
					AND b.IdAccount = @IdAccount
					AND  ISNULL(a.IsDeleted,0)=0
					)
				OR (
					@IdAccountGroup <> 10
					AND a.Idaccountgroup = @IdAccountGroup
					AND a.Active = 1
					AND  ISNULL(a.IsDeleted,0)=0
					)
				)

		INSERT INTO #T (
			IdCampaign
			,ValidationStatus
			,CNT
			,LastDateValidated
			,DateSent
			)
		SELECT IdCampaign = a.IdCampaign
			,ValidationStatus = a.ValidationStatus
			,CNT = COUNT(*)
			,LastDateValidated = MAX(a.DateValidated)
			,''
		FROM dbo.CampaignEmail a WITH (NOLOCK)
		INNER JOIN dbo.Campaign b WITH (NOLOCK) ON a.IdCampaign = b.IdCampaign
		INNER JOIN #T1 bb ON b.IdCampaign = bb.IdCampaign
		LEFT JOIN (
			SELECT TOP 1 *
			FROM [ext].[vw_Campaign_Leads] WITH (NOLOCK)
			) cl ON cl.IdCampaign = bb.IdCampaign
		LEFT JOIN dbo.Lead d WITH (NOLOCK) ON cl.IdLead = d.IdLead
		LEFT JOIN dbo.Contact e WITH (NOLOCK) ON d.IdContact = e.IdContact
		LEFT JOIN ContactSecondaryOwners CS WITH (NOLOCK) ON CS.IdContact = e.IdContact
			AND @IsSecondaryOwners = 1
		LEFT JOIN @ChildRoles CR ON (
				CS.IdAgent = CR.IdAgent
				OR (
					@ParentRole = 1
					AND ISNULL(CS.IdAgent, '') = ''
					)
				OR (
					@ParentRole = 0
					AND ISNULL(CS.IdAgent, '') = ''
					AND CS.AssignmentType = 'city-realty'
					)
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
	END

	IF @IdCampaignType = 1000
	BEGIN
		SELECT a.IdCampaign
			,ROW_NUMBER() OVER (
				ORDER BY CASE 
						WHEN @OrderAscending = 1
							THEN CASE 
									WHEN @OrderBy = 'DateCreated'
										THEN CONVERT(CHAR(20), a.DateCreated, 120)
									ELSE CAST(a.IdCampaign AS VARCHAR)
									END
						END ASC
					,CASE 
						WHEN @OrderAscending = 0
							THEN CASE 
									WHEN @OrderBy = 'DateCreated'
										THEN CONVERT(CHAR(20), a.DateCreated, 120)
									ELSE CAST(a.IdCampaign AS VARCHAR)
									END
						END DESC
				) AS RowNumber
		INTO #MassEmailCampaigns
		FROM dbo.Campaign a WITH (NOLOCK)
		INNER JOIN dbo.AppUser_Contexts b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
			AND b.IsDefault = 1
		INNER JOIN dbo.Queue_DripEmail qd WITH (NOLOCK) ON a.IdCampaign = qd.IdCampaign
		LEFT JOIN @ChildRoles CR ON CR.IdAgent = a.CreatedBy
		WHERE (
				(
					(a.CreatedBy = ISNULL(@IdAgent, a.CreatedBy))
					AND @IsSecondaryOwners = 0
					)
				OR a.IdAppUserContext = @IdAppUserContext
				OR CR.IdAgent IS NOT NULL
				)
			AND ISNULL(a.IdAccountGroup, @IdAccountGroup) = @IdAccountGroup
			AND b.IdAccountGroup = @IdAccountGroup
			AND (
				a.IdAccount = @IdAccount
				OR @IdAccount = 0
				OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			AND a.IdCampaignType = @IdCampaignType
			AND (
				(
					a.Active = 'Y'
					AND @ShowActive = 'Y'
					)
				OR CAST(ISNULL(@ShowActive, 'N') AS CHAR) = 'N'
				)
			AND 1 = CASE 
				WHEN ISNULL(@SearchTerm, '') = ''
					THEN 1
				WHEN Convert(VARCHAR, a.Name) LIKE '%' + @SearchTerm + '%'
					THEN 1
				ELSE 0
				END

		SELECT IdCampaign
			,RowNumber
		INTO #MassEmailFilteredCampaigns
		FROM #MassEmailCampaigns
		WHERE RowNumber BETWEEN @RecordsFrom
				AND @RecordsTo

		INSERT INTO #T (
			IdCampaign
			,ValidationStatus
			,CNT
			,LastDateValidated
			,DateSent
			)
		SELECT IdCampaign = c.IdCampaign
			,ValidationStatus = 0
			,CNT = COUNT(*)
			,LastDateValidated = MAX(a.DateValidated)
			,DateSent = ''
		FROM #MassEmailFilteredCampaigns c WITH (NOLOCK)
		INNER JOIN dbo.CampaignEmail a WITH (NOLOCK) ON a.IdCampaign = c.IdCampaign
		WHERE ISNULL(a.DateSent, '') <> ''
		GROUP BY c.IdCampaign
		
		UNION
		
		SELECT IdCampaign = c.IdCampaign
			,ValidationStatus = 2
			,CNT = COUNT(*)
			,LastDateValidated = MAX(a.DateValidated)
			,DateSent = ''
		FROM #MassEmailFilteredCampaigns c WITH (NOLOCK)
		INNER JOIN dbo.CampaignEmail a WITH (NOLOCK) ON a.IdCampaign = c.IdCampaign
		WHERE ISNULL(a.DateSent, '') = ''
		GROUP BY c.IdCampaign
		
		UNION
		
		SELECT IdCampaign = c.IdCampaign
			,ValidationStatus = a.ValidationStatus
			,CNT = COUNT(*)
			,LastDateValidated = MAX(a.DateValidated)
			,DateSent = ''
		FROM #MassEmailFilteredCampaigns c WITH (NOLOCK)
		INNER JOIN dbo.CampaignEmail a WITH (NOLOCK) ON a.IdCampaign = c.IdCampaign
		WHERE a.ValidationStatus = - 1
		GROUP BY c.IdCampaign
			,a.ValidationStatus
		
		UNION
		
		SELECT IdCampaign = c.IdCampaign
			,ValidationStatus = a.ValidationStatus
			,CNT = COUNT(DISTINCT a.IdCampaignEmail)
			,LastDateValidated = MAX(a.DateLogged)
			,DateSent = ''
		FROM #MassEmailFilteredCampaigns c WITH (NOLOCK)
		INNER JOIN dbo.CampaignEmailImpressions a WITH (NOLOCK) ON a.IdCampaign = c.IdCampaign
		GROUP BY c.IdCampaign
			,a.ValidationStatus
	END

	----------------------------------------------------------------------------------------------------------------------------    
	-- Listing Search Campaigns    
	----------------------------------------------------------------------------------------------------------------------------    
	IF @IdCampaignType = 10
	BEGIN
		SELECT DISTINCT IdCampaign = a.IdCampaign
			,CampaignName = a.Name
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
			,IdAlertType = ISNULL(a.IdAlertType, 5)
			,IdTemplate = a.IdTemplate
			,TemplateName = el.Name
			,Type = @IdCampaignType
			,IdListing = a.IdListing
		FROM [ext].[vw_ListingAlerts] a WITH (NOLOCK)
		INNER JOIN Campaign cam ON a.idcampaign = cam.IdCampaign
			AND cam.IdAccountGroup = @IdAccountGroup
			AND (
				cam.IdAccount = @IdAccount
				OR @IdAccount = 0
				OR cam.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
		LEFT JOIN [ext].[vw_Campaign_Leads] cl WITH (NOLOCK) ON cl.IdCampaign = cam.IdCampaign
		LEFT JOIN dbo.Lead b WITH (NOLOCK) ON cl.IdLead = b.IdLead
		LEFT JOIN dbo.Contact ct WITH (NOLOCK) ON b.IdContact = ct.IdContact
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
		LEFT JOIN dbo.vw_AppUser_AppUserContexts AUP WITH (NOLOCK) ON a.IdAppUser = AUP.IdAppuser
		LEFT JOIN ContactSecondaryOwners CS WITH (NOLOCK) ON CS.IdContact = ct.IdContact
			AND @IsSecondaryOwners = 1
		LEFT JOIN @ChildRoles CR ON CR.IdAgent = CS.IdAgent
			OR (
				@ParentRole = 1
				AND ISNULL(CS.IdAgent, '') = ''
				)
			OR (
				@ParentRole = 0
				AND ISNULL(CS.IdAgent, '') = ''
				AND CS.AssignmentType = 'city-realty'
				)
		LEFT JOIN EmailTemplate el ON a.IdTemplate = el.IdEmailTemplate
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
			---AND ct.IdContactStatus > 0  
			AND a.IdCampaignType = @IdCampaignType
			AND ISNULL(a.IsDeleted,0)=0
		ORDER BY a.DateCreated DESC
	END

	----------------------------------------------------------------------------------------------------------------------------    
	-- Mass Email Campaigns (One Off)    
	----------------------------------------------------------------------------------------------------------------------------    
	IF @IdCampaignType = 1000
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
			,a.RowNumber
		FROM (
			SELECT DISTINCT IdCampaign = a.IdCampaign
				,CampaignName = a.Name
				,DateCreated = a.DateCreated
				,CreatedBy = a.CreatedBy
				,IdAppuser = ISNULL(a.IdAppuser, '')
				,EmailSent = ISNULL(c.CNT, 0)
				,EmailOpened = ISNULL(d.CNT, 0)
				,EmailClicked = ISNULL(e.CNT, 0)
				,EmailUnsubscribed = ISNULL(f.CNT, 0)
				,ProcessStatus =
				CASE 
					WHEN @IdWebsite = 561
						THEN CASE 
								WHEN (
										a.IdCampaign IS NOT NULL
										AND EXISTS (
											SELECT TOP 1 1
											FROM Queue_Email_GGSIR z WITH (NOLOCK)
											INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
											WHERE y.Idcampaign = c.Idcampaign
												AND ISNULL(DateSent, '') = ''
												AND RequiresReview = 0
											)
										AND NOT EXISTS (
											SELECT TOP 1 1
											FROM Queue_Email_GGSIR z WITH (NOLOCK)
											INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
											WHERE y.Idcampaign = c.Idcampaign
												AND (
													ISNULL(DateSent, '') <> ''
													OR RequiresReview = 1
													)
											)
										)
									THEN @InProgressStatus
								WHEN (
										a.IdCampaign IS NOT NULL
										AND EXISTS (
											SELECT TOP 1 1
											FROM Queue_Email_GGSIR z WITH (NOLOCK)
											INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
											WHERE y.Idcampaign = c.Idcampaign
												AND ISNULL(DateSent, '') = ''
												AND RequiresReview = 0
											)
										AND EXISTS (
											SELECT TOP 1 1
											FROM Queue_Email_GGSIR z WITH (NOLOCK)
											INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
											WHERE y.Idcampaign = c.Idcampaign
												AND ISNULL(DateSent, '') <> ''
											)
										)
									THEN @PartialProcessStatus
								WHEN (
										a.IdCampaign IS NOT NULL
										AND NOT EXISTS (
											SELECT TOP 1 1
											FROM Queue_Email_GGSIR z WITH (NOLOCK)
											INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
											WHERE y.Idcampaign = c.Idcampaign
												AND (
													ISNULL(DateSent, '') = ''
													AND RequiresReview = 0
													)
											)
										AND EXISTS (
											SELECT TOP 1 1
											FROM Queue_Email_GGSIR z WITH (NOLOCK)
											INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
											WHERE y.Idcampaign = c.Idcampaign
												AND (
													ISNULL(DateSent, '') <> ''
													OR RequiresReview = 1
													)
											)
										)
									THEN @SentStatus
								ELSE ProcessStatus
								END
					ELSE CASE 
							WHEN (
									a.IdCampaign IS NOT NULL
									AND EXISTS (
										SELECT TOP 1 1
										FROM Queue_Email z WITH (NOLOCK)
										INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
										WHERE y.Idcampaign = c.Idcampaign
											AND ISNULL(DateSent, '') = ''
											AND RequiresReview = 0
										)
									AND NOT EXISTS (
										SELECT TOP 1 1
										FROM Queue_Email z WITH (NOLOCK)
										INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
										WHERE y.Idcampaign = c.Idcampaign
											AND (
												ISNULL(DateSent, '') <> ''
												OR RequiresReview = 1
												)
										)
									)
								THEN @InProgressStatus
							WHEN (
									a.IdCampaign IS NOT NULL
									AND EXISTS (
										SELECT TOP 1 1
										FROM Queue_Email z WITH (NOLOCK)
										INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
										WHERE y.Idcampaign = c.Idcampaign
											AND ISNULL(DateSent, '') = ''
											AND RequiresReview = 0
										)
									AND EXISTS (
										SELECT TOP 1 1
										FROM Queue_Email z WITH (NOLOCK)
										INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
										WHERE y.Idcampaign = c.Idcampaign
											AND ISNULL(DateSent, '') <> ''
										)
									)
								THEN @PartialProcessStatus
							WHEN (
									a.IdCampaign IS NOT NULL
									AND NOT EXISTS (
										SELECT TOP 1 1
										FROM Queue_Email z WITH (NOLOCK)
										INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
										WHERE y.Idcampaign = c.Idcampaign
											AND (
												ISNULL(DateSent, '') = ''
												AND RequiresReview = 0
												)
										)
									AND EXISTS (
										SELECT TOP 1 1
										FROM Queue_Email z WITH (NOLOCK)
										INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
										WHERE y.Idcampaign = c.Idcampaign
											AND (
												ISNULL(DateSent, '') <> ''
												OR RequiresReview = 1
												)
										)
									)
								THEN @SentStatus
							ELSE ProcessStatus
							END
					END
				,ScheduledDateTime = ISNULL(CONVERT(VARCHAR, qd.ScheduledDateTime, 20), '')
				,Active = a.Active
				,RowNumber = me.RowNumber
			FROM dbo.Campaign a WITH (NOLOCK)
			INNER JOIN #MassEmailFilteredCampaigns me WITH (NOLOCK) ON a.IdCampaign = me.IdCampaign
			INNER JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
				AND b.ActiveContext = 1
			INNER JOIN dbo.Queue_DripEmail qd WITH (NOLOCK) ON a.IdCampaign = qd.IdCampaign
			LEFT JOIN #T c ON a.IdCampaign = c.IdCampaign
				AND c.ValidationStatus = 0
			LEFT JOIN #T d ON a.IdCampaign = d.IdCampaign
				AND d.ValidationStatus = 1
			LEFT JOIN #T e ON a.IdCampaign = e.IdCampaign
				AND e.ValidationStatus = 10
			LEFT JOIN #T f ON a.IdCampaign = f.IdCampaign
				AND f.ValidationStatus = - 1
			) a
		LEFT JOIN dbo.Campaign_MassEmail b WITH (NOLOCK) ON a.IdCampaign = b.IdCampaign
		LEFT JOIN dbo.vw_AppUser_AppUserContexts AU WITH (NOLOCK) ON a.IdAppUser = AU.IdAppUser
			AND AU.ActiveContext = 1
		ORDER BY a.RowNumber

		SELECT Count(*) AS TotalResults
		FROM #MassEmailCampaigns
	END

	----------------------------------------------------------------------------------------------------------------------------    
	-- Lead Drip Marketing Workflow    
	----------------------------------------------------------------------------------------------------------------------------    
	IF @IdCampaignType = 50
	BEGIN
		SELECT a.IdCampaign
			,b.IdDripMarketingWorkflow
			,COUNT(*) AS 'MaxSequence'
		INTO #CampaignReciptientFilter
		FROM dbo.Campaign a
		INNER JOIN dbo.Campaign_DripMarketing b ON a.IdCampaign = b.idcampaign
		INNER JOIN dbo.DripMarketingWorkflow c ON b.IdDripMarketingWorkflow = c.IdDripMarketingWorkflow
		INNER JOIN dbo.DripMarketingWorkflowtask d ON c.IdDripMarketingWorkflow = d.IdDripMarketingWorkflow
		WHERE a.Active = 'Y'
			AND a.IdCampaignType = 50
		GROUP BY a.IdCampaign
			,b.IdDripMarketingWorkflow

		SELECT DISTINCT a.IdCampaign
			,a.IdDripMarketingWorkflow
			,a.MaxSequence
		INTO #CampaignReciptientcalendar
		FROM #CampaignReciptientFilter a
		INNER JOIN DripMarketingWorkflowtask b ON a.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
		WHERE EXISTS (
				SELECT *
				FROM dbo.Calendarevent ca
				WHERE ca.idcampaign = a.IdCampaign
					AND b.IdDripMarketingWorkflowTask = ca.IdDripMarketingWorkflowTask
				)

		SELECT DISTINCT a.IdCampaign
			,a.IdDripMarketingWorkflow
			,a.MaxSequence
		INTO #CampaignReciptientemail
		FROM #CampaignReciptientFilter a
		INNER JOIN DripMarketingWorkflowtask b ON a.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
		WHERE EXISTS (
				SELECT *
				FROM dbo.Queue_DripEmail qd
				WHERE qd.idcampaign = a.IdCampaign
					AND b.IdDripMarketingWorkflowTask = qd.IdDripMarketingWorkflowTask
				)

		CREATE TABLE #CampaignReciptient (
			IdCampaign INT
			,IdDripMarketingWorkflow INT
			,MaxSequence INT
			)

		INSERT INTO #CampaignReciptient (
			IdCampaign
			,IdDripMarketingWorkflow
			,MaxSequence
			)
		SELECT IdCampaign
			,IdDripMarketingWorkflow
			,MaxSequence
		FROM #CampaignReciptientcalendar
		
		UNION
		
		SELECT IdCampaign
			,IdDripMarketingWorkflow
			,MaxSequence
		FROM #CampaignReciptientemail
		
		CREATE TABLE #CampaignLead (
			IdCampaign INT
			,IdLead INT
			,IdContact INT
			)

		INSERT INTO #CampaignLead (
			IdCampaign
			,IdLead
			,IdContact
			)
		SELECT a.IdCampaign
			,b.IdLead
			,b.IdContact
		FROM Campaign a
		INNER JOIN Lead b ON a.IdLead = b.IdLead
		WHERE a.Active = 'Y'
			AND a.IdCampaignType = 50

		UNION

		SELECT a.IdCampaign
			,ISNULL(b.IdLead, 0)
			,a.IdContact
		FROM Campaign a
		LEFT JOIN lead b ON a.IdContact = b.IdContact
		LEFT JOIN contact c ON a.IdContact = c.IdContact
		WHERE a.Active = 'Y'
			AND a.IdCampaignType = 50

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
		INNER JOIN #CampaignLead b ON a.IdCampaign = b.IdCampaign
		INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
		INNER JOIN dbo.Campaign_DripMarketing g ON a.IdCampaign = g.IdCampaign
		INNER JOIN dbo.DripMarketingWorkflow h ON g.IdDripMarketingWorkflow = h.IdDripMarketingWorkflow
		INNER JOIN #CampaignReciptient i ON h.IdDripMarketingWorkflow = i.IdDripMarketingWorkflow
			AND i.IdCampaign = a.IdCampaign
		LEFT JOIN dbo.vw_AppUser_AppUserContexts AUP ON a.IdAppUser = AUP.IdAppuser
			AND AUP.ActiveContext = 1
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
			AND a.Active = 'Y'
		ORDER BY a.Name
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCampaigns
	TO [crm]
