SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateCalendarExternalSyncId') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateCalendarExternalSyncId
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateCalendarExternalSyncId] @IdCalendarEvent INT
	,@ExternalSyncId VARCHAR(500) = NULL
	,@AuthenticationToken VARCHAR(500) = NULL
	,@SyncProviderType INT = 1
AS
BEGIN
	--------------------------------------
	-- Update Contact
	--------------------------------------
	UPDATE dbo.Calendar_ExternalSync
	SET ExternalSyncId = ISNULL(@ExternalSyncId, ExternalSyncId)
	WHERE IdCalendar = @IdCalendarEvent
		AND SyncProviderType = @SyncProviderType
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateCalendarExternalSyncId
	TO [crm]