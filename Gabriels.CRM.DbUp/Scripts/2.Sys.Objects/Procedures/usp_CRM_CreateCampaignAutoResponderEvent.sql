SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_CreateCampaignAutoResponderEvent] -- 563,562,'test','test',1630835,3319800,1,'test',10,'564-54736'
	@PrimaryAccount INT
	,@IdAccountGroup INT
	,@LeadFlag VARCHAR(MAX)
	,@Name NVARCHAR(100)
	,@IdLead INT
	,@IdContact INT
	,@RecordType INT
	,@Title VARCHAR(4000)
	,@IdLeadType INT
	,@IdAgent VARCHAR(30) = NULL
	,@Address VARCHAR(4000) = NULL
	,@SEOUrl NVARCHAR(MAX) = NULL
AS
BEGIN
	DECLARE @IdEmailTemplate INT
		,@EventName VARCHAR(500)
		,@IdEventType INT = 10
		,@Subject VARCHAR(500)
		,@Body VARCHAR(MAX)
		,@DefaultCC VARCHAR(200)
		,@DefaultBCC VARCHAR(200)
		,@ActivityComments VARCHAR(4000)
		,@IdCampaign INT
		,@AuthenticationToken VARCHAR(500)
		,@LeadSource VARCHAR(200)
		,@AccountHierarchy NVARCHAR(200)
		,@IdAppUserContext INT
		,@ClientIdAccount INT
		,@IdWebsite INT
		,@CheckCorpIdWebsite BIT = 0
		,@DefaultAdminAuthenticationToken VARCHAR(500) = NULL
		,@DefaultAdminAppuserContext INT = NULL
		,@AgentName NVARCHAR(100) = NULL
		,@FromAddress VARCHAR(100) = ''
		,@ReplyToAddress VARCHAR(100) = ''
		,@ContactFirstName NVARCHAR(100)

	SELECT @LeadSource = b.NAME
	FROM Configuration_LeadTypes a
	INNER JOIN Configuration_Website_LeadTypes b ON a.IdLeadType = b.IdLeadType
	WHERE a.IdLeadType = @IdLeadType
		AND b.IdWebsite = 0

	SELECT @ContactFirstName = FirstName
	FROM Contact WITH (NOLOCK)
	WHERE IdContact = @IdContact

	IF @IdAccountGroup = 680
		AND @RecordType = 2
	BEGIN
		SET @IdEventType = 120
		SET @FromAddress = 'CityHomes Velocity'

		SELECT @AgentName = ISNULL(AgentNameFirst, '') + ' ' + ISNULL(AgentNameLast, '')
		FROM Cache_Agent
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAgent = @IdAgent
	END

	IF @IdAccountGroup = 680
		AND @RecordType = 1
	BEGIN
		SET @IdEventType = 130
		SET @FromAddress = 'CityHomes Velocity'
	END

	IF @IdAccountGroup = 526
		AND @RecordType = 2
		SET @IdEventType = 30

	IF @IdAccountGroup = 526
		AND @RecordType = 1
		AND @IdLeadType NOT IN (
			35
			,30
			,25
			,3310
			,23
			,27
			)
		SET @IdEventType = 40

	IF @IdAccountGroup = 526
		AND @IdLeadType IN (
			35
			,30
			,25
			,3310
			,23
			,27
			)
		SET @IdEventType = 50

	IF @IdAccountGroup = 526
	BEGIN
		SET @FromAddress = 'Elliman studio'
		SET @ReplyToAddress = 'Elliman studio <info@elliman.com>'
	END

	IF @IdAccountGroup = 585
		AND ISNULL(@IdAgent, '') = ''
		SET @IdEventType = 140

	IF @IdAccountGroup = 585
		AND ISNULL(@IdAgent, '') <> ''
		AND @RecordType = 1
		SET @IdEventType = 150

	IF @IdAccountGroup = 585
		AND ISNULL(@IdAgent, '') <> ''
		AND @RecordType = 2
		SET @IdEventType = 160

	IF @IdAccountGroup = 585
		AND ISNULL(@IdAgent, '') <> ''
		AND @RecordType IN (
			1
			,2
			)
	BEGIN
		SELECT @AgentName = ISNULL(AgentNameFirst, '') + ' ' + ISNULL(AgentNameLast, '')
		FROM Cache_Agent
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAgent = @IdAgent
	END

	IF @IdAccountGroup = 567
		AND (
			ISNULL(@IdAgent, '') = ''
			OR @Idagent = '576-64466'
			)
		SET @IdEventType = 60

	IF @IdAccountGroup = 562
		AND ISNULL(@IdAgent, '') <> ''
		SET @IdEventType = 10

	IF @IdAccountGroup = 562
		AND ISNULL(@IdAgent, '') = ''
		AND EXISTS (
			SELECT TOP 1 1
			FROM Configuration_LeadRouting_Zipcode
			WHERE IdAccountGroup = 562
				AND ISNULL(Location, '') = 'Manhattan'
				AND @Title LIKE '%' + Zipcode + '%'
			)
		SET @IdEventType = 70

	IF @IdAccountGroup = 562
		AND ISNULL(@IdAgent, '') = ''
		AND NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_LeadRouting_Zipcode
			WHERE IdAccountGroup = 562
				AND ISNULL(Location, '') = 'Manhattan'
				AND @Title LIKE '%' + Zipcode + '%'
			)
		SET @IdEventType = 80
	SET @AccountHierarchy = [dbo].[udf_CRM_GetAccountHierarchy](@IdAccountGroup, @PrimaryAccount)
	SET @IdWebsite = (
			SELECT TOP 1 ClientIdWebSite
			FROM Cache_ParentAccounts
			WHERE IdAccountgroup = @IdAccountGroup
				AND IdAccount = @PrimaryAccount
			)

	IF (
			@IdWebsite = 170
			AND @IdLeadType = 10
			AND @RecordType = 1
			)
	BEGIN
		SET @ClientIdAccount = 170
		SET @CheckCorpIdWebsite = 1
		SET @DefaultAdminAuthenticationToken = '1D280F9D-2099-4F03-AB73-5D23D0BD0681'
		SET @DefaultAdminAppuserContext = (
				SELECT TOP 1 IdAppuserContext
				FROM vw_AppUser_AppUserContexts
				WHERE AuthenticationToken = @DefaultAdminAuthenticationToken
				)
	END

	--------------------------------------------
	-- Get Email Template
	--------------------------------------------
	SELECT @IdEmailTemplate = a.IdEmailTemplate
		,@EventName = b.NAME
	FROM dbo.EventTemplateAssociation a WITH (NOLOCK)
	INNER JOIN dbo.EventType b WITH (NOLOCK) ON a.IdEventType = b.IdEventType
	INNER JOIN dbo.EmailTemplate c WITH (NOLOCK) ON a.IdEmailTemplate = c.IdEmailTemplate
	WHERE a.IdEventType = @IdEventType -- New Web Lead
		AND (
			a.IdAccount = CASE 
				WHEN (@CheckCorpIdWebsite = 1)
					THEN @ClientIdAccount
				ELSE @PrimaryAccount
				END
			OR a.IdAccount = 0
			)
		AND a.IdAccountGroup = @IdAccountGroup

	IF @IdEmailTemplate IS NOT NULL
		AND (
			(
				@IdAccountGroup = 526
				AND @Title = 'Elliman.com - Thinking of Selling Lead'
				)
			OR (
				@LeadFlag = 'Company Lead'
				AND @IdAccountGroup <> 526
				)
			OR @IdAccountGroup IN (
				562
				,567
				,680
				,585
				)
			OR (
				@IdAccountGroup = 10
				AND @PrimaryAccount = 83246
				)
			OR (
				@IdAccountGroup = 170
				AND @PrimaryAccount = 82278
				)
			OR @CheckCorpIdWebsite = 1
			)
	BEGIN
		--------------------------------------------
		-- Email Template Details
		--------------------------------------------
		SELECT @Subject = [Subject]
			,@Body = Body
			,@DefaultCC = DefaultCC
			,@DefaultBCC = DefaultBCC
		FROM dbo.EmailTemplate WITH (NOLOCK)
		WHERE IdEmailTemplate = @IdEmailTemplate

		SET @Body = REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(@Body, '{{LeadSource}}', ISNULL(@LeadSource, '')), '{{PropertyAddress}}', ISNULL(@Address, '')), '{{ListingDetails}}', ISNULL(@Title, '')), '{{SeoURL}}', ISNULL(@SEOUrl, '')), '{{AgentName}}', ISNULL(@AgentName, '')), '{{FirstName}}', ISNULL(@ContactFirstName, ''))
		SET @ActivityComments = 'Autoresponder - ' + @EventName

		SELECT @IdAppUserContext = IdAppUserContext
		FROM dbo.AppUser_Contexts WITH (NOLOCK)
		WHERE dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @PrimaryAccount
			AND IdAccountGroup = @IdAccountGroup
			AND IdAgent = @IdAgent
			AND IsDefault = 1

		IF @IdAccountGroup = 10
			AND @PrimaryAccount = 83246
			AND ISNULL(@IdAppUserContext, '') = ''
			SET @IdAppUserContext = 4707

		IF ISNULL(@IdAppUserContext, '') = ''
			SELECT @IdAppUserContext = IdAppUserContext
			FROM dbo.AppUser_Contexts WITH (NOLOCK)
			WHERE (
					(
						IdAccount = @PrimaryAccount
						AND IdAccountGroup = @IdAccountGroup
						AND RecordType = 3
						)
					OR (
						IdAccount = 0
						AND IdAccountGroup = @IdAccountGroup
						AND RecordType = 4
						)
					)
				AND IsDefault = 1

		IF ISNULL(@IdAppuserContext, '') = ''
			AND @IdWebsite = 170
			SET @IdAppuserContext = @DefaultAdminAppuserContext

		IF @IdAccountGroup = 680
			AND ISNULL(@IdAppUserContext, '') = ''
			SET @IdAppUserContext = 16718

		IF @IdAccountGroup = 585
			AND ISNULL(@IdAppUserContext, '') = ''
			SET @IdAppUserContext = 275

		IF @PrimaryAccount = 83246
			AND ISNULL(@IdAgent, '') = ''
			SET @FromAddress = 'Market Center <inquiries@ggsir.com>'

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
			,AccountHierarchy
			,IdAppUserContext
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
			,@AccountHierarchy
			,@IdAppUserContext
			)

		SET @IdCampaign = SCOPE_IDENTITY()

		SELECT @AuthenticationToken = AuthenticationToken
		FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
		WHERE dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @PrimaryAccount
			AND IdAccountGroup = @IdAccountGroup
			AND IdAgent = @IdAgent
			AND DefaultContext = 1

		IF @IdAccountGroup = 10
			AND @PrimaryAccount = 83246
			AND ISNULL(@AuthenticationToken, '') = ''
			SET @AuthenticationToken = 'B05D063A-BF5C-4A1D-BC8E-F11A8C8887F8'

		IF @IdAccountGroup = 585
			AND ISNULL(@AuthenticationToken, '') = ''
			SET @AuthenticationToken = '5640F0E2-AE6D-4E52-AB05-C3FBB32FB6AD'

		IF ISNULL(@AuthenticationToken, '') = ''
			SELECT @AuthenticationToken = AuthenticationToken
			FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
			WHERE (
					(
						IdAccount = @PrimaryAccount
						AND IdAccountGroup = @IdAccountGroup
						AND RecordType = 3
						)
					OR (
						IdAccount = 0
						AND IdAccountGroup = @IdAccountGroup
						AND RecordType = 4
						)
					)
				AND DefaultContext = 1

		IF ISNULL(@AuthenticationToken, '') = ''
			AND @IdWebsite = 170
			SET @AuthenticationToken = @DefaultAdminAuthenticationToken

		IF @IdAccountGroup = 680
			AND ISNULL(@AuthenticationToken, '') = ''
			SET @AuthenticationToken = '9E936772-E993-40B0-BDF3-AE8FF58F9F5C'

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
			@BCCAddress = ''
			,@FromAddress = @FromAddress
			,@ReplyToAddress = @ReplyToAddress
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CreateCampaignAutoResponderEvent
	TO [crm]