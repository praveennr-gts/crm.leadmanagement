SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('udf_CRM_GetListingUrl_IdListing_DE') IS NOT NULL
	DROP FUNCTION udf_CRM_GetListingUrl_IdListing_DE
GO

CREATE FUNCTION [dbo].[udf_CRM_GetListingUrl_IdListing_DE] (
	@IdListing VARCHAR(100)
	,@Key VARCHAR(100)
	)
RETURNS VARCHAR(500)
AS
BEGIN
	DECLARE @Value VARCHAR(500)
		,@IdWebsite VARCHAR(50)
		,@IdAccount VARCHAR(50)
		,@IdAccountGroup VARCHAR(50)
		,@ListingId VARCHAR(50)
		,@ClientIdWebsite INT
		,@WebSiteUrl VARCHAR(500)
	DECLARE @ListingValues TABLE (
		Id INT identity
		,Val VARCHAR(100)
		)

	INSERT INTO @ListingValues (Val)
	SELECT Value
	FROM dbo.Split(@IdListing, '-')
	WHERE @IdListing LIKE '%-%-%-%'

	SELECT @IdWebsite = Val
	FROM @ListingValues
	WHERE Id = 1

	SELECT @IdAccount = Val
	FROM @ListingValues
	WHERE Id = 3

	SELECT @ListingId = Val
	FROM @ListingValues
	WHERE Id = 4

	SELECT @ClientIdWebsite = ClientIdWebsite
		,@WebSiteUrl = WebsiteURL
		,@IdAccountGroup = IdAccountGroup
	FROM Cache_ParentAccounts
	WHERE ClientIdWebsite = Convert(INT, @IdWebsite)
		AND IdAccount = Convert(INT, @IdAccount)

	IF @Key = 'IdListing'
	BEGIN
		SET @Value = Convert(VARCHAR, @ClientIdWebsite) + '-l-' + @IdAccount + '-' + @ListingId
	END
	ELSE
	BEGIN
		IF @IdAccountGroup = 526
		BEGIN
			SET @Value = 'www.elliman.com/{{IdMLS}}'
		END
		ELSE
		BEGIN
			SET @Value = @WebSiteUrl + '/id/' + Convert(VARCHAR, @ClientIdWebsite) + '-l-' + @IdAccount + '-' + @ListingId
		END
	END

	RETURN @Value
END
GO