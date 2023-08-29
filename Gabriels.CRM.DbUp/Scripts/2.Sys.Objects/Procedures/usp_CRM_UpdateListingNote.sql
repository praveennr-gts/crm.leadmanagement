SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_UpdateListingNote] @IdNote INT
	,@Note VARCHAR(MAX) = NULL
	,@IdAppUserContext INT
	,@IdAgents NVarCharTVP READONLY
AS
BEGIN
	DECLARE @RecordType INT
		,@IdAgent VARCHAR(50) = ''
		,@IdAccountGroup INT
		,@IdAccount INT
		,@ListingNotesSharing BIT = 0
		,@IdWebsite INT

	SELECT @RecordType = RecordType
		,@IdAgent = IdAgent
		,@IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
	FROM dbo.[vw_AppUser_AppUserContexts]
	WHERE IdAppUserContext = @IdAppUserContext
	
	SELECT @IdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_Feature a
			LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @IdWebsite
			WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue(Configuration, 'enableListingNotesSharing') = 'true'
				AND a.IdAccountGroup = @IdAccountGroup
				AND (
					a.IdAccount = @IdAccount
					OR (
						a.IdAccount = 0
						AND b.IdWebsite IS NULL
						)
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
	ON [dbo].usp_CRM_UpdateListingNote
	TO [crm]