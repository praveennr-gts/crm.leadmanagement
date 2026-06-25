SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_SaveLead] @IdWebsite INT
	,@IdAccount INT
	,@Name NVARCHAR(100)
	,@Email NVARCHAR(150)
	,@Phone NVARCHAR(100) = NULL
	,@Message NVARCHAR(MAX) = NULL
	,@IdRecord NVARCHAR(50)
	,@ContactIdAgent NVARCHAR(50)
	,@Title VARCHAR(4000)
	,@PropertyThumbnail VARCHAR(4000) = ''
	,@Channel VARCHAR(50) = ''
	,@PropertyLink VARCHAR(4000) = ''
	,@ListingPrice MONEY = NULL
	,@SEOUrl NVARCHAR(MAX) = NULL
	,@RecordType INT
	,@RequestDateTime NVARCHAR(50) = NULL
	,@IdUser INT = 0
	,@IdLeadType INT = 10
	,@ExtraInfo VARCHAR(MAX) = '[]'
	,@LeadFlag VARCHAR(MAX) = NULL
	,--For this SP, we can assume that front end code is already doing authentication    
	@DateCreated DATETIME = NULL
	,@Tag VARCHAR(MAX) = NULL
	,--Added for MPS logic    
	@IdLogMPSEmail INT = NULL
	,@Address VARCHAR(4000) = NULL
	,@BedRooms INT = NULL
	,@BathRooms INT = NULL
	,@SqFeetInterior INT = NULL
	,@AppointmentType NVARCHAR(64) = NULL
	,@IsFromMobileApp BIT = 0
	,@IdMLS NVARCHAR(100) = NULL
	,@Notes NVARCHAR(MAX) = NULL
	,@ContactTypeName VARCHAR(300) = NULL
	,@PropertyType VARCHAR(50) = NULL
	,@Bathroom VARCHAR(50) = NULL
	,@Bedroom VARCHAR(50) = NULL
	,@UserIpAddress NVARCHAR(100) = NULL
	,@RatetheSite NVARCHAR(500) = NULL
	,@VisitorType NVARCHAR(500) = NULL
