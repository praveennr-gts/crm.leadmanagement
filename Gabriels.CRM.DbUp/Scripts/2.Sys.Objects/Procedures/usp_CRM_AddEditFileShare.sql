SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AddEditFileShare] @IdAppUserContext INT
	,@IdFile INT
	,@FileShare ShareTVP READONLY
AS
BEGIN
	DELETE
	FROM FileShare
	WHERE IdAppUserContext = @IdAppUserContext
		AND IdFile = @IdFile

	IF EXISTS (
			SELECT TOP 1 1
			FROM @FileShare
			)
	BEGIN
		INSERT INTO FileShare (
			IdAppUserContext
			,IdFile
			,IdRegion
			,IdAccount
			,IdRole
			)
		SELECT @IdAppUserContext
			,@IdFile
			,CASE 
				WHEN IdRegion = 0
					THEN NULL
				ELSE IdRegion
				END
			,CASE 
				WHEN IdAccount = 0
					THEN NULL
				ELSE IdAccount
				END
			,CASE 
				WHEN IdRole = 0
					THEN NULL
				ELSE IdRole
				END
		FROM @FileShare
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddEditFileShare
	TO [crm]