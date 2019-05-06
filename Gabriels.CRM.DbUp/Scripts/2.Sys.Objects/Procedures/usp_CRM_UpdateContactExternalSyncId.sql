SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateContactExternalSyncId') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateContactExternalSyncId
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateContactExternalSyncId] @IdContact INT
	,@ExternalSyncId VARCHAR(500) = NULL
	,@AuthenticationToken VARCHAR(500) = NULL
	,@SyncProviderType INT = 1
AS
BEGIN
	--------------------------------------
	-- Update Contact
	--------------------------------------
	IF(EXISTS(SELECT * FROM Contact_ExternalSync WHERE IdContact = @IdContact AND SyncProviderType = @SyncProviderType))
	BEGIN
		UPDATE dbo.Contact_ExternalSync
		SET ExternalSyncId = ISNULL(@ExternalSyncId, ExternalSyncId)
		WHERE IdContact = @IdContact
			AND SyncProviderType = @SyncProviderType
	END
	ELSE 
	BEGIN
		INSERT INTO Contact_ExternalSync (
			Idcontact
			,ExternalSyncId
			,SyncProviderType)
		SELECT @IdContact
				,ISNULL(@ExternalSyncId, '')
				,@SyncProviderType
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateContactExternalSyncId
	TO [crm]