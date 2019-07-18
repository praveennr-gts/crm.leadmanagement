SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_SoleilSIR_ListingPriceUpdate_Notification') IS NOT NULL
	DROP PROCEDURE usp_CRM_SoleilSIR_ListingPriceUpdate_Notification
GO

CREATE PROCEDURE [dbo].[usp_CRM_SoleilSIR_ListingPriceUpdate_Notification]
AS
BEGIN
	DECLARE @Body VARCHAR(max)
		,@Subject VARCHAR(200)
		,@CCAddress VARCHAR(200)
		,@ListingUrl VARCHAR(500) = 'https://www.soleilsir.com/id/'
		,@TempBody VARCHAR(max)

	SELECT @Body = Body
		,@Subject = Subject
	FROM EmailTemplate WITH (NOLOCK)
	WHERE IdEmailTemplate = 27879

	SELECT a.Idlisting
		,StartDate
		,EndDate
		,IdContactShowingAgent
	INTO #ShowingDetails
	FROM Listing_ShowingEvent a
	INNER JOIN CRM_Listings.dbo.DP_CRMExport_SIR_SOLEIL b ON a.IdListing = '453-l-' + b.IdListing
	WHERE a.IdListing LIKE '453%'
		AND IdShowingEventType = 10
		AND StartDate >= Convert(DATE, dateadd(mm, - 12, getdate()))
		AND b.dates=Convert(date,Getdate())

	CREATE TABLE #listings (
		IdNo INT Identity(1, 1)
		,Idlisting VARCHAR(30)
		)

	INSERT INTO #listings (Idlisting)
	SELECT DISTINCT Idlisting
	FROM #ShowingDetails

	CREATE TABLE #Agents (
		IdAgentNo INT Identity(1, 1)
		,IdContact INT
		)

	DECLARE @MinListingId INT
		,@MaxListingId INT
		,@Idlisting VARCHAR(30)
		,@AgentName VARCHAR(200)
		,@MinIdcon INT
		,@MaxIdcon INT
		,@AgentEmail VARCHAR(100)
		,@Idcontact INT

	SELECT @MinListingId = Min(IdNo)
		,@MaxListingId = Max(IdNo)
	FROM #listings

	WHILE @MinListingId <= @MaxListingId
	BEGIN
		SELECT @Idlisting = Idlisting
		FROM #listings
		WHERE IdNo = @MinListingId

		SET @ListingUrl = @ListingUrl + @Idlisting

		INSERT INTO #Agents (IdContact)
		SELECT DISTINCT IdContactShowingAgent
		FROM #ShowingDetails
		WHERE Idlisting = @Idlisting

		SELECT @MinIdcon = Min(IdAgentNo)
			,@MaxIdcon = max(IdAgentNo)
		FROM #Agents

		WHILE @MinIdcon <= @MaxIdcon
		BEGIN
			SELECT @Idcontact = Idcontact
			FROM #Agents
			WHERE IdAgentNo = @MinIdcon

			SELECT @AgentName = ISNULL(Firstname,'')+' '+ISNULL(LastName,'')
			FROM contact
			WHERE idcontact = @Idcontact
				AND SubscribedToEmails = 1

			SELECT @AgentEmail = Email
			FROM ContactEmails
			WHERE idcontact = @Idcontact
				AND [Primary] = 1

			SET @TempBody = @Body
			SET @TempBody = REPLACE(Replace(@TempBody, '{{ContactFirstName}}', @AgentName), '{{ListingUrl}}', @ListingUrl)

			-----SET @AgentEmail='praveennrjobs@gmail.com'

			IF ISNULL(@TempBody, '') <> ''
				AND ISNULL(@AgentEmail, '') <> ''
				INSERT INTO dbo.queue_email (
					FromAddress
					,ToAddress
					,BCCAddress
					,[Subject]
					,Body
					,DateCreated
					,IdSMTPConfig
					)
				SELECT 'Soleil SIR <info@soleilsir.com>'
					,ISNULL(@AgentEmail, '')
					,'praveen@gabriels.net,ragulbalakrishnan89@gmail.com'
					,ISNULL(@Subject, '')
					,ISNULL(@TempBody, '')
					,Getdate()
					,131

			SET @MinIdcon = @MinIdcon + 1
			SET @Idcontact = NULL
			SET @AgentName = NULL
			SET @AgentEmail = NULL
		END

		DELETE
		FROM #Agents

		SET @ListingUrl = 'https://www.soleilsir.com/id/'
		SET @MinListingId = @MinListingId + 1
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_SoleilSIR_ListingPriceUpdate_Notification
	TO [crm]