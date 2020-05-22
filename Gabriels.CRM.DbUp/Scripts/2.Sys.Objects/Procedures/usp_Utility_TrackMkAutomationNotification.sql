SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_TrackMkAutomationNotification') IS NOT NULL
	DROP PROCEDURE usp_Utility_TrackMkAutomationNotification
GO

CREATE PROCEDURE [dbo].[usp_Utility_TrackMkAutomationNotification] @ValidationToken VARCHAR(2500)
AS
BEGIN
	UPDATE MkListingAutomation_Notification
	SET IdStatus = 10
	WHERE ValidationToken = @ValidationToken
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_TrackMkAutomationNotification
	TO [crm]