SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AddUpdateSellerPreference') IS NOT NULL
	DROP PROCEDURE usp_CRM_AddUpdateSellerPreference
GO

CREATE PROCEDURE usp_CRM_AddUpdateSellerPreference (
	@IdContact INT
	,@SellerIdListing NVARCHAR(25) = NULL
	,@SellerAddress1 NVARCHAR(150) = NULL
	,@SellerAddress2 NVARCHAR(150) = NULL
	,@SellerCountry NVARCHAR(30) = NULL
	,@SellerState NVARCHAR(50) = NULL
	,@SellerCity NVARCHAR(50) = NULL
	,@SellerZip NVARCHAR(20) = NULL
	,@SellerBedrooms INT = NULL
	,@SellerBathrooms INT = NULL
	,@SellerMinPrice DECIMAL(18, 0) = NULL
	,@SellerMaxPrice DECIMAL(18, 0) = NULL
	)
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM SellerPreference
			WHERE IdContact = @IdContact
			)
	BEGIN
		UPDATE SellerPreference
		SET Bedrooms = ISNULL(@SellerBedrooms, Bedrooms)
			,Bathrooms = ISNULL(@SellerBathrooms, Bathrooms)
			,MinPrice = CASE 
				WHEN @SellerMinPrice >= 0
					THEN ISNULL(@SellerMinPrice, MinPrice)
				ELSE NULL
				END
			,MaxPrice = CASE 
				WHEN @SellerMaxPrice >= 0
					THEN ISNULL(@SellerMaxPrice, MaxPrice)
				ELSE NULL
				END
			,IdListing = ISNULL(@SellerIdListing, IdListing)
			,Address1 = ISNULL(@SellerAddress1, Address1)
			,Address2 = ISNULL(@SellerAddress2, Address2)
			,Country = ISNULL(@SellerCountry, Country)
			,STATE = ISNULL(@SellerState, STATE)
			,City = ISNULL(@SellerCity, City)
			,Zip = ISNULL(@SellerZip, Zip)
		WHERE IdContact = @IdContact
	END
	ELSE
	BEGIN
		INSERT INTO SellerPreference (
			IdContact
			,IdListing
			,Address1
			,Address2
			,Country
			,STATE
			,City
			,Zip
			,Bedrooms
			,Bathrooms
			,MinPrice
			,MaxPrice
			)
		SELECT @IdContact
			,@SellerIdListing
			,ISNULL(@SellerAddress1, '')
			,@SellerAddress2
			,ISNULL(@SellerCountry, '')
			,@SellerState
			,ISNULL(@SellerCity, '')
			,ISNULL(@SellerZip, '')
			,ISNULL(@SellerBedrooms, 0)
			,ISNULL(@SellerBathrooms, 0)
			,@SellerMinPrice
			,@SellerMaxPrice
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddUpdateSellerPreference
	TO [crm]