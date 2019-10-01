SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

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
	DECLARE @IdAppUser INT
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)
		,@IdAccountHierarchy NVARCHAR(200)

	----------------------------------------------------------------
	-- Get Account Details
	----------------------------------------------------------------
	SELECT @IdAppUser = IdAppUser
		,@IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = IdAgent
	FROM dbo.AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdAccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	----------------------------------------------------------------
	-- Get Broker Pocket Listing Access Setting
	----------------------------------------------------------------
	IF @IdAccount IS NOT NULL
	BEGIN
		SELECT a.IdPocketListing
			,a.IdAccountGroup
			,a.IdAccount
			,a.IdAgent
			,a.ListingInfo
			,AllowUpdate = CASE 
				WHEN a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
					OR dbo.udf_IsUserAuthorized(@IdAppUser, 'manage-account-level-pocket-listing') = 1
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
				OR a.IdAccountHierarchy LIKE @IdAccountHierarchy+'%'
				)
			AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
			AND a.Active = 1
			AND a.IdPocketListing = @IdListing
		ORDER BY a.IdPocketListing DESC
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_GetPocketListingById
	TO [crm]