SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsite_UpdateMLS_IndexedStatus] @IdMLS INT
	,@IndexedStatus BIT
AS
BEGIN
	DECLARE @ToBeIndexed TABLE (
		Id INT IDENTITY(1, 1)
		,IdWebsite INT
		)

	IF @IndexedStatus = 1
	BEGIN
		INSERT INTO @ToBeIndexed
		SELECT IdWebsite
		FROM BrokerWebsite_MLS
		WHERE IdMLS = @IdMLS
			AND IsIndexed = 0

		UPDATE BrokerWebsite_MLS
		SET IsIndexed = @IndexedStatus
		WHERE IdMLS = @IdMLS
			AND IsNewMLS = 1

		SELECT *
		FROM @ToBeIndexed

		DECLARE @Alias_Listings VARCHAR(MAX)
			,@IdWebsite INT
			,@MinId INT
			,@MaxId INT

		SELECT @MinId = Min(Id)
			,@MaxId = Max(Id)
		FROM @ToBeIndexed

		WHILE (@MinId <= @MaxId)
		BEGIN
			SELECT @IdWebsite = IdWebsite
			FROM @ToBeIndexed
			WHERE Id = @MinId

			SET @Alias_Listings = STUFF((
						SELECT ',' + 'listings-global-mls-' + convert(VARCHAR, IdMLS)
						FROM BrokerWebsite_MLS
						WHERE IdWebsite = @IdWebsite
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

			SET @MinId = @MinId + 1
			SET @IdWebsite = 0

			SELECT @IdWebsite
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_UpdateMLS_IndexedStatus
	TO [crm]