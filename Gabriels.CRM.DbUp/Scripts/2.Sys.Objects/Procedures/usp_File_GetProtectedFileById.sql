SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_File_GetProtectedFileById') IS NOT NULL
    DROP PROCEDURE usp_File_GetProtectedFileById
GO

CREATE PROCEDURE [dbo].[usp_File_GetProtectedFileById]
	@IdAppUserContext INT,
	@IdFile INT,
	@Password VARCHAR(200) = ''
AS
BEGIN

	--08/31/15: Adjust dates with UTC offset for display


	DECLARE @IdAgent AS VARCHAR(50),
			@IdAccount AS INT,
			@IdAccountGroup AS INT,
			@RecordType AS INT
	
	
	SELECT
		@IdAgent = IdAgent,
		@IdAccount = IdAccount,
		@IdAccountGroup = IdAccountGroup,
		@RecordType = RecordType
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext
	
	
	IF @IdAgent IS NOT NULL
		BEGIN
			SELECT
				IdFile,
				IdSource,
				FileName,
				FileSize,
				StorageAccessKey,
				IdAgent,
				DateCreated			= DateCreated
			FROM dbo.File_Protected
			WHERE IdFile = @IdFile
				AND (PasswordProtection = @Password OR @RecordType >= 3 OR IdAgent = @IdAgent)
				AND Active = 'Y'
		END

END	

GO

GRANT EXEC 
	ON [dbo].usp_File_GetProtectedFileById 
	TO [crm]
