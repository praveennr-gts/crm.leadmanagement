
IF OBJECT_ID('usp_Listing_UpdatePocketListing') IS NOT NULL
 DROP PROCEDURE usp_Listing_UpdatePocketListing
GO

CREATE PROCEDURE [dbo].[usp_Listing_UpdatePocketListing]
	@IdListing INT,
	@ListingInfo TEXT = NULL,
	@Active CHAR(1) = NULL,
	@AuthenticationToken VARCHAR(500) = NULL,
	@ZipCode VARCHAR(50) = NULL
AS
BEGIN

	--06/17/15: CLM-1194 - Mauritius SIR would like Agents to be able to access Pocket Listings created by Brokers also


	----------------------------------------------------------------
	-- Temporary Variables
	----------------------------------------------------------------

	DECLARE @IdAccount INT,
			@IdAccountGroup INT,
			@IdAgent VARCHAR(50),
			@AllowBrokerListingAccess INT = 0


	----------------------------------------------------------------
	-- Get Account Details
	----------------------------------------------------------------
	
	SELECT
		@IdAccount = IdAccount,
		@IdAccountGroup = IdAccountGroup,
		@IdAgent = CASE WHEN RecordType = 2 THEN IdRecord ELSE NULL END
	FROM dbo.AppUser
	WHERE AuthenticationToken = @AuthenticationToken


	SET	@IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount) 


	----------------------------------------------------------------
	-- Get Broker Pocket Listing Access Setting
	----------------------------------------------------------------

	SELECT @AllowBrokerListingAccess = 1
	FROM dbo.Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
		AND IdWebsite IN (487)					--Mauritius SIR


	----------------------------------------------------------------
	-- Update Pocket Listing
	----------------------------------------------------------------
	
	IF @IdAccount IS NOT NULL
		BEGIN
			UPDATE dbo.Listing_PocketListing
			SET ListingInfo	= ISNULL(@ListingInfo, ListingInfo),
				Active		= ISNULL(@Active, Active),
				ZipCode		= ISNULL(@ZipCode, ZipCode)		
			WHERE IdAccount = @IdAccount
				AND IdAccountGroup = @IdAccountGroup
				AND (IdAgent = ISNULL(@IdAgent, IdAgent)									--Brokers access all listings and Agents access their own only
						OR (@AllowBrokerListingAccess = 1 AND ISNULL(IdAgent,'') = ''))		--Agents can access Broker listings if setting is enabled
				AND IdPocketListing = @IdListing
		END
END	

GO

GRANT EXEC ON [dbo].usp_Listing_UpdatePocketListing TO [crm]