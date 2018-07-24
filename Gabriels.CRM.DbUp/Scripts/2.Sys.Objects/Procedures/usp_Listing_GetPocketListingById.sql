IF OBJECT_ID('usp_Listing_GetPocketListingById') IS NOT NULL
	DROP PROCEDURE usp_Listing_GetPocketListingById
GO

CREATE PROCEDURE [dbo].[usp_Listing_GetPocketListingById] @IdAppUserContext INT
	,@IdListing INT
AS
BEGIN
	----------------------------------------------------------------
	-- Temporary Variables
	----------------------------------------------------------------
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)

	----------------------------------------------------------------
	-- Get Account Details
	----------------------------------------------------------------
	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@IdAgent = IdAgent
	FROM dbo.AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	----------------------------------------------------------------
	-- Get Broker Pocket Listing Access Setting
	----------------------------------------------------------------
	IF @IdAccount IS NOT NULL
	BEGIN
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
		FROM dbo.Listing_PocketListing
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
			AND IdAgent = ISNULL(@IdAgent, IdAgent)
			AND Active = 'Y'
			AND IdPocketListing = @IdListing
		ORDER BY IdPocketListing DESC
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_GetPocketListingById
	TO [crm]