SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_File_UpdateFile] @IdFile INT
	,@IdParentFile INT = NULL
	,@FileName VARCHAR(500) = NULL
	,@IdAgent VARCHAR(50) = NULL
	,@Tag VARCHAR(50) = NULL
	,@IdAppUserContext INT
	,@IdListing VARCHAR(100) = NULL
AS
BEGIN
	DECLARE @IdRecord AS VARCHAR(50)
	DECLARE @IdAccount AS INT
	DECLARE @IdAccountGroup AS INT
		,@AccountHierarchy NVARCHAR(200)

	SELECT @IdRecord = IdAgent
		,@IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	IF @IdRecord IS NOT NULL
		UPDATE dbo.File_Public
		SET IdParentFile = ISNULL(@IdParentFile, IdParentFile)
			,[FileName] = ISNULL(@FileName, [FileName])
			,IdAgent = ISNULL(@IdAgent, IdAgent)
			,Tag = ISNULL(@Tag, Tag)
			,IdListing = ISNULL(@IdListing, IdListing)
		WHERE IdFile = @IdFile
			AND (
				IdAccount = @IdAccount
				OR AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			AND IdAccountGroup = @IdAccountGroup
END
GO

GRANT EXEC
	ON [dbo].[usp_File_UpdateFile]
	TO [crm]