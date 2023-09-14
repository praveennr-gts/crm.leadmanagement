SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_SaveFileShareOption] @IdAppUserContext INT
	,@IdFile INT
	,@IsShared BIT
	,@IdAppUsers IntTVP READONLY
	,@FileShare ShareTVP READONLY
AS
BEGIN
	DECLARE @IdAgent VARCHAR(50) = NULL

	SELECT @IdAgent = CASE 
			WHEN RecordType > 2
				THEN NULL
			ELSE IdAgent
			END
	FROM [vw_AppUser_AppUserContexts] WITH (NOLOCK)
	WHERE IdAppuserContext = @IdAppUserContext

	EXEC usp_CRM_AddEditFileShare @IdAppUserContext = @IdAppUserContext
		,@IdFile = @IdFile
		,@FileShare = @FileShare

	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.File_public
			WHERE IdAgent = ISNULL(@IdAgent, IdAgent)
			)
	BEGIN
		UPDATE dbo.File_public
		SET IsShared = @IsShared
		WHERE IdFile = @IdFile

		DELETE
		FROM File_Public_Users
		WHERE IdFile = @IdFile

		IF @IsShared = 0
			INSERT INTO File_Public_Users (
				IdFile
				,IdAppUser
				)
			SELECT @IdFile
				,[Value]
			FROM @IdAppUsers
			WHERE [Value] IS NOT NULL

		SELECT 1 AS Result
	END
	ELSE
		SELECT 0 AS Result
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_SaveFileShareOption]
	TO [crm]