SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateCampaign') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateCampaign
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateCampaign] @IdCampaign INT
	,@Name VARCHAR(500) = NULL
	,@IdLead INT = NULL
	,@Frequency INT = NULL
	,@SearchRegionId VARCHAR(500) = NULL
	,@SearchAddress VARCHAR(500) = NULL
	,@SearchKeyword VARCHAR(500) = NULL
	,@SearchPropertyType VARCHAR(500) = NULL
	,@SearchLifeStyle VARCHAR(500) = NULL
	,@SearchChannel VARCHAR(500) = NULL
	,@SearchBedroom INT = NULL
	,@SearchBathroom INT = NULL
	,@SearchPriceMin INT = NULL
	,@SearchPriceMax INT = NULL
	,@OpenHouse VARCHAR(10) = NULL
	,@SearchParking VARCHAR(50) = NULL
	,@SearchLotAcreage VARCHAR(50) = NULL
	,@DataSourceType VARCHAR(50) = NULL
	,@SerializedFilters VARCHAR(MAX) = NULL
	,@CreatedBy VARCHAR(50) = NULL
	,@Active CHAR(1) = NULL
	,@Reset CHAR(1) = NULL
AS
BEGIN
	----------------------------------------------------------------------------
	-- Temp Variables
	----------------------------------------------------------------------------
	DECLARE @IdCampaignType INT
		,@ID INT

	----------------------------------------------------------------------------
	-- Update Campaign
	----------------------------------------------------------------------------
	UPDATE dbo.Campaign
	SET Name = ISNULL(@Name, Name)
		,IdLead = ISNULL(@IdLead, IdLead)
		,DateCreated = GETDATE()
		,CreatedBy = ISNULL(@CreatedBy, CreatedBy)
		,Active = ISNULL(@Active, Active)
	WHERE IdCampaign = @IdCampaign

	----------------------------------------------------------------------------
	-- Update Listing Search Campaign
	----------------------------------------------------------------------------
	UPDATE dbo.Campaign_ListingSearch
	SET Frequency = ISNULL(@Frequency, Frequency)
		,SearchRegionId = ISNULL(@SearchRegionId, SearchRegionId)
		,SearchAddress = ISNULL(@SearchAddress, SearchAddress)
		,SearchKeyword = ISNULL(@SearchKeyword, SearchKeyword)
		,SearchPropertyType = ISNULL(@SearchPropertyType, SearchPropertyType)
		,SearchLifeStyle = ISNULL(@SearchLifeStyle, SearchLifeStyle)
		,SearchChannel = ISNULL(@SearchChannel, SearchChannel)
		,SearchBedroom = ISNULL(@SearchBedroom, SearchBedroom)
		,SearchBathroom = ISNULL(@SearchBathroom, SearchBathroom)
		,SearchPriceMin = ISNULL(@SearchPriceMin, SearchPriceMin)
		,SearchPriceMax = ISNULL(@SearchPriceMax, SearchPriceMax)
		,OpenHouse = ISNULL(@OpenHouse, OpenHouse)
		,DataSourceType = ISNULL(@DataSourceType, DataSourceType)
		,SerializedFilters = ISNULL(@SerializedFilters, SerializedFilters)
		,DateReset = CASE 
			WHEN @Reset = 'Y'
				THEN GETDATE()
			ELSE DateReset
			END
	WHERE IdCampaign = @IdCampaign

	----------------------------------------------------------------------------
	-- Update Drip Marketing Campaign (Setting Inactive Only)
	----------------------------------------------------------------------------
	SELECT @IdCampaignType = IdCampaignType
	FROM dbo.Campaign
	WHERE IdCampaign = @IdCampaign

	IF @Active = 'N'
		AND @IdCampaignType = 50
	BEGIN
		----------------- Drip Emails -----------------
		UPDATE dbo.Queue_DripEmail
		SET ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ScheduledFailed'
				) --Set Deleted
		WHERE IdCampaign = @IdCampaign
			AND (
				ProcessStatus = (
					SELECT IdEmailProcessStatus
					FROM Configuration_EmailProcessStatus
					WHERE [NAME] = 'ReadyToProcess'
					)
				OR ProcessStatus = (
					SELECT IdEmailProcessStatus
					FROM Configuration_EmailProcessStatus
					WHERE [NAME] = 'Scheduled'
					)
				) --Pending or Scheduled Emails

		----------------- Drip Events -----------------
		SELECT IdCalendarEvent
		INTO #ActiveDripEvents
		FROM dbo.CalendarEvent
		WHERE IdCampaign = @IdCampaign
			AND IdEventStatus = 10 --Active

		SELECT @ID = MIN(IdCalendarEvent)
		FROM #ActiveDripEvents

		WHILE @ID IS NOT NULL
		BEGIN
			EXEC usp_CRM_DeleteCalendarEvent @IdCalendarEvent = @ID
				,@AuthenticationToken = ''
				,@ForceUpdate = 'Y' --Force the deletion without authentication

			SELECT @ID = MIN(IdCalendarEvent)
			FROM #ActiveDripEvents
			WHERE IdCalendarEvent > @ID
		END
	END

	-- If user deletes a scheduled drip email. The drip email will not be triggered.
	IF @Active = 'N'
		AND @IdCampaignType = 1000
		AND EXISTS (
			SELECT *
			FROM dbo.Queue_DripEmail
			WHERE ProcessStatus = (
					SELECT IdEmailProcessStatus
					FROM Configuration_EmailProcessStatus
					WHERE [NAME] = 'Scheduled'
					)
				AND IdCampaign = @IdCampaign
			)
	BEGIN
		UPDATE dbo.Queue_DripEmail
		SET ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ScheduledFailed'
				)
		WHERE ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'Scheduled'
				)
			AND IdCampaign = @IdCampaign
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateCampaign
	TO [crm]