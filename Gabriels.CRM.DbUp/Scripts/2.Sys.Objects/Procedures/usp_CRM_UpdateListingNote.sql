SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateListingNote') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateListingNote
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateListingNote] @IdNote INT
	,@Note VARCHAR(MAX) = NULL
	,@IdAppUser INT
	,@IdAgents NVarCharTVP READONLY
AS
BEGIN
	DECLARE @RecordType INT
		,@RowCount INT
		,@IdAgent VARCHAR(50) = ''
		,@IdAccountGroup INT
		,@IdAccount INT
		,@ListingNotesSharing BIT = 0

	SELECT @RecordType = RecordType
		,@IdAgent = IdRecord
		,@IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
	FROM dbo.AppUser
	WHERE IdAppUser = @IdAppUser

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_Feature
			WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue(Configuration, 'enableListingNotesSharing') = 'true'
				AND IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @IdAccount
					OR IdAccount = 0
					)
			)
		AND EXISTS (
			SELECT TOP 1 1
			FROM @IdAgents
			)
	BEGIN
		SET @ListingNotesSharing = 1
	END

	UPDATE dbo.Listing_Note
	SET Note = ISNULL(@Note, Note)
	WHERE IdNote = @IdNote
		AND (
			IdAgent = @IdAgent
			OR @RecordType > 2
			OR (
				@ListingNotesSharing = 1
				AND IdAgent IN (
					SELECT ISNULL(CASE 
								WHEN (VALUE LIKE '%-a-%')
									THEN LTRIM(RTRIM(REPLACE(SUBSTRING(VALUE, CHARINDEX('-a-', VALUE), LEN(VALUE)), '-a-', '')))
								ELSE VALUE
								END, '')
					FROM @IdAgents
					)
				)
			)

	SET @RowCount = @@ROWCOUNT

	SELECT @@ROWCOUNT
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateListingNote
	TO [crm]