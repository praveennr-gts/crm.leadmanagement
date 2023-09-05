SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER  PROCEDURE dbo.[usp_CRM_SIRAgents_NewListings_Followup_Notification]
AS
BEGIN
	DECLARE @LastTwoDays DATETIME
		,@IdNotificationType INT
		,@Min INT
		,@Max INT
		,@AgentName NVARCHAR(500)
		,@AgentEmailAddress NVARCHAR(500)
		,@IdAgent NVARCHAR(500)
		,@ListingAddress NVARCHAR(500)
		,@TemplateHeaderLogo NVARCHAR(500)
		,@IdListing NVARCHAR(500)
		,@IdWebsite INT
		,@ListingCity NVARCHAR(500)
		,@ListingState NVARCHAR(500)
		,@ListingZip NVARCHAR(500)
		,@ListingCountry NVARCHAR(500)
		,@IdAccountgroup INT
		,@IdAccount INT
		,@AccountName NVARCHAR(500)
		,@AgentFullName NVARCHAR(500)
		,@IdAppuserContext INT
		,@PropertyWebsiteLink_Pre NVARCHAR(500)
		,@PropertyWebsiteLink_Post NVARCHAR(500)
		,@Token NVARCHAR(500)
		,@CombinedInfo NVARCHAR(MAX)

	SET @LastTwoDays = (
			SELECT DATEADD(DD, - 2, GETDATE())
			)

	SELECT @IdNotificationType = IdNotificationType
	FROM NotificationType
	WHERE [Description] = 'Agent NewListings Followup Notification'

	CREATE TABLE #Followup_Listings (
		Id INT IDENTITY(1, 1)
		,[AgentName] [varchar](500)
		,[AgentEmailAddress] [nvarchar](500)
		,[IdAgent] [nvarchar](500)
		,[ListingAddress] [nvarchar](500)
		,[TemplateHeaderLogo] [nvarchar](500)
		,[IdListing] [nvarchar](100)
		,[IdWebsite] [int]
		,[ListingCity] [nvarchar](500)
		,[ListingState] [nvarchar](500)
		,[ListingZip] [nvarchar](500)
		,[ListingCountry] [nvarchar](500)
		,[IdAccountgroup] [int]
		,[IdAccount] [int]
		,[AccountName] [nvarchar](500)
		,[AgentFullName] [nvarchar](500)
		,[IdAppuserContext] [int]
		,[PropertyWebsiteLink_Pre] NVARCHAR(500)
		,[PropertyWebsiteLink_Post] NVARCHAR(500)
		,[Token] NVARCHAR(500)
		)

	INSERT INTO #Followup_Listings (
		[AgentName]
		,[AgentEmailAddress]
		,[IdAgent]
		,[ListingAddress]
		,[TemplateHeaderLogo]
		,[IdListing]
		,[IdWebsite]
		,[ListingCity]
		,[ListingState]
		,[ListingZip]
		,[ListingCountry]
		,[IdAccountgroup]
		,[IdAccount]
		,[AccountName]
		,[AgentFullName]
		,[IdAppuserContext]
		,[PropertyWebsiteLink_Pre]
		,[PropertyWebsiteLink_Post]
		,[Token]
		)
	SELECT a.[AgentName]
		,a.[AgentEmailAddress]
		,a.[IdAgent]
		,a.[ListingAddress]
		,a.[TemplateHeaderLogo]
		,a.[IdListing]
		,a.[IdWebsite]
		,a.[ListingCity]
		,a.[ListingState]
		,a.[ListingZip]
		,a.[ListingCountry]
		,a.[IdAccountgroup]
		,a.[IdAccount]
		,a.[AccountName]
		,a.[AgentFullName]
		,a.[IdAppuserContext]
		,a.[PropertyWebsiteLink_Pre]
		,a.[PropertyWebsiteLink_Post]
		,a.[Token]
	FROM Archive_Cache_AgentsNewListings_SIR a
	LEFT JOIN Listing_PropertyWebsite b ON a.IdListing = b.IdListing
	WHERE CONVERT(VARCHAR(10), a.ProcessedDate, 121) = CONVERT(VARCHAR(10), @LastTwoDays, 121)
		AND (
			ISNULL(b.IdListing, '') = ''
			OR b.IdListing IS NULL
			)
		AND a.[NotificationSent] = 1
		AND a.[Followup] = 0		

	IF EXISTS (
			SELECT TOP 1 1
			FROM #Followup_Listings
			)
	BEGIN
		SET @Min = 1
		SET @Max = (
				SELECT MAX(Id)
				FROM #Followup_Listings
				)

		WHILE (@Min <= @Max)
		BEGIN
			SET @AgentName = (
					SELECT AgentName
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @AgentEmailAddress = (
					SELECT AgentEmailAddress
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @ListingAddress = (
					SELECT ListingAddress
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @ListingCity = (
					SELECT SUBSTRING(ListingCity, 1, CHARINDEX(':', ListingCity))
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @ListingState = (
					SELECT ListingState
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @ListingZip = (
					SELECT ListingZip
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @ListingCountry = (
					SELECT ListingCountry
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @TemplateHeaderLogo = (
					SELECT TemplateHeaderLogo
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @IdListing = (
					SELECT Idlisting
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @IdAccount = (
					SELECT IdAccount
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @IdAccountGroup = (
					SELECT IdAccountgroup
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @AccountName = (
					SELECT AccountName
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @AgentFullName = (
					SELECT AgentFullName
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @IdAppuserContext = (
					SELECT IdAppuserContext
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @IdAgent = (
					SELECT IdAgent
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @PropertyWebsiteLink_Pre = (
					SELECT [PropertyWebsiteLink_Pre]
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @PropertyWebsiteLink_Post = (
					SELECT [PropertyWebsiteLink_Post]
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @Token = (
					SELECT [Token]
					FROM #Followup_Listings
					WHERE Id = @Min
					)
			SET @CombinedInfo = 'AgentName:' + ISNULL(@AgentName, '') + ',' + 'AgentEmail:' + ISNULL(@AgentEmailAddress, '') + ',' + 'ListingAddress:' + ISNULL(@ListingAddress, '') + ',' + 'ListingCity:' + ISNULL(@ListingCity, '') + ',' + 'ListingState:' + ISNULL(@ListingState, '') + ',' + 'ListingZip:' + ISNULL(@ListingZip, '') + ',' + 'ListingCountry:' + ISNULL(@ListingCountry, '') + ',' + 'TemplateHeaderLogo:' + ISNULL(@TemplateHeaderLogo, '') + ',' + 'IdListing:' + ISNULL(@IdListing, '') + ',' + 'IdAccountgroup:' + ISNULL(CAST(@IdAccountgroup AS VARCHAR), '') + ',' + 'IdAccount:' + ISNULL(CAST(@IdAccount AS VARCHAR), '') + ',' + 'OfficeName:' + ISNULL(@AccountName, '') + ',' + 'AgentFullName:' + ISNULL(@AgentFullName, '') + ',' + 'IdAppuserContext:' + ISNULL(CAST(@IdAppuserContext AS VARCHAR), '') + ',' + 'IdAgent:' + ISNULL(@IdAgent, '') + ',' + 'PropertyWebsiteCreateLink:' + ISNULL(@PropertyWebsiteLink_Pre,'')+ISNULL(@Token,'')+ISNULL(@PropertyWebsiteLink_Post,'')+ISNULL(@IdListing,'')

			IF (ISNULL(@AgentEmailAddress, '') <> '')
			BEGIN
				EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdnotificationType
					,@Comments = 'Agent NewListings Followup Notification'
					,@IdAppUserContext = @IdAppuserContext
					,@NotificationData = @CombinedInfo
					
				UPDATE [Archive_Cache_AgentsNewListings_SIR] 
				SET [Followup] = 1
				WHERE IdListing = @IdListing 	
				AND CONVERT(VARCHAR(10), ProcessedDate, 121) = CONVERT(VARCHAR(10), @LastTwoDays, 121)
				
			END
			
			

			SET @Min = @Min + 1
		END
	END

	DROP TABLE #Followup_Listings
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SIRAgents_NewListings_Followup_Notification
	TO [crm]