AS
BEGIN
	-------------------------------------------------------------------------------------------------------------------------    
	-- Temp Variables    
	-------------------------------------------------------------------------------------------------------------------------    
	DECLARE @IdLead INT
		,@IdAccountGroup INT
		,@IdContact INT
		,@IdAccountGroupList VARCHAR(MAX)
		,@IdAccountList VARCHAR(MAX)
		,@IdAgentList VARCHAR(MAX)
		,@IdCacheTypeList VARCHAR(MAX)
		,@SignatureList VARCHAR(MAX)
		,@PrimaryAccount INT
		,@FlagNameCheck INT
		,@FlagAgentCheck INT
		,@RoutingActive CHAR(1)
		,@Interval INT
		,@IdEmailTemplate INT
		,@EventName VARCHAR(200)
		,@Subject VARCHAR(200)
		,@Body VARCHAR(MAX)
		,@DefaultCC VARCHAR(1000)
		,@DefaultBCC VARCHAR(1000)
		,@ActivityComments VARCHAR(200)
		,@IdCampaign INT
		,@AuthenticationToken VARCHAR(200)
		,@IdAgent VARCHAR(50)
		,@IdNotificationPreference INT
		,@IsSpam BIT = 0
		,@ParamString NVARCHAR(MAX)
		,@IdAdminUser VARCHAR(50)
		,@EnableRouting CHAR(1) = 'N'
		,@IdContactStatus INT = 10
		,@IdContactGroup INT = 0
		,@IdAgentTeam VARCHAR(100) = NULL
		,-----Holds the matching team    
		@IdAgentTeamList VARCHAR(4000) = NULL
		,----Holds the IdAgent list of the matching team    
		@ProcessingAgentList VARCHAR(4000) = NULL
		,----Holds the ProcessingAgentList from Configuration_LeadRouting table    
		@ProcessingTitle VARCHAR(4000)
		,@AgentWebsiteInquiry CHAR(1) = 'N'
		,@QueueNotification INT = 1
		,@IdContactType INT
		,@PrimaryAccountSetup CHAR(1) = 'Y'
		,@SaveLeadIdLog INT
		,@SQL NVARCHAR(MAX)
		,@PARAMDEFINITION NVARCHAR(MAX)
		,@Id INT
		,@SQL_Assign NVARCHAR(MAX)
		,@PARAMDEFINITION_Assign NVARCHAR(MAX)
		,@IdTag INT
		,@IdChannel INT
		,@FirstName VARCHAR(200)
		,@LastName VARCHAR(200)
		,@AccountHierarchy VARCHAR(200)
		,@EnableLeadNotification BIT
		,@RoutingType VARCHAR(100)
		,@LeadRecordAssociation BIT = 0
		,@EnableNewLeadContacttype BIT = 0
		,@ClientIdWebsite INT
		,@BrokerEmail NVARCHAR(100)
		,@IdListing_ThirdParty NVARCHAR(50)
		,@IdAppuser INT
		,@IdAppuserContext INT
		,@RestrictDupLeadsBySeconds INT
		,@CountOfLeadInquiry INT
		,@DurationOfIpCountByMin INT
		,@LimitLeadsCount INT
		,@CorpIdWebsite INT
		,@SqFootAvgCost MONEY
		,@NewSqFeetInterior INT
		,@FeedbackInquiries INT = 0
		,@NoCompanyLeadFlag BIT = 0
		,@IdWebsiteForWebsiteLead INT

	SET @DateCreated = ISNULL(@DateCreated, GETDATE())
	SET @ProcessingTitle = @Title
	SET @Email = REPLACE(@Email, '*', '')

	IF @IsFromMobileApp = 1
		SET @IdLeadType = (
				SELECT IdLeadType
				FROM Configuration_LeadTypes
				WHERE [Key] = 'affinity-mobile-app'
				)

	SET @IdWebsiteForWebsiteLead = (
			SELECT TOP 1 Idwebsite
			FROM Cache_ParentAccounts
			WHERE ClientIdWebsite = @IdWebsite
			)

	INSERT INTO [SaveLead_Log] (
		[IdWebsite]
		,[IdAccount]
		,[Name]
		,[Email]
		,[Phone]
		,[Message]
		,[IdRecord]
		,[ContactIdAgent]
		,[Title]
		,[PropertyThumbnail]
		,[Channel]
		,[PropertyLink]
		,[ListingPrice]
		,[SEOUrl]
		,[RecordType]
		,[RequestDateTime]
		,[IdUser]
		,[IdLeadType]
		,[ExtraInfo]
		,[LeadFlag]
		,[DateCreated]
		,[Tag]
		,[IdLogMPSEmail]
		,[Address]
		,[LeadCreateddate]
		,[BedRooms]
		,[BathRooms]
		,[SqFeetInterior]
		,[AppointmentType]
		,[IsFromMobileApp]
		,[IdMLS]
		,[UserIpAddress]
		)
	SELECT @IdWebsite
		,@IdAccount
		,@Name
		,@Email
		,@Phone
		,@Message
		,@IdRecord
		,@ContactIdAgent
		,@Title
		,@PropertyThumbnail
		,@Channel
		,@PropertyLink
		,@ListingPrice
		,@SEOUrl
		,@RecordType
		,@RequestDateTime
		,@IdUser
		,@IdLeadType
		,@ExtraInfo
		,@LeadFlag
		,@DateCreated
		,@Tag
		,@IdLogMPSEmail
		,@Address
		,GETDATE()
		,@BedRooms
		,@BathRooms
		,@SqFeetInterior
		,@AppointmentType
		,@IsFromMobileApp
		,@IdMLS
		,@UserIpAddress

	SET @SaveLeadIdLog = SCOPE_IDENTITY()

	IF @IdLeadType = 10
	BEGIN

	INSERT INTO BrokerWebsite_WebsiteLeads (
		[IdWebsite]
		,[ClientIdWebsite]
		,[IdAccount]
		,[Name]
		,[Email]
		,[Phone]
		,[Message]
		,[IdRecord]
		,[ContactIdAgent]
		,[Title]
		,[PropertyThumbnail]
		,[Channel]
		,[SEOUrl]
		,[RecordType]
		,[IdLeadType]
		,[DateCreated]
		,[Address]
		)
	SELECT @IdWebsiteForWebsiteLead
		,@IdWebsite
		,@IdAccount
		,@Name
		,@Email
		,@Phone
		,@Message
		,@IdRecord
		,@ContactIdAgent
		,@Title
		,@PropertyThumbnail
		,@Channel
		,@PropertyLink
		,@RecordType
		,@IdLeadType
		,@DateCreated
		,@Address
	END

	BEGIN TRY
		INSERT INTO LeadInquiries (
			Email
			,Comments
			,DateAdded
			,Title
			)
		SELECT @Email
			,LEFT(@Message, 499)
			,DATEADD(minute, DATEDIFF(minute, 0, GetDate()), 0)
			,LEFT(@Title, 140)
		
		UNION
		
		SELECT @Email
			,LEFT(@Message, 499)
			,DATEADD(minute, DATEDIFF(minute, 0, GetDate()) + 1, 0)
			,LEFT(@Title, 140)
		
		UNION
		
		SELECT @Email
			,LEFT(@Message, 499)
			,DATEADD(minute, DATEDIFF(minute, 0, GetDate()) + 2, 0)
			,LEFT(@Title, 140)
		WHERE @IdLeadType IN (
				SELECT a.IdleadType
				FROM Configuration_LeadTypes a
				INNER JOIN Configuration_Website_LeadTypes b ON a.IdLeadType = b.IdLeadType
				WHERE b.Name = 'StreetEasy'
					AND b.IdWebsite = 0
				)
	END TRY

	BEGIN CATCH
		SELECT 0 AS IdLead;

		UPDATE SaveLead_Log
		SET IsDuplicate = 1
		WHERE Id = @SaveLeadIdLog

		RETURN
	END CATCH

	IF @IdLeadType = 10
		AND @PropertyLink LIKE 'https://%.elliman.com/%'
		AND @PropertyLink NOT LIKE 'https://www.elliman.com%'
		AND @IdRecord LIKE '%-l-%'
	BEGIN
		CREATE TABLE #Agents_DE (
			IdNo INT Identity(1, 1)
			,IdAgent VARCHAR(MAX)
			)

		DECLARE @Agents_de VARCHAR(200)

		SELECT @Agents_de = value
		FROM [ext].[vw_DE_Endeca_ListingsAgents] WITH (NOLOCK)
		WHERE IdListing_Web = @IdRecord
			AND fieldname = 'idagents'

		INSERT INTO #Agents_DE (IdAgent)
		SELECT a.Value
		FROM dbo.Split(@Agents_de, '^') a

		UPDATE #Agents_DE
		SET IdAgent = replace(IdAgent, '-a-', '#')

		UPDATE #Agents_DE
		SET IdAgent = RIGHT(IdAgent, CHARINDEX('#', REVERSE(IdAgent)) - 1)

		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM #Agents_DE
				WHERE IdAgent = @ContactIdAgent
				)
		BEGIN
			DECLARE @NewIdAgent VARCHAR(200) = NULL

			SELECT @NewIdAgent = IdAgent
			FROM #Agents_DE
			WHERE IdNo = 1

			IF ISNULL(@NewIdAgent, '') <> ''
			BEGIN
				SELECT @IdAccount = IdAccount
				FROM Cache_Agent
				WHERE IdAccountGroup = 526
					AND IdAgent = @NewIdAgent

				SET @ContactIdAgent = @NewIdAgent
			END
			ELSE
			BEGIN
				SET @ContactIdAgent = ''
			END
		END
	END

	--CLM-13223 - Inquiries made on office/broker pages -> Lookup user/agent record by broker email    
	IF CHARINDEX('-b-', @IdRecord) > 0
		AND ISNULL(@ContactIdAgent, '') = ''
	BEGIN
		SELECT @BrokerEmail = b.BrokerEmail
			,@IdAccountGroup = b.IdAccountGroup
		FROM ext.vw_Admin_Internal_AccountWebsiteLink a
		INNER JOIN Brokers_ManuallyEntered b ON a.IdAccountGroup = b.IdAccountGroup
			AND a.IdAccount = b.IdAccount
		WHERE a.IdWebSite = @IdWebsite
			AND a.IdAccount = @IdAccount
			AND b.IdBroker = SUBSTRING(@IdRecord, CHARINDEX('-b-', @IdRecord) + 3, LEN(@IdRecord))

		IF @IdAccountGroup = 10
		BEGIN
			SELECT @ContactIdAgent = IdAgent
			FROM ext.vw_SIRAffG1_Agents
			WHERE AgentEmail1 = @BrokerEmail
				AND IdAccountGroup = @IdAccountGroup
		END
		ELSE IF @IdAccountGroup = 170
		BEGIN
			SELECT @ContactIdAgent = IdAgent
			FROM ext.vw_CIRE_Agents
			WHERE AgentEmail1 = @BrokerEmail
				AND IdAccountGroup = @IdAccountGroup
		END
		ELSE IF @IdAccountGroup = 526
		BEGIN
			SELECT @ContactIdAgent = IdAgent
			FROM ext.vw_IndBrokersG2_Agents
			WHERE AgentEmail1 = @BrokerEmail
				AND IdAccountGroup = @IdAccountGroup
		END
		ELSE IF @IdAccountGroup = 680
		BEGIN
			SELECT @ContactIdAgent = IdAgent
			FROM ext.vw_CityHomes_Agents
			WHERE AgentEmail1 = @BrokerEmail
				AND IdAccountGroup = @IdAccountGroup
		END
		ELSE IF @IdAccountGroup IN (
				524
				,584
				,605
				,536
				)
		BEGIN
			SELECT @ContactIdAgent = IdAgent
			FROM ext.vw_IndBrokersG3_Agents
			WHERE AgentEmail1 = @BrokerEmail
				AND IdAccountGroup = @IdAccountGroup
		END
		ELSE
		BEGIN
			SELECT @ContactIdAgent = IdAgent
			FROM ext.vw_IndBrokers_Agents
			WHERE AgentEmail1 = @BrokerEmail
				AND IdAccountGroup = @IdAccountGroup
		END
	END

	IF @IdLeadType = 3130
		SET @Channel = 'Rentals'

	IF @IdWebsite IN (
			288
			,395
			,398
			)
		SET @IdWebsite = 561

	IF NOT EXISTS (
			SELECT 1
			FROM Configuration_WebsitePrimaryAccount
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SET @PrimaryAccountSetup = 'N'
	END

	IF (
			(
				@IdAccount = 0
				OR @PrimaryAccountSetup = 'N'
				)
			AND ISNULL(@ContactIdAgent, '') <> ''
			)
	BEGIN
		DECLARE @WebsiteMatch AS TABLE (IdWebsite INT)

		INSERT INTO @WebsiteMatch (IdWebsite)
		SELECT @IdWebsite
		
		UNION
		
		SELECT RegionIdWebsite
		FROM Regions
		WHERE Idwebsite = @IdWebsite
			AND RegionIdWebsite IS NOT NULL

		SELECT @IdAccount = IdAccount
		FROM Cache_Agent a WITH (NOLOCK)
		WHERE a.IdAgent = @ContactIdAgent
			AND a.IdWebsite IN (
				SELECT @IdWebsite
				FROM @WebsiteMatch
				)
	END

	-------------------------------------------------------------------------------------------------------------------------    
	-- Get IdAccountGroup    
	-------------------------------------------------------------------------------------------------------------------------    
	IF @IdWebsite = 180 -- Special Rule for SIR Corp -- Added on 8/5/2015    
	BEGIN
		SELECT TOP 1 @IdAccountGroup = IdAccountGroup
			,@PrimaryAccount = IdAccountPrimary
		FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
		WHERE IdAccountGroup = 10
			AND IdAccount = @IdAccount
	END
	ELSE
	BEGIN
		SELECT TOP 1 @IdAccountGroup = IdAccountGroup
			,@PrimaryAccount = IdAccountPrimary
		FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
		WHERE (
				(
					ClientIdWebSite = @IdWebsite
					OR IdWebsite = @IdWebsite
					)
				OR (
					@IdWebsite = 10
					AND IdAccountGroup = 10
					)
				)
			AND IdAccount = @IdAccount

		IF ISNULL(@IdAccountGroup, '') = ''
		BEGIN
			SELECT TOP 1 @IdAccountGroup = CP.IdAccountGroup
				,@PrimaryAccount = CP.IdAccountPrimary
			FROM dbo.Cache_ParentAccounts CP WITH (NOLOCK)
			LEFT JOIN Configuration_CorpRegionWebsiteMapping CR WITH (NOLOCK) ON CR.RegionIdWebsite = @IdWebsite
			WHERE CP.IdWebSite = CR.CorpIdWebsite
				AND IdAccount = @IdAccount
		END
	END

	SELECT @AccountHierarchy = AccountHierarchy
		,@ClientIdWebsite = ClientIdWebSite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @PrimaryAccount

	IF ISNULL(@ContactIdAgent, '') <> ''
		SELECT @IdAppuserContext = IdAppuserContext
		FROM AppUser_Contexts
		WHERE IdAgent = @ContactIdAgent
			AND IdAccountGroup = @IdAccountGroup
			AND RecordType = 2

	SET @CorpIdWebsite = (
			SELECT TOP 1 IdWebsite
			FROM Cache_ParentAccounts WITH (NOLOCK)
			WHERE ClientIdWebsite = @IdWebsite
			)

	------Throttling process  
	IF (
			(
				@IdRecord LIKE '%FormSubmission-l-%'
				OR @IdRecord LIKE '%PropertySubmission-l-%'
				)
			AND ISNULL(@UserIpAddress, '') <> ''
			)
	BEGIN
		IF EXISTS (
				SELECT 1
				FROM Configuration_ThrottlingLeadInquiry WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
				)
		BEGIN
			SET @RestrictDupLeadsBySeconds = (
					SELECT RestrictDupLeadsBySeconds
					FROM Configuration_ThrottlingLeadInquiry
					WHERE IdWebsite = @IdWebsite
					)
			SET @DurationOfIpCountByMin = (
					SELECT DurationOfIpCountByMin
					FROM Configuration_ThrottlingLeadInquiry WITH (NOLOCK)
					WHERE IdWebsite = @IdWebsite
					)
			SET @LimitLeadsCount = (
					SELECT LimitLeadsCount
					FROM Configuration_ThrottlingLeadInquiry WITH (NOLOCK)
					WHERE IdWebsite = @IdWebsite
					)
			SET @CountOfLeadInquiry = (
					SELECT COUNT(*)
					FROM SaveLead_Log WITH (NOLOCK)
					WHERE UserIpAddress = @UserIpAddress
						AND LeadCreateddate BETWEEN DATEAdd(MINUTE, - @DurationOfIpCountByMin, @DateCreated)
							AND GETDATE()
						AND Id <> @SaveLeadIdLog
					)

			IF (@CountOfLeadInquiry > @LimitLeadsCount)
			BEGIN
				INSERT INTO Configuration_SpamLeadInquiryIpAddress (
					IdAccountGroup
					,IdAccount
					,RegionIdWebsite
					,IdWebsite
					,BlockIpAddress
					,Comments
					)
				SELECT @IdAccountGroup
					,@PrimaryAccount
					,''
					,@CorpIdWebsite
					,@UserIpAddress
					,'SaveLead'
			END

			IF EXISTS (
					SELECT 1
					FROM SaveLead_Log WITH (NOLOCK)
					WHERE UserIpAddress = @UserIpAddress
						AND LeadCreateddate BETWEEN DATEADD(second, - @RestrictDupLeadsBySeconds, @DateCreated)
							AND GETDATE()
						AND Id <> @SaveLeadIdLog
					)
			BEGIN
				SELECT 0 AS IdLead;

				UPDATE SaveLead_Log
				SET ISSPAM = 1
				WHERE Id = @SaveLeadIdLog

				RETURN
			END
		END
	END

	-------------------------------------------------------------------------------------------------------------------------    
	-- Block Spammers    
	-------------------------------------------------------------------------------------------------------------------------    
	--Check against spam rules    
	EXEC @IsSpam = usp_CRM_CheckSpamRules @IdAccountGroup = @IdAccountGroup
		,@IdAccount = @PrimaryAccount
		,@Email = @Email
		,@IdAppuserContext = @IdAppuserContext

	-----Decker Bullock Email Domains Block    
	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_SpamLeadInquiryEmailDomain
			WHERE IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @PrimaryAccount
					OR IdAccount = 0
					)
				AND @Email LIKE '%' + BlockEmailDomain + '%'
			)
		SET @IsSpam = 1

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_SpamLeadInquiryMessages
			WHERE IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @PrimaryAccount
					OR IdAccount = 0
					)
				AND @Message LIKE '%' + BlockMessageContent + '%'
			)
		SET @IsSpam = 1

	---Block IpAddress As SPAM  
	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_SpamLeadInquiryIpAddress
			WHERE (
					(
						IdAccountGroup = @IdAccountGroup
						AND (
							IdAccount = @PrimaryAccount
							OR IdAccount = 0
							)
						AND BlockIpAddress = @UserIpAddress
						)
					OR (
						@PrimaryAccountSetup = 'N'
						AND IdAccountGroup = @IdAccountGroup
						AND (
							RegionIdWebsite = @IdWebsite
							OR IdWebsite = @IdWebsite
							)
						AND BlockIpAddress = @UserIpAddress
						)
					)
			)
		SET @IsSpam = 1

	IF @IdRecord LIKE 'PropertySubmission-l%'
		AND (
			@Message LIKE '%http://%'
			OR @Message LIKE '%https://%'
			)
		SET @IsSpam = 1

	IF [dbo].[udf_CRM_CheckValidMessage](@message) = 0
		SET @IsSpam = 1

	--Spam detected!!    
	IF @IsSpam = 1
	BEGIN
		--Generate a string of the list of SP parameters    
		SET @ParamString = '@IdWebsite = ' + ISNULL(CONVERT(VARCHAR(50), @IdWebsite), 'NULL') + ', ' + '@IdAccount = ' + ISNULL(CONVERT(VARCHAR(50), @IdAccount), 'NULL') + ', ' + '@Name = ' + ISNULL('''' + @Name + '''', 'NULL') + ', ' + '@Email = ' + ISNULL('''' + @Email + '''', 'NULL') + ', ' + '@Phone = ' + ISNULL('''' + @Phone + '''', 'NULL') + ', ' + '@Message = ' + ISNULL('''' + @Message + '''', 'NULL') + ', ' + '@IdRecord = ' + ISNULL('''' + @IdRecord + '''', 'NULL') + ', ' + '@ContactIdAgent = ' + ISNULL('''' + @ContactIdAgent + '''', 'NULL') + ', ' + '@Title = ' + ISNULL('''' + @Title + '''', 'NULL') + ', ' + '@PropertyThumbnail = ' + ISNULL('''' + @PropertyThumbnail + '''', 'NULL') + ', ' + '@Channel = ' + ISNULL('''' + @Channel + '''', 'NULL') + ', ' + '@PropertyLink = ' + ISNULL('''' + @PropertyLink + '''', 'NULL') + ', ' + '@ListingPrice = ' + ISNULL(CONVERT(VARCHAR(50), @ListingPrice), 'NULL') + ', ' + '@SEOUrl = ' + ISNULL('''' + @SEOUrl + '''', 'NULL') + ', ' + '@RecordType = ' + ISNULL(CONVERT(VARCHAR(50), @RecordType), 'NULL') + ', ' + '@RequestDateTime = ' + ISNULL('''' + @RequestDateTime + '''', 'NULL') + ', ' + '@IdUser = ' + 
			ISNULL(CONVERT(VARCHAR(50), @IdUser), 'NULL') + ', ' + '@IdLeadType = ' + ISNULL(CONVERT(VARCHAR(50), @IdLeadType), 'NULL') + ', ' + '@ExtraInfo = ' + ISNULL('''' + @ExtraInfo + '''', 'NULL') + ', ' + '@LeadFlag = ' + ISNULL('''' + @LeadFlag + '''', 'NULL') + ', ' + '@DateCreated = ''' + ISNULL(CONVERT(VARCHAR(50), @DateCreated), 'NULL') + ''''

		--Log the spam request    
		INSERT INTO Log_SpamRequest (
			LogDateTime
			,IdWebsite
			,Email
			,SPName
			,SPParameters
			)
		SELECT LogDateTime = GETDATE()
			,IdWebsite = @IdWebsite
			,Email = @Email
			,SPName = OBJECT_NAME(@@PROCID)
			,SPParameters = @ParamString

		--No lead created or updated    
		SELECT - 1 AS Result

		UPDATE SaveLead_Log
		SET IsSpam = 1
		WHERE Id = @SaveLeadIdLog

		--Stop all remaining processes in the tracks    
		RETURN
	END

	BEGIN TRY
		-------------------------------------------------------------------------------------------------------------------------    
		-- Commence If IdAccountGroup Exists    
		-------------------------------------------------------------------------------------------------------------------------    
		IF @IdAccountGroup IS NOT NULL
			AND @PrimaryAccount IS NOT NULL
			AND ISNULL(@IsSpam, 0) <> 1
		BEGIN
			BEGIN TRANSACTION

			--------------------------------------------    
			-- Correct @ContactIdAgent    
			--------------------------------------------    
			-- Added - https://workflow.gabriels.net/browse/CLM-976    
			IF @ContactIdAgent = '-1'
			BEGIN
				SET @ContactIdAgent = ''
			END

			IF EXISTS (
					SELECT TOP 1 1
					FROM Configuration_StopLeadIncoming WITH (NOLOCK)
					WHERE (
							(
								IdAccountGroup = @IdAccountgroup
								AND IdAccount = @PrimaryAccount
								)
							OR IdWebsite = @IdWebsite
							)
						AND (
							FromIdWebsite = @Idwebsite
							OR AllLeads = 1
							OR IdLeadType = @IdLeadType
							)
					)
			BEGIN
				UPDATE SaveLead_Log
				SET IsInValid = 1
				WHERE Id = @SaveLeadIdLog

				COMMIT TRANSACTION

				RETURN
			END

			-- https://workflow.gabriels.net/browse/CLM-1775    
			IF @Channel = 'Rentals'
				AND @PrimaryAccount = 2777
				AND @IdAccountGroup = 10
				-- Only allow rental leads for the following towns    
				-- Westborough, Northborough, Southborough, Shrewsbury, Grafton, Hopkinton    
				IF NOT (
						@Title LIKE '%Westborough%'
						OR @Title LIKE '%Northborough%'
						OR @Title LIKE '%Southborough%'
						OR @Title LIKE '%Shrewsbury%'
						OR @Title LIKE '%Grafton%'
						OR @Title LIKE '%Hopkinton%'
						)
				BEGIN
					UPDATE SaveLead_Log
					SET IsInValid = 1
					WHERE Id = @SaveLeadIdLog

					COMMIT TRANSACTION

					RETURN
				END

			--------------------------------------------    
			-- DISABLE FOR SOLEIL, Excluding Anthony Marotta    
			--------------------------------------------    
			IF @PrimaryAccount = 82809
				AND @IdAccountGroup = 10
			BEGIN
				UPDATE SaveLead_Log
				SET IsInValid = 1
				WHERE Id = @SaveLeadIdLog

				COMMIT TRANSACTION

				RETURN
			END

			--------------------------------------------    
			-- DISABLE FOR TodaY SIR    
			--------------------------------------------    
			IF @PrimaryAccount = 887
				AND @IdAccountGroup = 10
			BEGIN
				UPDATE SaveLead_Log
				SET IsInValid = 1
				WHERE Id = @SaveLeadIdLog

				COMMIT TRANSACTION

				RETURN
			END

			SELECT @IdChannel = IdChannel
			FROM Configuration_Channel
			WHERE [Name] = @Channel
				OR [Name] = 'All'
			ORDER BY IdChannel DESC


			IF @IdWebsite = 756 AND @IdRecord NOT LIKE '%-l-%'
			SET @IdChannel = 3

			SELECT @ContactIdAgent = ISNULL(ProcessingIdAgent, @ContactIdAgent)
				,@PrimaryAccount = ISNULL(IdAccountPrimary, @PrimaryAccount)
				,@LeadFlag = ISNULL(LeadFlag, @LeadFlag)
			FROM Configuration_LeadConversion
			WHERE IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @PrimaryAccount
					OR IdAccount IS NULL
					)
				AND (
					IdLeadType = @IdLeadType
					OR IdLeadType IS NULL
					)
				AND (
					LeadIdAgent LIKE '%' + @ContactIdAgent + '%'
					OR LeadIdAgent IS NULL
					)
				AND (
					IdChannel = @IdChannel
					OR IdChannel IS NULL
					)
				AND [Location] IS NULL
				AND (
					Title = @Title
					OR Title IS NULL
					)

			------------------------------------------------------------    
			--Assigning Contact Group as Agent Private Group For GGSIR AND TTRSIR    
			------------------------------------------------------------    
			IF @Idaccountgroup = 10
				AND @PrimaryAccount = 696
				SELECT @IdTag = IdTag
				FROM Configuration_Tags
				WHERE IdAccountGroup = @Idaccountgroup
					AND IdAccount = @PrimaryAccount
					AND Name = 'Lead'
					AND IsCompany = 1
			ELSE
				SELECT @IdTag = IdTag
				FROM Configuration_Tags
				WHERE IdAccountGroup = @Idaccountgroup
					AND (
						IdAccount = @PrimaryAccount
						OR IdAccount IN (
							0
							,1
							,170
							)
						)
					AND Name = 'WebsiteInquiry'

			---Soleil Agent Website Inquiry Check    
			IF @IdAccountGroup = 10
				AND @PrimaryAccount = 724
			BEGIN
				DECLARE @ContactIdAgentCount INT = 0

				SELECT @ContactIdAgent = IdAgent
				FROM dbo.Cache_Agent WITH (NOLOCK)
				WHERE IdWebsite = 453
					AND @PropertyLink LIKE CASE 
						WHEN AgentUrl LIKE 'http://%'
							THEN '%' + AgentUrl + '%'
						ELSE '%http://' + AgentUrl + '.soleilsir.com%'
						END

				SET @ContactIdAgentCount = @@ROWCOUNT

				IF @ContactIdAgentCount > 0
					SET @AgentWebsiteInquiry = 'Y'
			END

			IF @IdAccountGroup = 10
				AND @PrimaryAccount = 749
				IF EXISTS (
						SELECT 1
						FROM dbo.Cache_Agent WITH (NOLOCK)
						WHERE IdWebsite = 616
							AND @PropertyLink LIKE CASE 
								WHEN AgentUrl LIKE 'https://%'
									THEN '%' + AgentUrl + '%'
								ELSE '%https://' + AgentUrl + '.kurfiss.com%'
								END
						)
					SET @AgentWebsiteInquiry = 'Y'

			--IF @IdAccountGroup = 585
			--BEGIN
			--	DECLARE @AddressState VARCHAR(20)

			--	SELECT @AddressState = AddrStateAbbr
			--	FROM [ext].[vw_IndBrokers_Endeca_ListingsByIdWebsite] A
			--	INNER JOIN [ext].[vw_IndBrokers_Endeca_Listings] B ON A.IdListing = B.IdListing
			--	WHERE a.idlisting = @IdRecord

			--	IF @AddressState = 'GB'
			--		SET @ContactIdAgent = 'ina-agent'
			--END

			--------------------------------------------    
			-- Check Lead Exists    
			--------------------------------------------    
			--Assume the lead should be combined on the account level.    
			--In another word, lead is uniquely identified on the account level, and only belongs to one agent per account    
			--Ticket MAURITIUS-17: Check Name + Email for Mauritius SIR, instead of just Email    
			--Ticket SIRUNLIMIT-211: Check Name + Email for Unlimited SIR, instead of just Email    
			--Ticket CLM-1361: Check Name + IdAgent for Decker Bullock SIR, instead of just Email    
			--Check Name + IdAgent for Warren Lewis SIR, instead of just Email -- Email Request on 9/19/2015 - Brian / Aroza    
			--List SIR Check IdAgent    
			IF ISNULL(@Email, '') <> ''
			BEGIN
				SET @FlagNameCheck = CASE 
						WHEN @IdAccountGroup = 10
							AND @PrimaryAccount IN (684)
							THEN 1
						ELSE 0
						END

				IF EXISTS (
						SELECT TOP 1 1
						FROM Configuration_LeadMapping
						WHERE Idwebsite = @IdWebsite
							AND AgentCheck = 1
						)
					OR @AgentWebsiteInquiry = 'Y'
					OR @RecordType = 2
					SET @FlagAgentCheck = 1

				SELECT @IdLead = IdLead
				FROM dbo.Lead a --WITH(NOLOCK)    
				INNER JOIN dbo.Contact ct --WITH(NOLOCK)    
					ON a.IdContact = ct.IdContact
				INNER JOIN dbo.Cache_ParentAccounts cp ON ct.IdAccountGroup = cp.IdAccountGroup
					AND ct.IdAccount = CP.IdAccount
				INNER JOIN ContactEmails cee ON ct.IdContact = cee.Idcontact
					AND cee.[Primary] = 1
					AND cee.Email = CAST(@Email AS VARCHAR(150))
				WHERE (
						ct.IdAccount = @PrimaryAccount
						OR @IdAccount = 0
						OR cp.ClientIdWebSite = @ClientIdWebsite
						) -- Add master login deduplication check    
					AND ct.IdAccountGroup = @IdAccountGroup
					AND ISNULL(ct.Firstname, '') + ' ' + ISNULL(ct.LastName, '') = ISNULL((
							CASE 
								WHEN @FlagNameCheck = 1
									THEN @Name
								ELSE ISNULL(ct.Firstname, '') + ' ' + ISNULL(ct.LastName, '')
								END
							), '')
					AND (
						(
							ISNULL(ct.IdAgent, '') = ISNULL((
									CASE 
										WHEN @FlagAgentCheck = 1
											THEN @ContactIdAgent
										ELSE ct.IdAgent
										END
									), '')
							)
						OR (
							ISNULL(ct.IdAgent, '') <> ''
							AND ISNULL(a.LeadFlag, '') = 'Company Lead'
							AND ISNULL(@ContactIdAgent, '') = ''
							)
						)
					AND ct.Active = 1
					AND (
						ct.IdContactStatus <> - 10
						OR ISNULL(ct.IdContactStatus, '') = ''
						)
				ORDER BY a.IdLead DESC
			END

			-----GGSIR Multiple Inquiry Check    
			IF ISNULL(@IdLead, '') <> ''
				AND (
					@PrimaryAccount IN (83246)
					OR @IdAccountGroup IN (526)
					)
			BEGIN
				IF EXISTS (
						SELECT 1
						FROM dbo.LeadRecordAssociation WITH (NOLOCK)
						WHERE IdLead = @IdLead
							AND IdRecord = @IdRecord
							AND RecordType = @RecordType
							AND [Message] = @Message
							AND ReferrerUrl = @PropertyLink
						)
				BEGIN
					SELECT @IdLead AS Result

					UPDATE SaveLead_Log
					SET IsDuplicate = 1
					WHERE Id = @SaveLeadIdLog

					COMMIT TRANSACTION

					RETURN
				END
			END

			IF (
					@IdAccountGroup = 526
					AND ISNULL(@IdLead, '') = ''
					AND ISNULL(@ContactIdAgent, '') = ''
					AND (
						@IdLeadType IN (
							10
							,4100
							,4102
							,4107
							,4534
							,1020
							)
						OR @Title = 'Elliman.com - Thinking of Selling Lead'
						)
					)
			BEGIN
				SELECT @IdLead = IdLead
				FROM dbo.Lead a --WITH(NOLOCK)    
				INNER JOIN dbo.Contact ct --WITH(NOLOCK)    
					ON a.IdContact = ct.IdContact
				INNER JOIN dbo.Cache_ParentAccounts cp ON ct.IdAccountGroup = cp.IdAccountGroup
					AND ct.IdAccount = CP.IdAccount
				INNER JOIN ContactEmails cee ON ct.IdContact = cee.Idcontact
					AND cee.[Primary] = 1
					AND cee.Email = CAST(@Email AS VARCHAR(150))
				WHERE (
						ct.IdAccount = @PrimaryAccount
						OR @IdAccount = 0
						OR cp.ClientIdWebSite = @ClientIdWebsite
						OR ct.IdAccount = 1
						) -- Add master login deduplication check    
					AND ct.IdAccountGroup = @IdAccountGroup
					AND ISNULL(ct.Firstname, '') + ' ' + ISNULL(ct.LastName, '') = ISNULL((
							CASE 
								WHEN @FlagNameCheck = 1
									THEN @Name
								ELSE ISNULL(ct.Firstname, '') + ' ' + ISNULL(ct.LastName, '')
								END
							), '')
					AND (
						(
							ISNULL(ct.IdAgent, '') = ISNULL((
									CASE 
										WHEN @FlagAgentCheck = 1
											THEN @ContactIdAgent
										ELSE ct.IdAgent
										END
									), '')
							)
						OR (
							ISNULL(ct.IdAgent, '') <> ''
							AND ISNULL(a.LeadFlag, '') = 'Company Lead'
							AND ISNULL(@ContactIdAgent, '') = ''
							)
						)
					AND ct.Active = 1
					AND (
						ct.IdContactStatus <> - 10
						OR ISNULL(ct.IdContactStatus, '') = ''
						)
				ORDER BY a.IdLead DESC
			END

			IF (
					@IdAccountGroup = 526
					AND ISNULL(@IdLead, '') <> ''
					AND ISNULL(@ContactIdAgent, '') = ''
					AND @IdLeadType NOT IN (
						10
						,4100
						,4102
						,4107
						,4534
						,1020
						)
					AND @Title <> 'Elliman.com - Thinking of Selling Lead'
					)
			BEGIN
				DECLARE @ETeam_IdContact INT

				SET @ETeam_IdContact = (
						SELECT IdContact
						FROM Lead WITH (NOLOCK)
						WHERE IdLead = @IdLead
						)

				IF EXISTS (
						SELECT TOP 1 1
						FROM ContactSecondaryOwners WITH (NOLOCK)
						WHERE IdContact = @ETeam_IdContact
						)
				BEGIN
					SET @IdLead = NULL
						----SET @NoCompanyLeadFlag = 1  
				END
			END

			DECLARE @TurtleBackURL VARCHAR(MAX)
					,@TurtleIdTag INT = NULL
					,@TurtleDripCheck INT = 0

			IF (@IdWebsite = 876 AND ISNULL(@Tag, '') = '')
			BEGIN
				SET @TurtleBackURL = dbo.udf_CRM_GetExtraInfoKeyValue_URL(@ExtraInfo, 'URL')

				IF @TurtleBackURL LIKE '%the-club%'
				BEGIN
					SET @TurtleIdTag = 89198
					SET @ContactIdAgent = '876-aux-001'
				END

				IF @TurtleBackURL LIKE '%restaurant%'
				BEGIN
					SET @TurtleIdTag = 89209
					SET @ContactIdAgent = '876-aux-001'
				END

				IF @TurtleBackURL LIKE '%outdoor-recreation%'
				BEGIN
					SET @TurtleIdTag = 89200
					SET @ContactIdAgent = '876-aux-001'
				END

				IF @TurtleBackURL LIKE '%flex-cash%'
				BEGIN
					SET @TurtleIdTag = 89197
					SET @ContactIdAgent = '876-aux-001'
				END

				IF @TurtleBackURL LIKE '%golf-course%'
				BEGIN
					SET @TurtleIdTag = 89216
					SET @ContactIdAgent = '876-aux-004'
				END

				IF @TurtleBackURL LIKE '%oasis-suites%'
				BEGIN
					SET @TurtleIdTag = 89189
				END

				IF (@TurtleBackURL LIKE '%oasis%')
					AND (@TurtleBackURL NOT LIKE '%oasis-suites%')
				BEGIN
					SET @TurtleIdTag = 89190
				END

				IF @TurtleBackURL LIKE '%desert-rose-suites%'
				BEGIN
					SET @TurtleIdTag = 89191
				END

				IF @TurtleBackURL LIKE '%willow-grande%'
				BEGIN
					SET @TurtleIdTag = 89192
				END

				IF (@TurtleBackURL LIKE '%willow%')
					AND (@TurtleBackURL NOT LIKE '%willow-grande%')
				BEGIN
					SET @TurtleIdTag = 89193
				END

				IF @TurtleBackURL LIKE '%yucca%'
				BEGIN
					SET @TurtleIdTag = 89194
				END

				IF @TurtleBackURL LIKE '%yucca-suites%'
				BEGIN
					SET @TurtleIdTag = 89195
				END

				IF @TurtleBackURL LIKE '%vista-frente%'
				BEGIN
					SET @TurtleIdTag = 89196
				END

				IF @TurtleBackURL LIKE '%sandstone%'
				BEGIN
					SET @TurtleIdTag = 89202
				END

				IF @TurtleBackURL LIKE '%sierra-county-truth-report%'
				BEGIN
					SET @TurtleIdTag = 89354
					SET @TurtleDripCheck = 1
				END
			END

			IF(@IdWebsite = 876 AND ISNULL(@Tag,'') <> '')
			BEGIN
				DECLARE @TurtleTag TABLE (
					Id INT Identity(1, 1)
					,TagName NVARCHAR(100)
					)
				DECLARE @TurtleTag_Count INT
					,@TurtleTag_Name NVARCHAR(100)

				INSERT INTO @TurtleTag (TagName)
				SELECT a.Value
				FROM dbo.Split(@Tag, ',') a

				SET @TurtleTag_Count = (
						SELECT COUNT(*)
						FROM @TurtleTag
						)

				IF (@TurtleTag_Count > 1)
				BEGIN
					SET @ContactIdAgent = '876-aux-003'
				END
				ELSE
				BEGIN
					SET @TurtleTag_Name = (
							SELECT TagName
							FROM @TurtleTag
							)

					IF (@TurtleTag_Name LIKE '%Real Estate%')
					BEGIN
						SET @ContactIdAgent = '876-aux-003'
					END

					IF (@TurtleTag_Name LIKE '%Restaurant%')
					BEGIN
						SET @ContactIdAgent = '876-aux-001'
					END

					IF (@TurtleTag_Name LIKE '%Events%')
					BEGIN
						SET @ContactIdAgent = '876-aux-001'
					END

					IF (@TurtleTag_Name LIKE '%Golf%')
					BEGIN
						SET @ContactIdAgent = '876-aux-004'
					END
				END
			END

			IF @IdAccountGroup = 876 AND @IdLeadType = 10
			BEGIN
				SET @ContactIdAgent = '876-aux-003'
			END


			IF @IdAccountGroup=585 AND ISNULL(@IdLead,0)>0
			BEGIN

			DECLARE @MCRIdAgent NVARCHAR(50)

			SELECT @MCRIdAgent=IdAgent
			FROM Contact a WITH(NOLOCK)
			INNER JOIN Lead b WITH(NOLOCK)
			ON a.IdContact=b.IdContact
			WHERE b.IdLead=@IdLead

			IF ISNULL(@MCRIdAgent,'')<>''
			BEGIN
			IF NOT EXISTS(SELECT TOP 1 1 FROM Cache_Agent WITH(NOLOCK) WHERE IdAccountGroup=585 AND IdAgent=@MCRIdAgent)
			SET @IdLead=NULL
			END
			END

			IF @IdAccountGroup = 879
			BEGIN
				DECLARE @AddrStateAbbr_JLH NVARCHAR(100)

				SELECT @AddrStateAbbr_JLH = AddrStateAbbr
				FROM CRM_AffinityData.crm.IndBrokers_Endeca_Listings a WITH(NOLOCK)
				INNER JOIN CRM_AffinityData.crm.IndBrokers_Endeca_ListingsByIdWebsite b WITH(NOLOCK)
				ON b.IdListing=a.IdListing
				WHERE a.IdListing=@IdRecord

				IF (@AddrStateAbbr_JLH = 'AB' AND ISNULL(@ContactIdAgent,'') = '')
				BEGIN
					SET @ContactIdAgent = 'df26010514478798802'
				END
				ELSE IF(@AddrStateAbbr_JLH <> 'AB' AND ISNULL(@ContactIdAgent,'') = '' AND @ListingPrice >= 10000000)
				BEGIN
					SET @ContactIdAgent = 'df25071019148798801137'
				END
			END

			--------------------------------------------    
			-- Create Lead If Not Exists    
			--------------------------------------------    
			IF @IdLead IS NULL
			BEGIN
				--------------------------------------------    
				-- Identify Routing Settings    
				--------------------------------------------    
				SELECT @RoutingActive = Active
					,@Interval = Interval
				FROM dbo.Configuration_LeadRouting WITH (NOLOCK)
				WHERE (
						IdAccount = @PrimaryAccount
						OR IdAccount = 0
						)
					AND IdAccountGroup = @IdAccountGroup
					AND @IdAccountGroup <> 526

				IF @IdAccountgroup = 10
					AND @PrimaryAccount = 916
				BEGIN
					SET @EnableRouting = 'N'
					SET @ProcessingTitle = @ContactIdAgent ----For routing the lead to the assigned agent    
					SET @ContactIdAgent = '' ----Unassigning the lead before routing    
				END

				/*  
  
    IF @IdAccountGroup = 526 AND @IdLeadType=10 AND @SEOUrl LIKE 'https://%.elliman.com/%' AND @SEOUrl NOT LIKE 'https://www.elliman.com%' AND @IdRecord LIKE '%-l-%'  
    BEGIN  
  
    CREATE TABLE #Agents_DE (  
  IdNo INT Identity(1, 1)  
  ,IdAgent VARCHAR(MAX))  
  
  DECLARE @Agents_de VARCHAR(200)  
  
  SELECT @Agents_de = value  
  FROM [ext].[vw_DE_Endeca_ListingsAgents] WITH (NOLOCK)  
  WHERE IdListing_Web = @IdRecord  
   AND fieldname = 'idagents'  
  
  INSERT INTO #Agents_DE (IdAgent)  
  SELECT a.Value  
  FROM dbo.Split(@Agents_de, '^') a  
  
    
   UPDATE #Agents_DE  
  SET IdAgent = replace(IdAgent, '-a-', '#')  
  
  UPDATE #Agents_DE  
  SET IdAgent = RIGHT(IdAgent, CHARINDEX('#', REVERSE(IdAgent)) - 1)  
  
  IF NOT  EXISTS(SELECT TOP 1 1 FROM #Agents_DE WHERE IdAgent=@ContactIdAgent)  
  
  BEGIN  
  
  Declare @NewIdAgent VARCHAR(200)=NULL  
  
  SELECT @NewIdAgent=IdAgent FROM #Agents_DE WHERE IdNo=1  
  
  IF ISNULL(@NewIdAgent,'')<>''  
  BEGIN  
  
  SELECT @IdAccount=IdAccount FROM Cache_Agent WHERE IdAccountGroup=526 AND IdAgent=@NewIdAgent  
  
  SET @ContactIdAgent=@NewIdAgent  
  
  END  
  END  
  ELSE  
  BEGIN  
  SET @ContactIdAgent=''  
  END  
  
  END  
  
  */
				IF @IdWebsite = 747
				BEGIN
					CREATE TABLE #Zipcode_Agent_Routing_CS (
						IdNo INT IDENTITY(1, 1)
						,Zipcode VARCHAR(50)
						)

					-----Inserting the zipcode in the #Zipcode_Agent_Routing which has active users and routing enabled agents  
					INSERT INTO #Zipcode_Agent_Routing_CS
					SELECT DISTINCT Zipcode
					FROM dbo.Configuration_LeadRouting_ChristianShane_ZipCode a
					WHERE IdLeadType = @IdLeadType

					DECLARE @MinId INT
						,@MaxId INT
						,@RoutingZipcode VARCHAR(100) = NULL

					----Identifying the lead zipcode                                                                                                  
					SELECT @MinId = MIN(Idno)
						,@MaxId = MAX(Idno)
					FROM #Zipcode_Agent_Routing_CS

					WHILE @RoutingZipcode IS NULL
						AND @MinId <= @MaxId
					BEGIN
						SELECT @RoutingZipcode = Zipcode
						FROM #Zipcode_Agent_Routing_CS
						WHERE IdNo = @MinId
							AND @Address LIKE '%' + zipcode + '%' -----Will get the matching Zipcode here  

						SET @MinId = @MinId + 1
					END

					IF ISNULL(@RoutingZipcode, '') <> ''
					BEGIN
						SET @ProcessingTitle = @Address
						SET @RoutingActive = 'Y'
						SET @ContactIdAgent = ''
					END
					ELSE
					BEGIN
						DECLARE @Agents_cs VARCHAR(200)
							,@AgentsCount_cs INT
							,@csroutingagent VARCHAR(500)

						CREATE TABLE #Agents (
							IdNo INT Identity(1, 1)
							,IdAgent VARCHAR(MAX)
							)

						SELECT @Agents_cs = value
						FROM [ext].[vw_IndBrokers_Endeca_ListingsAgents] WITH (NOLOCK)
						WHERE IdListing_Web = @IdRecord
							AND fieldname = 'idagents'

						INSERT INTO #Agents (IdAgent)
						SELECT a.Value
						FROM dbo.Split(@Agents_cs, '^') a

						SET @AgentsCount_cs = (
								SELECT COUNT(1)
								FROM #Agents
								)

						IF @AgentsCount_cs > 1
						BEGIN
							UPDATE #Agents
							SET IdAgent = replace(IdAgent, '-a-', '#')

							UPDATE #Agents
							SET IdAgent = RIGHT(IdAgent, CHARINDEX('#', REVERSE(IdAgent)) - 1)

							IF EXISTS (
									SELECT TOP 1 1
									FROM #Agents
									WHERE IdAgent = 'df22101709247477515'
									)
							BEGIN
								DELETE
								FROM #Agents
								WHERE IdAgent = 'df22101709247477515'

								SET @csroutingagent = STUFF((
											SELECT ',' + IdAgent
											FROM #Agents
											FOR XML PATH('')
											), 1, 1, '')
								SET @RoutingActive = 'Y'
								SET @ContactIdAgent = ''
							END
						END
					END
				END

				--------------------------------------------    
				-- Luann's Special Logic for Willoughby Realty    
				--------------------------------------------    
				-- IdAgent = '484-500046' -- Luann    
				IF @IdWebsite = 483
					AND EXISTS (
						SELECT 1
						FROM dbo.Configuration_LeadRouting WITH (NOLOCK)
						WHERE IdAccountgroup = @IdWebsite
							AND RoutingAgentList = '484-500046'
						)
					AND @ContactIdAgent <> '484-500046'
				BEGIN
					SET @ContactIdAgent = CASE 
							WHEN @IdLeadType IN (
									1410
									,1420
									,1490
									)
								THEN '484-500046' ---Lead types GolfCourseHome.com,PrivateCommunities.com,GolfHomeListings.com assigned directly to agent    
							ELSE ''
							END
					SET @RoutingActive = 'N' ---Handle the routing here to stop hard coding of the user    
				END

				IF @IdAccountGroup = 526
				BEGIN
					IF ISNULL(@ContactIdAgent, '') = ''
						AND (
							@IdLeadType IN (
								10
								,4100
								,4102
								,4107
								,4534
								,1020
								)
							OR @Title = 'Elliman.com - Thinking of Selling Lead'
							)
						SET @RoutingActive = 'Y'

					IF (
							@Channel IN (
								'VacationRentals'
								,'Rentals'
								,'Rented'
								)
							OR (
								ISNULL(@Channel, '') = ''
								AND @Title <> 'Elliman.com - Thinking of Selling Lead'
								)
							OR (@IdRecord LIKE '%-c-%')
							)
						AND @ListingPrice <= 7500
						SET @RoutingType = 'Rental'
					ELSE IF @RoutingActive = 'Y'
						SET @RoutingType = 'Manager'

					IF ISNULL(@ContactIdAgent, '') = '' ----- AND @NoCompanyLeadFlag <> 1  
						SET @LeadFlag = 'Company Lead'
				END

				IF ISNULL(@Name, '') <> ''
				BEGIN
					SET @Name = LTRIM(RTRIM(@Name))
					SET @FirstName = left(@Name, len(@Name) - CHARINDEX(' ', REVERSE(@Name)))
					SET @LastName = substring(@Name, len(@Name) - CHARINDEX(' ', REVERSE(@Name)) + 2, len(@Name))
				END

				IF (ISNULL(@IdMLS, '') <> '')
				BEGIN
					IF @IdAccountGroup = 10
					BEGIN
						SELECT @IdListing_ThirdParty = b.IdListing_Web
						FROM CRM_AffinityData.crm.SIR_Endeca_Listings a
						INNER JOIN CRM_AffinityData.crm.SIR_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
						WHERE IdMLS = @IdMLS
					END
					ELSE IF @IdAccountGroup = 526
					BEGIN
						SELECT @IdListing_ThirdParty = b.IdListing_Web
						FROM CRM_AffinityData.crm.IndBrokersG2_Endeca_Listings a
						INNER JOIN CRM_AffinityData.crm.IndBrokersG2_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
						WHERE IdMLS = @IdMLS
					END
					ELSE IF @IdAccountGroup = 170
					BEGIN
						SELECT @IdListing_ThirdParty = b.IdListing_Web
						FROM CRM_AffinityData.crm.CIRE_Endeca_Listings a
						INNER JOIN CRM_AffinityData.crm.CIRE_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
						WHERE IdMLS = @IdMLS
					END
					ELSE IF @IdAccountGroup = 680
					BEGIN
						SELECT @IdListing_ThirdParty = b.IdListing_Web
						FROM CRM_AffinityData.crm.CityHomes_Endeca_Listings a
						INNER JOIN CRM_AffinityData.crm.CityHomes_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
						WHERE IdMLS = @IdMLS
					END
					ELSE IF @IdAccountGroup IN (
							524
							,584
							,605
							,536
							)
					BEGIN
						SELECT @IdListing_ThirdParty = b.IdListing_Web
						FROM CRM_AffinityData.crm.IndBrokersG3_Endeca_Listings a
						INNER JOIN CRM_AffinityData.crm.IndBrokersG3_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
						WHERE IdMLS = @IdMLS
					END
					ELSE
					BEGIN
						SELECT @IdListing_ThirdParty = b.IdListing_Web
						FROM CRM_AffinityData.crm.IndBrokers_Endeca_Listings a
						INNER JOIN CRM_AffinityData.crm.IndBrokers_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
						WHERE IdMLS = @IdMLS
					END

					IF (ISNULL(@IdListing_ThirdParty, '') <> '')
					BEGIN
						SET @IdRecord = @IdListing_ThirdParty
					END
				END

				IF @IdAccountGroup = 680
				BEGIN
					SELECT @SqFootAvgCost = a.SqFootAveragePrice
						,@NewSqFeetInterior = a.SqFeetInterior
					FROM CRM_AffinityData.crm.CityHomes_Endeca_Listings a
					WHERE a.IdListing = @IdRecord
				END

				--------------------------------------------    
				-- Add Contact    
				--------------------------------------------    
				INSERT INTO dbo.Contact (
					IdAgent
					,IdAccount
					,IdAccountGroup
					,FirstName
					,LastName
					,Email
					,Phone
					,DateCreated
					,DateModified
					,Active
					,ExtraInfo --,Tag    
					,IdContactStatus
					,AccountHierarchy
					)
				VALUES (
					COALESCE(@ContactIdAgent, '')
					,@PrimaryAccount
					,-- IdAccount - int    
					@IdAccountGroup
					,-- IdAccountGroup - int    
					ISNULL(@FirstName, '')
					,ISNULL(@LastName, '')
					,ISNULL(@Email, '')
					,-- Email - nvarchar(150)    
					ISNULL(@Phone, '')
					,-- Phone - nvarchar(25)    
					CASE 
						WHEN @IdWebsite = 479
							THEN dbo.udf_CRM_GetUTCAdjustedDateTime(@IdAccountGroup, @PrimaryAccount, @DateCreated, NULL)
						ELSE @DateCreated
						END
					,CASE 
						WHEN @IdWebsite = 479
							THEN dbo.udf_CRM_GetUTCAdjustedDateTime(@IdAccountGroup, @PrimaryAccount, Getdate(), NULL)
						ELSE GetDate()
						END
					,1
					,@ExtraInfo
					,@IdContactStatus
					,@AccountHierarchy
					)

				SET @IdContact = SCOPE_IDENTITY()

				DECLARE @Feedback_Idleadtype INT

				SET @Feedback_Idleadtype = (
						SELECT IdLeadType
						FROM Configuration_LeadTypes
						WHERE [Key] = 'feedback-inquiries'
						)

				IF (ISNULL(@Idleadtype, '') = @Feedback_Idleadtype)
				BEGIN
					INSERT INTO Contact_FeedbackInquiries (
						[IdContact]
						,[Rate The Site]
						,[Visitor Type]
						,[DateCreated]
						)
					SELECT @IdContact
						,ISNULL(@RatetheSite, '')
						,ISNULL(@VisitorType, '')
						,GETDATE()

					SET @FeedbackInquiries = 1
				END

				IF (ISNULL(@Tag, '') <> '')
				BEGIN
					SELECT [Value] AS TagName
					INTO #TagValue
					FROM [dbo].[Split](@Tag, ',')

					IF (ISNULL(@ContactIdAgent, '') <> '')
					BEGIN
						SET @IdAppuser = (
								SELECT DISTINCT TOP 1 IdAppuser
								FROM AppUser_Contexts
								WHERE IdAgent = @ContactIdAgent
									AND IsDefault = 1
								)

						DECLARE @Tags nvarchartvp

						INSERT INTO @Tags
						SELECT TagName
						FROM #TagValue

						EXEC [usp_Utility_AddTagsIfMissing] @IdAppUser = @IdAppuser
							,@Tags = @Tags

						SELECT b.IdTag
							,TagName
						INTO #IdTagValue
						FROM #TagValue a
						INNER JOIN Configuration_Tags b ON LTRIM(RTRIM(a.TagName)) = LTRIM(RTRIM(b.[Name]))
						WHERE b.IdAppuser = @IdAppuser

						INSERT INTO dbo.ContactTag (
							IdContact
							,IdTag
							,Active
							)
						SELECT @IdContact
							,IdTag
							,1
						FROM #IdTagValue
						WHERE ISNULL(IdTag, '') <> ''
					END
				END

				IF NOT EXISTS (
						SELECT TOP 1 1
						FROM ContactTag WITH (NOLOCK)
						WHERE IdContact = @IdContact
							AND IdTag = @TurtleIdTag
							AND Active = 1
						)
					AND ISNULL(@TurtleIdTag, '') <> ''
				BEGIN
					INSERT INTO ContactTag (
						IdContact
						,IdTag
						,Active
						)
					SELECT @IdContact
						,@TurtleIdTag
						,1
				END

				IF ISNULL(@Notes, '') <> ''
				BEGIN
					INSERT INTO Contact_Note (
						IdContact
						,Note
						,DateCreated
						,IdUser
						)
					SELECT @IdContact
						,@Notes
						,GETDATE()
						,@IdAppuser
				END

				INSERT INTO ContactPhones (
					Idcontact
					,IdPhoneType
					,Phone
					,Verified
					,[Primary]
					)
				SELECT @IdContact
					,0
					,@Phone
					,0
					,1

				INSERT INTO ContactEmails (
					Idcontact
					,Email
					,Verified
					,[primary]
					)
				SELECT @IdContact
					,@Email
					,0
					,1

				IF @IdTag > 1
					INSERT INTO dbo.ContactTag (
						IdContact
						,IdTag
						,Active
						)
					VALUES (
						@IdContact
						,@IdTag
						,1
						)

				INSERT INTO contacttag (
					Idcontact
					,IdTag
					,Active
					)
				SELECT @IdContact
					,b.IdTag
					,1
				FROM Configuration_LeadConversion a
				INNER JOIN Configuration_Tags b ON a.IdTag = b.IdTag
				WHERE a.IdAccountGroup = @IdAccountGroup
					AND (
						a.IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
						OR a.IdAccount = 0
						)
					AND (
						(
							a.IsAgentTag = 1
							AND Isnull(@ContactIdAgent, '') <> ''
							)
						OR a.IsAgentTag = 0
						)
					AND (
						Title = @Title
						OR Title IS NULL
						)

				DECLARE @IdContactType_RowCount INT = 0

				SELECT @IdContactType = IdContactType
				FROM Configuration_LeadConversion_ContactTypes
				WHERE IdWebsite = @IdWebsite
					AND (
						IdChannel = @IdChannel
						OR (
							ISNULL(IdChannel, '') = ''
							AND (
								(
									(
										ISNULL(@ContactIdAgent, '') = ''
										OR @IdLeadType = 4104
										)
									AND AgentAssociation = 0
									)
								OR IdLeadType = @IdLeadType
								OR Title = @Title
								)
							)
						)

				SET @IdContactType_RowCount = @@ROWCOUNT

				IF @IdContactType_RowCount > 0
				BEGIN
					IF @Title = 'Elliman.com - Thinking of Selling Lead'
					BEGIN
						SET @IdLeadType = 10
					END

					IF @IdContactType IS NOT NULL
					BEGIN
						IF NOT EXISTS (
								SELECT TOP 1 1
								FROM dbo.ContactTypes WITH (NOLOCK)
								WHERE IdContact = @IdContact
									AND IdContactType = @IdContactType
								)
							INSERT INTO ContactTypes (
								Idcontact
								,IdContactType
								)
							SELECT @IdContact
								,@IdContactType
					END
				END
				ELSE
				BEGIN
					SELECT @IdContactType = IdContactType
					FROM Configuration_LeadConversion_ContactTypes
					WHERE IdWebsite = 0
						AND IdChannel = @IdChannel
						AND ISNULL(@ContactTypeName, '') = ''

					IF (ISNULL(@ContactTypeName, '') <> '')
					BEGIN
						SELECT @IdContactType = IdContactType
						FROM Contact_ContactTypes
						WHERE [Name] = @ContactTypeName

						IF NOT EXISTS (
								SELECT TOP 1 1
								FROM dbo.ContactTypes WITH (NOLOCK)
								WHERE IdContact = @IdContact
									AND IdContactType = @IdContactType
								)
							INSERT INTO ContactTypes (
								Idcontact
								,IdContactType
								)
							SELECT @IdContact
								,@IdContactType
					END

					IF @IdContactType IS NOT NULL
					BEGIN
						IF NOT EXISTS (
								SELECT TOP 1 1
								FROM dbo.ContactTypes WITH (NOLOCK)
								WHERE IdContact = @IdContact
									AND IdContactType = @IdContactType
								)
							INSERT INTO ContactTypes (
								Idcontact
								,IdContactType
								)
							SELECT @IdContact
								,@IdContactType
					END
				END

				IF @IdContactType IS NOT NULL
					AND EXISTS (
						SELECT 1
						FROM Configuration_LeadConversion_ContactTypes
						WHERE (
								IdContactType = @IdContactType
								OR @IdContactType = 9
								)
							AND (
								(
									IdChannel IS NULL
									AND AgentAssociation = 0
									)
								OR Title = @Title
								)
						)
					SET @EnableNewLeadContacttype = 1

				IF @IdContactType = 9
				BEGIN
					INSERT INTO SellerListingPreference (
						IdContact
						,Address1
						,Country
						,City
						,Zip
						,Bedrooms
						,Bathrooms
						)
					SELECT @IdContact
						,ISNULL(@Address, '')
						,''
						,''
						,''
						,0
						,0
				END

				--------------------------------------------    
				-- Add Lead    
				--------------------------------------------    
				INSERT INTO dbo.Lead (
					IdWebsite
					,IdContact
					,IdUser
					,IdLeadType
					,LeadFlag
					)
				VALUES (
					@IdWebsite
					,-- IdWebsite - int    
					@IdContact
					,@IdUser
					,-- IdUser - int    
					@IdLeadType
					,-- Web Lead    
					@LeadFlag
					)

				SET @IdLead = SCOPE_IDENTITY()

				INSERT INTO Contact_ExternalSync (
					Idcontact
					,ExternalSyncId
					,SyncProviderType
					)
				SELECT @IdContact
					,''
					,1
				
				UNION
				
				SELECT @IdContact
					,''
					,2
				
				UNION
				
				SELECT @IdContact
					,''
					,3

				EXEC dbo.usp_Utility_AppendRecordLookup @IdRecord = @IdRecord
					,-- varchar(50)    
					@PropertyThumbnail = @PropertyThumbnail
					,-- varchar(4000)    
					@Title = @Title
					,-- varchar(4000)    
					@Channel = @Channel
					,@PropertyLink = @PropertyLink
					,@Address = @Address

				INSERT INTO LeadRecordAssociation (
					IdLead
					,IdRecord
					,RecordType
					,[Message]
					,ReferrerUrl
					,RequestDateTime
					,DateCreated
					,IdLogMPSEmail
					,AppointmentType
					,IdMLS
					,PropertyType
					,Bedroom
					,Bathroom
					,ListingPrice
					)
				VALUES (
					@IdLead
					,@IdRecord
					,@RecordType
					,@Message
					,@PropertyLink
					,@RequestDateTime
					,@DateCreated
					,@IdLogMPSEmail
					,@AppointmentType
					,@IdMLS
					,@PropertyType
					,@Bedroom
					,@Bathroom
					,@ListingPrice
					)

				SET @LeadRecordAssociation = 1

				-----Kurfis Lead Routing Check    
				IF @IdAccountgroup = 10
					AND @PrimaryAccount = 749
					AND (
						@ListingPrice > 1000000
						OR ISNULL(@AgentWebsiteInquiry, '') = 'Y'
						OR @RecordType <> 1
						)
					SET @RoutingActive = 'N'

				--------------------------------------------    
				-- Lead Routing    
				--------------------------------------------    
				IF @RoutingActive = 'Y'
					AND ISNULL(@ContactIdAgent, '') = '' --Only Route For MLS Leads or Leads Unassigned.  
				BEGIN
					SET @EnableRouting = 'Y'
				END

				-----Kurfis Lead Routing Check    
				IF @IdAccountgroup = 10
					AND @PrimaryAccount = 749
					AND @RecordType = 1
					AND @ListingPrice < 1000000
					AND ISNULL(@AgentWebsiteInquiry, '') <> 'Y'
					SET @EnableRouting = 'Y'

				IF @IdAccountgroup = 747
					AND ISNULL(@csroutingagent, '') <> ''
				BEGIN
					INSERT INTO ChristianShane_LeadRouting_Log (
						IdLead
						,RoutingAgents
						,AssignAgent
						)
					SELECT @IdLead
						,@csroutingagent
						,'df22101709247477515'
				END

				IF @IdAccountgroup = 526
					AND @RoutingType = 'Manager'
					AND ISNULL(@ContactIdAgent, '') = ''
				BEGIN
					SET @EnableRouting = 'N'

					INSERT INTO ContactSecondaryOwners (
						IdContact
						,IdAppUser
						,IdAccountGroup
						,IdAccount
						,IdAgent
						,AssignmentType
						,AccountHierarchy
						,DateAssigned
						)
					SELECT @IdContact
						,22802
						,@IdAccountGroup
						,1
						,NULL
						,'city-realty' 
						,'526/526/1'
						,GETDATE()

					IF NOT EXISTS (
							SELECT TOP 1 1
							FROM dbo.ContactTypes WITH (NOLOCK)
							WHERE IdContact = @IdContact
								AND IdContactType = 31
							)
						INSERT INTO ContactTypes (
							Idcontact
							,IdContactType
							)
						SELECT @IdContact
							,31
				END

				--IF @IdAccountgroup = 526
				--	AND @RoutingType = 'Rental'
				--	AND ISNULL(@ContactIdAgent, '') = ''
				--BEGIN
				--	SET @EnableRouting = 'N'

				--	IF EXISTS (
				--			SELECT TOP 1 1
				--			FROM [Configuration_LeadRouting_Region]
				--			WHERE RegionIdWebsite = @ClientIdWebsite
				--			)
				--	BEGIN
				--		DECLARE @Region_RentalIdAgent NVARCHAR(50)
				--			,@Region_RentalIdAppuser INT
				--			,@CountOfRegionWebsite INT

				--		SET @Region_RentalIdAppuser = (
				--				SELECT IdAppuser
				--				FROM [Configuration_LeadRouting_Region]
				--				WHERE RegionIdWebsite = @ClientIdWebsite
				--					AND OrderNo = 1
				--				)
				--		SET @Region_RentalIdAgent = (
				--				SELECT IdAgents
				--				FROM [Configuration_LeadRouting_Region]
				--				WHERE RegionIdWebsite = @ClientIdWebsite
				--					AND OrderNo = 1
				--				)
				--		SET @CountOfRegionWebsite = (
				--				SELECT COUNT(*)
				--				FROM [Configuration_LeadRouting_Region]
				--				WHERE RegionIdWebsite = @ClientIdWebsite
				--				)

				--		INSERT INTO ContactSecondaryOwners (
				--			IdContact
				--			,IdAppUser
				--			,IdAccountGroup
				--			,IdAccount
				--			,IdAgent
				--			,AssignmentType
				--			,AccountHierarchy
				--			,DateAssigned
				--			)
				--		SELECT @IdContact
				--			,@Region_RentalIdAppuser
				--			,@IdAccountGroup
				--			,1
				--			,@Region_RentalIdAgent
				--			,'clearing-center'
				--			,'526/526/1'
				--			,GETDATE()

				--		IF NOT EXISTS (
				--				SELECT TOP 1 1
				--				FROM dbo.ContactTypes WITH (NOLOCK)
				--				WHERE IdContact = @IdContact
				--					AND IdContactType = 31
				--				)
				--			INSERT INTO ContactTypes (
				--				Idcontact
				--				,IdContactType
				--				)
				--			SELECT @IdContact
				--				,31

				--		IF (@CountOfRegionWebsite > 1)
				--		BEGIN
				--			UPDATE [Configuration_LeadRouting_Region]
				--			SET OrderNo = 0
				--			WHERE RegionIdWebsite = @ClientIdWebsite
				--				AND OrderNo = 1
				--				AND IdAgents = @Region_RentalIdAgent

				--			SELECT RegionIdWebsite
				--				,IdAgents
				--				,OrderNo
				--				,OrderNo - 1 AS NewOrder
				--			INTO #tmp
				--			FROM [Configuration_LeadRouting_Region]
				--			WHERE RegionIdWebsite = @ClientIdWebsite
				--				AND OrderNo <> 0
				--			ORDER BY OrderNo

				--			--Add First Record to Last Record
				--			INSERT INTO #tmp (
				--				RegionIdWebsite
				--				,IdAgents
				--				,OrderNo
				--				,NewOrder
				--				)
				--			SELECT @ClientIdWebsite
				--				,@Region_RentalIdAgent
				--				,0
				--				,@CountOfRegionWebsite

				--			-- Update New OrderNo
				--			MERGE [Configuration_LeadRouting_Region] AS TGET
				--			USING #tmp AS SRCE
				--				ON SRCE.IdAgents = TGET.IdAgents
				--					AND SRCE.RegionIdWebsite = TGET.RegionIdWebsite
				--			WHEN MATCHED
				--				THEN
				--					UPDATE
				--					SET TGET.OrderNo = SRCE.NewOrder;

				--			DROP TABLE #tmp;
				--		END
				--	END
				--	ELSE
				--	BEGIN
				--		DECLARE @IdListing_ZipCode VARCHAR(50)
				--			,@ZipIdAgent NVARCHAR(50)
				--			,@ZipIdAppuser INT
				--			,@GetIdZipCode INT
				--			,@CountOfZip INT

				--		SELECT @IdListing_ZipCode = a.AddrZip
				--		FROM CRM_AffinityData.crm.IndBrokersG2_Endeca_Listings a
				--		JOIN CRM_AffinityData.crm.[IndBrokersG2_Endeca_ListingsByIdWebsite] b ON a.IdListing = b.IdListing
				--		WHERE b.IdListing_Web = @IdRecord

				--		IF @IdRecord LIKE '%-c-%'
				--		BEGIN
				--			SELECT @IdListing_ZipCode = a.AddrZip
				--			FROM CRM_AffinityData.crm.IndBrokersG2_Endeca_Community a
				--			INNER JOIN CRM_AffinityData.crm.[IndBrokersG2_Endeca_CommunityByIdWebsite] b ON a.IdCommunity = b.IdCommunity
				--			WHERE b.IdCommunity_Web = @IdRecord
				--		END

				--		IF EXISTS (
				--				SELECT TOP 1 1
				--				FROM Configuration_Region_Zipcode
				--				WHERE Zipcode = @IdListing_ZipCode
				--				)
				--		BEGIN
				--			SET @GetIdZipCode = (
				--					SELECT TOP 1 IdZipCode
				--					FROM Configuration_Region_Zipcode
				--					WHERE Zipcode = @IdListing_ZipCode
				--					)
				--			SET @ZipIdAgent = (
				--					SELECT IdAgents
				--					FROM Configuration_LeadRouting_Region
				--					WHERE IdZipCode = @GetIdZipCode
				--						AND OrderNo = 1
				--					)
				--			SET @ZipIdAppuser = (
				--					SELECT IdAppuser
				--					FROM Configuration_LeadRouting_Region
				--					WHERE IdZipCode = @GetIdZipCode
				--						AND OrderNo = 1
				--					)
				--			SET @CountOfZip = (
				--					SELECT COUNT(*)
				--					FROM Configuration_LeadRouting_Region
				--					WHERE IdZipCode = @GetIdZipCode
				--					)

				--			INSERT INTO ContactSecondaryOwners (
				--				IdContact
				--				,IdAppUser
				--				,IdAccountGroup
				--				,IdAccount
				--				,IdAgent
				--				,AssignmentType
				--				,AccountHierarchy
				--				,DateAssigned
				--				)
				--			SELECT @IdContact
				--				,@ZipIdAppuser
				--				,@IdAccountGroup
				--				,1
				--				,@ZipIdAgent
				--				,'clearing-center'
				--				,'526/526/1'
				--				,GETDATE()

				--			IF NOT EXISTS (
				--					SELECT TOP 1 1
				--					FROM dbo.ContactTypes WITH (NOLOCK)
				--					WHERE IdContact = @IdContact
				--						AND IdContactType = 31
				--					)
				--				INSERT INTO ContactTypes (
				--					Idcontact
				--					,IdContactType
				--					)
				--				SELECT @IdContact
				--					,31

				--			IF (@CountOfZip > 1)
				--			BEGIN
				--				UPDATE [Configuration_LeadRouting_Region]
				--				SET OrderNo = 0
				--				WHERE IdZipCode = @GetIdZipCode
				--					AND OrderNo = 1
				--					AND IdAgents = @ZipIdAgent

				--				SELECT IdZipCode
				--					,IdAgents
				--					,OrderNo
				--					,OrderNo - 1 AS NewOrder
				--				INTO #tmp1
				--				FROM [Configuration_LeadRouting_Region]
				--				WHERE IdZipCode = @GetIdZipCode
				--					AND OrderNo <> 0
				--				ORDER BY OrderNo

				--				--Add First Record to Last Record
				--				INSERT INTO #tmp1 (
				--					IdZipCode
				--					,IdAgents
				--					,OrderNo
				--					,NewOrder
				--					)
				--				SELECT @GetIdZipCode
				--					,@ZipIdAgent
				--					,0
				--					,@CountOfZip

				--				-- Update New OrderNo
				--				MERGE [Configuration_LeadRouting_Region] AS TGET
				--				USING #tmp1 AS SRCE
				--					ON SRCE.IdAgents = TGET.IdAgents
				--						AND SRCE.IdZipCode = TGET.IdZipCode
				--				WHEN MATCHED
				--					THEN
				--						UPDATE
				--						SET TGET.OrderNo = SRCE.NewOrder;

				--				DROP TABLE #tmp1;
				--			END
				--		END
				--	END
				--END

				--IF @IdAccountgroup = 585
				--	AND @AddressState = 'GB'
				--BEGIN
				--	SET @EnableRouting = 'N'

				--	INSERT INTO ContactSecondaryOwners (
				--		IdContact
				--		,IdAppUser
				--		,IdAccountGroup
				--		,IdAccount
				--		,IdAgent
				--		,AssignmentType
				--		,AccountHierarchy
				--		,DateAssigned
				--		)
				--	SELECT @IdContact
				--		,22157
				--		,@IdAccountGroup
				--		,586
				--		,NULL
				--		,'city-realty'
				--		,'585/585/1/586'
				--		,GETDATE()

				--	INSERT INTO dbo.ContactTag (
				--		IdContact
				--		,IdTag
				--		,Active
				--		)
				--	SELECT @IdContact
				--		,87367
				--		,1
				--END

				IF @EnableRouting = 'Y'
				BEGIN
					IF @Email NOT LIKE '%gtstest%'
					BEGIN
						INSERT INTO Log_LeadRoutingLeads (
							IdLead
							,DateRouted
							,RoutingType
							)
						SELECT @IdLead
							,Getdate()
							,@RoutingType

						EXEC usp_Utility_StartLeadRouting @IdLead = @IdLead
							,@Title = @ProcessingTitle
							,@ListingPrice = @ListingPrice ----New Parameter for the SP to get the title of the new lead and identify the routing    
					END
				END
				ELSE
				BEGIN
					EXEC usp_CRM_AppendLeadActivity @IdLead = @IdLead
						,@IdLeadContact = @IdContact
						,@ActivityType = 1
						,@IdAgent = @ContactIdAgent
						,@IdRecord = @IdRecord
						,@Comments = ''
						,@IdContact = @IdContact
				END

				--------------------------------------------------
				--DripWorkflow Activate for New Leads 
				--------------------------------------------------

				IF @IdAccountGroup = 876 
					AND @TurtleDripCheck = 1
					AND EXISTS (
							SELECT *
							FROM dbo.DripMarketingWorkflow
							WHERE IdDripMarketingWorkflow = 2041
							)
				BEGIN
					EXEC [usp_CRM_CreateCampaign_DripMarketing] @IdContact = @IdContact
							,@IdDripMarketingWorkflow = 2041
							,@CreatedBy = 'CRM Auto Create'
							,@IdCampaignType = 50
							,@IdAppUserContext = 46628
				END

				--------------------------------------------    
				-- Campaign    
				--------------------------------------------    
				IF @IdWebsite > 0
				BEGIN
					EXEC usp_CRM_CreateCampaignAutoResponderEvent @PrimaryAccount = @PrimaryAccount
						,@IdAccountGroup = @IdAccountGroup
						,@LeadFlag = @LeadFlag
						,@Name = @Name
						,@IdLead = @IdLead
						,@IdContact = @IdContact
						,@RecordType = @RecordType
						,@Title = @Title
						,@IdLeadType = @IdLeadType
						,@Idagent = @ContactIdAgent
						,@Address = @Address
						,@SEOUrl = @PropertyLink
						,@IdRecord = @IdRecord
				END
			END
					--------------------------------------------    
					-- Logic When Lead Already Exist    
					--------------------------------------------    
			ELSE
			BEGIN
				--------------------------------------------    
				-- Custom List SIR Logic    
				--------------------------------------------    
				--SIRLIST-140    
				--Set unassign the existing Lead and send a "Lead Conflict" notification when ALL the following conditions are met:    
				-- 1) Lead is in List SIR    
				-- 2) Existing Lead is assigned to an agent. New Lead is submitted with an agent. The two agents don't match.    
				-- 3) Existing Lead hasn't seen activity in 3 months or more.    
				-- 4) Lead Inquiry is type "Agent"    
				IF (
						@IdAccountGroup = 10
						AND @PrimaryAccount = 601
						AND @RecordType = 2
						AND ISNULL(@ContactIdAgent, '') NOT IN (
							''
							,'601-4033534'
							)
						AND EXISTS (
							SELECT TOP 1 1
							FROM dbo.Lead a WITH (NOLOCK)
							INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
							WHERE a.IdLead = @IdLead
								AND ISNULL(b.IdAgent, '') NOT IN (
									''
									,@ContactIdAgent
									)
								AND DATEDIFF(D, a.DateLastActive, GETDATE()) > 90
							)
						)
				BEGIN
					EXEC usp_CRM_ReassignLead @IdLead = @IdLead
						,@IdAgent = ''
						,@Comments = 'A duplicate lead was submitted with a different agent. The existing lead is marked unassigned.'
						,@ActivityType = 1
						,@IdNotificationType = 25
						,@ShouldNotifyAgentByEmail = 1
				END

				IF @IdWebsite IN (
						529
						,170
						,526
						,756
						)
				BEGIN
					SELECT @IdContact = IdContact
					FROM Lead WITH (NOLOCK)
					WHERE IdLead = @IdLead

					IF @Title = 'Elliman.com - Thinking of Selling Lead'
					BEGIN
						IF NOT EXISTS (
								SELECT TOP 1 1
								FROM dbo.ContactTypes WITH (NOLOCK)
								WHERE IdContact = @IdContact
									AND IdContactType = 9
								)
							INSERT INTO ContactTypes (
								Idcontact
								,IdContactType
								)
							SELECT @IdContact
								,9

						INSERT INTO SellerListingPreference (
							IdContact
							,Address1
							,Country
							,City
							,Zip
							,Bedrooms
							,Bathrooms
							)
						SELECT @IdContact
							,ISNULL(@Address, '')
							,''
							,''
							,''
							,0
							,0
					END

					EXEC usp_CRM_CreateCampaignAutoResponderEvent @PrimaryAccount = @PrimaryAccount
						,@IdAccountGroup = @IdAccountGroup
						,@LeadFlag = @LeadFlag
						,@Name = @Name
						,@IdLead = @IdLead
						,@IdContact = @IdContact
						,@RecordType = @RecordType
						,@Title = @Title
						,@IdLeadType = @IdLeadType
						,@Idagent = @ContactIdAgent
						,@Address = @Address
						,@SEOUrl = @PropertyLink
						,@IdRecord = @IdRecord
				END

				IF @IdAccountGroup = 526
				BEGIN
					DECLARE @IdListingForLastInquiry VARCHAR(300)
						,@ChannelForLastInquiry VARCHAR(100)

					SET @IdListingForLastInquiry = (
							SELECT TOP 1 b.IdRecord
							FROM Lead A WITH (NOLOCK)
							INNER JOIN LeadRecordAssociation B WITH (NOLOCK) ON a.IdLead = b.idLead
							WHERE A.IdLead = @IdLead
							ORDER BY IdLeadRecordAssociation DESC
							)
					SET @ChannelForLastInquiry = (
							SELECT TOP 1 Channel
							FROM RecordLookup WITH (NOLOCK)
							WHERE IdRecord = @IdListingForLastInquiry
							)

					IF ISNULL(@ContactIdAgent, '') = ''
						AND @Channel IN (
							'VacationRentals'
							,'Rentals'
							,'Rented'
							)
						AND @ListingPrice <= 7500
						AND @ChannelForLastInquiry = 'sales'
					BEGIN
						INSERT INTO Log_LeadRoutingLeads (
							IdLead
							,DateRouted
							,RoutingType
							)
						SELECT @IdLead
							,Getdate()
							,'Rental'

						EXEC usp_Utility_StartLeadRouting @IdLead = @IdLead
							,@Title = @ProcessingTitle
							,@ListingPrice = @ListingPrice
					END

					IF ISNULL(@ContactIdAgent, '') = ''
						AND @Channel = 'Sales'
						AND @ListingPrice <= 7500
						AND @ChannelForLastInquiry IN (
							'vacationrentals'
							,'rentals'
							,'rented'
							)
					BEGIN
						IF NOT EXISTS (
								SELECT TOP 1 1
								FROM dbo.ContactSecondaryOwners WITH (NOLOCK)
								WHERE IdAppuser = 22802
								)
						BEGIN
							INSERT INTO ContactSecondaryOwners (
								IdContact
								,IdAppUser
								,IdAccountGroup
								,IdAccount
								,IdAgent
								,AssignmentType
								,AccountHierarchy
								,DateAssigned
								)
							SELECT @IdContact
								,22802
								,@IdAccountGroup
								,1
								,NULL
								,'city-realty'
								,'526/526/1'
								,GETDATE()
						END

						IF NOT EXISTS (
								SELECT TOP 1 1
								FROM dbo.ContactTypes WITH (NOLOCK)
								WHERE IdContact = @IdContact
									AND IdContactType = 31
								)
						BEGIN
							INSERT INTO ContactTypes (
								Idcontact
								,IdContactType
								)
							SELECT @IdContact
								,31
						END
					END
				END

				-------------------------------------------------    
				--- Custom BHHSNJ National Lead Logic    
				-------------------------------------------------    
				--- Avoid BHHSNJ Duplicated Import from RED    
				IF @IdLeadType = 2420
				BEGIN
					UPDATE SaveLead_Log
					SET IsDuplicate = 1
					WHERE Id = @SaveLeadIdLog

					COMMIT TRANSACTION

					RETURN
				END
			END

			SELECT @IdContact = IdContact
			FROM dbo.Lead
			WHERE IdLead = @IdLead

			DECLARE @Feedback_Idleadtype1 INT

			SET @Feedback_Idleadtype1 = (
					SELECT IdLeadType
					FROM Configuration_LeadTypes
					WHERE [Key] = 'feedback-inquiries'
					)

			IF (
					(ISNULL(@Idleadtype, '') = @Feedback_Idleadtype1)
					AND @FeedbackInquiries = 0
					)
			BEGIN
				INSERT INTO Contact_FeedbackInquiries (
					[IdContact]
					,[Rate The Site]
					,[Visitor Type]
					,[DateCreated]
					)
				SELECT @IdContact
					,ISNULL(@RatetheSite, '')
					,ISNULL(@VisitorType, '')
					,GETDATE()
			END

			DECLARE @RegionIdWebsite INT
				,@RegionTagName VARCHAR(50)
				,@ZipCode VARCHAR(10)
				,@RegionNameByZipCode VARCHAR(50)

			IF @IdAccountGroup = 526
				AND @RoutingType = 'Rental'
				AND @ListingPrice <= 7500
				AND @ContactIdAgent = ''
			BEGIN
				SELECT @RegionIdWebsite = ClientIdWebSite
				FROM cache_parentaccounts
				WHERE IdAccountGroup = 526
					AND Idaccount = @Idaccount

				SELECT @RegionTagName = RegionName + '-' + 'RE'
				FROM Regions
				WHERE Idwebsite = 526
					AND regionIdwebsite = @RegionIdWebsite

				SELECT @ZipCode = a.AddrZip
				FROM CRM_AffinityData.crm.IndBrokersG2_Endeca_Listings a
				JOIN CRM_AffinityData.crm.[IndBrokersG2_Endeca_ListingsByIdWebsite] b ON a.IdListing = b.IdListing
				WHERE b.IdListing_Web = @IdRecord

				SELECT @RegionNameByZipCode = RegionName + '-' + 'RE'
				FROM Configuration_Region_Zipcode
				WHERE zipcode = @ZipCode

				IF EXISTS (
						SELECT TOP 1 1
						FROM Configuration_Tags
						WHERE LTRIM(RTRIM(Name)) = LTRIM(RTRIM(@RegionNameByZipCode))
							AND IdAccountGroup = 526
							AND IsCompany = 1
						)
					AND ISNULL(@RegionNameByZipCode, '') <> ''
				BEGIN
					INSERT INTO dbo.ContactTag (
						IdContact
						,IdTag
						,Active
						)
					SELECT @IdContact
						,IdTag
						,1
					FROM Configuration_tags
					WHERE LTRIM(RTRIM(Name)) = LTRIM(RTRIM(@RegionNameByZipCode))
						AND IdAccountGroup = 526
						AND IsCompany = 1
				END
				ELSE
				BEGIN
					INSERT INTO dbo.ContactTag (
						IdContact
						,IdTag
						,Active
						)
					SELECT @IdContact
						,IdTag
						,1
					FROM Configuration_tags
					WHERE LTRIM(RTRIM(Name)) = LTRIM(RTRIM(@RegionTagName))
						AND IdAccountGroup = 526
						AND IsCompany = 1
				END
			END

			IF @IdAccountGroup = 526
				AND @ListingPrice > 7500
				AND @ContactIdAgent = ''
				AND (
					@RoutingType = 'Manager'
					OR @Channel = 'Sales'
					)
			BEGIN
				SELECT @RegionIdWebsite = ClientIdWebSite
				FROM cache_parentaccounts
				WHERE IdAccountGroup = 526
					AND Idaccount = @Idaccount

				SELECT @RegionTagName = RegionName
				FROM Regions
				WHERE Idwebsite = 526
					AND regionIdwebsite = @RegionIdWebsite

				SELECT @ZipCode = a.AddrZip
				FROM CRM_AffinityData.crm.IndBrokersG2_Endeca_Listings a
				JOIN CRM_AffinityData.crm.[IndBrokersG2_Endeca_ListingsByIdWebsite] b ON a.IdListing = b.IdListing
				WHERE b.IdListing_Web = @IdRecord

				SELECT @RegionNameByZipCode = RegionName
				FROM Configuration_Region_Zipcode
				WHERE zipcode = @ZipCode

				IF EXISTS (
						SELECT TOP 1 1
						FROM Configuration_Tags
						WHERE LTRIM(RTRIM(Name)) = LTRIM(RTRIM(@RegionNameByZipCode))
							AND IdAccountGroup = 526
							AND IsCompany = 1
						)
					AND ISNULL(@RegionNameByZipCode, '') <> ''
				BEGIN
					INSERT INTO dbo.ContactTag (
						IdContact
						,IdTag
						,Active
						)
					SELECT @IdContact
						,IdTag
						,1
					FROM Configuration_tags
					WHERE LTRIM(RTRIM(Name)) = LTRIM(RTRIM(@RegionNameByZipCode))
						AND IdAccountGroup = 526
						AND IsCompany = 1
				END
				ELSE
				BEGIN
					INSERT INTO dbo.ContactTag (
						IdContact
						,IdTag
						,Active
						)
					SELECT @IdContact
						,IdTag
						,1
					FROM Configuration_tags
					WHERE LTRIM(RTRIM(Name)) = LTRIM(RTRIM(@RegionTagName))
						AND IdAccountGroup = 526
						AND IsCompany = 1
				END
			END

			DELETE CT
			FROM ContactTypes CT
			INNER JOIN Configuration_MyPortfolioUsers CP ON CT.IdContactType = CP.IdContactType
			LEFT JOIN Configuration_CorpRegionWebsiteMapping CW ON CW.CorpIdWebsite = CP.IdWebsite
			WHERE CT.IdContact = @IdContact
				AND (
					CP.IdWebsite = @IdWebsite
					OR CW.RegionIdWebsite = @IdWebsite
					)

			IF (ISNULL(@IdMLS, '') <> '')
			BEGIN
				IF @IdAccountGroup = 10
				BEGIN
					SELECT @IdListing_ThirdParty = b.IdListing_Web
					FROM CRM_AffinityData.crm.SIR_Endeca_Listings a
					INNER JOIN CRM_AffinityData.crm.SIR_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
					WHERE IdMLS = @IdMLS
				END
				ELSE IF @IdAccountGroup = 526
				BEGIN
					SELECT @IdListing_ThirdParty = b.IdListing_Web
					FROM CRM_AffinityData.crm.IndBrokersG2_Endeca_Listings a
					INNER JOIN CRM_AffinityData.crm.IndBrokersG2_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
					WHERE IdMLS = @IdMLS
				END
				ELSE IF @IdAccountGroup = 170
				BEGIN
					SELECT @IdListing_ThirdParty = b.IdListing_Web
					FROM CRM_AffinityData.crm.CIRE_Endeca_Listings a
					INNER JOIN CRM_AffinityData.crm.CIRE_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
					WHERE IdMLS = @IdMLS
				END
				ELSE IF @IdAccountGroup = 680
				BEGIN
					SELECT @IdListing_ThirdParty = b.IdListing_Web
					FROM CRM_AffinityData.crm.CityHomes_Endeca_Listings a
					INNER JOIN CRM_AffinityData.crm.CityHomes_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
					WHERE IdMLS = @IdMLS
				END
				ELSE IF @IdAccountGroup IN (
						524
						,584
						,605
						,536
						)
				BEGIN
					SELECT @IdListing_ThirdParty = b.IdListing_Web
					FROM CRM_AffinityData.crm.IndBrokersG3_Endeca_Listings a
					INNER JOIN CRM_AffinityData.crm.IndBrokersG3_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
					WHERE IdMLS = @IdMLS
				END
				ELSE
				BEGIN
					SELECT @IdListing_ThirdParty = b.IdListing_Web
					FROM CRM_AffinityData.crm.IndBrokers_Endeca_Listings a
					INNER JOIN CRM_AffinityData.crm.IndBrokers_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
					WHERE IdMLS = @IdMLS
				END

				IF (ISNULL(@IdListing_ThirdParty, '') <> '')
				BEGIN
					SET @IdRecord = @IdListing_ThirdParty
				END
			END

			IF @LeadRecordAssociation = 0
			BEGIN
				--------------------------------------------    
				-- Record Lookup    
				--------------------------------------------    
				EXEC dbo.usp_Utility_AppendRecordLookup @IdRecord = @IdRecord
					,-- varchar(50)    
					@PropertyThumbnail = @PropertyThumbnail
					,-- varchar(4000)    
					@Title = @Title
					,-- varchar(4000)    
					@Channel = @Channel
					,@PropertyLink = @PropertyLink
					,@Address = @Address

				INSERT INTO LeadRecordAssociation (
					IdLead
					,IdRecord
					,RecordType
					,[Message]
					,ReferrerUrl
					,RequestDateTime
					,DateCreated
					,IdLogMPSEmail
					,AppointmentType
					,IdMLS
					,PropertyType
					,Bedroom
					,Bathroom
					,ListingPrice
					)
				VALUES (
					@IdLead
					,@IdRecord
					,@RecordType
					,@Message
					,@PropertyLink
					,@RequestDateTime
					,@DateCreated
					,@IdLogMPSEmail
					,@AppointmentType
					,@IdMLS
					,@PropertyType
					,@Bedroom
					,@Bathroom
					,@ListingPrice
					)
			END
			

			--IF (
			--		@IdAccountGroup = 526
			--		AND ISNULL(@IdLead, '') <> ''
			--		AND ISNULL(@ContactIdAgent, '') = ''
			--		AND (
			--			@IdLeadType IN (
			--				10
			--				,4100
			--				,4102
			--				,4107
			--				,4534
			--				,1020
			--				)
			--			OR @Title = 'Elliman.com - Thinking of Selling Lead'
			--			)
			--		)
   --        BEGIN

			--    UPDATE lead
			--	SET LeadFlag = 'Company Lead'
			--	WHERE Idlead = @IdLead
			--	AND ISNULL(LeadFlag,'') = '' 

			--    SELECT @IdContact = IdContact
			--	FROM Lead 
			--	WHERE IdLead =@IdLead
				
			----IF NOT EXISTS (
			----			SELECT TOP 1 1
			----			FROM ContactSecondaryOwners
			----			WHERE IdContact = @IdContact
			----			)
			----	BEGIN
			----		INSERT INTO ContactSecondaryOwners (
			----			IdContact
			----			,IdAppUser
			----			,IdAccountGroup
			----			,IdAccount
			----			,IdAgent
			----			,AssignmentType
			----			,AccountHierarchy
			----			,DateAssigned
			----			)
			----		SELECT @IdContact
			----			,8825
			----			,@IdAccountGroup
			----			,1
			----			,NULL
			----			,'city-realty'
			----			,'526/526/1'
			----			,GETDATE()
			----	END
				
			--END

			UPDATE Lead
			SET DateLastActive = Getdate()
			WHERE IdLead = @IdLead

			IF @IdAccountGroup = 526
				AND EXISTS (
					SELECT TOP 1 1
					FROM Lead
					WHERE IdLead = @IdLead
						AND LeadFlag = 'Company Lead'
					)
				AND EXISTS (
					SELECT TOP 1 1
					FROM Contact
					WHERE IdContact = @IdContact
						AND ISNULL(IdAgent, '') = ''
					)
				AND (
					@IdLeadType IN (
						10
						,4100
						,4102
						,4107
						,4534
						,1020
						)
					OR @Title = 'Elliman.com - Thinking of Selling Lead'
					)
			BEGIN
				IF NOT EXISTS (
						SELECT TOP 1 1
						FROM dbo.ContactTypes WITH (NOLOCK)
						WHERE IdContact = @IdContact
							AND IdContactType = 31
						)
					INSERT INTO ContactTypes (
						Idcontact
						,IdContactType
						)
					SELECT @IdContact
						,31
			END

			IF (
					@IdWebsite = 756
					AND ISNULL(@ContactIdAgent, '') = ''
					)
			BEGIN
				EXEC [usp_CRM_WFP_NewInquiryAndPortfolio_Notification] @IdLead = @Idlead, @IdEmailtemplate = 84137
			END

			--------------------------------------------    
			-- Send Notification    
			--------------------------------------------    
			IF @IdWebsite > 0
				AND NOT EXISTS (
					SELECT 1
					FROM dbo.Process_LeadRouting
					WHERE IdLead = @IdLead
					)
				AND @QueueNotification = 1
			BEGIN
				DECLARE @PrimaryPhone VARCHAR(500)

				SELECT @IdAgent = b.IdAgent
				FROM dbo.Lead a WITH (NOLOCK)
				INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
				WHERE a.IdLead = @IdLead

				SELECT @IdAdminUser = IdAgent
				FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
				WHERE IdAccount = @PrimaryAccount
					AND IdAccountGroup = @IdAccountGroup
					AND RecordType = 3
					AND DefaultContext = 1

				IF @IdAgent = ''
					SELECT @PrimaryPhone = ISNULL(PrimaryPhone, '')
					FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
					WHERE IdAccountGroup = @IdAccountGroup
						AND IdAgent = @IdAdminUser
						AND IdNotificationPreference & 2 = 2
						AND DefaultContext = 1
				ELSE
					SELECT @PrimaryPhone = CASE 
							WHEN IdNotificationPreference & 2 = 2
								AND ISNULL(PrimaryPhone, '') <> ''
								THEN PrimaryPhone
							WHEN IdNotificationPreference & 2 = 2
								AND ISNULL(ca.AgentPhoneMobile, '') <> ''
								THEN ca.AgentPhoneMobile
							WHEN IdNotificationPreference & 2 = 2
								AND ISNULL(ca.AgentPhonePrimary, '') <> ''
								THEN ca.AgentPhonePrimary
							ELSE ''
							END
					FROM dbo.vw_AppUser_AppUserContexts vaa WITH (NOLOCK)
					INNER JOIN Cache_Agent ca WITH (NOLOCK) ON vaa.IdAccountGroup = ca.IdAccountGroup
						AND vaa.IdAgent = ca.IdAgent
					WHERE vaa.IdAccountGroup = @IdAccountGroup
						AND vaa.IdAgent = @IdAgent
						AND DefaultContext = 1

				SELECT @IdNotificationPreference = ISNULL(IdNotificationPreference, 0)
				FROM dbo.Configuration_Feature a WITH (NOLOCK)
				WHERE (
						a.IdAccount = @PrimaryAccount
						OR (
							a.IdAccount = 0
							AND @PrimaryAccountSetup = 'N'
							)
						--OR (
						--	1 = CASE WHEN @IdAccountGroup = 876 THEN 1 END )
						)
					AND a.IdAccountGroup = @IdAccountGroup

				IF @IdAccountGroup = 526
					AND @RecordType = 1
					AND ISNULL(@ContactIdAgent, '') <> ''
					SET @IdNotificationPreference = 0

				-- Special logic to trigger Xcelerate lead notifiaction for leads generated on Warren Lewis / SIR Corp site    
				IF @PrimaryAccount = 2188
					AND @IdAccountGroup = 10
					AND @IdLeadType = 10
				BEGIN
					SET @IdNotificationPreference = 2
				END

				-- Special logic to trigger Xcelerate lead notification for leads generated on Deckerbullock Property Website    
				IF @PrimaryAccount = 83246
					AND @IdAccountGroup = 10
					AND @IdRecord LIKE 'PropertySubmission-l-%'
				BEGIN
					SET @IdNotificationPreference = 2
				END

				-- Special logic for Zillow ZTC leads    
				-- Exculding Kuper SIR -- LIVE for Lead Routing -- Added by Brian on 5/26/2016    
				IF @IdLeadType = 36
					AND @PrimaryAccount NOT IN (601)
					SET @IdNotificationPreference = 0

				IF @PrimaryAccount = 1145
					AND ISNULL(@ContactIdAgent, '') <> ''
					SET @IdNotificationPreference = 0

				IF @IdAccountGroup = 10
					AND @PrimaryAccount = 83246
					SET @IdNotificationPreference = 3

				-- Only send email notification if no lead routing is activated.    
				IF @IdNotificationPreference & 2 > 0
					AND @EnableRouting <> 'Y'
				BEGIN
					DECLARE @IdNotificationType INT

					-- 20 for new lead aggregated    
					IF @IdAccountGroup = 680
						AND @RecordType = 2
						SET @IdNotificationType = 26
					ELSE IF @IdAccountGroup = 526
						AND ISNULL(@ContactIdAgent, '') <> ''
						AND @IdLeadType IN (
							25
							,27
							,35
							)
						SET @IdNotificationType = 26
					ELSE
						SET @IdNotificationType = 20

					IF EXISTS (
							SELECT 1
							FROM Configuration_Website_Settings
							WHERE IdWebsite = @IdWebsite
								AND LeadNotificationForNonRegisteredAgents = 1
							)
						OR EXISTS (
							SELECT 1
							FROM dbo.vw_AppUser_AppUserContexts
							WHERE IdAccountGroup = @IdAccountGroup
								AND IdAgent = @ContactIdAgent
								AND Active = 'Y'
								AND DefaultContext = 1
							)
						SET @EnableLeadNotification = 1

					IF NOT EXISTS (
							SELECT TOP 1 1
							FROM dbo.vw_AppUser_AppUserContexts
							WHERE IdAgent = @ContactIdAgent
								AND IdNotificationPreference IN (
									0
									,2
									)
								AND DefaultContext = 1
							)
						AND @EnableLeadNotification = 1
					BEGIN
						IF NOT EXISTS (
								SELECT TOP 1 1
								FROM [Configuration_UnsubscribedNotifications]
								WHERE (
										IdAppuser = @IdAppUser
										OR IdAgent = @ContactIdAgent
										)
									AND IdNotificationType = @IdNotificationType
								)
						BEGIN
							--Send Email Notification    
							INSERT INTO dbo.Queue_EmailNotification (
								IdNotificationType
								,IdLead
								,IdShowingEvent
								,IdListingAgent
								,Comments
								,ProcessStatus
								,IdAppuser
								)
							SELECT IdNotificationType = @IdNotificationType
								,IdLead = @IdLead
								,IdShowingEvent = NULL
								,IdListingAgent = NULL
								,Comments = 'Automated lead aggregation.'
								,ProcessStatus = (
									SELECT IdEmailProcessStatus
									FROM Configuration_EmailProcessStatus
									WHERE [NAME] = 'ReadyToProcess'
									)
								,@IdAppuser

							DECLARE @IdNotificationEmail INT = SCOPE_IDENTITY();

							EXEC usp_CRM_Redis_AddNotification @IdNotificationEmail
						END
					END

					IF @PrimaryPhone <> ''
					BEGIN
						DECLARE @ActionUrl AS VARCHAR(2000)
							,@SMSBody VARCHAR(max)
							,@SMSAgentName VARCHAR(200) = NULL

						SELECT @SMSAgentName = AgentNameFirst
						FROM Cache_Agent
						WHERE IdAccountGroup = @IdAccountGroup
							AND IdAgent = @ContactIdAgent

						SET @SMSBody = '[New Lead] ' + @Name + ' / ' + @Email + ' / ' + @Phone

						SELECT @ActionUrl = CASE 
								WHEN WebsiteUrl IS NULL
									THEN ''
								ELSE 'http://' + WebsiteUrl + '/ContactDetail/' + CONVERT(VARCHAR, @IdContact)
								END
						FROM dbo.Configuration_AccountGroupCRMUrlAssociation WITH (NOLOCK)
						WHERE IdAccountGroup = @IdAccountGroup
							AND (
								IdAccount = @PrimaryAccount
								OR IdAccount = 0
								)

						INSERT INTO dbo.Queue_SMSNotification (
							IdNotificationType
							,IdAccountGroup
							,IdAccount
							,ToPhoneNumbers
							,Body
							,Attachments
							,ProcessStatus
							)
						VALUES (
							@IdNotificationType
							,-- IdNotificationType - int    
							@IdAccountGroup
							,-- IdAccountGroup - int    
							@IdAccount
							,-- IdAccount - int    
							@PrimaryPhone
							,-- ToPhoneNumbers - varchar(max)    
							@SMSBody
							,@ActionUrl
							,-- Attachments - varchar(max)    
							0 -- ProcessStatus - int    
							)
					END

					INSERT INTO dbo.Queue_MobileNotification (
						IdLead
						,IdUser
						,IdMobileNotificationType
						,ProcessStatus
						,DateCreated
						)
					SELECT IdLead = @IdLead
						,IdUser = ISNULL(NULLIF(@IdAgent, ''), @IdAdminUser)
						,IdMobileNotificationType = CASE 
							WHEN ISNULL(@IdAgent, '') <> ''
								THEN 1 --Lead assigned to agent    
							ELSE 3
							END
						,--Lead require manual assign    
						ProcessStatus = 0
						,DateCreated = GETDATE()
					WHERE EXISTS (
							SELECT *
							FROM dbo.Mobile_PushNotificationRegistration WITH (NOLOCK)
							WHERE IdAccountGroup = @IdAccountGroup
								AND IdAccount = (
									CASE 
										WHEN ISNULL(@IdAgent, '') <> ''
											THEN @IdAccount
										ELSE @PrimaryAccount
										END
									)
								AND IdUser = ISNULL(NULLIF(@IdAgent, ''), @IdAdminUser)
							)
				END
			END

			IF (
					@EnableNewLeadContacttype = 0
					AND (
						@Channel = 'Sales'
						OR ISNULL(@Channel, '') = ''
						)
					AND @IdContactType IS NULL
					AND @Title <> 'Elliman.com - Thinking of Selling Lead'
					)
			BEGIN
				IF (@IdWebsite = 876)
				BEGIN
					SELECT @IdContactType = IdContactType
					FROM dbo.Contact_ContactTypes
					WHERE NAME = 'Other' AND @IdRecord like '%-l-%'
				END
				ELSE
				BEGIN
					SELECT @IdContactType = IdContactType
					FROM dbo.Contact_ContactTypes
					WHERE NAME = 'Residential Buyer' AND @IdRecord like '%-l-%'
				END

				IF NOT EXISTS (
						SELECT 1
						FROM dbo.ContactTypes WITH (NOLOCK)
						WHERE IdContact = @IdContact
							AND IdContactType = @IdContactType
						)
					INSERT INTO ContactTypes (
						Idcontact
						,IdContactType
						)
					SELECT @IdContact
						,@IdContactType
			END

			IF (
					@EnableNewLeadContacttype = 0
					AND @Channel = 'Rentals'
					)
			BEGIN
				SELECT @IdContactType = IdContactType
				FROM dbo.Contact_ContactTypes
				WHERE NAME = 'Renter'

				IF NOT EXISTS (
						SELECT 1
						FROM dbo.ContactTypes WITH (NOLOCK)
						WHERE IdContact = @IdContact
							AND IdContactType = @IdContactType
						)
					INSERT INTO ContactTypes (
						Idcontact
						,IdContactType
						)
					SELECT @IdContact
						,@IdContactType
			END

			COMMIT TRANSACTION
		END
		ELSE
		BEGIN
			UPDATE SaveLead_Log
			SET IsInValid = 1
			WHERE Id = @SaveLeadIdLog
		END

		IF @IdAccountGroup IS NOT NULL
			AND @PrimaryAccount IS NOT NULL
			AND ISNULL(@IsSpam, 0) <> 1
		BEGIN
			-------------------------------------------------------------------------------------------------------------------------    
			-- Sync in ContactChangeLogs    
			-------------------------------------------------------------------------------------------------------------------------    
			INSERT INTO ContactChangeLogs (
				IdContact
				,[Action]
				,[Source]
				)
			SELECT TOP 1 IdContact
				,'insert'
				,'mailparser::usp_CRM_SaveLead'
			FROM Lead
			WHERE IdLead = @IdLead

			DECLARE @ListingType VARCHAR(30)

			SET @ListingType = CASE 
					WHEN @Channel = 'Sales'
						THEN 'Sales'
					ELSE 'Rental'
					END

			EXEC [AutoImportContactProfiles] @IdContact = @IdContact
				,@IdListing = @IdRecord
				,@PriceMaxRange = @ListingPrice
				,@ListingType = @ListingType
				,@BedRooms = @BedRooms
				,@BathRooms = @BathRooms
				,@InteriorSizeMax = @SqFeetInterior
		END
	END TRY

	BEGIN CATCH
		INSERT INTO Queue_Email (
			FromAddress
			,ReplyToAddress
			,ToAddress
			,CCAddress
			,BCCAddress
			,[Subject]
			,Body
			,Headers
			,Attachments
			,DateCreated
			,IdSMTPConfig
			,IsPriority
			)
		VALUES (
			'gts.xcelerate@gmail.com'
			,''
			,'CRM_DB_Team@Gabriels.net'
			,''
			,''
			,'Lead Incoming Failed'
			,Convert(VARCHAR, @SaveLeadIdLog) + ' ' + ISNULL(ERROR_MESSAGE(), '')
			,''
			,''
			,GETDATE()
			,100
			,1
			)
	END CATCH

	-------------------------------------------------------------------------------------------------------------------------    
	-- Get IdLead    
	-------------------------------------------------------------------------------------------------------------------------    
	SELECT ISNULL(@IdLead, 0) AS Result

	UPDATE SaveLead_Log
	SET IdLead = @Idlead
	WHERE Id = @SaveLeadIdLog
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SaveLead
	TO [crm]