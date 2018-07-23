IF OBJECT_ID('usp_Listing_CreatePocketListing') IS NOT NULL
 DROP PROCEDURE usp_Listing_CreatePocketListing
GO

CREATE PROCEDURE [dbo].[usp_Listing_CreatePocketListing]
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdAgent VARCHAR(50) = NULL,
	@ListingInfo TEXT,
	@ZipCode VARCHAR(50) = NULL
AS
BEGIN
	INSERT INTO dbo.Listing_PocketListing
	        ( IdAccountGroup ,
	          IdAccount ,
	          IdAgent ,
	          ListingInfo ,
	          Active,
	          ZipCode
	        )
	VALUES  ( @IdAccountGroup , -- IdAccountGroup - int
	          @IdAccount , -- IdAccount - int
	          ISNULL(@IdAgent, '') , -- IdAgent - varchar(50)
	          @ListingInfo , -- ListingInfo - text
	          'Y' , -- Active - char(1)
	          @ZipCode
	        )
	        
	SELECT SCOPE_IDENTITY() AS IdListing
END

GO

GRANT EXEC ON [dbo].usp_Listing_CreatePocketListing TO [crm]	