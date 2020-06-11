SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_GetPocketListings') IS NOT NULL
	DROP PROCEDURE usp_Listing_GetPocketListings
GO

CREATE PROCEDURE [dbo].[usp_Listing_GetPocketListings] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAgent VARCHAR(50) = NULL
AS
BEGIN
	--06/17/15: CLM-1194 - Mauritius SIR would like Agents to be able to access Pocket Listings created by Brokers also
	----------------------------------------------------------------
	-- Get Broker Pocket Listing Access Setting
	----------------------------------------------------------------
	DECLARE @AccountHierarchy NVARCHAR(200),
	@AllowBrokerListingAccess INT = 0,
	@AllowAllListingAccess INT = 0

	SELECT @AllowAllListingAccess = 1
	FROM dbo.Cache_ParentAccounts  WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
		AND IdWebsite  = 561

	SELECT @AllowBrokerListingAccess = 1
	FROM dbo.Cache_ParentAccounts  WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
		AND IdWebsite IN (487) --Mauritius SIR

	SET @AccountHierarchy = [dbo].[udf_CRM_GetAccountHierarchy](@IdAccountGroup, @IdAccount)

	----------------------------------------------------------------
	-- Return Pocket Listings
	----------------------------------------------------------------
	SELECT a.IdPocketListing
		,a.IdAccountGroup
		,a.IdAccount
		,a.IdAgent
		,a.ListingInfo
		,AllowUpdate = CASE 
			WHEN a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
				THEN 1
			ELSE 0
			END
		,a.ZipCode
		,a.Address
		,a.City
		,a.STATE
		,a.Country
		,a.Channel
		,a.Title
		,b.IdListing AS 'IdActiveListing'
	FROM dbo.Listing_PocketListing a WITH (NOLOCK)
LEFT JOIN Listing_PocketListingMatch b  WITH (NOLOCK) ON a.IdPocketListing = b.IdPocketListing
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR a.AccountHierarchy LIKE @AccountHierarchy+'%'
			)
		AND (
			a.IdAgent = ISNULL(@IdAgent, IdAgent) --Brokers access all listings and Agents access their own only
			OR (
				@AllowBrokerListingAccess = 1
				AND ISNULL(a.IdAgent, '') = ''
				)
			OR @AllowAllListingAccess = 1
			) --Agents can access Broker listings if setting is enabled
		AND a.Active = 1
	ORDER BY a.IdPocketListing DESC
END

GRANT EXEC
	ON [dbo].usp_Listing_GetPocketListings
	TO [crm]