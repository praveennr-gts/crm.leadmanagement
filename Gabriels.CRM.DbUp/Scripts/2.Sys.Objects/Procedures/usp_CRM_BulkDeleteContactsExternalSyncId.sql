SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_CRM_BulkDeleteContactsExternalSyncId] @IdContact intTVP READONLY
	,@ExternalSyncId VARCHAR(500) = NULL
	,@SyncProviderType INT
AS
BEGIN
	DECLARE @MinContId INT
		,@MaxContId INT
		,@DelIdContact INT

	CREATE TABLE #TempContact (
		ID INT IDENTITY(1, 1)
		,IdContact INT
		)

	INSERT INTO #TempContact (IdContact)
	SELECT VALUE
	FROM @IdContact

	SELECT @MaxContId = MAX(ID)
		,@MinContId = MIN(ID)
	FROM #TempContact

	WHILE @MinContId <= @MaxContId
	BEGIN
		SELECT @DelIdContact = IdContact
		FROM #TempContact
		WHERE ID = @MinContId

		IF ISNULL(@ExternalSyncId, '') <> ''
		BEGIN
			DELETE
			FROM dbo.Contact_ExternalSync
			WHERE IdContact = @DelIdContact
				AND ExternalSyncId = @ExternalSyncId
				AND SyncProviderType = @SyncProviderType
		END
		ELSE
		BEGIN
			DELETE
			FROM dbo.Contact_ExternalSync
			WHERE IdContact = @DelIdContact
				AND SyncProviderType = @SyncProviderType
		END

		SET @MinContId = @MinContId + 1
	END
END

GO
GRANT EXEC
	ON [dbo].[usp_CRM_BulkDeleteContactsExternalSyncId]
	TO [crm]