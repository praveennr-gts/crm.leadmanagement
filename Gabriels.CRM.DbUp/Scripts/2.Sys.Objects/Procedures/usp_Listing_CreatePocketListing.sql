SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_CreatePocketListing') IS NOT NULL
	DROP PROCEDURE usp_Listing_CreatePocketListing
GO

CREATE PROCEDURE [dbo].[usp_Listing_CreatePocketListing] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAgent VARCHAR(50) = NULL
	,@ListingInfo TEXT
	,@ZipCode VARCHAR(50) = NULL
	,@Address VARCHAR(200) = NULL
	,@City VARCHAR(50) = NULL
	,@State VARCHAR(50) = NULL
	,@Country VARCHAR(50) = NULL
	,@Channel VARCHAR(20) = NULL
	,@AddrDisplay VARCHAR(200) = NULL
AS
BEGIN
	DECLARE @IdAccountHierarchy NVARCHAR(200)

	SELECT @IdAccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	INSERT INTO dbo.Listing_PocketListing (
		IdAccountGroup
		,IdAccount
		,IdAgent
		,ListingInfo
		,Active
		,ZipCode
		,Address
		,City
		,STATE
		,Country
		,Channel
		,Title
		,IdAccountHierarchy
		)
	VALUES (
		@IdAccountGroup
		,@IdAccount
		,ISNULL(@IdAgent, '')
		,ISNULL(@ListingInfo, '')
		,1
		,@ZipCode
		,@Address
		,@City
		,@State
		,@Country
		,@Channel
		,@AddrDisplay
		,@IdAccountHierarchy
		)

	SELECT SCOPE_IDENTITY() AS IdListing
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_CreatePocketListing
	TO [crm]