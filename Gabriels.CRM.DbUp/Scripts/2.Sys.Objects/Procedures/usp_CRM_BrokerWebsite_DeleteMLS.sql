SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsite_DeleteMLS] @IdWebsite INT
	,@IdMLS INT
AS
BEGIN
	DELETE
	FROM BrokerWebsite_MLS
	WHERE IdWebsite = @IdWebsite
		AND IdMLS = @IdMLS

	DELETE
	FROM BrokerWebsite_MLSOffices
	WHERE IdWebsite = @IdWebsite
		AND IdMLS = @IdMLS

	DECLARE @Alias_Listings VARCHAR(MAX)

	SET @Alias_Listings = STUFF((
				SELECT ',' + 'listings-global-mls-' + convert(VARCHAR, IdMLS)
				FROM BrokerWebsite_MLS
				WHERE IdWebsite = @IdWebsite
					AND IsActive = 1
					AND (
						ISNULL(IsNewMLS, 0) <> 1
						OR (
							IsNewMLS = 1
							AND IsIndexed = 1
							)
						)
				ORDER BY IdMLS
				FOR XML PATH('')
				), 1, 1, '')

	IF ISNULL(@Alias_Listings, '') <> ''
		SET @Alias_Listings = 'bws-listings-*,' + @Alias_Listings
	ELSE
		SET @Alias_Listings = 'bws-listings-*'

	UPDATE Configuration_ElasticSearch
	SET Alias_Listings = @Alias_Listings
		,Alias_Agents = REPLACE(@Alias_Listings, 'listings', 'agents')
	WHERE IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_DeleteMLS
	TO [crm]