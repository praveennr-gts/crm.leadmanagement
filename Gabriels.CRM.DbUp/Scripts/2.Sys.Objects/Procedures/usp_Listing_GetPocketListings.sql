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
	DECLARE @AllowBrokerListingAccess INT = 0;

	SELECT @AllowBrokerListingAccess = 1
	FROM dbo.Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
		AND IdWebsite IN (487) --Mauritius SIR

	----------------------------------------------------------------
	-- Return Pocket Listings
	----------------------------------------------------------------
	SELECT IdPocketListing
		,IdAccountGroup
		,IdAccount
		,IdAgent
		,ListingInfo
		,AllowUpdate = CASE 
			WHEN IdAgent = ISNULL(@IdAgent, IdAgent)
				THEN 'Y'
			ELSE 'N'
			END
		,ZipCode
		,Address
		,City
		,STATE
		,Country
		,Channel
		,Title
	FROM dbo.Listing_PocketListing
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
		AND (
			IdAgent = ISNULL(@IdAgent, IdAgent) --Brokers access all listings and Agents access their own only
			OR (
				@AllowBrokerListingAccess = 1
				AND ISNULL(IdAgent, '') = ''
				)
			) --Agents can access Broker listings if setting is enabled
		AND Active = 'Y'
	ORDER BY IdPocketListing DESC
END

GO

GRANT EXEC
	ON [dbo].usp_Listing_GetPocketListings
	TO [crm]