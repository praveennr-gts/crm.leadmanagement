SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsite_SaveMLS] @IdWebsite INT
	,@IdMLS INT
	,@IsActive BIT = 1
	,@IsNewMLS BIT = 0
	,@MlsName VARCHAR(500) = ''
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
			,IsNewMLS
			,MlsName
			)
		SELECT @IdWebsite
			,@IdMLS
			,@IsActive
			,GETDATE()
			,GETDATE()
			,@IsNewMLS
			,@MlsName

		DECLARE @IdAppUserContext INT

		SELECT @IdAppUserContext = MIN(IdAppUserContext)
		FROM AppUser_Contexts a
		INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
			AND a.IdAccount = b.IdAccount
		WHERE b.IdWebsite = @IdWebsite

		EXEC [usp_CRM_ProcessVelocityMLSApprovalNotification] @IdAppUserContext = @IdAppUserContext
			,@MLSName = @MlsName
			,@IsNewMLS = @IsNewMLS
	END
	ELSE
	BEGIN
		UPDATE BrokerWebsite_MLS
		SET IsActive = @IsActive
			,DateUpdated = GETDATE()
			,IsNewMLS = @IsNewMLS
			,MlsName = @MlsName
		WHERE IdWebsite = @IdWebsite
			AND IdMLS = @IdMLS
	END

	DECLARE @Alias_Listings VARCHAR(MAX)

	SET @Alias_Listings = STUFF((
				SELECT ',' + 'listings-global-mls-' + convert(VARCHAR, IdMLS)
				FROM BrokerWebsite_MLS
				WHERE IdWebsite = @IdWebsite
					AND IsActive = 1
				---AND (ISNULL(IsNewMLS,0)<>1 OR(IsNewMLS=1 AND IsIndexed=1))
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
	ON [dbo].usp_CRM_BrokerWebsite_SaveMLS
	TO [crm]