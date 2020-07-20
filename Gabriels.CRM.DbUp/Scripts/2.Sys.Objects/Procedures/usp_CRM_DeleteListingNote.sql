SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_DeleteListingNote') IS NOT NULL
	DROP PROCEDURE usp_CRM_DeleteListingNote
GO

CREATE PROCEDURE [dbo].[usp_CRM_DeleteListingNote] @AuthenticationToken VARCHAR(500) = NULL
	,@IdNote INT
	,@IdAgents NVarCharTVP READONLY
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@RecordType INT
		,@ListingNotesSharing BIT = 0

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = IdRecord
		,@RecordType = RecordType
	FROM dbo.AppUser
	WHERE AuthenticationToken = @AuthenticationToken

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
	SET Active = 'N'
	WHERE IdNote = @IdNote
		AND (
			IdAgent = @IdAgent
			OR @RecordType > 2
			OR (
				@ListingNotesSharing = 1
				AND @IdAgent IN (
					SELECT ISNULL(CASE 
								WHEN (VALUE LIKE '%-a-%')
									THEN LTRIM(RTRIM(REPLACE(SUBSTRING(VALUE, CHARINDEX('-a-', VALUE), LEN(VALUE)), '-a-', '')))
								ELSE VALUE
								END, '')
					FROM @IdAgents
					)
				)
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteListingNote
	TO [crm]