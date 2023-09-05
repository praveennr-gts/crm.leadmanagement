SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Listing_GetExtraInfo] 
	@AccountHierarchy VARCHAR(200) = '',
	@IdListing varchar(110)
AS
BEGIN

	DECLARE @AreaDescription varchar(max)
	DECLARE @NoOfParkingPlaces varchar(max)
	DECLARE	@LandTenure varchar(max),
			@TemplateHeaderLogo varchar(500),
			@Refreshments varchar(max)

	DECLARE @IdWebsite int;
	DECLARE @IdAccountGroup int;
	DECLARE @IdAccount int
	,@ClientIdWebsite INT

	SELECT
		@IdWebsite = IdWebsite,
		@IdAccountGroup = IdAccountGroup,
		@IdAccount = IdAccount
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE AccountHierarchy = @AccountHierarchy

	DECLARE @primaryAccount int
	SET @primaryAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)
	
	SELECT @ClientIdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount


	SELECT
		@AreaDescription = AreaDescription
	FROM dbo.Cache_Listing_AreaDesc WITH (NOLOCK)
	WHERE IdListing = @IdListing
		AND IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT
		@NoOfParkingPlaces = NoOfParkingPlaces,
		@LandTenure = LandTenure
	FROM [CRM_Listings].dbo.ListingData_RawXML WITH (NOLOCK)
	WHERE IdListing = @IdListing
		AND IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT
		@TemplateHeaderLogo = TemplateHeaderLogo
	FROM Configuration_Feature a
	LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @ClientIdWebsite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @primaryAccount
			OR (
				a.IdAccount = 0
				AND b.IdWebsite IS NULL
				)
			)

	SELECT
		@Refreshments = Refreshments
	FROM [CRM_Listings].[dbo].[ListingData_AFHSIR] WITH (NOLOCK)
	WHERE IdListing = CONVERT(varchar, @IdWebsite) + '-l-' + @IdListing
	AND IdWebsite = 258

	SELECT
		ISNULL(@AreaDescription, '') AS ListingAreaDescription,
		ISNULL(@NoOfParkingPlaces, '') AS NoOfParkingPlaces,
		ISNULL(@LandTenure, '') AS LandTenure,
		ISNULL(@TemplateHeaderLogo, '') AS TemplateHeaderLogo,
		ISNULL(@Refreshments, '') AS Refreshments

END
GO
GRANT EXEC
	ON [dbo].usp_Listing_GetExtraInfo
	TO [crm]
	