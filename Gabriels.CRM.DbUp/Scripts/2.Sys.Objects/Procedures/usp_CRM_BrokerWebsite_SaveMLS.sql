SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsite_SaveMLS] @IdWebsite INT
	,@IdMLS INT
	,@IsActive BIT = 1
AS
BEGIN
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM BrokerWebsite_MLS WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
				AND IdMLS = @IdMLS
			)
	BEGIN
		INSERT INTO BrokerWebsite_MLS (
			IdWebsite
			,IdMLS
			,IsActive
			,DateCreated
			,DateUpdated
			)
		SELECT @IdWebsite
			,@IdMLS
			,@IsActive
			,GETDATE()
			,GETDATE()
	END
	ELSE
	BEGIN
		UPDATE BrokerWebsite_MLS
		SET IsActive = @IsActive
			,DateUpdated = GETDATE()
		WHERE IdWebsite = @IdWebsite
			AND IdMLS = @IdMLS
	END

	DECLARE @Alias_Listings VARCHAR(MAX)

	SET @Alias_Listings = STUFF((
				SELECT ',' + 'listings-global-mls-' + convert(VARCHAR, IdMLS)
				FROM BrokerWebsite_MLS
				WHERE IdWebsite = @IdWebsite
				ORDER BY IdMLS
				FOR XML PATH('')
				), 1, 1, '')

	IF ISNULL(@Alias_Listings, '') <> ''
		SET @Alias_Listings = 'bws-listings-*,'+@Alias_Listings
	ELSE
		SET @Alias_Listings = 'bws-listings-*'

	UPDATE Configuration_ElasticSearch
	SET Alias_Listings = @Alias_Listings
	WHERE IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_SaveMLS
	TO [crm]