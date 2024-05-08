SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Listing_CreatePropertyWebsite]
	@IdListing varchar(50),
	@IdTemplate INT =NULL,
	@PrimaryColor VARCHAR(200) = NULL
AS
BEGIN
	IF NOT EXISTS (SELECT * FROM dbo.Listing_PropertyWebsite WHERE IdListing = @IdListing)
	BEGIN
		INSERT INTO dbo.Listing_PropertyWebsite
				( IdListing ,
				  ProcessStatus,
				  DateExpired,
				  IncludeBilling,
				  IdTemplate,
				  PrimaryColor
				)
		VALUES  ( @IdListing , -- IdListing - varchar(50)
				  0,
				  CASE WHEN LEFT(@IdListing, CHARINDEX('-', @IdListing) - 1)IN (274,279,536) THEN DATEADD(MONTH, 12, getdate())
                               ELSE DATEADD(MONTH, 6, getdate()) END,
                  1,
				  @IdTemplate,             
				  @PrimaryColor
				)
				
		SELECT SCOPE_IDENTITY() AS IdPropertyWebsite

	END 
	
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_CreatePropertyWebsite
	TO [crm]
