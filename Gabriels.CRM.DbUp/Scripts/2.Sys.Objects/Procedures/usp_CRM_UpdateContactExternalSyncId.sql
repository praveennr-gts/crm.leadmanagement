SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_UpdateContactExternalSyncId] @IdContact INT
	,@ExternalSyncId VARCHAR(500) = NULL
	,@AuthenticationToken VARCHAR(500) = NULL
	,@SyncProviderType INT = 1
AS
BEGIN
	--------------------------------------
	-- Update Contact
	--------------------------------------
	UPDATE dbo.Contact_ExternalSync
	SET ExternalSyncId = ISNULL(@ExternalSyncId, ExternalSyncId)
	WHERE IdContact = @IdContact
		AND SyncProviderType = @SyncProviderType

	IF @@rowcount = 0
		INSERT INTO Contact_ExternalSync (
			Idcontact
			,ExternalSyncId
			,SyncProviderType
			)
		SELECT @IdContact
			,ISNULL(@ExternalSyncId, '')
			,@SyncProviderType

	INSERT INTO ContactChangeLogs (
		IdContact
		,Action
		,Source
		)
	SELECT @IdContact
		,'update'
		,'usp_CRM_UpdateContactExternalSyncId'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateContactExternalSyncId
	TO [crm]