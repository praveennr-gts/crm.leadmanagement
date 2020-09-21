SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetListingMatchingResidentialBuyersIdsFromOtherAgents') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetListingMatchingResidentialBuyersIdsFromOtherAgents
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetListingMatchingResidentialBuyersIdsFromOtherAgents] @IdAppUserContext INT
	,@ListingIdAgents NVarCharTVP READONLY
	,@Country NVARCHAR(30) = NULL
	,@State NVARCHAR(50) = NULL
	,@City NVARCHAR(50) = NULL
AS
BEGIN
	DECLARE @IdAgent VARCHAR(30) = ''
		,@AccountHierarchy NVARCHAR(200)
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdWebsite INT
		,@PortNo INT
		,@RegionId VARCHAR(30)
		,@PrimaryAccount INT
		,@NonPrimaryClientCheck BIT = 0
		,@ClientIdWebSite INT

	SELECT @IdAgent = ISNULL(IdAgent, '')
		,@AccountHierarchy = AccountHierarchy
		,@IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @PrimaryAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

	--Gets the IdWebsite
	SELECT @IdWebsite = IdWebSite
		,@ClientIdWebSite = ClientIdWebSite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF NOT EXISTS (
			SELECT 1
			FROM Configuration_WebsitePrimaryAccount
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SET @NonPrimaryClientCheck = 1
	END

	IF (
			SELECT dbo.udf_CRM_GetConfigurationInfoKeyValue([configuration], 'enableMatchedBuyersFromOtherAgentsFromRegionalClients')
			FROM Configuration_Feature
			WHERE IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @PrimaryAccount
					OR (
						IdAccount = 0
						AND @NonPrimaryClientCheck = 1
						)
					)
			) = 'true'
	BEGIN
		SELECT @AccountHierarchy = AccountHierarchy
		FROM dbo.Cache_Websites_AccountHierarchy
		WHERE IdWebsite = @IdWebsite
	END

	--Gets the PortNo for DX data
	SELECT @PortNo = [Port]
	FROM [ext].[vw_RENO_Pipelines]
	WHERE IdWebsite = @ClientIdWebSite
		AND IdPipelineType = 1;

	--Gets the RegionId by if the region exists under a specific platform
	SELECT @RegionId = CAST(RegionId AS VARCHAR(30))
	FROM [ext].[vw_DX_G_Region]
	WHERE PortNo = @PortNo
		AND CityName = @City
		AND StateAbbr = @State
		AND CountryAbbr = @Country
		AND SRLevel = 70;

	--Gets the RegionId by if the region exists under all platforms
	IF @RegionId IS NULL
	BEGIN
		SELECT @RegionId = CAST(RegionId AS VARCHAR(30))
		FROM [ext].[vw_DX_G_Region]
		WHERE PortNo = 0
			AND CityName = @City
			AND StateAbbr = @State
			AND CountryAbbr = @Country
			AND SRLevel = 70;
	END

	SELECT DISTINCT a.Idcontact
	FROM Contact a
	INNER JOIN dbo.vw_AppUser_AppUserContexts d ON a.IdAgent = d.IdAgent
		AND d.RecordType = 2
		AND d.DefaultContext = 1
	INNER JOIN ContactLocation cl ON a.IdContact = cl.IdContact
	INNER JOIN ContactTypes ct ON a.IdContact = ct.IdContact
		AND ct.IdContactType = 5 -- Residential Buyer		
	WHERE a.AccountHierarchy LIKE @AccountHierarchy + '%'
		AND a.Active = 1
		AND a.IdAgent <> @IdAgent
		AND a.IdAgent NOT IN (
			SELECT REPLACE(value, LEFT(value, CHARINDEX('-a-', value) + 2), '')
			FROM @ListingIdAgents
			)
		AND (
			@RegionId LIKE CAST(cl.IdRegion AS NVARCHAR(30)) + '%'
			OR CAST(cl.IdRegion AS NVARCHAR(30)) LIKE @RegionId + '%'
			);
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetListingMatchingResidentialBuyersIdsFromOtherAgents
	TO [crm]