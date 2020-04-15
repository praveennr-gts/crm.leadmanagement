SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('udf_CRM_GetListingUrl_IdListing') IS NOT NULL
    DROP FUNCTION udf_CRM_GetListingUrl_IdListing
GO

CREATE FUNCTION [dbo].[udf_CRM_GetListingUrl_IdListing]
(
	@IdListing VARCHAR(100),
	@Key VARCHAR(100)
)
RETURNS
	VARCHAR(500)
AS
BEGIN

	DECLARE @Value VARCHAR(500),@IdWebsite VARCHAR(50),@IdAccount VARCHAR(50),@ListingId VARCHAR(50),@ClientIdWebsite INT,@WebSiteUrl VARCHAR(500)
	
	declare @ListingValues TABLE (Id int identity, Val VARCHAR(100))

	INSERT INTO @ListingValues (Val)
		SELECT
			Value
		FROM dbo.Split(@IdListing, '-')
		where @IdListing LIKE '%-%-%-%'

	Select @IdWebsite=Val From @ListingValues Where Id=1
	Select @IdAccount=Val From @ListingValues Where Id=3
	Select @ListingId=Val From @ListingValues Where Id=4

	SELECT @ListingId = @ListingId + '-' + Val  
	FROM @ListingValues
	WHERE Id > 4

	Select @ClientIdWebsite=ClientIdWebsite,
	@WebSiteUrl=WebsiteURL
	From Cache_ParentAccounts
	Where (ClientIdWebsite=Convert(INT,@IdWebsite) OR IdWebsite=Convert(INT,@IdWebsite))
	AND IdAccount= Convert(INT,@IdAccount)

	IF @Key='IdListing'
	SET @Value=Convert(VARCHAR,@ClientIdWebsite)+'-l-'+@IdAccount+'-'+@ListingId
	ELSE
	SET @Value=@WebSiteUrl+'/id/'+Convert(VARCHAR,@ClientIdWebsite)+'-l-'+@IdAccount+'-'+@ListingId

	RETURN @Value

END
GO