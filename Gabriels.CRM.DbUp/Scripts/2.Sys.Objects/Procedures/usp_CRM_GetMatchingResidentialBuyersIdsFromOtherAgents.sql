SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetMatchingResidentialBuyersIdsFromOtherAgents') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetMatchingResidentialBuyersIdsFromOtherAgents
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetMatchingResidentialBuyersIdsFromOtherAgents]
	@IdContact INT,
	@Country NVARCHAR(30) = NULL,
	@State NVARCHAR(50) = NULL,
	@City NVARCHAR(50) = NULL
AS
BEGIN
	DECLARE 
		@IdAccount INT,
		@IdAccountGroup INT,
		@IdAgent VARCHAR(30),
		@AccountHierarchy VARCHAR(200),
		@RegionId VARCHAR(30),
		@PortNo INT,
		@IdWebsite INT;

	SELECT 
		@IdAccount = IdAccount,
		@IdAccountGroup = IdAccountGroup,
		@IdAgent = IdAgent,
		@AccountHierarchy = AccountHierarchy
	FROM Contact
	WHERE IdContact = @IdContact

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
	
	SELECT DISTINCT 
		a.IdContact
	FROM Contact a	
		INNER JOIN dbo.vw_AppUser_AppUserContexts d 
			ON a.IdAgent = d.IdAgent AND d.DefaultContext = 1
			AND d.RecordType = 2
		INNER JOIN ContactLocation cl
			ON a.IdContact = cl.IdContact	
		INNER JOIN ContactTypes ct
			ON a.IdContact = ct.IdContact
			AND ct.IdContactType = 5 -- Residential Buyer	
		INNER JOIN Cache_ParentAccounts CP 
			ON CP.IdAccountGroup = a.IdAccountGroup
		LEFT JOIN Configuration_WebsitePrimaryAccount PA 
			ON CP.IdWebsite = PA.IdWebsite	
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
				(
					a.IdAccount = @IdAccount
					AND PA.IdWebsite IS NOT NULL
				)
				OR PA.IdWebsite IS NULL
			)
		AND a.Active = 1
		AND a.IdAgent <> @IdAgent		
		AND 
			(
				@RegionId LIKE CAST(cl.IdRegion AS NVARCHAR(30)) + '%'
				OR
				CAST(cl.IdRegion AS NVARCHAR(30)) LIKE @RegionId + '%'
			);

END



GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMatchingResidentialBuyersIdsFromOtherAgents
	TO [crm]