SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE  [dbo].[usp_CRM_ConvertMyPortfolioUserToLead] 
	@IdUser INT
	,@IdWebsite INT
	,@IdAccount INT
	,@IdAccountGroup INT
	,@AutoConvert INT = NULL
AS
BEGIN
	--06/22/15: CLM-1221 - Dedup against IdAccountGroup, IdAccount & Email. If any Leads exists, update all Leads that matches
	BEGIN TRANSACTION

	--------------------------------------------------------------------------------------------------
	-- Temp Variables
	--------------------------------------------------------------------------------------------------
	DECLARE @Name NVARCHAR(100)
		,@Email NVARCHAR(150)
		,@Phone NVARCHAR(100)
		,@IdAgent NVARCHAR(50)
		,@IdLead INT
		,@IdContact INT
		,@PrimaryAccount INT
		,@IdNotificationPreference INT
		,@RoutingActive CHAR(1)
		,@Interval INT
		,@FlagCreateLead INT = 1
		,@IdEmailTemplate INT
		,@EventName VARCHAR(200)
		,@Subject VARCHAR(200)
		,@Body VARCHAR(MAX)
		,@DefaultCC VARCHAR(1000)
		,@DefaultBCC VARCHAR(1000)
		,@ActivityComments VARCHAR(200)
		,@IdCampaign INT
		,@AuthenticationToken VARCHAR(500)
		,@IdTag INT
		,@ListIdAgentUpdate NVARCHAR(50)
		,@FirstName NVARCHAR(100)
		,@LastName NVARCHAR(100)
		,@AccountHierarchy NVARCHAR(200)
		,@LeadFlag VARCHAR(200)
		,@IdLeadType INT
		,@IdContactType INT
		,@IdAppuser INT

	--------------------------------------------------------------------------------------------------
	-- Get Portfolio Details
	--------------------------------------------------------------------------------------------------
	SELECT @Name = NAME
		,@Email = ISNULL(Email, '')
		,@Phone = ISNULL(Phone, '')
		,@IdAgent = ISNULL(CASE 
				WHEN (IdAgent LIKE '%-a-%')
					THEN LTRIM(RTRIM(REPLACE(SUBSTRING(IdAgent, CHARINDEX('-a-', IdAgent), LEN(IdAgent)), '-a-', '')))
				ELSE IdAgent
				END, '')
	FROM dbo.Cache_MyPortfolio
	WHERE IdUser = @IdUser

	SET @FirstName = left(@Name, len(@Name) - CHARINDEX(' ', REVERSE(@Name)))
	SET @LastName = substring(@Name, len(@Name) - CHARINDEX(' ', REVERSE(@Name)) + 1, len(@Name))
	SET @IdAppuser = (SELECT TOP 1 IdAppuser FROM AppUser_Contexts WHERE IdAgent = @IdAgent AND IdAccountGroup = @IdAccountGroup)

	--------------------------------------------------------------------------------------------------
	-- Get IdAccount for Without Primary Account
	---------------------------------------------------------------------------------------------------
	IF (
			@IdAccount = 0
			AND ISNULL(@IdAgent, '') <> ''
			)
	BEGIN
		SET @IdAccount = (
				SELECT IdAccount
				FROM Cache_Agent
				WHERE IdWebsite = @IdWebsite
					AND IdAgent = @IdAgent
				)
	END

	IF (@IdWebsite = 756 AND @IdAccount = 0)
	BEGIN
		SET @IdAccount = 1
	END

	SELECT @AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_StopLeadIncoming WITH (NOLOCK)
			WHERE (
					(
						IdAccountGroup = @IdAccountgroup
						AND IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
						)
					OR IdWebsite = @IdWebsite
					)
				AND PortfolioLeads = 1
				AND FromIdWebsite = @IdWebsite
			)
	BEGIN
		COMMIT TRANSACTION

		RETURN
	END

	IF @IdAccountGroup = 526
		SET @LeadFlag = 'Company Lead'

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_MyPortfolioUsers
			WHERE IdWebsite = @IdWebsite
			)
		SELECT @IdLeadType = IdLeadType
			,@IdContactType = IdContactType
			,@IdTag = IdTag
		FROM Configuration_MyPortfolioUsers
		WHERE IdWebsite = @IdWebsite
	ELSE
		SELECT @IdLeadType = IdLeadType
			,@IdContactType = IdContactType
		FROM Configuration_MyPortfolioUsers
		WHERE IdWebsite = 0

	--------------------------------------------------------------------------------------------------
	-- Check For Existing Lead
	--------------------------------------------------------------------------------------------------
	SELECT TOP 1 @IdLead = IdLead
		,@IdContact = ct.IdContact
	FROM dbo.Lead a
	INNER JOIN dbo.Contact ct ON a.IdContact = ct.IdContact
	INNER JOIN ContactEmails ce ON ct.IdContact = ce.IdContact
		AND ce.[Primary] = 1
	WHERE ct.IdAccount = @IdAccount
		AND ct.IdAccountGroup = @IdAccountGroup
		AND ISNULL(ce.Email, '') = @Email

	IF @IdWebsite = 479
	BEGIN
		SELECT @ListIdAgentUpdate = IdAgent
		FROM Cache_Agent
		WHERE IdWebsite = @IdWebsite
			AND AgentEmail = 'mangelesmontero@listsir.com'
	END

	--------------------------------------------------------------------------------------------------
	-- Lead Doesn't Exist - Create Lead
	--------------------------------------------------------------------------------------------------		
	IF @IdLead IS NULL
		AND 1 = CASE 
			WHEN @IdAccountGroup = 567
				AND @IdAgent <> ''
				THEN 1
			WHEN @IdAccountGroup <> 567
				THEN 1
			ELSE 0
			END
	BEGIN
		----------------------------------
		-- New Contact
		----------------------------------
		INSERT INTO dbo.Contact (
			IdAgent
			,IdAccount
			,IdAccountGroup
			,FirstName
			,LastName
			,DateCreated
			,Active
			,IdContactStatus
			,AccountHierarchy
			)
		SELECT CASE 
				WHEN @IdWebsite = 479
					THEN ISNULL(@ListIdAgentUpdate, @IdAgent)
				ELSE ISNULL(@IdAgent, '')
				END
			,@IdAccount
			,-- IdAccount - int
			@IdAccountGroup
			,-- IdAccountGroup - int
			ISNULL(@FirstName, '')
			,ISNULL(@LastName, '')
			,-- Name - nvarchar(100)
			GETDATE()
			,1
			,10
			,@AccountHierarchy

		SET @IdContact = SCOPE_IDENTITY()

		SELECT @IdTag = a.IdTag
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
					AND Isnull(@IdAgent, '') <> ''
					)
				OR a.IsAgentTag = 0
				)
			AND a.Title IS NULL

		IF @IdTag < 1
			SELECT @IdTag = IdTag
			FROM configuration_tags
			WHERE IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @IdAccount
					OR IdAccount = 0
					)
				AND NAME = 'Default'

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

		CREATE TABLE #Email (
			IdEmail INT Identity(1, 1)
			,Email VARCHAR(100)
			)

		INSERT INTO #Email (Email)
		SELECT Email = a.Value
		FROM dbo.Split(@Email, '^') a
		WHERE ISNULL(a.Value, '') <> ''

		CREATE TABLE #Phone (
			IdPhone INT Identity(1, 1)
			,Phone VARCHAR(100)
			)

		INSERT INTO #Phone (Phone)
		SELECT Phone = a.Value
		FROM dbo.Split(@Phone, '^') a
		WHERE ISNULL(a.Value, '') <> ''

		INSERT INTO ContactPhones (
			IdContact
			,IdPhoneType
			,Phone
			,Verified
			,[Primary]
			)
		SELECT @IdContact
			,0
			,Phone
			,0
			,CASE 
				WHEN IdPhone = 1
					THEN 1
				ELSE 0
				END
		FROM #Phone

		INSERT INTO ContactEmails (
			IdContact
			,Email
			,Verified
			,[Primary]
			)
		SELECT @IdContact
			,Email
			,0
			,CASE 
				WHEN IdEmail = 1
					THEN 1
				ELSE 0
				END
		FROM #Email

		IF (
				@IdContactType IS NOT NULL
				AND ISNULL(@IdAgent, '') = ''
				)
			INSERT INTO ContactTypes (
				IdContact
				,IdContactType
				)
			SELECT @IdContact
				,@IdContactType

		----------------------------------
		-- New Lead
		----------------------------------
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
			-- IdUser - int
			,@IdLeadType -- Portfolio Lead
			,@LeadFlag
			)

		SET @IdLead = SCOPE_IDENTITY()
		SET @PrimaryAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

		INSERT INTO dbo.LeadActivity
		(Idlead,ActivityType,IdAgent,IdRecord,Datecreated,Comments,IdContact,IdcampaignEmail,IdAppuser)
		SELECT @IdLead,1010,@IdAgent,'',GETDATE(),NULL,@IdContact,NULL,@IdAppuser

		----------------------------------
		-- Email Notification
		----------------------------------			
		SELECT @IdNotificationPreference = ISNULL(IdNotificationPreference, 0)
		FROM Configuration_Feature a
	LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @IdWebsite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @PrimaryAccount
			OR (
				a.IdAccount = 0
				AND b.IdWebsite IS NULL
				)
			)

		INSERT INTO Contact_Note (
			IdContact
			,Note
			,DateCreated
			)
		SELECT @IdContact
			,'Automated My Portfolio User Converted to Lead'
			,getdate()

		IF @IdWebsite <> 479
			AND (
				@IdContactType IS NULL
				OR ISNULL(@IdAgent, '') <> ''
				)
			INSERT INTO ContactTypes (
				IdContact
				,IdContactType
				)
			SELECT @IdContact
				,5

		IF @IdNotificationPreference & 2 > 0
			AND @IdAccountGroup NOT IN (
				558
				,536
				)
		BEGIN
			IF NOT EXISTS (
			SELECT TOP 1 1
			FROM [Configuration_UnsubscribedNotifications]
			WHERE (IdAppuser = @IdAppUser OR IdAgent = @IdAgent)
				AND IdNotificationType = 20
			)
			BEGIN
				INSERT INTO dbo.Queue_EmailNotification (
					IdNotificationType
					,IdLead
					,IdShowingEvent
					,IdListingAgent
					,Comments
					,ProcessStatus
					,IdAppuser
					)
				VALUES (
					20
					,@IdLead
					,NULL
					,NULL
					,'Automated My Portfolio User Conversion.'
					,(
						SELECT IdEmailProcessStatus
						FROM Configuration_EmailProcessStatus
						WHERE [NAME] = 'ReadyToProcess'
						)
					,@IdAppuser
					)

				DECLARE @IdNotificationEmail INT = SCOPE_IDENTITY();

				EXEC usp_CRM_Redis_AddNotification @IdNotificationEmail
			END
		END

		-- Special Logic for Barker Realty --
		----IF ((@IdAccount = 2 AND @IdAccountGroup = 333) OR @IdAccountGroup IN(483,558)) AND ISNULL(@IdAgent,'')=''
		---BEGIN
		SELECT @RoutingActive = Active
			,@Interval = Interval
		FROM dbo.Configuration_LeadRouting
		WHERE IdAccount = @PrimaryAccount
			AND IdAccountGroup = @IdAccountGroup

		IF @IdAccountGroup = 585
		BEGIN
			SET @RoutingActive = 'N'
		END

		--Based on Laura Mail, added the below script to stop routing for Luann Flick
		IF @IdAccountGroup = 483
			AND (
				EXISTS (
					SELECT *
					FROM dbo.Configuration_LeadRouting
					WHERE IdAccountgroup = @IdAccountGroup
						AND RoutingAgentList = '484-500046'
					)
				OR ISNULL(@IdAgent, '') <> ''
				)
			OR (
				@IdAccountGroup = 10
				AND @IdAccount = 749
				)
			SET @RoutingActive = 'N'

		DECLARE @RoutingType VARCHAR(100)

		IF @IdAccountGroup = 526
			AND ISNULL(@IdAgent, '') = ''
		BEGIN
			SET @RoutingType = 'Manager'
			SET @RoutingActive = 'Y'

			--IF NOT EXISTS (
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
		END

		IF @RoutingActive = 'Y'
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
		END
				----END
				----------------------------------
				-- Update Signature
				----------------------------------
				--Update four related signatures (Lead + Agent, Lead + No Agent, Contact + Agent, Contact + No Agent)
				--IF (@IdAccountGroup IS NOT NULL
				--		AND @IdAccount IS NOT NULL)
				--	BEGIN
				--		DECLARE @IdAccountGroupList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccountGroup)
				--													+ REPLICATE('^' + CONVERT(VARCHAR,@IdAccountGroup),3),
				--				@IdAccountList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccount)
				--												+ REPLICATE('^' + CONVERT(VARCHAR,@IdAccount),3),
				--				@IdAgentList VARCHAR(MAX) = ISNULL(@IdAgent,'') + '^^' + ISNULL(@IdAgent,'') + '^',
				--				@IdCacheTypeList VARCHAR(MAX) = '100^100^200^200',
				--				@SignatureList VARCHAR(MAX)= CONVERT(VARCHAR(100),NEWID())
				--												+ '^' + CONVERT(VARCHAR(100),NEWID())
				--												+ '^' + CONVERT(VARCHAR(100),NEWID())
				--												+ '^' + CONVERT(VARCHAR(100),NEWID())
				--		EXEC usp_Utility_UpdateCacheSignatureList
				--				@IdAccountGroupList = @IdAccountGroupList,
				--				@IdAccountList = @IdAccountList,
				--				@IdAgentList = @IdAgentList,
				--				@IdCacheTypeList = @IdCacheTypeList,
				--				@SignatureList = @SignatureList
				--	END
	END
			--------------------------------------------------------------------------------------------------
			-- Lead Exist - Update IdUser
			--------------------------------------------------------------------------------------------------		
	ELSE
	BEGIN
		UPDATE a
		SET IdUser = @IdUser
		FROM dbo.Lead a
		INNER JOIN dbo.Contact ct ON a.IdContact = ct.IdContact
		INNER JOIN ContactEmails ce ON ct.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		WHERE ct.IdAccount = @IdAccount
			AND ct.IdAccountGroup = @IdAccountGroup
			AND ISNULL(ce.Email, '') = @Email
	END

	IF (@IdWebsite = 756)
	BEGIN
		EXEC [usp_CRM_WFP_NewInquiryAndPortfolio_Notification] @IdLead = @Idlead, @IdEmailtemplate = 84138
	END

	IF @IdWebsite > 0
		AND NOT EXISTS (
			SELECT 1
			FROM dbo.Log_ConvertPortfolioUser WITH (NOLOCK)
			WHERE IdUser = @IdUser
				AND IdWebsite = @IdWebsite
			)
	BEGIN
		--------------------------------------------
		-- Get Email Template
		--------------------------------------------
		SELECT @IdEmailTemplate = a.IdEmailTemplate
			,@EventName = b.NAME
		FROM dbo.EventTemplateAssociation a WITH (NOLOCK)
		INNER JOIN dbo.EventType b WITH (NOLOCK) ON a.IdEventType = b.IdEventType
		INNER JOIN dbo.EmailTemplate c WITH (NOLOCK) ON a.IdEmailTemplate = c.IdEmailTemplate
		WHERE a.IdEventType = 20 -- New Web Lead
			AND (
				a.IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
				OR a.IdAccount = 0
				)
			AND a.IdAccountGroup = @IdAccountGroup

		IF @IdEmailTemplate IS NOT NULL
			AND @IdAccountGroup = 493
		BEGIN
			--------------------------------------------
			-- Email Template Details
			--------------------------------------------
			SELECT @Subject = [Subject]
				,@Body = Body
				,@DefaultCC = DefaultCC
				,@DefaultBCC = 'praveen@gabriels.net'
			FROM dbo.EmailTemplate WITH (NOLOCK)
			WHERE IdEmailTemplate = @IdEmailTemplate

			SET @ActivityComments = '[Event Template] - ' + @EventName

			--------------------------------------------
			-- Create Campaign
			--------------------------------------------
			INSERT INTO Campaign (
				NAME
				,IdLead
				,Active
				,DateCreated
				,CreatedBy
				,IdCampaignType
				)
			VALUES (
				ISNULL('[' + @Name + '] ', '') + @EventName
				,--Name
				@IdLead
				,--IdLead
				'Y'
				,--Active
				GETDATE()
				,--DateCreated
				'CRM Auto Create'
				,--CreatedBy
				100 --IdCampaignType: New Lead Email Validation Type
				)

			SET @IdCampaign = SCOPE_IDENTITY()

			SELECT @AuthenticationToken = AuthenticationToken
			FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
			WHERE (
					IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
					AND IdAccountGroup = @IdAccountGroup
					AND RecordType = 3
					AND DefaultContext = 1
					)
				OR (
					IdAccount = 0
					AND IdAccountGroup = @IdAccountGroup
					AND RecordType = 4
					AND DefaultContext = 1
					)

			EXEC dbo.usp_Utility_PushDripCampaignQueue @IdContacts = @IdContact
				,-- varchar(max)
				@IdStatusGroups = ''
				,-- varchar(max)
				@IdTagGroups = ''
				,-- varchar(max)
				@IdLeadTypeGroups = ''
				,-- varchar(max)
				@IncludeChildrenContactsOnly = 'N'
				,-- char(1)
				@AuthenticationToken = @AuthenticationToken
				,-- varchar(500)
				@IdCampaign = @IdCampaign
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

	--------------------------------------------------------------------------------------------------
	-- Return Lead
	--------------------------------------------------------------------------------------------------		
	SELECT @IdLead AS IdLead
		,@IdContact AS IdContact

	--------------------------------------------------------------------------------------------------
	-- Log Auto Conversion
	--------------------------------------------------------------------------------------------------
	IF @AutoConvert = 1
		AND NOT EXISTS (
			SELECT 1
			FROM dbo.Log_ConvertPortfolioUser WITH (NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND IdWebsite = @IdWebsite
				AND IdUser = @IdUser
				AND IdLead = @IdLead
			)
	BEGIN
		INSERT INTO dbo.Log_ConvertPortfolioUser (
			DateConverted
			,IdUser
			,IdWebsite
			,IdAccount
			,IdAccountGroup
			,IdLead
			,ResultMsg
			)
		VALUES (
			GETDATE()
			,@IdUser
			,@IdWebsite
			,@IdAccount
			,@IdAccountGroup
			,@IdLead
			,'Success'
			)
	END

	INSERT INTO ContactChangeLogs (
		IdContact
		,[Action]
		,[IsProcessed]
		,[Source]
		)
	SELECT @IdContact
		,'insert'
		,0
		,'usp_CRM_ConvertMyPortfolioUserToLead'

	COMMIT TRANSACTION
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_ConvertMyPortfolioUserToLead
	TO [crm]