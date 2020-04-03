SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_DeleteContactExternalSyncId') IS NOT NULL
	DROP PROCEDURE usp_CRM_DeleteContactExternalSyncId
GO

CREATE PROCEDURE [dbo].[usp_CRM_DeleteContactExternalSyncId] @IdContact INT
	,@ExternalSyncId VARCHAR(500) = NULL
	,@SyncProviderType INT
AS
BEGIN
	IF ISNULL(@ExternalSyncId, '') <> ''
	BEGIN
		DELETE FROM dbo.Contact_ExternalSync
		WHERE IdContact = @IdContact
			AND ExternalSyncId = @ExternalSyncId
			AND SyncProviderType = @SyncProviderType
	END
	ELSE
	BEGIN
		DELETE FROM dbo.Contact_ExternalSync
		WHERE IdContact = @IdContact
			AND SyncProviderType = @SyncProviderType
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteContactExternalSyncId
	TO [crm]