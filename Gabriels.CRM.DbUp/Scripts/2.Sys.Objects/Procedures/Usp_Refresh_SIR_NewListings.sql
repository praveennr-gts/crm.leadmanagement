SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[Usp_Refresh_SIR_NewListings]
AS
BEGIN
	INSERT INTO Archive_SIR_AgentsNewListings_Log (
		AgentName
		,AgentEmailAddress
		,IdAgent
		,ListingAddress
		,ListingDate
		,ProcessedDate
		,IdListing
		,ListingCity
		,ListingState
		,ListingZip
		,ListingCountry
		,PropertyWebsiteLink_Pre
		,PropertyWebsiteLink_Post
		,[Token]
		,[EmailSent]
		,[Followup]
		,[IdCampaign]
		)
	SELECT AgentName
		,AgentEmailAddress
		,IdAgent
		,ListingAddress
		,ListingDate
		,ProcessedDate
		,IdListing
		,ListingCity
		,ListingState
		,ListingZip
		,ListingCountry
		,PropertyWebsiteLink_Pre
		,PropertyWebsiteLink_Post
		,[Token]
		,[EmailSent]
		,[Followup]
		,[IdCampaign]
	FROM Cache_SIR_AgentsNewListings

	TRUNCATE TABLE Cache_SIR_AgentsNewListings

	CREATE TABLE #NewListingDetails (
		Id INT Identity(1, 1)
		,ListingAddress NVARCHAR(500)
		,ListingCity NVARCHAR(500)
		,ListingState NVARCHAR(500)
		,ListingZip NVARCHAR(500)
		,ListingCountry NVARCHAR(500)
		,IdAgent NVARCHAR(500)
		,ListingDate NVARCHAR(500)
		,IdListing NVARCHAR(100)
		,PropertyWebsiteLink_Pre NVARCHAR(300)
		,PropertyWebsiteLink_Post NVARCHAR(300)
		)

	SELECT DISTINCT ISNULL(a.Address,a.AddrDisplay) AS ListingAddress
		,CASE 
			WHEN AddrCity LIKE '%:%'
				THEN SUBSTRING(AddrCity, 1, CHARINDEX(':', AddrCity) - 1)
			ELSE AddrCity
			END AS ListingCity
		,CASE 
			WHEN AddrState LIKE '%:%'
				THEN SUBSTRING(AddrState, 1, CHARINDEX(':', AddrState) - 1)
			ELSE AddrState
			END AS ListingState
		,CASE 
			WHEN AddrZip LIKE '%:%'
				THEN SUBSTRING(AddrZip, 1, CHARINDEX(':', AddrZip) - 1)
			ELSE AddrZip 
			END AS ListingZip
		,CASE 
			WHEN AddrCountry LIKE '%:%'
				THEN SUBSTRING(AddrCountry, 1, CHARINDEX(':', AddrCountry) - 1)
			ELSE AddrCountry
			END  AS ListingCountry
		,REPLACE(REPLACE(SUBSTRING(LEFT(c.Value + '^', CHARINDEX('^', c.Value + '^')), CHARINDEX('a', c.Value + '^'), LEN(c.Value + '^')), 'a-', ''), '^', '') AS IdAgent
		,DateNewGTS AS ListingDate
		,b.IdListing_Web AS IdListing
		,d.PropertyWebsiteLink_Pre
		,d.PropertyWebsiteLink_Post
		INTO #NewListings
	FROM CRM_AffinityData.crm.SIR_Endeca_Listings a WITH (NOLOCK)
	INNER JOIN CRM_AffinityData.crm.SIR_Endeca_ListingsByIdWebsite b WITH (NOLOCK) ON a.IdListing = b.IdListing
	INNER JOIN Configuration_AgentNewListings d WITH (NOLOCK) ON b.IdWebsite = d.IdWebsite
	INNER JOIN Configuration_Feature CF WITH (NOLOCK) ON d.IdAccountgroup = CF.IdAccountGroup
		AND d.IdAccount = CF.IdAccount
	INNER JOIN Configuration_AccountGroupCRMUrlAssociation CACA WITH (NOLOCK) ON d.IdAccountgroup = CACA.IdAccountGroup
		AND d.IdAccount = CACA.IdAccount
	INNER JOIN CRM_AffinityData.crm.SIR_Endeca_ListingsAgents c WITH (NOLOCK) ON b.IdListing_Web = c.IdListing_Web
	INNER JOIN vw_AppUser_AppUserContexts VAAC WITH (NOLOCK) ON REPLACE(REPLACE(SUBSTRING(LEFT(c.Value + '^', CHARINDEX('^', c.Value + '^')), CHARINDEX('a', c.Value + '^'), LEN(c.Value + '^')), 'a-', ''), '^', '') = VAAC.IdAgent
		AND DefaultContext = 1
	WHERE CONVERT(VARCHAR(10), DateNewGTS, 121) = CONVERT(VARCHAR(10), GETDATE() - 1, 121)	

	;with cte
	AS
	(
	SELECT *,ROW_NUMBER() OVER(Partition by Idlisting, IdAGent ORDER BY Idagent)as RR
	from #NewListings
	)
	SELECT * INTO #NewListings_Final from CTE WHERE RR= 1

	INSERT INTO #NewListingDetails (
		ListingAddress
		,ListingCity
		,ListingState
		,ListingZip
		,ListingCountry
		,IdAgent
		,ListingDate
		,IdListing
		,PropertyWebsiteLink_Pre
		,PropertyWebsiteLink_Post
		)
	SELECT ListingAddress
		,ListingCity
		,ListingState
		,ListingZip
		,ListingCountry
		,IdAgent
		,ListingDate
		,IdListing
		,PropertyWebsiteLink_Pre
		,PropertyWebsiteLink_Post
		FROM #NewListings_Final

	IF EXISTS (
			SELECT TOP 1 1
			FROM #NewListingDetails
			)
	BEGIN
		DECLARE @MinId INT
			,@MaxId INT
			,@ListingAddress NVARCHAR(500)
			,@ListingCity NVARCHAR(500)
			,@ListingState NVARCHAR(500)
			,@ListingZip NVARCHAR(500)
			,@ListingCountry NVARCHAR(500)
			,@IdAgent NVARCHAR(500)
			,@ListingDate DATETIME
			,@IdListing NVARCHAR(100)
			,@PropertyWebsiteLink_Pre NVARCHAR(300)
			,@PropertyWebsiteLink_Post NVARCHAR(300)

		SET @MinId = 1
		SET @MaxId = (
				SELECT MAX(Id)
				FROM #NewListingDetails
				)

		WHILE (@MinId <= @MaxId)
		BEGIN
			SET @IdAgent = (
					SELECT IdAgent
					FROM #NewListingDetails
					WHERE Id = @MinId
					)
			SET @ListingAddress = (
					SELECT ListingAddress
					FROM #NewListingDetails
					WHERE Id = @MinId
					)
			SET @ListingCity = (
					SELECT ListingCity
					FROM #NewListingDetails
					WHERE Id = @MinId
					)
			SET @ListingState = (
					SELECT ListingState
					FROM #NewListingDetails
					WHERE Id = @MinId
					)
			SET @ListingZip = (
					SELECT ListingZip
					FROM #NewListingDetails
					WHERE Id = @MinId
					)
			SET @ListingCountry = (
					SELECT ListingCountry
					FROM #NewListingDetails
					WHERE Id = @MinId
					)
			SET @ListingDate = (
					SELECT ListingDate
					FROM #NewListingDetails
					WHERE Id = @MinId
					)
			SET @IdListing = (
					SELECT IdListing
					FROM #NewListingDetails
					WHERE Id = @MinId
					)
			SET @PropertyWebsiteLink_Pre = (
					SELECT PropertyWebsiteLink_Pre
					FROM #NewListingDetails
					WHERE Id = @MinId
					)
			SET @PropertyWebsiteLink_Post = (
					SELECT PropertyWebsiteLink_Post
					FROM #NewListingDetails
					WHERE Id = @MinId
					)

			SELECT @IdAgent AS IdAgent
				,@ListingAddress AS ListingAddress
				,@ListingCity AS ListingCity
				,@ListingState AS ListingState
				,@ListingZip AS ListingZip
				,@ListingCountry AS ListingCountry
				,@ListingDate AS ListingDate
				,@IdListing AS IdListing
				,@PropertyWebsiteLink_Pre AS PropertyWebsiteLink_Pre
				,@PropertyWebsiteLink_Post AS PropertyWebsiteLink_Post
			INTO #SplitAgents

			INSERT INTO Cache_SIR_AgentsNewListings (
				AgentName
				,AgentEmailAddress
				,IdAgent
				,ListingAddress
				,ListingDate
				,ProcessedDate
				,IdListing
				,ListingCity
				,ListingState
				,ListingZip
				,ListingCountry
				,PropertyWebsiteLink_Pre
				,PropertyWebsiteLink_Post
				,[Token]
				,[EmailSent]
				,[Followup]
				)
			SELECT DISTINCT b.FirstName + ' ' + b.LastName
				,b.Email
				,a.IdAgent
				,a.ListingAddress
				,a.ListingDate
				,GETDATE()
				,a.IdListing
				,a.ListingCity
				,a.ListingState
				,a.ListingZip
				,a.ListingCountry
				,a.PropertyWebsiteLink_Pre
				,a.PropertyWebsiteLink_Post
				,ATL.Token
				,0
				,0
			FROM #SplitAgents a
			INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAgent = b.IdAgent AND DefaultContext = 1
			INNER JOIN Cache_ParentAccounts d ON d.IdAccount = b.IdAccount
				AND d.IdAccountGroup = b.IdAccountGroup
			INNER JOIN Configuration_AgentNewListings e ON d.IdWebsite = e.IdWebsite
			LEFT JOIN Cache_Agent_ContactInfo c WITH (NOLOCK) ON b.IdAgent = c.IdAgent
				AND b.IdAccountGroup = c.IdAccountGroup
			INNER JOIN [AppUser_TemporaryLoginTokenDetails] ATL WITH (NOLOCK) ON b.IdAppUser = ATL.IdAppuser
			WHERE b.Active = 'Y'

			SET @MinId = @MinId + 1

			DROP TABLE #SplitAgents
		END
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM Cache_SIR_AgentsNewListings
			)
	BEGIN
		DECLARE @Min INT
			,@Max INT
			,@AgentEmailAddress1 NVARCHAR(500)
			,@ListingCity1 NVARCHAR(500)
			,@ListingState1 NVARCHAR(500)
			,@ListingZip1 NVARCHAR(500)
			,@ListingCountry1 NVARCHAR(500)
			,@IdListing1 NVARCHAR(100)
			,@IdAccountGroup INT
			,@IdAccount INT
			,@AgentFullName NVARCHAR(500)
			,@IdAppuserContext1 INT
			,@PropertyWebsiteLink_Pre1 NVARCHAR(300)
			,@PropertyWebsiteLink_Post1 NVARCHAR(300)
			,@Token1 NVARCHAR(300)
			,@Address1 NVARCHAR(300)
			,@CombineAddress NVARCHAR(MAX)
			,@PropertyWebsiteCreateLink NVARCHAR(MAX)

		SET @Min = 1
		SET @Max = (
				SELECT MAX(Id)
				FROM Cache_SIR_AgentsNewListings
				)

		WHILE (@Min <= @Max)
		BEGIN
			SET @AgentEmailAddress1 = (
					SELECT AgentEmailAddress
					FROM Cache_SIR_AgentsNewListings
					WHERE Id = @Min
					)
			SET @Address1 = (
					SELECT ListingAddress
					FROM Cache_SIR_AgentsNewListings
					WHERE Id = @Min
					)
			SET @ListingCity1 = (
					SELECT CASE 
							WHEN ListingCity LIKE '%:%'
								THEN SUBSTRING(ListingCity, 1, CHARINDEX(':', ListingCity))
							ELSE ListingCity
							END
					FROM Cache_SIR_AgentsNewListings
					WHERE Id = @Min
					)
			SET @ListingState1 = (
					SELECT ListingState
					FROM Cache_SIR_AgentsNewListings
					WHERE Id = @Min
					)
			SET @ListingZip1 = (
					SELECT ListingZip
					FROM Cache_SIR_AgentsNewListings
					WHERE Id = @Min
					)
			SET @ListingCountry1 = (
					SELECT ListingCountry
					FROM Cache_SIR_AgentsNewListings
					WHERE Id = @Min
					)
			SET @CombineAddress = REPLACE(ISNULL(@Address1,'') + ', ' + ISNULL(@ListingCity1,'') + ', ' + ISNULL(@ListingState1,'') + ', ' + ISNULL(@ListingZip1,'') + ', ' + ISNULL(@ListingCountry1,''), ', ,', ',')
			SET @IdListing1 = (
					SELECT Idlisting
					FROM Cache_SIR_AgentsNewListings
					WHERE Id = @Min
					)
			SET @AgentFullName = (
					SELECT AgentName
					FROM Cache_SIR_AgentsNewListings
					WHERE Id = @Min
					)
			SET @IdAppuserContext1 = (
					Select TOP 1 IdAppUserContext from vw_AppUser_AppUserContexts 
					WHERE idaccountgroup = 10
					and idaccount = 11
					and RecordType = 3
					and Active = 'Y'
					order by idappuser 
					)
			SET @IdAccount = (
					SELECT IdAccount
					FROM AppUser_Contexts
					WHERE IdAppUserContext = @IdAppuserContext1
					)
			SET @IdAccountGroup = (
					SELECT IdAccountGroup
					FROM AppUser_Contexts
					WHERE IdAppUserContext = @IdAppuserContext1
					)
			SET @PropertyWebsiteLink_Pre1 = (
					SELECT [PropertyWebsiteLink_Pre]
					FROM Cache_SIR_AgentsNewListings
					WHERE Id = @Min
					)
			SET @PropertyWebsiteLink_Post1 = (
					SELECT [PropertyWebsiteLink_Post]
					FROM Cache_SIR_AgentsNewListings
					WHERE Id = @Min
					)
			SET @Token1 = (
					SELECT [Token]
					FROM Cache_SIR_AgentsNewListings
					WHERE Id = @Min
					)
			SET @PropertyWebsiteCreateLink = ISNULL(@PropertyWebsiteLink_Pre1, '') + ISNULL(@Token1, '') + ISNULL(@PropertyWebsiteLink_Post1, '') + ISNULL(@IdListing1, '')

			DECLARE @Name VARCHAR(500)
				,@CreatedBy VARCHAR(50)
				,@PreviewEmailSubject NVARCHAR(500) = ''
				,@PreviewEmailHTML NVARCHAR(MAX) = NULL
				,@IdEmailTemplate INT = 0
				,@PostToYapmo BIT = 0
				,@IdCampaign INT = 0
				,@IdContacts VARCHAR(max) = ''
				,@IdStatusGroups VARCHAR(max) = ''
				,@IdTagGroups VARCHAR(max) = ''
				,@IdLeadTypeGroups VARCHAR(max) = ''
				,@IdContactTypeGroups VARCHAR(max) = ''
				,@IncludeChildrenContactsOnly CHAR(1) = 'N'
				,@AuthenticationToken VARCHAR(500)
				,@ActivityComments AS VARCHAR(max) = ''
				,@Subject NVARCHAR(200) = ''
				,@Body NVARCHAR(max) = ''
				,@FromAddress VARCHAR(100) = '$7 Property Websites <concierge@gabrielstechnology.com>'
				,@CCAddress VARCHAR(4000) = ''
				,@BCCAddress VARCHAR(4000) = 'ramkumar@gabriels.net,praveen@gabriels.net,ragul@gabriels.net'
				,@ReplyToAddress VARCHAR(4000) = 'concierge@gabrielstechnology.com'
				,@IdRecords VARCHAR(max) = ''
				,@ScheduledDateTime DATETIME = NULL
				,@IdDripMarketingWorkflowTask INT = NULL
				,@ProcessStatus INT = NULL
				,@IdAppUser INT = NULL
				,@AccountHierarchy NVARCHAR(200)

			SELECT @Name = [Name]
				,@PreviewEmailSubject = [Subject]
				,@PreviewEmailHTML = [Body]
				,@IdEmailTemplate = [IdEmailTemplate]
			FROM EmailTemplate WITH (NOLOCK)
			WHERE IdEmailTemplate = 84460

			SET @IdAppUser = (
					SELECT IdAppuser
					FROM AppUser_Contexts WITH (NOLOCK)
					WHERE IdAppUserContext = @IdAppuserContext1
					)
			SET @AccountHierarchy = (
					SELECT AccountHierarchy
					FROM AppUser_Contexts WITH (NOLOCK)
					WHERE IdAppUserContext = @IdAppuserContext1
					)
			SET @IdContacts = (
					SELECT DISTINCT TOP 1 a.Idcontact
					FROM Contact a with(nolock)
					INNER JOIN ContactEmails b with(nolock)
					ON a.Idcontact = b.IdContact
					INNER JOIN ContactTag C WITH (NOLOCK)
					ON a.IdContact = c.IdContact
					INNER JOIN Configuration_Tags d WITH (NOLOCK)
					ON c.IdTag = d.IdTag
					WHERE b.Email = @AgentEmailAddress1
					AND d.[Name] LIKE '%AgentMarketing%' 
					AND d.IdAccountGroup = 10
					)
			SET @AuthenticationToken = (
					SELECT AuthenticationToken
					FROM Appuser
					WHERE IdAppuser = @IdAppUser
					)
			SET @ActivityComments = 'Subject:' + ' [' + @PreviewEmailSubject + ']'
			SET @Subject = 'Impress Your Seller: ' + @Address1
			SET @Body = @PreviewEmailHTML
			SET @Body = REPLACE(@Body, '{{AgentName}}', @AgentFullName)
			SET @Body = REPLACE(@Body, '{{Address}}', @CombineAddress)
			SET @Body = REPLACE(@Body, '{{{PropertyWebsiteCreateLink}}}', @PropertyWebsiteCreateLink)
			SET @Name = REPLACE(@Name, '/', '')

				INSERT INTO dbo.Campaign (
				NAME
				,IdCampaignType
				,Active
				,DateCreated
				,CreatedBy
				,IdAccountGroup
				,IdAppuser
				,IdAccount
				,AccountHierarchy
				,IdAppUserContext
				)
			VALUES (
				@Name
				,1001
				,'Y'
				,GETDATE()
				,'111-admin'
				,@IdAccountGroup
				,ISNULL(@IdAppuser, '')
				,@IdAccount
				,@AccountHierarchy
				,ISNULL(@IdAppuserContext1, '')
				)

			SET @IdCampaign = SCOPE_IDENTITY()

			INSERT INTO dbo.Campaign_MassEmail (
				IdCampaign
				,PreviewEmailSubject
				,PreviewEmailHTML
				,PublicAccessToken
				,IdEmailTemplate
				)
			VALUES (
				@IdCampaign
				,@PreviewEmailSubject
				,@Body
				,NEWID()
				,@IdEmailTemplate
				)

			EXEC [usp_Utility_PushDripCampaignQueue] @IdContacts = @IdContacts
			,@IdStatusGroups = @IdStatusGroups
			,@IdTagGroups = @IdTagGroups
			,@IdLeadTypeGroups = @IdLeadTypeGroups
			,@IdContactTypeGroups = @IdContactTypeGroups
			,@IncludeChildrenContactsOnly = @IncludeChildrenContactsOnly
			,@AuthenticationToken = @AuthenticationToken
			,@IdCampaign = @IdCampaign
			,@ActivityComments = @ActivityComments
			,@Subject = @Subject
			,@Body = @Body
			,@FromAddress = @FromAddress
			,@CCAddress = @CCAddress
			,@BCCAddress = @BCCAddress
			,@ReplyToAddress = @ReplyToAddress
			,@IdRecords = @IdRecords
			,@ScheduledDateTime = @ScheduledDateTime
			,@IdDripMarketingWorkflowTask = @IdDripMarketingWorkflowTask
			,@ProcessStatus = 0
			,@IdEmailTemplate = @IdEmailTemplate
			,@IdAppUser = @IdAppUser
			,@TotalRecipientsCount = 1
			,@ExcludeUnengagedContacts  = 0

			UPDATE Cache_SIR_AgentsNewListings
			SET [EmailSent] = 1,
				[Idcampaign] = @IdCampaign
			WHERE IdListing = @IdListing1
				AND Id = @Min

			SET @Min = @Min + 1
		END
	END

	DROP TABLE #NewListingDetails

END
GO

GRANT EXEC
	ON [dbo].Usp_Refresh_SIR_NewListings
	TO [crm]