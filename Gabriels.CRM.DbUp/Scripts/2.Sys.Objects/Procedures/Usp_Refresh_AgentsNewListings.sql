SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[Usp_Refresh_AgentsNewListings]
AS
BEGIN
	DECLARE @IdNotificationType INT

	SELECT @IdNotificationType = IdNotificationType
	FROM NotificationType
	WHERE [Description] = 'Agent NewListings Notification'

	INSERT INTO Archieve_Cache_AgentsNewListings (
		AgentName
		,AgentEmailAddress
		,IdAgent
		,ListingAddress
		,ListingDate
		,ProcessedDate
		,UserAccount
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
		)
	SELECT AgentName
		,AgentEmailAddress
		,IdAgent
		,ListingAddress
		,ListingDate
		,GETDATE()
		,UserAccount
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
	FROM Cache_AgentsNewListings

	TRUNCATE TABLE Cache_AgentsNewListings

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
		)
	SELECT Address
		,CASE WHEN AddrCity Like '%:%' THEN SUBSTRING(AddrCity,1,CHARINDEX(':',AddrCity)-1) ELSE AddrCity END
		,CASE WHEN AddrState Like '%:%' THEN SUBSTRING(AddrState,1,CHARINDEX(':',AddrState)-1) ELSE AddrState END
		,CASE WHEN AddrZip Like '%:%' THEN SUBSTRING(AddrZip,1,CHARINDEX(':',AddrZip)-1) ELSE AddrZip END
		,CASE WHEN AddrCountry Like '%:%' THEN SUBSTRING(AddrCountry,1,CHARINDEX(':',AddrCountry)-1) ELSE AddrCountry END
		,REPLACE(SUBSTRING(c.Value, CHARINDEX('a', c.value), LEN(c.value)), 'a-', '') AS IdAgent
		,DateNewGTS AS ListingDate
		,REPLACE(SUBSTRING(CF.TemplateHeaderLogo, CHARINDEX(':',CF.TemplateHeaderLogo), LEN(CF.TemplateHeaderLogo)),':','')
		,a.IdListing
		,'//'+CACA.WebsiteUrl+'/ListingDetail/'
		,d.IdWebsite
		,VAAC.IdAppuserContext
	FROM CRM_AffinityData.crm.CityHomes_Endeca_Listings a WITH (NOLOCK)
	INNER JOIN CRM_AffinityData.crm.CityHomes_Endeca_ListingsByIdWebsite b WITH (NOLOCK) ON a.IdListing = b.IdListing
	INNER JOIN Configuration_AgentNewListings d WITH (NOLOCK) ON b.IdWebsite = d.IdWebsite
	INNER JOIN Configuration_Feature CF WITH (NOLOCK) ON d.IdAccountgroup = CF.IdAccountGroup AND d.IdAccount = CF.IdAccount
	INNER JOIN Configuration_AccountGroupCRMUrlAssociation CACA WITH (NOLOCK) ON d.IdAccountgroup = CACA.IdAccountGroup AND d.IdAccount = CACA.IdAccount
	INNER JOIN CRM_AffinityData.crm.CityHomes_Endeca_ListingsAgents c WITH (NOLOCK) ON b.IdListing_Web = c.IdListing_Web
	LEFT JOIN vw_AppUser_AppUserContexts VAAC WITH (NOLOCK) ON REPLACE(SUBSTRING(c.Value, CHARINDEX('a', c.value), LEN(c.value)), 'a-', '') = VAAC.IdAgent AND DefaultContext = 1
	WHERE CONVERT(VARCHAR(10), DateNewGTS, 121) = CONVERT(VARCHAR(10), GETDATE() - 1, 101)  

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

			SELECT [Value] AS IdAgent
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
				,CASE 
					WHEN EXISTS (
							SELECT TOP 1 1
							FROM vw_AppUser_AppUserContexts
							WHERE IdAccountGroup = 680
								AND IdAgent = [Value]
							)
						THEN 1
					ELSE 0
					END AS UserAccount
			INTO #SplitAgents
			FROM dbo.Split(@IdAgent, '^') a
			WHERE ISNULL(a.Value, '') <> ''

			INSERT INTO Cache_AgentsNewListings (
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
				,UserAccount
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
				)
			SELECT b.FirstName
				,b.Email
				,a.IdAgent
				,a.ListingAddress
				,a.ListingCity
				,a.ListingState
				,a.ListingZip
				,a.ListingCountry
				,a.ListingDate
				,GETDATE()
				,a.UserAccount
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
			FROM #SplitAgents a
			INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAgent = b.IdAgent
			INNER JOIN Cache_ParentAccounts d ON d.IdAccount = b.IdAccount
				AND d.IdAccountGroup = b.IdAccountGroup
			INNER JOIN Configuration_AgentNewListings e ON d.IdWebsite = e.IdWebsite
			LEFT JOIN Cache_Agent_ContactInfo c WITH (NOLOCK) ON b.IdAgent = c.IdAgent
				AND b.IdAccountGroup = c.IdAccountGroup
			WHERE a.UserAccount = 1
				AND b.Active = 'Y'

			INSERT INTO Cache_AgentsNewListings (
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
				,UserAccount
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
				)
			SELECT b.AgentNameFirst
				,b.AgentEmail
				,a.IdAgent
				,a.ListingAddress
				,a.ListingCity
				,a.ListingState
				,a.ListingZip
				,a.ListingCountry
				,a.ListingDate
				,GETDATE()
				,a.UserAccount
				,a.TemplateHeaderLogo
				,a.IdListing
				,a.ClientURL
				,a.IdWebsite
				,b.IdAccountGroup
				,b.IdAccount
				,d.AccountName
				,ca.AccountAddress1
				,ca.AccountAddress2
				,b.AgentNameFirst+' '+b.AgentNameLast
				,NULL
			FROM #SplitAgents a
			INNER JOIN Cache_Agent b ON a.IdAgent = b.IdAgent
			INNER JOIN Cache_ParentAccounts d ON d.IdAccount = b.IdAccount
				AND d.IdAccountGroup = b.IdAccountGroup
			INNER JOIN Configuration_AgentNewListings e ON d.IdWebsite = e.IdWebsite
			LEFT JOIN Cache_AgentsNewListings c ON b.AgentEmail = c.AgentEmailAddress
			LEFT JOIN Cache_Agent_ContactInfo ca WITH (NOLOCK) ON b.IdAgent = ca.IdAgent
				AND b.IdAccountGroup = ca.IdAccountGroup AND b.IdWebsite = ca.IdWebsite
			WHERE a.UserAccount = 0
				AND c.AgentEmailAddress IS NULL

			SET @MinId = @MinId + 1

			DROP TABLE #SplitAgents
		END
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM Cache_AgentsNewListings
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

		SET @Min = 1
		SET @Max = (
				SELECT MAX(Id)
				FROM Cache_AgentsNewListings
				)

		WHILE (@Min <= @Max)
		BEGIN
			SET @AgentName1 = (
					SELECT AgentName
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @AgentEmailAddress1 = (
					SELECT AgentEmailAddress
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @ListingAddress1 = (
					SELECT ListingAddress
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @ListingCity1 = (
					SELECT SUBSTRING(ListingCity,1,CHARINDEX(':',ListingCity))
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @ListingState1 = (
					SELECT ListingState
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @ListingZip1 = (
					SELECT ListingZip
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @ListingCountry1 = (
					SELECT ListingCountry
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @TemplateHeaderLogo1 = (
					SELECT TemplateHeaderLogo
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @UserAccount = (
					SELECT UserAccount
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @IdListing1 = (
					SELECT Idlisting
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @ClientURL1 = (
					SELECT ClientURL
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @IdAccount = (
					SELECT IdAccount
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @IdAccountGroup = (
					SELECT IdAccountgroup
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @AccountName = (
					SELECT AccountName
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @AgentAddress1 = (
					SELECT AgentAddress1
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @AgentAddress2 = (
					SELECT AgentAddress2
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @AgentFullName = (
					SELECT AgentFullName
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @IdAppuserContext1 = (
					SELECT IdAppuserContext
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					)
			SET @IdAgent1 = (
					SELECT IdAgent
					FROM Cache_AgentsNewListings
					WHERE Id = @Min
					) 
			SET @CombinedInfo = 'AgentName:' + ISNULL(@AgentName1,'') + ',' + 'AgentEmail:' + ISNULL(@AgentEmailAddress1,'') + ',' + 'ListingAddress:' + ISNULL(@ListingAddress1,'') + ',' + 'ListingCity:' + ISNULL(@ListingCity1,'') + ',' + 'ListingState:' + ISNULL(@ListingState1,'') + ',' + 'ListingZip:' + ISNULL(@ListingZip1,'') + ',' + 'ListingCountry:' + ISNULL(@ListingCountry1,'') + ',' + 'TemplateHeaderLogo:' + ISNULL(@TemplateHeaderLogo1,'') + ',' + 'UserAccount:' + CAST(@UserAccount AS VARCHAR) + ',' + 'IdListing:' + ISNULL(@IdListing1,'') + ',' + 'ClientURL:' + ISNULL(@ClientURL1,'') + ',' + 'IdAccountgroup:' + ISNULL(CAST(@IdAccountgroup AS VARCHAR),'') + ',' + 'IdAccount:' + ISNULL(CAST(@IdAccount AS VARCHAR),'') + ',' + 'OfficeName:' + ISNULL(@AccountName,'') + ',' + 'AgentAddress1:' + ISNULL(@AgentAddress1,'') + ',' + 'AgentAddress2:' + ISNULL(@AgentAddress2,'') + ',' + 'AgentFullName:' + ISNULL(@AgentFullName,'') + ',' + 'IdAppuserContext:' + ISNULL(@IdAppuserContext1,'') + ',' + 'IdAgent:' + ISNULL(@IdAgent1,'')
			
			IF (ISNULL(@AgentEmailAddress1, '') <> '')
			BEGIN
				EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdnotificationType
					,@Comments = 'Agent NewListings Notification'
					,@IdAppUserContext = @IdAppuserContext1
					,@NotificationData = @CombinedInfo
			END

			SET @Min = @Min + 1
		END
	END
END
GO
GRANT EXEC
	ON [Usp_Refresh_AgentsNewListings]
	TO CRM