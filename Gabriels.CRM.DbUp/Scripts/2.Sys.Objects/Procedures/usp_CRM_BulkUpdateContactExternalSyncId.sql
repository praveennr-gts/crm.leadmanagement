SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_BulkUpdateContactExternalSyncId') IS NOT NULL
	DROP PROCEDURE usp_CRM_BulkUpdateContactExternalSyncId
GO

CREATE PROCEDURE usp_CRM_BulkUpdateContactExternalSyncId @ContactBulkSync ContactBulkSyncTVP READONLY
AS
BEGIN
	UPDATE a
	SET a.ExternalSyncId = b.ExternalSyncId
	FROM Contact_ExternalSync a
	INNER JOIN @ContactBulkSync b ON a.Idcontact = b.IdContact
		AND a.SyncProviderType = b.SyncProviderType
	WHERE ISNULL(b.ExternalSyncId, '') <> ''

	INSERT INTO Contact_ExternalSync (
		Idcontact
		,ExternalSyncId
		,SyncProviderType
		)
	SELECT a.Idcontact
		,a.ExternalSyncId
		,a.SyncProviderType
	FROM @ContactBulkSync a
	LEFT JOIN Contact_ExternalSync b ON a.Idcontact = b.IdContact
		AND a.SyncProviderType = b.SyncProviderType
	WHERE b.Idcontact IS NULL
		AND ISNULL(a.ExternalSyncId, '') <> ''
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_BulkUpdateContactExternalSyncId
	TO [crm]