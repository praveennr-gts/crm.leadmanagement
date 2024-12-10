SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetListingsAdditionalData] @IdAppUserContext INT
	,@Channel VARCHAR(50)
	,@IdListings NVarCharTVP READONLY
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAgent VARCHAR(100)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType > 2
				THEN ''
			ELSE IdAgent
			END
	FROM dbo.[vw_AppUser_AppUserContexts]
	WHERE IdAppUserContext = @IdAppUserContext

	IF @Channel = 'Sales'
	BEGIN
		SELECT A.[Value] AS IdListing
			,B.IdContact AS SellerIdContact
			,B.SellerName
			,CASE 
				WHEN C.IdPropertyWebsite IS NOT NULL
					THEN 1
				ELSE 0
				END AS IsPropertyWebsiteAvailable
		FROM @IdListings A
		LEFT JOIN (
			SELECT DISTINCT Y.Idcontact
				,Z.IdListing
				,ISNULL(Y.FirstName, '') + ' ' + ISNULL(Y.LastName, '') AS SellerName
				,ROW_NUMBER() OVER (
					PARTITION BY IdListing ORDER BY IdListingPreference DESC
					) AS RowNo
			FROM SellerListingPreference Z
			INNER JOIN Contact Y ON Z.IdContact = Y.IdContact
			WHERE Y.IdAccountGroup = @IdAccountGroup
				AND Y.Active = 1
				AND 1 = CASE 
					WHEN ISNULL(@IdAgent, '') = ''
						THEN 1
					WHEN ISNULL(@IdAgent, '') <> ''
						AND Y.IdAgent = @IdAgent
						THEN 1
					ELSE 0
					END
			) B ON A.Value = B.IdListing
			AND RowNo = 1
		LEFT JOIN Listing_PropertyWebsite C ON A.Value = c.IdListing
			AND C.DateExpired > GETDATE()
			AND C.ProcessStatus = 1
	END

	IF @Channel = 'Rentals'
	BEGIN
		SELECT A.[Value] AS IdListing
			,B.IdContact AS SellerIdContact
			,B.SellerName
			,CASE 
				WHEN C.IdPropertyWebsite IS NOT NULL
					THEN 1
				ELSE 0
				END AS IsPropertyWebsiteAvailable
		FROM @IdListings A
		LEFT JOIN (
			SELECT DISTINCT Y.Idcontact
				,Z.IdListing
				,ISNULL(Y.FirstName, '') + ' ' + ISNULL(Y.LastName, '') AS SellerName
				,ROW_NUMBER() OVER (
					PARTITION BY IdListing ORDER BY IdListingPreference DESC
					) AS RowNo
			FROM RenterListingPreference Z
			INNER JOIN Contact Y ON Z.IdContact = Y.IdContact
			WHERE Y.IdAccountGroup = @IdAccountGroup
				AND Y.Active = 1
				AND 1 = CASE 
					WHEN ISNULL(@IdAgent, '') = ''
						THEN 1
					WHEN ISNULL(@IdAgent, '') <> ''
						AND Y.IdAgent = @IdAgent
						THEN 1
					ELSE 0
					END
			) B ON A.Value = B.IdListing
			AND RowNo = 1
		LEFT JOIN Listing_PropertyWebsite C ON A.Value = c.IdListing
			AND C.DateExpired > GETDATE()
			AND C.ProcessStatus = 1
	END

	IF @Channel = 'Sold,Rented'
	BEGIN
		SELECT A.[Value] AS IdListing
		FROM @IdListings A
	END

	IF @Channel = 'Sold'
	BEGIN
		SELECT A.[Value] AS IdListing
		FROM @IdListings A
	END

	IF @Channel = 'Rented'
	BEGIN
		SELECT A.[Value] AS IdListing
		FROM @IdListings A
	END

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetListingsAdditionalData
	TO [crm]