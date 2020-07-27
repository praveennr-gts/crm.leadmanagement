SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetListingOwnMatchingResidentialBuyersIds') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetListingOwnMatchingResidentialBuyersIds
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetListingOwnMatchingResidentialBuyersIds]
	@IdAppUserContext INT,
	@Country NVARCHAR(30),
	@State NVARCHAR(50),
	@City NVARCHAR(50)	
AS
BEGIN
	DECLARE
		@IdAccount INT,
		@IdAccountGroup INT,
		@IdAgent VARCHAR(30),
		@IdWebsite INT,
		@AccountHierarchy NVARCHAR(200),
		@RegionId VARCHAR(30),
		@PortNo INT;		

	SELECT
		@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount),
		@IdAccountGroup = IdAccountGroup,
		@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
		,@AccountHierarchy = AccountHierarchy
	FROM AppUser WITH (NOLOCK)
	WHERE IdAppUser IN (
			SELECT IdAppUser
			FROM AppUser_Contexts WITH (NOLOCK)
			WHERE IdAppUserContext = @IdAppUserContext
			)

	--Gets the IdWebsite
	SELECT 
		@IdWebsite = ClientIdWebSite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	--Gets the PortNo for DX data
	SELECT 
		@PortNo = [Port]
	FROM [ext].[vw_RENO_Pipelines]
	WHERE IdWebsite = @IdWebsite
		AND IdPipelineType = 1;

	--Gets the RegionId by if the region exists under a specific platform
	SELECT
		@RegionId = CAST(RegionId AS VARCHAR(30))
	FROM [ext].[vw_DX_G_Region]
	WHERE PortNo = @PortNo 
		AND CityName = @City
		AND StateAbbr = @State
		AND CountryAbbr = @Country
		AND SRLevel = 70;
			
	--Gets the RegionId by if the region exists under all platforms
	IF @RegionId IS NULL
	BEGIN
		SELECT
			@RegionId = CAST(RegionId AS VARCHAR(30))
		FROM [ext].[vw_DX_G_Region]
		WHERE PortNo = 0
			AND CityName = @City
			AND StateAbbr = @State
			AND CountryAbbr = @Country
			AND SRLevel = 70;
	END


	SELECT 
		a.IdContact		
	FROM Contact a WITH (NOLOCK)
		INNER JOIN ContactLocation cl
			ON a.IdContact = cl.IdContact
		INNER JOIN ContactTypes ct
			ON a.IdContact = ct.IdContact
			AND ct.IdContactType = 5 -- Residential Buyer		
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.AccountHierarchy LIKE @AccountHierarchy + '%'			
		AND a.Active = 1
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
		AND 
			(
				@RegionId LIKE CAST(cl.IdRegion AS NVARCHAR(30)) + '%'
				OR
				CAST(cl.IdRegion AS NVARCHAR(30)) LIKE @RegionId + '%'
			);

END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetListingOwnMatchingResidentialBuyersIds
	TO [crm]