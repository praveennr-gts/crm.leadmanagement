SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_File_UpdateFile') IS NOT NULL
	DROP PROCEDURE usp_File_UpdateFile
GO

CREATE PROCEDURE [dbo].[usp_File_UpdateFile] @IdFile INT
	,@IdParentFile INT = NULL
	,@FileName VARCHAR(500) = NULL
	,@IdAgent VARCHAR(50) = NULL
	,@Tag VARCHAR(50) = NULL
	,@AuthenticationToken VARCHAR(500)
AS
BEGIN
	DECLARE @IdRecord AS VARCHAR(50)
	DECLARE @IdAccount AS INT
	DECLARE @IdAccountGroup AS INT
		,@IdAccountHierarchy NVARCHAR(200)

	SELECT @IdRecord = IdRecord
		,@IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAccountHierarchy = IdAccountHierarchy
	FROM dbo.AppUser
	WHERE AuthenticationToken = @AuthenticationToken

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	IF @IdRecord IS NOT NULL
		UPDATE dbo.File_Public
		SET IdParentFile = ISNULL(@IdParentFile, IdParentFile)
			,[FileName] = ISNULL(@FileName, [FileName])
			,IdAgent = ISNULL(@IdAgent, IdAgent)
			,Tag = ISNULL(@Tag, Tag)
		WHERE IdFile = @IdFile
			AND (
				IdAccount = @IdAccount
				OR IdAccountHierarchy LIKE @IdAccountHierarchy+'%'
				)
			AND IdAccountGroup = @IdAccountGroup
END
GO

GRANT EXEC
	ON [dbo].usp_File_UpdateFile
	TO [crm]