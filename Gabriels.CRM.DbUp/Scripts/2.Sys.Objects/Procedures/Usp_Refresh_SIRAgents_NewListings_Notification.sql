SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[Usp_Refresh_SIRAgents_NewListings_Notification]
AS
BEGIN
	DECLARE @IdNotificationType INT

	SELECT @IdNotificationType = IdNotificationType
	FROM NotificationType
	WHERE [Description] = 'Agent NewListings Notification'

	INSERT INTO Archive_Cache_AgentsNewListings_SIR (
		AgentName
		,AgentEmailAddress
		,IdAgent
		,ListingAddress
		,ListingDate
		,ProcessedDate
		,TemplateHeaderLogo
		,IdListing
		,ClientURL
		,IdWebsite
		,ListingCity
		,ListingState
		,ListingZip
		,ListingCountry
		,IdAccountGroup
		,IdAccount
		,IdAppuserContext
		,PropertyWebsiteLink_Pre
		,PropertyWebsiteLink_Post
		,[Token]
		,[NotificationSent]
		,[Followup]
		)
	SELECT AgentName
		,AgentEmailAddress
		,IdAgent
		,ListingAddress
		,ListingDate
		,GETDATE()
		,TemplateHeaderLogo
		,IdListing
		,ClientURL
		,IdWebsite
		,ListingCity
		,ListingState
		,ListingZip
		,ListingCountry
		,IdAccountGroup
		,IdAccount
		,IdAppuserContext
		,PropertyWebsiteLink_Pre
		,PropertyWebsiteLink_Post
		,[Token]
		,[NotificationSent]
		,[Followup]
	FROM Cache_AgentsNewListings_SIR

	TRUNCATE TABLE Cache_AgentsNewListings_SIR

	CREATE TABLE #NewListingDetails (
		Id INT Identity(1, 1)
		,ListingAddress NVARCHAR(500)
		,ListingCity NVARCHAR(500)
		,ListingState NVARCHAR(500)
		,ListingZip NVARCHAR(500)
		,ListingCountry NVARCHAR(500)
		,IdAgent NVARCHAR(500)
		,ListingDate NVARCHAR(500)
		,TemplateHeaderLogo NVARCHAR(500)
		,IdListing NVARCHAR(100)
		,ClientURL NVARCHAR(500)
		,IdWebsite INT
		,IdAccountGroup INT
		,IdAccount INT
		,IdAppuserContext INT
		,PropertyWebsiteLink_Pre NVARCHAR(300)
		,PropertyWebsiteLink_Post NVARCHAR(300)
		)

	INSERT INTO #NewListingDetails (
		ListingAddress
		,ListingCity
		,ListingState
		,ListingZip
		,ListingCountry
		,IdAgent
		,ListingDate
		,TemplateHeaderLogo
		,IdListing
		,ClientURL
		,IdWebsite
		,IdAppuserContext
		,PropertyWebsiteLink_Pre
		,PropertyWebsiteLink_Post
		)
	SELECT DISTINCT Address
		,CASE WHEN AddrCity Like '%:%' THEN SUBSTRING(AddrCity,1,CHARINDEX(':',AddrCity)-1) ELSE AddrCity END
		,CASE WHEN AddrState Like '%:%' THEN SUBSTRING(AddrState,1,CHARINDEX(':',AddrState)-1) ELSE AddrState END
		,CASE WHEN AddrZip Like '%:%' THEN SUBSTRING(AddrZip,1,CHARINDEX(':',AddrZip)-1) ELSE AddrZip END
		,CASE WHEN AddrCountry Like '%:%' THEN SUBSTRING(AddrCountry,1,CHARINDEX(':',AddrCountry)-1) ELSE AddrCountry END
		,REPLACE(REPLACE(SUBSTRING(LEFT(c.Value+'^',CHARINDEX('^',c.Value+'^')), CHARINDEX('a', c.Value+'^'), LEN(c.Value+'^')), 'a-', ''), '^', '') AS IdAgent
		,DateNewGTS AS ListingDate
		,REPLACE(SUBSTRING(CF.TemplateHeaderLogo, CHARINDEX(':',CF.TemplateHeaderLogo), LEN(CF.TemplateHeaderLogo)),':','')
		,a.IdListing
		,'//'+CACA.WebsiteUrl+'/ListingDetail/'
		,d.IdWebsite
		,VAAC.IdAppuserContext
		,d.PropertyWebsiteLink_Pre
		,d.PropertyWebsiteLink_Post
	FROM CRM_AffinityData.crm.SIR_Endeca_Listings a WITH (NOLOCK)
	INNER JOIN CRM_AffinityData.crm.SIR_Endeca_ListingsByIdWebsite b WITH (NOLOCK) ON a.IdListing = b.IdListing
	INNER JOIN Configuration_AgentNewListings d WITH (NOLOCK) ON b.IdWebsite = d.IdWebsite
	INNER JOIN Configuration_Feature CF WITH (NOLOCK) ON d.IdAccountgroup = CF.IdAccountGroup AND d.IdAccount = CF.IdAccount
	INNER JOIN Configuration_AccountGroupCRMUrlAssociation CACA WITH (NOLOCK) ON d.IdAccountgroup = CACA.IdAccountGroup AND d.IdAccount = CACA.IdAccount
	INNER JOIN CRM_AffinityData.crm.SIR_Endeca_ListingsAgents c WITH (NOLOCK) ON b.IdListing_Web = c.IdListing_Web
	INNER JOIN vw_AppUser_AppUserContexts VAAC WITH (NOLOCK) ON REPLACE(REPLACE(SUBSTRING(LEFT(c.Value+'^',CHARINDEX('^',c.Value+'^')), CHARINDEX('a', c.Value+'^'), LEN(c.Value+'^')), 'a-', ''), '^', '') = VAAC.IdAgent AND DefaultContext = 1
	WHERE CONVERT(VARCHAR(10), DateNewGTS, 121) = CONVERT(VARCHAR(10), GETDATE() - 1, 121)  

	IF EXISTS (
			SELECT TOP 1 1
			FROM #NewListingDetails
			)
	BEGIN
		DECLARE @MinId INT
			,@MaxId INT
			,@AgentName VARCHAR(500)
			,@ListingAddress NVARCHAR(500)
			,@ListingCity NVARCHAR(500)
			,@ListingState NVARCHAR(500)
			,@ListingZip NVARCHAR(500)
			,@ListingCountry NVARCHAR(500)
			,@IdAgent NVARCHAR(500)
			,@ListingDate DATETIME
			,@TemplateHeaderLogo NVARCHAR(500)
			,@IdListing NVARCHAR(100)
			,@ClientURL NVARCHAR(500)
			,@IdWebsite INT
			,@IdAppuserContext INT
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
			SET @TemplateHeaderLogo = (
					SELECT TemplateHeaderLogo
					FROM #NewListingDetails
					WHERE Id = @MinId
					)
			SET @IdListing = (
					SELECT IdListing
					FROM #NewListingDetails
					WHERE Id = @MinId
					)
			SET @ClientURL = (
					SELECT ClientURL
					FROM #NewListingDetails
					WHERE Id = @MinId
					)
			SET @IdWebsite = (
					SELECT IdWebsite
					FROM #NewListingDetails
					WHERE Id = @MinId
					)
			SET @IdAppuserContext = (
					SELECT IdAppuserContext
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
				,@TemplateHeaderLogo AS TemplateHeaderLogo
				,@IdListing AS IdListing
				,@ClientURL AS ClientURL
				,@IdWebsite AS IdWebsite
				,@IdAppuserContext AS IdAppuserContext
				,@PropertyWebsiteLink_Pre AS PropertyWebsiteLink_Pre
				,@PropertyWebsiteLink_Post AS PropertyWebsiteLink_Post
			INTO #SplitAgents

			INSERT INTO Cache_AgentsNewListings_SIR (
				AgentName
				,AgentEmailAddress
				,IdAgent
				,ListingAddress
				,ListingCity
				,ListingState
				,ListingZip
				,ListingCountry
				,ListingDate
				,ProcessedDate
				,TemplateHeaderLogo
				,IdListing
				,ClientURL
				,IdWebsite
				,IdAccountGroup
				,IdAccount
				,AccountName
				,AgentAddress1
				,AgentAddress2
				,AgentFullName
				,IdAppuserContext
				,PropertyWebsiteLink_Pre
				,PropertyWebsiteLink_Post
				,[Token]
				,[NotificationSent]
				,[Followup]
				)
			SELECT DISTINCT b.FirstName
				,b.Email
				,a.IdAgent
				,a.ListingAddress
				,a.ListingCity
				,a.ListingState
				,a.ListingZip
				,a.ListingCountry
				,a.ListingDate
				,GETDATE()
				,a.TemplateHeaderLogo
				,a.IdListing
				,a.ClientURL
				,a.IdWebsite
				,b.IdAccountGroup
				,b.IdAccount
				,d.AccountName
				,c.AccountAddress1
				,c.AccountAddress2
				,b.FirstName+' '+b.LastName
				,b.IdAppuserContext
				,a.PropertyWebsiteLink_Pre
				,a.PropertyWebsiteLink_Post
				,ATL.Token
				,0
				,0
			FROM #SplitAgents a
			INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAgent = b.IdAgent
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
			FROM Cache_AgentsNewListings_SIR
			)
	BEGIN
		DECLARE @Min INT
			,@Max INT
			,@AgentName1 NVARCHAR(500)
			,@AgentEmailAddress1 NVARCHAR(500)
			,@ListingAddress1 NVARCHAR(500)
			,@ListingCity1 NVARCHAR(500)
			,@ListingState1 NVARCHAR(500)
			,@ListingZip1 NVARCHAR(500)
			,@ListingCountry1 NVARCHAR(500)
			,@TemplateHeaderLogo1 NVARCHAR(500)
			,@UserAccount INT
			,@IdListing1 NVARCHAR(100)
			,@ClientURL1 NVARCHAR(500)
			,@IdAccountGroup INT
			,@IdAccount INT
			,@CombinedInfo NVARCHAR(MAX)
			,@AccountName NVARCHAR(500)
			,@AgentAddress1 NVARCHAR(500)
			,@AgentAddress2 NVARCHAR(500)
			,@AgentFullName NVARCHAR(500)
			,@IdAppuserContext1 INT
			,@IdAgent1 NVARCHAR(100)
			,@PropertyWebsiteLink_Pre1 NVARCHAR(300)
			,@PropertyWebsiteLink_Post1 NVARCHAR(300)
			,@Token1 NVARCHAR(300)

		SET @Min = 1
		SET @Max = (
				SELECT MAX(Id)
				FROM Cache_AgentsNewListings_SIR
				)

		WHILE (@Min <= @Max)
		BEGIN
			SET @AgentName1 = (
					SELECT AgentName
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @AgentEmailAddress1 = (
					SELECT AgentEmailAddress
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @ListingAddress1 = (
					SELECT ListingAddress
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @ListingCity1 = (
					SELECT SUBSTRING(ListingCity,1,CHARINDEX(':',ListingCity))
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @ListingState1 = (
					SELECT ListingState
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @ListingZip1 = (
					SELECT ListingZip
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @ListingCountry1 = (
					SELECT ListingCountry
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @TemplateHeaderLogo1 = (
					SELECT TemplateHeaderLogo
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @IdListing1 = (
					SELECT Idlisting
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @ClientURL1 = (
					SELECT ClientURL
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @IdAccount = (
					SELECT IdAccount
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @IdAccountGroup = (
					SELECT IdAccountgroup
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @AccountName = (
					SELECT AccountName
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @AgentAddress1 = (
					SELECT AgentAddress1
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @AgentAddress2 = (
					SELECT AgentAddress2
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @AgentFullName = (
					SELECT AgentFullName
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @IdAppuserContext1 = (
					SELECT IdAppuserContext
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @IdAgent1 = (
					SELECT IdAgent
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					) 
			SET @PropertyWebsiteLink_Pre1 = (
					SELECT [PropertyWebsiteLink_Pre]
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @PropertyWebsiteLink_Post1 = (
					SELECT [PropertyWebsiteLink_Post]
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)
			SET @Token1	= (
					SELECT [Token]
					FROM Cache_AgentsNewListings_SIR
					WHERE Id = @Min
					)			
			SET @CombinedInfo = 'AgentName:' + ISNULL(@AgentName1,'') + ',' + 'AgentEmail:' + ISNULL(@AgentEmailAddress1,'') + ',' + 'ListingAddress:' + ISNULL(@ListingAddress1,'') + ',' + 'ListingCity:' + ISNULL(@ListingCity1,'') + ',' + 'ListingState:' + ISNULL(@ListingState1,'') + ',' + 'ListingZip:' + ISNULL(@ListingZip1,'') + ',' + 'ListingCountry:' + ISNULL(@ListingCountry1,'') + ',' + 'TemplateHeaderLogo:' + ISNULL(@TemplateHeaderLogo1,'') + ',' + 'UserAccount:' + CAST(ISNULL(@UserAccount,'') AS VARCHAR) + ',' + 'IdListing:' + ISNULL(@IdListing1,'') + ',' + 'ClientURL:' + ISNULL(@ClientURL1,'') + ',' + 'IdAccountgroup:' + ISNULL(CAST(@IdAccountgroup AS VARCHAR),'') + ',' + 'IdAccount:' + ISNULL(CAST(@IdAccount AS VARCHAR),'') + ',' + 'OfficeName:' + ISNULL(@AccountName,'') + ',' + 'AgentAddress1:' + ISNULL(@AgentAddress1,'') + ',' + 'AgentAddress2:' + ISNULL(@AgentAddress2,'') + ',' + 'AgentFullName:' + ISNULL(@AgentFullName,'') + ',' + 'IdAppuserContext:' + ISNULL(CAST(@IdAppuserContext1 AS VARCHAR),'') + ',' + 'IdAgent:' + ISNULL(@IdAgent1,'') + ',' + 'PropertyWebsiteCreateLink:' + ISNULL(@PropertyWebsiteLink_Pre1,'')+ISNULL(@Token1,'')+ISNULL(@PropertyWebsiteLink_Post1,'')+ISNULL(@IdListing1,'')
			
			IF (ISNULL(@AgentEmailAddress1, '') <> '')
			BEGIN
				EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdnotificationType
					,@Comments = 'Agent NewListings Notification'
					,@IdAppUserContext = @IdAppuserContext1
					,@NotificationData = @CombinedInfo
				
				UPDATE Cache_AgentsNewListings_SIR
				SET [NotificationSent] = 1
				WHERE IdListing = @IdListing 
				AND Id = @Min				
			END

			SET @Min = @Min + 1
		END
	END
END
GO

GRANT EXEC
	ON [dbo].Usp_Refresh_SIRAgents_NewListings_Notification
	TO [crm]