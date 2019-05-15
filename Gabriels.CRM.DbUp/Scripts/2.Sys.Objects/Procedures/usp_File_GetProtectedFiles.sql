SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_File_GetProtectedFiles') IS NOT NULL
	DROP PROCEDURE usp_File_GetProtectedFiles
GO

CREATE PROCEDURE [dbo].[usp_File_GetProtectedFiles]
	@AuthenticationToken VARCHAR(500),
	@IdFileType INT,
	@IdSource VARCHAR(50)
AS
BEGIN

	--08/31/15: Adjust dates with UTC offset for display


	DECLARE @IdAgent AS VARCHAR(50),
			@IdAccount AS INT,
			@IdAccountGroup AS INT,
			@RecordType AS INT
	

	SELECT 
		@RecordType = RecordType,
		@IdAgent = IdRecord,
		@IdAccount = IdAccount,
		@IdAccountGroup = IdAccountGroup
	FROM dbo.AppUser
	WHERE AuthenticationToken = @AuthenticationToken
	
	
	IF @IdFileType = 2
		BEGIN
			SELECT
				IdFile				= a.IdFile,
				[FileName]			= a.[FileName],
				FileSize			= a.FileSize,
				DateCreated			= a.DateCreated,
				PasswordProtected	= CASE WHEN a.PasswordProtection = '' OR @RecordType >= 3 OR a.IdAgent = @IdAgent THEN 'N' ELSE 'Y' END,
				IdDocumentType		= b.IdDocumentType
			FROM dbo.File_Protected a
				LEFT JOIN dbo.GTS_CustomerDocument b
					ON a.IdFile = b.IdFile
			WHERE a.IdFileType = @IdFileType
				AND a.IdSource = @IdSource
				AND (@RecordType >=3 OR a.IsPrivate = 'N' OR a.IdAgent = @IdAgent)
				AND a.Active = 'Y'
		END
		
	ELSE
		BEGIN
			SELECT
				IdFile				= IdFile,
				[FileName]			= [FileName],
				FileSize			= FileSize,
				DateCreated			= DateCreated,
				PasswordProtected	= CASE WHEN PasswordProtection = '' OR @RecordType >= 3 OR IdAgent = @IdAgent THEN 'N' ELSE 'Y' END
			FROM dbo.File_Protected
			WHERE IdFileType = @IdFileType
				AND IdSource = @IdSource
				AND (@RecordType >=3 OR IsPrivate = 'N' OR IdAgent = @IdAgent)
				AND Active = 'Y'	
		END
END
GO

GRANT EXEC
	ON [dbo].usp_File_GetProtectedFiles
	TO [crm]