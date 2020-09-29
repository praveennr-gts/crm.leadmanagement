SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_UpdatePocketListing') IS NOT NULL
	DROP PROCEDURE usp_Listing_UpdatePocketListing
GO

CREATE PROCEDURE [dbo].[usp_Listing_UpdatePocketListing] 
	@IdListing INT
	,@ListingInfo TEXT = NULL
	,@Active BIT = NULL
	,@IdAppUserContext INT = NULL
	,@ZipCode VARCHAR(50) = NULL
	,@Address VARCHAR(200) = NULL
	,@City VARCHAR(50) = NULL
	,@State VARCHAR(50) = NULL
	,@Country VARCHAR(50) = NULL
	,@Channel VARCHAR(20) = NULL
	,@AddrDisplay VARCHAR(200) = NULL
AS
BEGIN
	--06/17/15: CLM-1194 - Mauritius SIR would like Agents to be able to access Pocket Listings created by Brokers also
	----------------------------------------------------------------
	-- Temporary Variables
	----------------------------------------------------------------
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)
		,@AllowBrokerListingAccess INT = 0
		,@AccountHierarchy NVARCHAR(200)

	----------------------------------------------------------------
	-- Get Account Details
	----------------------------------------------------------------
	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	----------------------------------------------------------------
	-- Get Broker Pocket Listing Access Setting
	----------------------------------------------------------------
	SELECT @AllowBrokerListingAccess = 1
	FROM dbo.Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
		AND IdWebsite IN (487) --Mauritius SIR
	----------------------------------------------------------------
	-- Update Pocket Listing
	----------------------------------------------------------------
	IF @IdAccount IS NOT NULL
	BEGIN
		UPDATE dbo.Listing_PocketListing
		SET ListingInfo = ISNULL(@ListingInfo, ListingInfo)
			,Active = ISNULL(@Active, Active)
			,ZipCode = ISNULL(@ZipCode, ZipCode)
			,Address = ISNULL(@Address, Address)
			,City = ISNULL(@City, City)
			,STATE = ISNULL(@State, STATE)
			,Country = ISNULL(@Country, Country)
			,Channel = ISNULL(@Channel, Channel)
			,Title = ISNULL(@AddrDisplay, Title)
		WHERE (
				IdAccount = @IdAccount
				OR @IdAccount = 0
				OR AccountHierarchy LIKE @AccountHierarchy+'%'
				)
			AND IdAccountGroup = @IdAccountGroup
			AND (
				IdAgent = ISNULL(@IdAgent, IdAgent) --Brokers access all listings and Agents access their own only
				OR (
					@AllowBrokerListingAccess = 1
					AND ISNULL(IdAgent, '') = ''
					)
				) --Agents can access Broker listings if setting is enabled
			AND IdPocketListing = @IdListing
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_UpdatePocketListing
	TO [crm]