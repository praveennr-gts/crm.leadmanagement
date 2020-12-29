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

	SET @DateCreated = ISNULL(@DateCreated, GETDATE())
	SET @ProcessingTitle = @Title
	SET @Email = REPLACE(@Email, '*', '')

	--https://workflow.gabriels.net/browse/CORENYC-92
	IF @IdWebsite = 562
		AND @IdLeadType = (
			SELECT IdLeadType
			FROM Configuration_LeadTypes 
			WHERE [Key] = 'web'
			)
	BEGIN
		SET @IdLeadType = (
				SELECT IdLeadType
				FROM Configuration_LeadTypes
				WHERE [Key] = 'core-website'
				)
	END

	IF @IsFromMobileApp = 1
		SET @IdLeadType = (
				SELECT IdLeadType
				FROM Configuration_LeadTypes
				WHERE [Key] = 'affinity-mobile-app'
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

	SET @SaveLeadIdLog = SCOPE_IDENTITY()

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
				INNER JOIN Configuration_Website_LeadTypes b
				ON a.IdLeadType = b.IdLeadType
				WHERE b.Name = 'StreetEasy' AND b.IdWebsite = 0
				)
	END TRY

	BEGIN CATCH
		SELECT 0 AS IdLead;

		UPDATE SaveLead_Log
		SET IsDuplicate = 1
		WHERE Id = @SaveLeadIdLog

		RETURN
	END CATCH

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
		ELSE IF @IdAccountGroup = 279
		BEGIN
			SELECT @ContactIdAgent = IdAgent
			FROM ext.vw_SIRAffG1_Agents
			WHERE AgentEmail1 = @BrokerEmail
				AND IdAccountGroup = @IdAccountGroup
		END
		ELSE IF @IdAccountGroup = 618
		BEGIN
			SELECT @ContactIdAgent = IdAgent
			FROM ext.vw_NYPortal_Agents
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
			@IdAccount = 0
			OR @PrimaryAccountSetup = 'N'
			)
		SELECT @IdAccount = IdAccount
		FROM Cache_Agent WITH (NOLOCK)
		WHERE IdAgent = @ContactIdAgent

	-------------------------------------------------------------------------------------------------------------------------
	-- Get IdAccountGroup
	-------------------------------------------------------------------------------------------------------------------------
	IF @IdWebsite = 180 -- Special Rule for SIR Corp -- Added on 8/5/2015
	BEGIN
		SELECT TOP 1 @IdAccountGroup = IdAccountGroup
			,@PrimaryAccount = IdAccountPrimary
		FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
		WHERE (
				IdAccountGroup = 10
				OR IdAccountGroup = 279
				)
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

	----------------
	-- CLM-8871
	----------------
	IF @IdWebsite = 526
	BEGIN
		SELECT @PrimaryAccount = IdAccountPrimary
		FROM Configuration_WebsitePrimaryAccount
		WHERE IdWebsite = @IdWebsite
	END

	-------------------------------------------------------------------------------------------------------------------------
	-- Block Spammers
	-------------------------------------------------------------------------------------------------------------------------
	--Check against spam rules
	EXEC @IsSpam = usp_CRM_CheckSpamRules @IdAccountGroup = @IdAccountGroup
		,@IdAccount = @PrimaryAccount
		,@Email = @Email

	----Willoughby Realty Email Block
	IF (
			@PrimaryAccount = 484
			AND @IdAccountGroup = 483
			AND (
				@Message LIKE '%Huey.whittle@jarcraft.com%'
				OR @Message LIKE '%Ashley.sofiano@animasconsolidatedditch.com%'
				OR @Message LIKE '%Shirley.fingerhuth@ccispm.com%'
				)
			)
		SET @IsSpam = 1

	-----Decker Bullock Email Domains Block
	IF (
			@PrimaryAccount = 83246
			AND @IdAccountGroup = 10
			AND (
				@Email LIKE '%@rbwarehouses.com'
				OR @Email LIKE '%@oakleys.store'
				OR @Email LIKE '%@oakleywarehouses.com'
				OR @Email LIKE '%@raybanwarehouses.com'
				OR @Email LIKE '%@oakleyfashions.com'
				OR @Email LIKE '%@rbfashionvip.com'
				OR @Email LIKE '%@results.biz'
				OR @Email LIKE '%@LogoX.co.uk'
				OR @Email LIKE '%@davisonlineconsultancy.com'
				OR @Email LIKE '%@local-advantage.net'
				OR @Email LIKE '%@realwebconsulting.online'
				OR @Email LIKE '%@ampleagency.online'
				OR @Email LIKE '%@keepwinning.online'
				OR @Email LIKE '%@nationalpremier.online'
				OR @Email LIKE '%@themarketingconsultants.online'
				OR @Email LIKE '%@apexmarketingpartners.online'
				OR @Email LIKE '%@webmailsvcs.com'
				OR @Email LIKE '%@onlinestatement.pw'
				OR @Email LIKE '%@powerstrategies.site'
				OR @Email LIKE '%@giantagency.site'
				OR @Email LIKE '%@bigagency.website'
				OR @Email LIKE '%@superagency.website'
				OR @Email LIKE '%@hjfcreative.site'
				OR @Email LIKE '%@merchantcashstar.com'
				OR @Email LIKE '%@businessassist.website'
				OR @Email LIKE '%@blazingbusiness.website'
				OR @Email LIKE '%@seobusinesses.com'
				OR @Email LIKE '%@executivemarketing.site'
				OR @Email LIKE '%.online'
				OR @Email LIKE '%@powersite.club'
				OR @Email LIKE '%@mistermarketing.site'
				OR @Email LIKE '%@powerpartners.website'
				OR @Email LIKE '%.website'
				OR @Email LIKE '%.site'
				OR @Email LIKE '%.club'
				OR @Email LIKE '%.top'
				OR @Email LIKE '%.win'
				OR @Email LIKE '%expertrankagency.pw'
				OR @Email LIKE '%bubblesearchpartners.us'
				OR @Email LIKE '%.pro'
				OR @Email LIKE '%.info'
				OR @Email LIKE '%.us'
				OR @Email LIKE '%@thefirstpageplan.com'
				)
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
		SELECT @IdLead AS Result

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

			--IF @IdAccountGroup=10 AND @PrimaryAccount=1145
			--Begin
			--Select @ContactIdAgent=ISNULL(AppUserIdAgent,@ContactIdAgent)
			--FROM Configuration_LeadIncomingAgentIdReassign
			--WHERE IdAccountGroup=@IdAccountGroup AND IdAccount=@PrimaryAccount
			--AND IdAgent=@ContactIdAgent
			--END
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

			--IF @PrimaryAccount = 724 AND @IdAccountGroup = 10 AND ISNULL(@ContactIdAgent, '') NOT IN('724-4015335','724-4014606')
			--BEGIN
			--	COMMIT TRAN
			--	RETURN
			--END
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

			--IF @IdAccountGroup = 526
			--BEGIN
			--	COMMIT TRAN
			--	RETURN
			--END
			-- https://workflow.gabriels.net/browse/SIRLIST-75
			---Malta SIR Change, assigning leads to admin
			--- MCR BAHAMAS, Assigning deactivated agents leads to admin
			--- ABA - Non ABA MLS route -- CLM-7983
			---GroupOne Change, assigning leads to admin
			-----------------------------------------------------------
			---Kuper SIR Change, assigning leads to admin
			--IF @IdAccountGroup=10 AND @PrimaryAccount=874 AND @RecordType<>2
			--SET @ContactIdAgent=''
			----https://workflow.gabriels.net/browse/CLM-3480
			----St.Martin SIR - Lesley Reed Accounts
			----DESATNICK --- RENTAL REQUEST -- LeadType
			-----Peace SIR Zillow (ZTC) routing
			SELECT @IdChannel = IdChannel
			FROM Configuration_Channel
			WHERE [Name] = @Channel
				OR [Name] = 'All'
			ORDER BY IdChannel DESC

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

			--------------------------------------------
			IF @IdAccountGroup = 581
			BEGIN
				SET @Id = (
						SELECT TOP 1 1
						FROM [ext].[vw_IndBrokers_Endeca_ListingsByIdWebsite_Custom] WITH (NOLOCK)
						WHERE IdWebsite = @IdWebsite
							AND IdListing_web = @IdRecord
						)

				IF @id = 1
					AND ISNULL(@ContactIdAgent, '') = ''
				BEGIN
					DECLARE @Neighborhood VARCHAR(500)

					SET @Neighborhood = (
							SELECT AddrNeighborhood_Custom
							FROM [ext].[vw_IndBrokers_Endeca_ListingsByIdWebsite_Custom] WITH (NOLOCK)
							WHERE IdWebsite = @IdWebsite
								AND IdListing_web = @IdRecord
							)

					SELECT @ContactIdAgent = ISNULL(ProcessingIdAgent, @ContactIdAgent)
						,@PrimaryAccount = ISNULL(IdAccountPrimary, @PrimaryAccount)
						,@QueueNotification = ISNULL(QueueNotification, @QueueNotification)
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
						AND @Neighborhood LIKE '%' + [Location] + '%'
				END
			END

			---J.J. Elek Lead Status change for directly contacted agent
			IF @IdWebsite = 504
				AND @RecordType = 2
				SET @IdContactStatus = 40

			--------------------------------------------
			---Set United Kingdom Sotheby's International Realty default lead status to searching
			IF @IdAccountGroup = 10
				AND @PrimaryAccount = 691
				SET @IdContactStatus = 600

			------------------------------------------------------------
			--Assigning Contact Group as Lead for Terrace SIR
			------------------------------------------------------------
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
					OR IdAccount IN (0,1,170)
				)
				AND Name = 'WebsiteInquiry'

			-----------------------------------------------------------
			---https://workflow.gabriels.net/browse/CLM-2494(Lead Flag)
			------------------------------------------------------------
			IF @IdAccountgroup = 10
				AND @PrimaryAccount = 874
				AND @IdLeadType IN (
					35
					,30
					,25
					,1650
					,10
					)
				AND @RecordType = 1
			BEGIN
				SET @LeadFlag = 'Company Lead'
			END

			--Removed the below condition on 03-22-2017 based on Mina request
			--https://workflow.gabriels.net/browse/SIRLIST-263
			--List SIR lead routing logic change for 3 Members
			--If @PrimaryAccount = 601 AND @IdAccountgroup = 10 AND @ContactIdAgent IN ('601-4041248','601-4041262')
			--SET @ContactIdAgent= '601-4041249'
			------------------------------------------------------------
			---https://workflow.gabriels.net/browse/CLM-4014(LeadFlag)
			------------------------------------------------------------
			IF @IdAccountgroup = 567
				AND @IdAccount = 585
				AND @RecordType = 1
			BEGIN
				SET @LeadFlag = 'International Sales'
			END

			----BHHSNJ Assign IdAgent for lead when the @ContactIdAgent is returned as NULL for the enquires made in PAW site.
			IF @IdAccountGroup = 514
				AND ISNULL(@ContactIdAgent, '') = ''
				SELECT @ContactIdAgent = IdAgent
				FROM dbo.Cache_Agent WITH (NOLOCK)
				WHERE IdAccountGroup = 514
					AND @SEOUrl LIKE CASE 
						WHEN AgentUrl LIKE 'http://%'
							THEN '%' + AgentUrl + '%'
						ELSE '%http://' + AgentUrl + '.bhhsnj.com%'
						END

			---Soleil Agent Website Inquiry Check
			IF @IdAccountGroup = 10
				AND @PrimaryAccount = 724
				IF EXISTS (
						SELECT 1
						FROM dbo.Cache_Agent WITH (NOLOCK)
						WHERE IdWebsite = 453
							AND @SEOUrl LIKE CASE 
								WHEN AgentUrl LIKE 'http://%'
									THEN '%' + AgentUrl + '%'
								ELSE '%http://' + AgentUrl + '.soleilsir.com%'
								END
						)
				BEGIN
					SELECT @ContactIdAgent = IdAgent
					FROM dbo.Cache_Agent WITH (NOLOCK)
					WHERE IdWebsite = 453
						AND @SEOUrl LIKE CASE 
							WHEN AgentUrl LIKE 'http://%'
								THEN '%' + AgentUrl + '%'
							ELSE '%http://' + AgentUrl + '.soleilsir.com%'
							END

					SET @AgentWebsiteInquiry = 'Y'
				END

			--IF @IdAccountgroup = 10 AND @PrimaryAccount = 874
			--IF @RecordType = 1 AND ISNULL(@ContactIdAgent,'') <> '' AND @LeadFlag = 'Company Lead'
			--IF @ContactIdAgent<>'874-4001380'-----https://workflow.gabriels.net/browse/KUPER-323(No routing for agent Robert Dullnig leads)
			--BEGIN
			--	SET @EnableRouting = 'Y'
			--	SET @ProcessingTitle = @ContactIdAgent----For routing the lead to the assigned agent
			--	SET @ContactIdAgent= ''----Unassigning the lead before routing
			--END
			--IF @IdAccountgroup = 493 AND @PrimaryAccount = 495
			--SET @ContactIdAgent = ''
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
							AND @PrimaryAccount IN (
								4039
								,4246
								,684
								)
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

			-----Peace SIR AND GGSIR Multiple Inquiry Check
			IF ISNULL(@IdLead, '') <> ''
				AND (
					@PrimaryAccount IN (
						82809
						,517
						,3001
						,689
						,83246
						)
					OR @IdAccountGroup IN (
						526
						,562
						)
					)
			BEGIN
				IF EXISTS (
						SELECT 1
						FROM dbo.LeadRecordAssociation WITH (NOLOCK)
						WHERE IdLead = @IdLead
							AND IdRecord = @IdRecord
							AND RecordType = @RecordType
							AND [Message] = @Message
							AND ReferrerUrl = @SEOUrl
						)
				BEGIN
					SELECT @IdLead AS Result

					UPDATE SaveLead_Log
					SET IsDuplicate = 1
					WHERE Id = @SaveLeadIdLog

					COMMIT TRANSACTION

					RETURN
				END
						----StreetEasy - Multiple Inquiry Check
						--IF @IdLeadType = 27
						--BEGIN
						--	IF EXISTS (
						--			SELECT TOP 1 1
						--			FROM dbo.LeadRecordAssociation WITH (NOLOCK)
						--			WHERE IdLead = @IdLead
						--				--AND CAST(REPLACE(@IdRecord,'StreetEasy-l-','') AS BIGINT) between CAST(REPLACE(IdRecord,'StreetEasy-l-','') AS BIGINT)-10 AND CAST(REPLACE(IdRecord,'StreetEasy-l-','') AS BIGINT)+10
						--				AND RecordType = @RecordType
						--				AND [Message] = @Message
						--				AND DATEDIFF(ss, DateCreated, GETDATE()) <= 10
						--			)
						--	BEGIN
						--		SELECT @IdLead AS Result
						--		RETURN
						--	END
						--END
						--IF @IdWebsite = 562
						--BEGIN
						--	IF EXISTS (
						--			SELECT TOP 1 1
						--			FROM dbo.LeadRecordAssociation WITH (NOLOCK)
						--			WHERE IdLead = @IdLead
						--				AND ReferrerUrl = @SEOUrl
						--				AND DATEDIFF(ss, DateCreated, GETDATE()) < 5
						--			)
						--	BEGIN
						--		SELECT @IdLead AS Result
						--		RETURN
						--	END
						--END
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

				--Kuper Routing check
				IF @IdAccountgroup = 10
					AND @PrimaryAccount = 874
					IF @RecordType = 1
						AND ISNULL(@ContactIdAgent, '') <> ''
						AND @LeadFlag = 'Company Lead'
						IF @ContactIdAgent <> '874-4001380' -----https://workflow.gabriels.net/browse/KUPER-323(No routing for agent Robert Dullnig leads)
						BEGIN
							SET @EnableRouting = 'Y'
							SET @ProcessingTitle = @ContactIdAgent ----For routing the lead to the assigned agent
							SET @ContactIdAgent = '' ----Unassigning the lead before routing
						END

				IF @IdAccountgroup = 10
					AND @PrimaryAccount = 916
				BEGIN
					SET @EnableRouting = 'N'
					SET @ProcessingTitle = @ContactIdAgent ----For routing the lead to the assigned agent
					SET @ContactIdAgent = '' ----Unassigning the lead before routing
				END

				--------------------------------------------
				-- Luann's Special Logic for Willoughby Realty
				--------------------------------------------
				-- IdAgent = '484-500046' -- Luann
				IF @IdWebsite = 483
					AND EXISTS (
						SELECT *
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
						AND @IdLeadType IN (
							10
							,4100
							,4102
							,4107
							,4534
							,1020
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
								AND @IdLeadType <> 1020
								)
							)
						AND @ListingPrice <= 5000
						SET @RoutingType = 'Rental'
					ELSE
						SET @RoutingType = 'Manager'

					IF ISNULL(@ContactIdAgent, '') = ''
						SET @LeadFlag = 'Company Lead'
				END

				IF ISNULL(@Name, '') <> ''
				BEGIN
					SET @Name = LTRIM(RTRIM(@Name))
					SET @FirstName = left(@Name, len(@Name) - CHARINDEX(' ', REVERSE(@Name)))
					SET @LastName = substring(@Name, len(@Name) - CHARINDEX(' ', REVERSE(@Name)) + 2, len(@Name))
				END

				IF (ISNULL(@IdMLS,'') <> '')
				BEGIN
				SET @IdListing_ThirdParty = (SELECT TOP 1 CAST(IdWebsite as VARCHAR)+'-'+REPLACE(Substring(IdListing,charindex('-l-',IdListing),LEN(IdListing)),'-l-','') 
				FROM [vw_ALL_Endeca_Listings] WITH(NOLOCK) WHERE IdMLS = @IdMLS and IdWebsite IN(SELECT ClientIdwebsite FROM Cache_ParentAccounts WHERE Idwebsite = @ClientIdWebsite OR ClientIdwebsite = @ClientIdWebsite))

					IF (ISNULL(@IdListing_ThirdParty,'')<> '')
					BEGIN
						SET @IdRecord = @IdListing_ThirdParty
					END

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

				--ISNULL(@Tag,'')
				SET @IdContact = SCOPE_IDENTITY()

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

				IF EXISTS (
						SELECT TOP 1 1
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
										)
									)
								)
						)
				BEGIN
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
									)
								)
							)

					IF @IdLeadType = 1020
					BEGIN
						SET @IdContactType = 9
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
							AND IdChannel IS NULL
							AND AgentAssociation = 0
						)
					SET @EnableNewLeadContacttype = 1

				IF @IdContactType = 9
				BEGIN
					INSERT INTO SellerPreference (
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
					)
				VALUES (
					@IdLead
					,@IdRecord
					,@RecordType
					,@Message
					,@SEOUrl
					,@RequestDateTime
					,@DateCreated
					,@IdLogMPSEmail
					,@AppointmentType
					,@IdMLS
					)

				SET @LeadRecordAssociation = 1

				--------------------------------------------
				-- Lead Routing
				--------------------------------------------
				IF @RoutingActive = 'Y'
					AND ISNULL(@ContactIdAgent, '') = '' --Only Route For MLS Leads or Leads Unassigned.
				BEGIN
					SET @EnableRouting = 'Y'
				END

				IF @IdWebsite = 514
					AND @IdLeadType IN (
						10
						,2420
						)
					AND ISNULL(@ContactIdAgent, '') = '' -- IDX Lead From Website or National
					-- Auto append "Company Lead" flag if IDX lead is generated on BHHSNJ website
				BEGIN
					SET @LeadFlag = 'Company Lead' -- Trigger Auto Responder Notification

					UPDATE dbo.Lead
					SET LeadFlag = @LeadFlag
						,IdLeadType = CASE 
							WHEN @IdLeadType = 10
								THEN 2410
							ELSE IdLeadType
							END ---https://workflow.gabriels.net/browse/CLM-2314, Lead Type change as per client request
					WHERE IdLead = @IdLead
				END

				---BHHSNJ Company Lead Routing Check
				IF @IdAccountGroup = 514
					AND ISNULL(@LeadFlag, '') <> 'Company Lead'
					SET @EnableRouting = 'N'

				-----Kurfis Lead Routing Check
				IF @IdAccountgroup = 10
				  AND @PrimaryAccount = 749
				  AND @ListingPrice >=1000000
				  SET @EnableRouting = 'N'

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
						,@SEOUrl = @SEOUrl
						----------------------------------------------
						---- Get Email Template
						----------------------------------------------
						--SELECT
						--	@IdEmailTemplate = a.IdEmailTemplate,
						--	@EventName = b.Name
						--FROM dbo.EventTemplateAssociation a WITH(NOLOCK)
						--	INNER JOIN dbo.EventType b WITH(NOLOCK)
						--		ON a.IdEventType = b.IdEventType
						--	INNER JOIN dbo.EmailTemplate c WITH(NOLOCK)
						--		ON a.IdEmailTemplate = c.IdEmailTemplate
						--WHERE a.IdEventType = 10 -- New Web Lead
						--	AND(a.IdAccount = @PrimaryAccount OR a.IdAccount=0)
						--	AND a.IdAccountGroup = @IdAccountGroup
						--IF @IdEmailTemplate IS NOT NULL AND (@LeadFlag = 'Company Lead'  OR @PrimaryAccount=905 )
						--	BEGIN
						--		--------------------------------------------
						--		-- Email Template Details
						--		--------------------------------------------
						--		SELECT
						--			@Subject = [Subject],
						--			@Body = Body,
						--			@DefaultCC = DefaultCC,
						--			@DefaultBCC = DefaultBCC
						--		FROM dbo.EmailTemplate WITH(NOLOCK)
						--		WHERE IdEmailTemplate = @IdEmailTemplate
						--		SET @ActivityComments = '[Event Template] - ' + @EventName
						--		--------------------------------------------
						--		-- Create Campaign
						--		--------------------------------------------
						--		INSERT INTO Campaign
						--		(
						--			Name, IdLead, Active, DateCreated, CreatedBy, IdCampaignType
						--		)
						--		VALUES
						--		(
						--			ISNULL('[' + @Name + '] ','') + @EventName,		--Name
						--			@IdLead,										--IdLead
						--			'Y',											--Active
						--			GETDATE(),										--DateCreated
						--			'CRM Auto Create',								--CreatedBy
						--			100												--IdCampaignType: New Lead Email Validation Type
						--		)
						--		SET @IdCampaign = SCOPE_IDENTITY()
						--		SELECT @AuthenticationToken = AuthenticationToken
						--		FROM dbo.AppUser WITH(NOLOCK)
						--		WHERE (IdAccount = @PrimaryAccount AND IdAccountGroup = @IdAccountGroup AND RecordType = 3)
						--		OR (IdAccount = 0 AND IdAccountGroup =  @IdAccountGroup AND RecordType = 4)
						--		IF @IdAccountGroup=567
						--		SET @AuthenticationToken='8D956F87-7072-4345-A768-89C962CC58F9'
						--		EXEC dbo.usp_Utility_PushDripCampaignQueue
						--			@IdContacts = @IdContact, -- varchar(max)
						--			@IdStatusGroups = '', -- varchar(max)
						--			@IdContactGroups = '', -- varchar(max)
						--			@IdTagGroups = '', -- varchar(max)
						--			@IdLeadTypeGroups = '', -- varchar(max)
						--			@IncludeChildrenContactsOnly = 'N', -- char(1)
						--			@AuthenticationToken = @AuthenticationToken, -- varchar(500)
						--			@IdCampaign = @IdCampaign, --Identity of Campaign , -- int
						--			@ActivityComments = @ActivityComments, -- varchar(max)
						--			@Subject = @Subject, -- varchar(200)
						--			@Body = @Body, -- varchar(max)
						--			@CCAddress = @DefaultCC, -- varchar(4000)
						--			@BCCAddress = 'praveen@gabriels.net' -- varchar(4000)
						--	END
				END
						--------------------------------------------
						---- Update Signatures (Contact)
						----------------------------------------------
						--IF (@IdContact > 0)
						--	BEGIN
						--		--Update four related signatures (Contact + Agent, Contact + No Agent)
						--		SET @IdAccountGroupList = CONVERT(VARCHAR,@IdAccountGroup) + '^' + CONVERT(VARCHAR,@IdAccountGroup)
						--		SET @IdAccountList = CONVERT(VARCHAR,@PrimaryAccount) + '^' + CONVERT(VARCHAR,@PrimaryAccount)
						--		SET @IdAgentList = ISNULL(@ContactIdAgent,'') + '^'
						--		SET @IdCacheTypeList = '200^200'
						--		SET @SignatureList = CONVERT(VARCHAR(100),NEWID()) + '^' + CONVERT(VARCHAR(100),NEWID())
						--		EXEC usp_Utility_UpdateCacheSignatureList
						--				@IdAccountGroupList = @IdAccountGroupList,
						--				@IdAccountList = @IdAccountList,
						--				@IdAgentList = @IdAgentList,
						--				@IdCacheTypeList = @IdCacheTypeList,
						--				@SignatureList = @SignatureList
						--	END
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
				--	1) Lead is in List SIR
				--	2) Existing Lead is assigned to an agent. New Lead is submitted with an agent. The two agents don't match.
				--	3) Existing Lead hasn't seen activity in 3 months or more.
				--	4) Lead Inquiry is type "Agent"
				IF (
						@IdAccountGroup = 10
						AND @PrimaryAccount = 601
						AND @RecordType = 2
						AND ISNULL(@ContactIdAgent, '') NOT IN (
							''
							,'601-4033534'
							)
						AND EXISTS (
							SELECT *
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
						,@ShouldNotifyAgentByEmail = 'Y'
				END

				IF @IdWebsite = 529
				BEGIN
					SELECT @IdContact = IdContact
					FROM Lead WITH (NOLOCK)
					WHERE IdLead = @IdLead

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
						,@SEOUrl = @SEOUrl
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

			DELETE CT
			FROM ContactTypes CT
			INNER JOIN Configuration_MyPortfolioUsers CP ON CT.IdContactType = CP.IdContactType
			LEFT JOIN Configuration_CorpRegionWebsiteMapping CW ON CW.CorpIdWebsite = CP.IdWebsite
			WHERE CT.IdContact = @IdContact
				AND (
					CP.IdWebsite = @IdWebsite
					OR CW.RegionIdWebsite = @IdWebsite
					)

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
					)
				VALUES (
					@IdLead
					,@IdRecord
					,@RecordType
					,@Message
					,@SEOUrl
					,@RequestDateTime
					,@DateCreated
					,@IdLogMPSEmail
					,@AppointmentType
					,@IdMLS
					)
			END

			UPDATE Lead
			SET DateLastActive = Getdate()
			WHERE IdLead = @IdLead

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
				DECLARE @ContactMobile VARCHAR(500)

				SELECT @IdAgent = b.IdAgent
				FROM dbo.Lead a WITH (NOLOCK)
				INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
				WHERE a.IdLead = @IdLead

				SELECT @IdAdminUser = IdRecord
				FROM dbo.AppUser WITH (NOLOCK)
				WHERE IdAccount = @PrimaryAccount
					AND IdAccountGroup = @IdAccountGroup
					AND RecordType = 3

				IF @IdAgent = ''
					SELECT @ContactMobile = ISNULL(ContactMobile, '')
					FROM dbo.AppUser WITH (NOLOCK)
					WHERE IdAccountGroup = @IdAccountGroup
						AND IdRecord = @IdAdminUser
						AND IdNotificationPreference & 2 = 2
				ELSE
					SELECT @ContactMobile = CASE 
							WHEN IdNotificationPreference & 2 = 2
								THEN ISNULL(ContactMobile, '')
							ELSE ''
							END
					FROM dbo.AppUser WITH (NOLOCK)
					WHERE IdAccountGroup = @IdAccountGroup
						AND IdRecord = @IdAgent

				SELECT @IdNotificationPreference = ISNULL(IdNotificationPreference, 0)
				FROM dbo.Configuration_Feature a WITH (NOLOCK)
				WHERE (
						a.IdAccount = @PrimaryAccount
						OR (
							a.IdAccount = 0
							AND @PrimaryAccountSetup = 'N'
							)
						)
					AND a.IdAccountGroup = @IdAccountGroup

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
					AND @PrimaryAccount NOT IN (
						874
						,601
						)
					SET @IdNotificationPreference = 0

				IF @PrimaryAccount = 1145
					AND ISNULL(@ContactIdAgent, '') <> ''
					SET @IdNotificationPreference = 0

				---Peace SIR @IdNotificationPreference update
				IF @IdAccountGroup = 10
					AND @PrimaryAccount = 83246
					SET @IdNotificationPreference = 3

				-- Only send email notification if no lead routing is activated.
				IF @IdNotificationPreference & 2 > 0
					AND @EnableRouting <> 'Y'
				BEGIN
					DECLARE @IdNotificationType INT

					-- 20 for new lead aggregated
					SET @IdNotificationType = 20

					IF @IdAccountGroup = 562
						AND ISNULL(@ContactIdAgent, '') <> ''
						SET @IdNotificationType = 26

					IF EXISTS (
							SELECT 1
							FROM Configuration_Website_Settings
							WHERE IdWebsite = @IdWebsite
								AND LeadNotificationForNonRegisteredAgents = 1
							)
						OR EXISTS (
							SELECT 1
							FROM AppUser
							WHERE IdAccountGroup = @IdAccountGroup
								AND IdRecord = @ContactIdAgent
								AND Active = 'Y'
							)
						SET @EnableLeadNotification = 1

					IF NOT EXISTS (
							SELECT 1
							FROM Appuser
							WHERE IdRecord = @ContactIdAgent
								AND IdNotificationPreference IN (
									0
									,2
									)
							)
						AND @EnableLeadNotification = 1
					BEGIN
						--Send Email Notification
						INSERT INTO dbo.Queue_EmailNotification (
							IdNotificationType
							,IdLead
							,IdShowingEvent
							,IdListingAgent
							,Comments
							,ProcessStatus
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

						DECLARE @IdNotificationEmail INT = SCOPE_IDENTITY();

						EXEC usp_CRM_Redis_AddNotification @IdNotificationEmail
					END

					IF @ContactMobile <> ''
					BEGIN
						DECLARE @ActionUrl AS VARCHAR(2000)
							,@SMSBody VARCHAR(max)
							,@SMSAgentName VARCHAR(200) = NULL

						SELECT @SMSAgentName = AgentNameFirst
						FROM Cache_Agent
						WHERE IdAccountGroup = @IdAccountGroup
							AND IdAgent = @ContactIdAgent

						SET @SMSBody = CASE 
								WHEN @IdAccountGroup = 279
									THEN ISNULL(@SMSAgentName, 'Admin') + ', you have a new lead. Visit your Bloom CRM account via the link below to learn more.' + CHAR(10) + 'https://bloom.ttrsir.com/Home'
								ELSE '[New Lead] ' + @Name + ' / ' + @Email + ' / ' + @Phone
								END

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
							@ContactMobile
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
					)
			BEGIN
				SELECT @IdContactType = IdContactType
				FROM dbo.Contact_ContactTypes
				WHERE NAME = 'Residential Buyer'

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

			IF @IdAccountGroup = 581
				AND @QueueNotification = 0
			BEGIN
				EXEC usp_CRM_DavisChant_LeadNotification @IdLead
					,@ContactIdAgent
					,@Neighborhood
			END

			--------------------------------------------
			-- Special Logic for AFH to Auto Tag Sales / Rental
			--------------------------------------------
			IF @PrimaryAccount = 948
				AND @IdAccountGroup = 10
			BEGIN
				IF ISNULL(@Channel, '') = ''
				BEGIN
					SELECT @Channel = CASE 
							WHEN Price < 30000
								THEN 'rentals'
							ELSE 'sales'
							END
					FROM dbo.vw_PersistentRecords_Listings WITH (NOLOCK)
					WHERE IdRecord_Web = @IdRecord
				END

				SET @Channel = UPPER(ISNULL(@Channel, 'SALES'))

				SELECT @IdContact = IdContact
				FROM dbo.Lead
				WHERE IdLead = @IdLead
					--SELECT @Tag = (',' + ISNULL(Tag,'') + ',')
					--FROM dbo.Contact
					--WHERE IdContact = @IdContact
					--IF PATINDEX('%,' + @Channel + ',%', @Tag) <= 0
					--	BEGIN
					--		UPDATE dbo.Contact
					--		SET Tag = CASE WHEN ISNULL(Tag,'') = '' THEN @Channel ELSE Tag + ',' + @Channel END
					--		WHERE IdContact = @IdContact
					--	END
					--IF NOT EXISTS(SELECT * FROM ContactTag WITH(NOLOCK)
					--WHERE IdContact = @IdContact AND ISNULL(Active,1)=1)
					--			BEGIN
					--				INSERT INTO dbo.ContactTag
					--				SELECT @IdContact,@Channel,1
					--			END
			END

			--------------------------------------------
			---- Update Signatures (Lead)
			----------------------------------------------
			--IF (@IdLead > 0)
			--	BEGIN
			--		--Update four related signatures (Lead + Agent, Lead + No Agent)
			--		SET @IdAccountGroupList = CONVERT(VARCHAR,@IdAccountGroup) + '^' + CONVERT(VARCHAR,@IdAccountGroup)
			--		SET @IdAccountList = CONVERT(VARCHAR,@PrimaryAccount) + '^' + CONVERT(VARCHAR,@PrimaryAccount)
			--		SET @IdAgentList = ISNULL(@ContactIdAgent,'') + '^'
			--		SET @IdCacheTypeList = '100^100'
			--		SET @SignatureList = CONVERT(VARCHAR(100),NEWID()) + '^' + CONVERT(VARCHAR(100),NEWID())
			--		EXEC usp_Utility_UpdateCacheSignatureList
			--				@IdAccountGroupList = @IdAccountGroupList,
			--				@IdAccountList = @IdAccountList,
			--				@IdAgentList = @IdAgentList,
			--				@IdCacheTypeList = @IdCacheTypeList,
			--				@SignatureList = @SignatureList
			--	END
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
	SELECT @IdLead AS Result

	UPDATE SaveLead_Log
	SET IdLead = @Idlead
	WHERE Id = @SaveLeadIdLog

	DELETE
	FROM SaveLead_Log
	WHERE DateCreated < GETDATE() - 30
		-------------------------------------------------------------------------------------------------------------------------
		-- Production Logic Only
		-------------------------------------------------------------------------------------------------------------------------
		------IMPORTANT: Should only be called from production (CRM database)
		--EXEC crm_dev.dbo.usp_CRM_SaveLead
		--	@IdWebsite = @IdWebsite, -- int
		--	@IdAccount = @IdAccount, -- int
		--	@Name = @Name, -- nvarchar(100)
		--	@Email = @Email, -- nvarchar(150)
		--	@Phone = @Phone, -- nvarchar(100)
		--	@Message = @Message, -- nvarchar(max)
		--	@IdRecord = @IdRecord, -- nvarchar(50)
		--	@ContactIdAgent = @ContactIdAgent, -- nvarchar(50)
		--	@Title = @Title, -- varchar(4000)
		--	@PropertyThumbnail = @PropertyThumbnail, -- varchar(4000)
		--	@Channel = @Channel, -- varchar(50)
		--	@PropertyLink = @PropertyLink,
		--	@ListingPrice = @ListingPrice, -- money
		--	@SEOUrl = @SEOUrl, -- nvarchar(200)
		--	@RecordType = @RecordType, -- int
		--	@RequestDateTime = @RequestDateTime, -- nvarchar(50)
		--	@IdUser = @IdUser, -- int
		--	@IdLeadType = @IdLeadType, -- int
		--	@ExtraInfo = @ExtraInfo,
		--	@LeadFlag = @LeadFlag,
		--	@DateCreated = @DateCreated
		--IF ISNULL(@PropertyLink, '') <> '' AND @IdWebsite = 333 --Append Lead to Demo Account -- Avoid Duplicates
		--	BEGIN
		--		EXEC dbo.usp_CRM_SaveLead
		--			@IdWebsite = 493, -- int
		--			@IdAccount = 495, -- int
		--			@Name = @Name, -- nvarchar(100)
		--			@Email = @Email, -- nvarchar(150)
		--			@Phone = @Phone, -- nvarchar(100)
		--			@Message = @Message, -- nvarchar(max)
		--			@IdRecord = @IdRecord, -- nvarchar(50)
		--			@ContactIdAgent = '', -- nvarchar(50)
		--			@Title = @Title, -- varchar(4000)
		--			@PropertyThumbnail = @PropertyThumbnail, -- varchar(4000)
		--			@Channel = @Channel, -- varchar(50)
		--			@PropertyLink = @PropertyLink,
		--			@ListingPrice = @ListingPrice, -- money
		--			@SEOUrl = @SEOUrl, -- nvarchar(200)
		--			@RecordType = @RecordType, -- int
		--			@RequestDateTime = @RequestDateTime, -- nvarchar(50)
		--			@IdUser = 0, -- int
		--			@IdLeadType = @IdLeadType, -- int
		--			@ExtraInfo = @ExtraInfo,
		--			@LeadFlag = @LeadFlag,
		--			@DateCreated = @DateCreated
		--	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_SaveLead
	TO [crm]