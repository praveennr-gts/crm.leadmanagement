SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_CreateShowingEvent') IS NOT NULL
	DROP PROCEDURE usp_Listing_CreateShowingEvent
GO

CREATE PROCEDURE [dbo].[usp_Listing_CreateShowingEvent]
	@IdListing VARCHAR(50)
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdContactShowingAgent INT
	,@IdShowingStatusOption INT
	,@Note VARCHAR(MAX)
	,@IdListingAgent VARCHAR(200) = NULL
	,@Buyer VARCHAR(200) = ''
AS
BEGIN
	INSERT INTO dbo.Listing_ShowingEvent (
		IdListing
		,StartDate
		,EndDate
		,IdContactShowingAgent
		,IdShowingStatusOption
		,Note
		,Buyer
		)
	VALUES (
		@IdListing
		,@StartDate
		,@EndDate
		,@IdContactShowingAgent
		,@IdShowingStatusOption
		,@Note
		,@Buyer
		)

	DECLARE @IdShowingEvent INT

	SET @IdShowingEvent = SCOPE_IDENTITY()

	IF ISNULL(@IdListingAgent, '') <> ''
	BEGIN
		INSERT INTO dbo.Queue_EmailNotification (
			IdNotificationType
			,IdShowingEvent
			,IdListingAgent
			,ProcessStatus
			)
		VALUES (
			10
			,-- ListingShowing Event
			@IdShowingEvent
			,-- IdShowingEvent - int
			@IdListingAgent
			,-- IdListingAgent - int
			(
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				) -- ProcessStatus - int
			)

		DECLARE @IdNotificationEmail INT = SCOPE_IDENTITY();

		EXEC usp_CRM_Redis_AddNotification @IdNotificationEmail
	END

	IF @IdListing LIKE '570-l-%'
	BEGIN
		DECLARE @IdAppUser INT

		SET @IdAppUser = (
				SELECT TOP 1 IdAppUser
				FROM vw_AppUser_AppUserContexts
				WHERE IdAccount = 83411
					AND RecordType = 3
					AND Active = 'Y'
				ORDER BY idappuser
				)

		INSERT INTO CalendarEvent (
			IdEventType
			,Title
			,Description
			,IsPrivate
			,StartDate
			,EndDate
			,DateCreated
			,IdEventStatus
			,IdListing
			,IdAppUser
			)
		SELECT 10
			,@IdListing + ' Listing Showing Event'
			,@IdListing + ' Listing Showing Event'
			,'N'
			,@StartDate
			,@EndDate
			,Getdate()
			,10
			,@IdListing
			,@IdAppUser
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_CreateShowingEvent
	TO [crm]