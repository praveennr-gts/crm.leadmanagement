SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_RemoveContactTag') IS NOT NULL
	DROP PROCEDURE usp_CRM_RemoveContactTag
GO

CREATE PROCEDURE [dbo].[usp_CRM_RemoveContactTag] --'fgfg,ffgfg',3
	@IdTags IntTVP ReadOnly
	,@IdAppUser INT
AS
BEGIN
	DECLARE @Data VARCHAR(MAX)

	CREATE TABLE #TempTable (
		RowId INT IDENTITY(1, 1) PRIMARY KEY
		,IdTag INT
		)

	INSERT INTO #TempTable (IdTag)
	SELECT [value]
	FROM @IdTags

	DECLARE @Count INT = 1
		,@TotalCount INT

	SELECT @TotalCount = COUNT(IdTag)
	FROM #TempTable

	WHILE @Count <= @TotalCount
	BEGIN
		DECLARE @IdTag INT

		SELECT @IdTag = IdTag
		FROM #TempTable
		WHERE RowId = @Count

		SELECT @Data = CAST(IdTag AS VARCHAR) + '^' + [Name] + '^' + CAST(IsPredefined AS VARCHAR) + '^' + CAST(IdAccountGroup AS VARCHAR) + '^' + CAST(IdAccount AS VARCHAR) + '^' + CAST(IdAppUser AS VARCHAR) + '^' + CAST(ISNULL(IsCompany, '') AS VARCHAR) + '^' + CAST(ISNULL(IsRestricted, '') AS VARCHAR) + '^' + [KEY] + '^' + CAST(ISNULL(IsCompanySendOnly, '') AS VARCHAR)
		FROM Configuration_Tags
		WHERE IdTag = @IdTag

		EXEC [usp_CRM_Admin_ChangeTrackingEvents] @IdAppUser = @IdAppUser
			,@TableName = 'Configuration_Tags'
			,@IdTag = @IdTag
			,@Data = @Data
			,@Action = 'Delete'

		SET @Count = @Count + 1
	END

	DELETE
	FROM Configuration_Tags
	WHERE IdTag IN (
			SELECT [value]
			FROM @IdTags
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_RemoveContactTag
	TO [crm]