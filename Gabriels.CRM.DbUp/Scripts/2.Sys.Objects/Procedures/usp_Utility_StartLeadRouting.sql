SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_StartLeadRouting') IS NOT NULL
	DROP PROCEDURE usp_Utility_StartLeadRouting
GO

CREATE PROCEDURE [dbo].[usp_Utility_StartLeadRouting] @IdLead INT
	,@Title VARCHAR(4000) = NULL
	,@ListingPrice MONEY = NULL
AS
BEGIN
	--Note: This SP manually puts a Lead into the routing queue. Originally created to handle situations where an Agent accepts a Lead,
	--		but doesn't do anything with it afterwards.
	-------------------------------------------------------------------------------------------------------------------------
	-- Temp Variables
	-------------------------------------------------------------------------------------------------------------------------
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdContact INT
		,@IdAgentOld VARCHAR(50)
		,@RoutingActive CHAR(1)
		,@Interval INT
		,@ReassignComments VARCHAR(MAX)
		,@PrimaryAccount INT
		,@IdAgentTeam VARCHAR(100) = NULL
		,-----Holds the matching team
		@IdAgentTeamList VARCHAR(MAX) = NULL
		,----To hold the IdAgent list of the matching team or Zipcode
		@ProcessingAgentList VARCHAR(MAX) = NULL
		,----Holds the ProcessingAgentList from Configuration_LeadRouting table
		@Zipcode VARCHAR(4000) = NULL
		,@MinId INT
		,@MaxId INT
		,@OldIdAgent VARCHAR(50)
		,@RoutingType VARCHAR(100)

	-------------------------------------------------------------------------------------------------------------------------
	-- Get Lead Details
	-------------------------------------------------------------------------------------------------------------------------
	SELECT @IdAccountGroup = b.IdAccountGroup
		,@IdAccount = b.IdAccount
		,@IdContact = b.IdContact
		,@IdAgentOld = b.IdAgent
	FROM dbo.Lead a
	INNER JOIN dbo.Contact b ON a.IdContact = b.IdContact
	WHERE a.IdLead = @IdLead

	SET @PrimaryAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	-------------------------------------------------------------------------------------------------------------------------
	-- Get Lead Routing Configuration
	-------------------------------------------------------------------------------------------------------------------------
	SELECT @RoutingActive = Active
		,@Interval = Interval
	FROM dbo.Configuration_LeadRouting
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR IdAccount = 0
			)

	IF @PrimaryAccount = 1837
		AND @IdAccountGroup = 10
		OR @IdAccountGroup = 514
	BEGIN
		IF ISNULL(@Title, '') = ''
		BEGIN
			SELECT @Title = c.Title
			FROM dbo.Lead a -------------To get the existing lead inquired listing title
			INNER JOIN (
				SELECT TOP 1 idlead
					,idrecord
				FROM dbo.LeadRecordAssociation
				WHERE idlead = @IdLead
					AND IdRecord <> 'BHHS-l-NOMLSID'
				ORDER BY DateCreated
				) b -- Remove Import Placeholder Record
				ON a.IdLead = b.idlead
			INNER JOIN dbo.RecordLookup c ON b.IdRecord = c.IdRecord
			WHERE a.IdLead = @IdLead
		END
	END

	-----------------------------------------------------------------------------------
	--- Barbados SIR
	-----------------------------------------------------------------------------------
	IF @IdAccountGroup = 10
		AND @PrimaryAccount = 83105
	BEGIN
		CREATE TABLE #TeamAgentsRoutingEntities2 (
			OrderNo INT
			,IdAgentRouting VARCHAR(50)
			)

		SELECT @ProcessingAgentList = ProcessingAgentList
		FROM dbo.Configuration_LeadRouting
		WHERE IdAccountGroup = 10
			AND IdAccount = 83105
			AND Active = 'Y'

		INSERT INTO #TeamAgentsRoutingEntities2
		SELECT a.Id
			,a.Value
		FROM dbo.Split(@ProcessingAgentList, ',') a
		WHERE ISNULL(a.Value, '') <> ''
		ORDER BY a.Id

		IF (
				@ListingPrice > 0
				AND @ListingPrice <= 1000000
				)
		BEGIN
			DELETE
			FROM #TeamAgentsRoutingEntities2
			WHERE IdAgentRouting = '83105-me305605'

			SET @IdAgentTeamList = STUFF((
						SELECT ',' + IdAgentRouting
						FROM #TeamAgentsRoutingEntities2
						ORDER BY OrderNo
						FOR XML PATH('')
						), 1, 1, '')
		END
		ELSE IF (
				@ListingPrice > 1000000
				AND @ListingPrice <= 5000000
				)
		BEGIN
			DELETE
			FROM #TeamAgentsRoutingEntities2
			WHERE IdAgentRouting IN (
					'83105-me308832'
					,'83105-me308833'
					,'83105-me305605'
					)

			SET @IdAgentTeamList = STUFF((
						SELECT ',' + IdAgentRouting
						FROM #TeamAgentsRoutingEntities2
						ORDER BY OrderNo
						FOR XML PATH('')
						), 1, 1, '')
		END
		ELSE IF (@ListingPrice > 5000000)
		BEGIN
			SET @IdAgentTeamList = '83105-me305605'
		END
	END

	-----------------------------------------------------------------------------------
	--- MCR BAHAMAS
	-----------------------------------------------------------------------------------
	IF @IdAccountGroup = 585
		AND @PrimaryAccount = 586 ---AND DATENAME(DW, GETDATE()) <> 'Sunday'
	BEGIN
		DECLARE @FloorAgentList VARCHAR(MAX)

		CREATE TABLE #TeamAgentsRoutingEntities5 (
			OrderNo INT
			,IdAgentRouting VARCHAR(50)
			)

		CREATE TABLE #FloorDutyAgent (
			OrderNo5 INT Identity(1, 1)
			,IdAgentRouting5 VARCHAR(50)
			)

		SELECT @ProcessingAgentList = ProcessingAgentList
		FROM dbo.Configuration_LeadRouting
		WHERE IdAccountGroup = 585
			AND Active = 'Y'

		INSERT INTO #TeamAgentsRoutingEntities5
		SELECT a.Id
			,a.Value
		FROM dbo.Split(@ProcessingAgentList, ',') a
		WHERE ISNULL(a.Value, '') <> ''
		ORDER BY a.Id

		INSERT INTO #FloorDutyAgent (IdAgentRouting5)
		SELECT DISTINCT RoutingAgentList
		FROM Configuration_LeadRouting_FloorDuty
		WHERE IdAccountGroup = 585
			AND IdAccount = 586
			AND CONVERT(VARCHAR(10), StartDate, 121) = CONVERT(VARCHAR(10), GETDATE(), 121)

		IF (ISNULL(@ListingPrice, 0) > 1000000)
			AND DATENAME(DW, GETDATE()) <> 'Sunday'
		BEGIN
			SET @IdAgentTeamList = STUFF((
						SELECT ',' + IdAgentRouting
						FROM #TeamAgentsRoutingEntities5
						ORDER BY OrderNo
						FOR XML PATH('')
						), 1, 1, '')
		END
		ELSE IF (@ListingPrice <= 1000000)
			AND DATENAME(DW, GETDATE()) <> 'Sunday'
		BEGIN
			SET @IdAgentTeamList = STUFF((
						SELECT ',' + IdAgentRouting5
						FROM #FloorDutyAgent
						ORDER BY OrderNo5
						FOR XML PATH('')
						), 1, 1, '')
		END
		ELSE IF DATENAME(DW, GETDATE()) = 'Sunday'
			SET @IdAgentTeamList = 'df18041716355855863'
	END

	------------------------------------------------------------
	--Custom Lead Routing Rule - USVI SIR
	------------------------------------------------------------
	IF @PrimaryAccount = 1837
		AND @IdAccountGroup = 10
	BEGIN
		SET @IdAgentTeam = CASE 
				WHEN @Title LIKE '%St Croix%'
					THEN '12'
				WHEN @Title LIKE '%St John%'
					THEN '13'
				WHEN @Title LIKE '%St Thomas%'
					THEN '14'
				ELSE ''
				END

		CREATE TABLE #TeamAgentsRoutingEntities (
			OrderNo INT
			,IdAgentRouting VARCHAR(50)
			)

		SELECT @ProcessingAgentList = ProcessingAgentList
		FROM dbo.Configuration_LeadRouting
		WHERE IdAccountGroup = 10
			AND IdAccount = 1837
			AND Active = 'Y'

		INSERT INTO #TeamAgentsRoutingEntities
		SELECT a.Id
			,a.Value
		FROM dbo.Split(@ProcessingAgentList, ',') a
		WHERE ISNULL(a.Value, '') <> ''
			AND EXISTS (
				SELECT *
				FROM dbo.TeamAgentAssociation
				WHERE IdAgent = a.Value
					AND IdTeam = @IdAgentTeam
				)
		ORDER BY a.Id

		SET @IdAgentTeamList = STUFF((
					SELECT ',' + IdAgentRouting
					FROM #TeamAgentsRoutingEntities
					FOR XML PATH('')
					), 1, 1, '')

		IF ISNULL(@IdAgentTeamList, '') = ''
			AND ISNULL(@Title, '') = ''
		BEGIN
			SET @IdAgentTeamList = @ProcessingAgentList
		END

		SET @RoutingActive = CASE 
				WHEN ISNULL(@IdAgentTeamList, '') = ''
					THEN 'N'
				ELSE 'Y'
				END
	END

	------------------------------------------------------------
	--Custom Lead Routing Rule - BHHSNJ
	------------------------------------------------------------
	--	IF @IdAccountGroup=514
	--	BEGIN
	--		DECLARE @MinId INT,
	--				@MaxId INT,
	--				@OldIdAgent VARCHAR(50)
	--	---To get the last assigned agent for the lead to stop sending the routing confirmation mail to the previous assigned agent in case of routing a lead again to the routing queue				
	--	SELECT @OldIdAgent=IdAgent 
	--		FROM dbo.LeadActivity 
	--	WHERE IdLeadActivity  in(SELECT MAX(IdLeadActivity) 
	--								FROM dbo.LeadActivity
	--								WHERE ActivityType=1 AND isnull(IdAgent,'')<>''and IdLead=@Idlead)
	--		CREATE TABLE #BHHSNJ_Zip (IdNo INT IDENTITY(1,1),Zipcode VARCHAR(50))---Temp table to hold the zipcode for matching
	--		INSERT INTO #BHHSNJ_Zip 
	--		SELECT DISTINCT Zipcode FROM dbo.BHHSNJ_Agent_Routing a
	--			INNER JOIN dbo.APPUSER b
	--				ON a.IdAgent=b.IdRecord
	--		WHERE b.IdaccountGroup=514 AND b.Active='Y'---Inserting the Agent Zipcodes for matching
	--		AND a.IdAgent<>ISNULL(@OldIdAgent,'')
	--		SELECT @MinId=MIN(Idno),@MaxId=MAX(Idno) 
	--		FROM #BHHSNJ_Zip----Assigning the Min Idno and Max Idno of the Zipcode for looping
	--		WHILE @IdAgentTeamList IS NULL AND @MinId<=@MaxId
	--		BEGIN
	--			SELECT @IdAgentTeamList=Zipcode 
	--			FROM #BHHSNJ_Zip 
	--			WHERE IdNo=@MinId 
	--				AND @Title LIKE '%'+zipcode+'%'-----Will get the matching Zipcode here
	--		SET @MinId=@MinId+1
	--		END
	--		SET @RoutingActive = CASE WHEN ISNULL(@IdAgentTeamList,'')='' THEN 'N'-----Deactivating the routing if there is no zipcode match
	--		ELSE 'Y' END
	--		SET @Interval=20
	--END
	----Kuper SIR
	IF @PrimaryAccount IN (
			874
			,916
			)
		AND @IdAccountGroup = 10
		SET @IdAgentTeamList = @Title

	---Artisan SIR
	IF @PrimaryAccount = 861
		AND @IdAccountGroup = 10
	BEGIN
		-----Temp table to hold all the Zipcode from the table Zipcode_Agent_Routing matching IdAccount and IdAccountGroup to identify the Zipcode for routing.
		CREATE TABLE #Zipcode_Agent_Routing (
			IdNo INT IDENTITY(1, 1)
			,Zipcode VARCHAR(50)
			)

		-----Inserting the zipcode in the #Zipcode_Agent_Routing which has active users and routing enabled agents
		INSERT INTO #Zipcode_Agent_Routing
		SELECT DISTINCT Zipcode
		FROM dbo.Configuration_LeadRouting_Zipcode a
		INNER JOIN dbo.vw_AppUser_AppUserContexts b ON a.IdAgent = b.IdAgent
		WHERE b.IdaccountGroup = 10
			AND [dbo].[udf_CRM_GetPrimaryAccount](b.IdAccountGroup, b.IdAccount) = 861
			AND b.Active = 'Y'
			AND b.LeadRoutingEnabled = 'Y'
			AND a.IdAgent <> ISNULL(@IdAgentOld, '')

		----Identifying the lead zipcode                                                                                                
		SELECT @MinId = MIN(Idno)
			,@MaxId = MAX(Idno)
		FROM #Zipcode_Agent_Routing

		WHILE @Zipcode IS NULL
			AND @MinId <= @MaxId
		BEGIN
			SELECT @Zipcode = Zipcode
			FROM #Zipcode_Agent_Routing
			WHERE IdNo = @MinId
				AND @Title LIKE '%' + zipcode + '%' -----Will get the matching Zipcode here

			SET @MinId = @MinId + 1
		END

		----To get all the active and routing enabled agents in the variable @IdAgentTeamList matching the lead zipcode                                                                                                                
		SET @IdAgentTeamList = STUFF((
					SELECT ',' + ZAR.IdAgent
					FROM dbo.Configuration_LeadRouting_Zipcode ZAR
					INNER JOIN dbo.vw_AppUser_AppUserContexts AP ON ZAR.IdAccountGroup = AP.IdAccountGroup
						AND ZAR.IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](AP.IdAccountGroup, AP.IdAccount)
						AND ZAR.IdAgent = AP.IdAgent
					WHERE Zipcode = @Zipcode
						AND ZAR.IdAccount = 861
						AND ZAR.IdAccountGroup = 10
						AND AP.Active = 'Y'
						AND AP.LeadRoutingEnabled = 'Y'
					FOR XML PATH('')
					), 1, 1, '')
		----To deactivate routing if there are no agent match                                                                                     
		SET @RoutingActive = CASE 
				WHEN ISNULL(@IdAgentTeamList, '') = ''
					THEN 'N'
				ELSE 'Y'
				END
	END

	IF @IdAccountGroup = 279
	BEGIN
		-----Temp table to hold all the Zipcode from the table Zipcode_Agent_Routing matching IdAccount and IdAccountGroup to identify the Zipcode for routing.
		CREATE TABLE #Zipcode_Agent_Routing1 (
			IdNo INT IDENTITY(1, 1)
			,Zipcode VARCHAR(50)
			)

		-----Inserting the zipcode in the #Zipcode_Agent_Routing which has active users and routing enabled agents
		INSERT INTO #Zipcode_Agent_Routing1
		SELECT DISTINCT Zipcode
		FROM dbo.Configuration_LeadRouting_Zipcode a WITH (NOLOCK)
		INNER JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAgent = b.IdAgent
		WHERE b.IdaccountGroup = 279
			AND b.Active = 'Y'
			AND b.LeadRoutingEnabled = 'Y'
			AND a.IdAgent <> ISNULL(@IdAgentOld, '')

		----Identifying the lead zipcode                                                                                                
		SELECT @MinId = MIN(Idno)
			,@MaxId = MAX(Idno)
		FROM #Zipcode_Agent_Routing1

		WHILE @Zipcode IS NULL
			AND @MinId <= @MaxId
		BEGIN
			SELECT @Zipcode = Zipcode
			FROM #Zipcode_Agent_Routing1
			WHERE IdNo = @MinId
				AND @Title LIKE '%' + zipcode + '%' -----Will get the matching Zipcode here

			SET @MinId = @MinId + 1
		END

		CREATE TABLE #TeamAgentsRoutingEntities1 (
			OrderNo INT
			,IdAgentRouting VARCHAR(50)
			)

		SELECT @ProcessingAgentList = ProcessingAgentList
		FROM dbo.Configuration_LeadRouting WITH (NOLOCK)
		WHERE IdAccountGroup = 279
			AND Active = 'Y'

		INSERT INTO #TeamAgentsRoutingEntities1
		SELECT a.Id
			,a.Value
		FROM dbo.Split(@ProcessingAgentList, ',') a
		WHERE ISNULL(a.Value, '') <> ''
			AND EXISTS (
				SELECT 1
				FROM dbo.Configuration_LeadRouting_Zipcode ZAR WITH (NOLOCK)
				INNER JOIN dbo.vw_AppUser_AppUserContexts AP WITH (NOLOCK) ON ZAR.IdAccountGroup = AP.IdAccountGroup
					AND ZAR.IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](AP.IdAccountGroup, AP.IdAccount)
					AND ZAR.IdAgent = AP.IdAgent
				WHERE Zipcode = @Zipcode
					AND ZAR.IdAccountGroup = 279
					AND AP.Active = 'Y'
					AND AP.LeadRoutingEnabled = 'Y'
					AND ZAR.IdAgent = a.Value
				)
		ORDER BY a.Id

		SET @IdAgentTeamList = STUFF((
					SELECT ',' + IdAgentRouting
					FROM #TeamAgentsRoutingEntities1
					FOR XML PATH('')
					), 1, 1, '')
		--SET @IdAgentTeamList = STUFF((SELECT ',' + IdAgent
		--FROM dbo.Configuration_LeadRouting_Zipcode ZAR
		--		INNER JOIN dbo.AppUser AP
		--			ON ZAR.IdAccountGroup=AP.IdAccountGroup AND ZAR.IdAccount=[dbo].[udf_CRM_GetPrimaryAccount](AP.IdAccountGroup,AP.IdAccount) AND ZAR.IdAgent=AP.IdRecord  
		--WHERE Zipcode=@Zipcode 
		--	AND ZAR.IdAccount=905 
		--	AND ZAR.IdAccountGroup = 10 
		--	AND AP.Active='Y'
		--	AND AP.LeadRoutingEnabled='Y'
		--	FOR XML PATH('')), 1, 1, '')
		----To deactivate routing if there are no agent match                                                                                     
		SET @RoutingActive = CASE 
				WHEN ISNULL(@IdAgentTeamList, '') = ''
					THEN 'N'
				ELSE 'Y'
				END
	END

	IF @PrimaryAccount = 586
		AND @IdAccountGroup = 584
	BEGIN
		-----Temp table to hold all the Zipcode from the table Zipcode_Agent_Routing matching IdAccount and IdAccountGroup to identify the Zipcode for routing.
		CREATE TABLE #Zipcode_Agent_Routing2 (
			IdNo INT IDENTITY(1, 1)
			,Zipcode VARCHAR(50)
			)

		-----Inserting the zipcode in the #Zipcode_Agent_Routing which has active users and routing enabled agents
		INSERT INTO #Zipcode_Agent_Routing2
		SELECT DISTINCT Zipcode
		FROM dbo.Configuration_LeadRouting_Zipcode a WITH (NOLOCK)
		INNER JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAgent = b.IdAgent
		WHERE b.IdaccountGroup = 584
			AND [dbo].[udf_CRM_GetPrimaryAccount](b.IdAccountGroup, b.IdAccount) = 586
			AND b.Active = 'Y'
			AND b.LeadRoutingEnabled = 'Y'
			AND a.IdAgent <> ISNULL(@IdAgentOld, '')

		----Identifying the lead zipcode                                                                                                
		SELECT @MinId = MIN(Idno)
			,@MaxId = MAX(Idno)
		FROM #Zipcode_Agent_Routing2

		WHILE @Zipcode IS NULL
			AND @MinId <= @MaxId
		BEGIN
			SELECT @Zipcode = Zipcode
			FROM #Zipcode_Agent_Routing2
			WHERE IdNo = @MinId
				AND @Title LIKE '%' + zipcode + '%' -----Will get the matching Zipcode here

			SET @MinId = @MinId + 1
		END

		CREATE TABLE #TeamAgentsRoutingEntities3 (
			OrderNo INT
			,IdAgentRouting VARCHAR(50)
			)

		SELECT @ProcessingAgentList = ProcessingAgentList
		FROM dbo.Configuration_LeadRouting WITH (NOLOCK)
		WHERE IdAccountGroup = 584
			AND IdAccount = 586
			AND Active = 'Y'

		INSERT INTO #TeamAgentsRoutingEntities3
		SELECT a.Id
			,a.Value
		FROM dbo.Split(@ProcessingAgentList, ',') a
		WHERE ISNULL(a.Value, '') <> ''
			AND EXISTS (
				SELECT 1
				FROM dbo.Configuration_LeadRouting_Zipcode ZAR WITH (NOLOCK)
				INNER JOIN dbo.vw_AppUser_AppUserContexts AP WITH (NOLOCK) ON ZAR.IdAccountGroup = AP.IdAccountGroup
					AND ZAR.IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](AP.IdAccountGroup, AP.IdAccount)
					AND ZAR.IdAgent = AP.IdAgent
				WHERE Zipcode = @Zipcode
					AND ZAR.IdAccount = 586
					AND ZAR.IdAccountGroup = 584
					AND AP.Active = 'Y'
					AND AP.LeadRoutingEnabled = 'Y'
					AND ZAR.IdAgent = a.Value
				)
		ORDER BY a.Id

		SET @IdAgentTeamList = STUFF((
					SELECT ',' + IdAgentRouting
					FROM #TeamAgentsRoutingEntities3
					FOR XML PATH('')
					), 1, 1, '')
		----To deactivate routing if there are no agent match                                                                                     
		SET @RoutingActive = CASE 
				WHEN ISNULL(@IdAgentTeamList, '') = ''
					THEN 'N'
				ELSE 'Y'
				END
	END

	IF @IdAccountGroup = 10
		AND @PrimaryAccount = 749
	BEGIN
		CREATE TABLE #Zipcode_Kurfiss_Routing (
			IdNo INT IDENTITY(1, 1)
			,Zipcode VARCHAR(50)
			)

		INSERT INTO #Zipcode_Kurfiss_Routing
		SELECT DISTINCT Zipcode
		FROM dbo.Configuration_LeadRouting_Zipcode a WITH (NOLOCK)
		INNER JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAgent = b.IdAgent
		WHERE b.IdaccountGroup = 10
			AND [dbo].[udf_CRM_GetPrimaryAccount](b.IdAccountGroup, b.IdAccount) = 749
			AND b.Active = 'Y'
			AND b.LeadRoutingEnabled = 'Y'
			AND a.IdAgent <> ISNULL(@IdAgentOld, '')

		----Identifying the lead zipcode                                                                                                
		SELECT @MinId = MIN(Idno)
			,@MaxId = MAX(Idno)
		FROM #Zipcode_Kurfiss_Routing

		WHILE @Zipcode IS NULL
			AND @MinId <= @MaxId
		BEGIN
			SELECT @Zipcode = Zipcode
			FROM #Zipcode_Kurfiss_Routing
			WHERE IdNo = @MinId
				AND @Title LIKE '%' + zipcode + '%' -----Will get the matching Zipcode here

			SET @MinId = @MinId + 1
		END

		CREATE TABLE #KurfissAgentsRoutingEntities (
			OrderNo INT Identity(1, 1)
			,IdAgentRouting VARCHAR(50)
			)

		IF ISNULL(@IdAgentOld, '') <> ''
		BEGIN
			INSERT INTO #KurfissAgentsRoutingEntities
			SELECT @IdAgentOld
			
			UNION
			
			SELECT a.IdAgent
			FROM Configuration_LeadRouting_Zipcode a WITH (NOLOCK)
			INNER JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAgent = b.IdAgent
			WHERE b.IdaccountGroup = 10
				AND [dbo].[udf_CRM_GetPrimaryAccount](b.IdAccountGroup, b.IdAccount) = 749
				AND b.Active = 'Y'
				AND b.LeadRoutingEnabled = 'Y'
				AND Zipcode = @Zipcode

			SET @IdAgentTeamList = STUFF((
						SELECT ',' + IdAgentRouting
						FROM #KurfissAgentsRoutingEntities
						ORDER BY OrderNo
						FOR XML PATH('')
						), 1, 1, '')
			----To deactivate routing if there are no agent match                                                                                     
			SET @RoutingActive = CASE 
					WHEN ISNULL(@IdAgentTeamList, '') = ''
						THEN 'N'
					ELSE 'Y'
					END
			SET @RoutingActive = 'N'
			SET @Interval = 60
		END
		ELSE
		BEGIN
			IF @ListingPrice >= 1000000
				SET @RoutingActive = 'N'
			ELSE
			BEGIN
				INSERT INTO #KurfissAgentsRoutingEntities
				SELECT b.IdAgent
				FROM Configuration_LeadRouting_Zipcode a WITH (NOLOCK)
				INNER JOIN Configuration_LeadRouting_FloorDuty_Kufiss b WITH (NOLOCK) ON a.Location = b.Location
				INNER JOIN dbo.vw_AppUser_AppUserContexts c WITH (NOLOCK) ON b.IdAgent = c.IdAgent
				WHERE c.IdaccountGroup = 10
					AND [dbo].[udf_CRM_GetPrimaryAccount](c.IdAccountGroup, c.IdAccount) = 749
					AND c.Active = 'Y'
					AND c.LeadRoutingEnabled = 'Y'
					AND a.Zipcode = @Zipcode
					AND GetDate() BETWEEN b.StartDate
						AND b.EndDate
				
				UNION
				
				SELECT a.IdAgent
				FROM Configuration_LeadRouting_Zipcode a WITH (NOLOCK)
				INNER JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAgent = b.IdAgent
				WHERE b.IdaccountGroup = 10
					AND [dbo].[udf_CRM_GetPrimaryAccount](b.IdAccountGroup, b.IdAccount) = 749
					AND b.Active = 'Y'
					AND b.LeadRoutingEnabled = 'Y'
					AND Zipcode = @Zipcode

				SET @IdAgentTeamList = STUFF((
							SELECT ',' + IdAgentRouting
							FROM #KurfissAgentsRoutingEntities
							ORDER BY OrderNo
							FOR XML PATH('')
							), 1, 1, '')
				----To deactivate routing if there are no agent match                                                                                     
				SET @RoutingActive = CASE 
						WHEN ISNULL(@IdAgentTeamList, '') = ''
							THEN 'N'
						ELSE 'Y'
						END
				SET @RoutingActive = 'N'
				SET @Interval = 15
			END
		END
	END

	IF @IdAccountGroup = 526
	BEGIN
		SET @RoutingActive = 'Y'

		SELECT TOP 1 @RoutingType = RoutingType
		FROM Log_LeadRoutingLeads
		WHERE IdLead = @IdLead
		ORDER BY IdLog DESC

		IF @RoutingType = 'Manager'
		BEGIN
			SET @Interval = 15

			SELECT @IdAgentTeamList = STUFF((
						SELECT ',' + Convert(VARCHAR, a.IdAppUser)
						FROM AppUser a
						INNER JOIN AppUser_Contexts b ON a.IdAppUser = b.IdAppUser
						INNER JOIN AppUser_Context_Roles c ON b.IdAppUserContext = c.IdAppUserContext
						INNER JOIN Roles d ON c.IdRole = d.IdRole
						WHERE d.RoleName = 'Clearing Center Manager'
							AND a.Active = 'Y'
						FOR XML PATH('')
						), 1, 1, '')
		END

		IF @RoutingType NOT IN (
				'Manager'
				,'Rental'
				)
		BEGIN
			SET @Interval = 120

			IF @RoutingType IN (
					'city-realty'
					,'clearing-center'
					)
				SET @Interval = 1440
			SET @IdAgentTeamList = @Title
		END

		IF @RoutingType = 'Rental'
		BEGIN
			SET @Interval = 15

			SELECT @IdAgentTeamList = STUFF((
						SELECT ',' + Convert(VARCHAR, a.IdAppUser)
						FROM AppUser a
						INNER JOIN AppUser_Contexts b ON a.IdAppUser = b.IdAppUser
						INNER JOIN AppUser_Context_Roles c ON b.IdAppUserContext = c.IdAppUserContext
						INNER JOIN Roles d ON c.IdRole = d.IdRole
						WHERE d.RoleName = 'Clearing Center Manager'
							AND a.Active = 'Y'
						FOR XML PATH('')
						), 1, 1, '')
		END
	END

	-------------------------------------------------------------------------------------------------------------------------
	-- Lead Routing
	-------------------------------------------------------------------------------------------------------------------------
	--Conditions: 1) Lead routing enabled, and 2) Lead isn't already routing
	IF @RoutingActive = 'Y'
		AND NOT EXISTS (
			SELECT *
			FROM Process_LeadRouting
			WHERE IdLead = @IdLead
			)
	BEGIN
		-----------------------------------------
		-- Unassign Lead
		-----------------------------------------
		--IF ISNULL(@IdAgentOld, '') <> '' AND ISNULL(@RoutingType,'Agent')='Agent'
		--BEGIN
		--	SET @ReassignComments = 'Unassigned current agent and moved Lead into routing queue'
		--	EXEC usp_CRM_ReassignLead @IdLead = @IdLead
		--		,@IdAgent = ''
		--		,@Comments = @ReassignComments
		--END
		-----------------------------------------
		-- Start Lead Routing
		-----------------------------------------
		INSERT INTO dbo.Process_LeadRouting (
			IdLead
			,Interval
			,LastActivated
			,VerificationCode
			,IdAgentTeamList
			,RoutingType
			)
		VALUES (
			@IdLead
			,@Interval
			,'1/1/1900'
			,NEWID()
			,ISNULL(@IdAgentTeamList, '')
			,@RoutingType
			)

		EXEC usp_CRM_AppendLeadActivity @IdLead = @IdLead
			,@IdLeadContact = @IdContact
			,@ActivityType = 1100
			,@IdAgent = ''
			,@IdRecord = ''
			,@Comments = 'Automated Lead Routing Started.'
			,@IdContact = @IdContact
			--EXEC usp_Utility_ProcessLeadRouting @IdLead
	END

	IF @RoutingActive = 'N'
		AND NOT EXISTS (
			SELECT *
			FROM Process_LeadRouting
			WHERE IdLead = @IdLead
			)
	BEGIN
		SET @ReassignComments = 'Assigned to Admin since no routing found.'

		EXEC usp_CRM_ReassignLead @IdLead = @IdLead
			,@IdAgent = ''
			,@Comments = @ReassignComments
			,@ShouldNotifyAgentByEmail = 'Y'
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_StartLeadRouting
	TO [crm]