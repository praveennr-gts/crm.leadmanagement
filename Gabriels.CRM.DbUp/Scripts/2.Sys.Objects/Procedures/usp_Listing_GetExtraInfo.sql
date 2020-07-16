IF OBJECT_ID('usp_Listing_GetExtraInfo') IS NOT NULL
	DROP PROCEDURE usp_Listing_GetExtraInfo
GO

CREATE PROCEDURE [dbo].[usp_Listing_GetExtraInfo] 
	@AccountHierarchy VARCHAR(200) = '',
	@IdListing varchar(110),
	@IdAccountGroup int = 0,
	@IdAccount int = 0
AS
BEGIN

	DECLARE @AreaDescription varchar(max)
	DECLARE @NoOfParkingPlaces varchar(max)
	DECLARE @SiteSettings varchar(max)
	DECLARE	@LandTenure varchar(max),
			@TemplateHeaderLogo varchar(500),
			@Refreshments varchar(max)

	DECLARE @IdWebsite int

	IF (@AccountHierarchy <> '')
	BEGIN
		SELECT
			@IdWebsite = IdWebsite,
			@IdAccountGroup = IdAccountGroup,
			@IdAccount = IdAccount
		FROM Cache_ParentAccounts WITH (NOLOCK)
		WHERE AccountHierarchy = @AccountHierarchy
	END
	ELSE
	BEGIN
		SELECT
			@IdWebsite = IdWebsite
		FROM Cache_ParentAccounts WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
	END

	DECLARE @primaryAccount int
	SET @primaryAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT
		@SiteSettings = SiteSettings
	FROM Listing_PropertyWebsite WITH (NOLOCK)
	WHERE IdListing = CONVERT(varchar, @IdWebsite) + '-l-' + @IdListing

	SELECT
		@AreaDescription = AreaDescription
	FROM dbo.Cache_Listing_AreaDesc WITH (NOLOCK)
	WHERE IdListing = @IdListing
		AND IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT
		@NoOfParkingPlaces = NoOfParkingPlaces,
		@LandTenure = LandTenure
	FROM [$ListingsDatabase$].dbo.ListingData_RawXML WITH (NOLOCK)
	WHERE IdListing = @IdListing
		AND IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT
		@TemplateHeaderLogo = TemplateHeaderLogo
	FROM dbo.Configuration_Feature WITH (NOLOCK)
	WHERE (IdAccount = @primaryAccount OR IdAccount = 0)
		AND IdAccountGroup = @IdAccountGroup

	SELECT
		@Refreshments = Refreshments
	FROM [$ListingsDatabase$].[dbo].[ListingData_AFHSIR] WITH (NOLOCK)
	WHERE IdListing = CONVERT(varchar, @IdWebsite) + '-l-' + @IdListing
	AND IdWebsite = 258

	SELECT
		ISNULL(@AreaDescription, '') AS ListingAreaDescription,
		ISNULL(@NoOfParkingPlaces, '') AS NoOfParkingPlaces,
		ISNULL(@LandTenure, '') AS LandTenure,
		ISNULL(@TemplateHeaderLogo, '') AS TemplateHeaderLogo,
		ISNULL(@SiteSettings, '') AS SiteSettings,
		ISNULL(@Refreshments, '') AS Refreshments

END
GO

GRANT EXEC
	ON [dbo].usp_Listing_GetExtraInfo
	TO [crm]