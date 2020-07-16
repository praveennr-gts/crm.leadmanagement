SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ScheduleListingAnnouncementNotifications') IS NOT NULL
	DROP PROCEDURE usp_Utility_ScheduleListingAnnouncementNotifications
GO

CREATE PROCEDURE [dbo].[usp_Utility_ScheduleListingAnnouncementNotifications] @IdWebsite INT
	,@IdListing VARCHAR(50)
	,@IdMkListingAutomation INT
	,@Body VARCHAR(MAX)
AS
BEGIN
	IF EXISTS (
			SELECT 1
			FROM MKListingAutomation_AnnouncementNotification_Content
			WHERE IdMkListingAutomation = @IdMkListingAutomation
			)
		UPDATE MKListingAutomation_AnnouncementNotification_Content
		SET Body = @Body
		WHERE IdMkListingAutomation = @IdMkListingAutomation
	ELSE
		INSERT INTO MKListingAutomation_AnnouncementNotification_Content (
			IdWebsite
			,IdListing
			,IdMkListingAutomation
			,Body
			)
		SELECT @IdWebsite
			,@IdListing
			,@IdMkListingAutomation
			,@Body
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_ScheduleListingAnnouncementNotifications
	TO [crm]