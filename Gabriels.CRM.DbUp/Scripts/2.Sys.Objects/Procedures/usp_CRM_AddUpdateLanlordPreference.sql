SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AddUpdateLanlordPreference') IS NOT NULL
	DROP PROCEDURE usp_CRM_AddUpdateLanlordPreference
GO

CREATE PROCEDURE usp_CRM_AddUpdateLanlordPreference (
	@IdContact INT
	,@LandlordIdListing NVARCHAR(25) = NULL
	,@LandlordAddress1 NVARCHAR(150) = NULL
	,@LandlordAddress2 NVARCHAR(150) = NULL
	,@LandlordCountry NVARCHAR(30) = NULL
	,@LandlordState NVARCHAR(50) = NULL
	,@LandlordCity NVARCHAR(50) = NULL
	,@LandlordZip NVARCHAR(20) = NULL
	,@LandlordBedrooms INT = NULL
	,@LandlordBathrooms INT = NULL
	,@LandlordMinPrice DECIMAL(18, 0) = NULL
	,@LandlordMaxPrice DECIMAL(18, 0) = NULL
	)
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM LandlordPreference
			WHERE IdContact = @IdContact
			)
	BEGIN
		UPDATE LandlordPreference
		SET Bedrooms = ISNULL(@LandlordBedrooms, Bedrooms)
			,Bathrooms = ISNULL(@LandlordBathrooms, Bathrooms)
			,MinPrice = CASE 
				WHEN @LandlordMinPrice >= 0
					THEN ISNULL(@LandlordMinPrice, MinPrice)
				ELSE NULL
				END
			,MaxPrice = CASE 
				WHEN @LandlordMaxPrice >= 0
					THEN ISNULL(@LandlordMaxPrice, MaxPrice)
				ELSE NULL
				END
			,IdListing = ISNULL(@LandlordIdListing, IdListing)
			,Address1 = ISNULL(@LandlordAddress1, Address1)
			,Address2 = ISNULL(@LandlordAddress2, Address2)
			,Country = ISNULL(@LandlordCountry, Country)
			,STATE = ISNULL(@LandlordState, STATE)
			,City = ISNULL(@LandlordCity, City)
			,Zip = ISNULL(@LandlordZip, Zip)
		WHERE IdContact = @IdContact
	END
	ELSE
	BEGIN
		INSERT INTO LandlordPreference (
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
			,@LandlordIdListing
			,ISNULL(@LandlordAddress1, '')
			,@LandlordAddress2
			,ISNULL(@LandlordCountry, '')
			,@LandlordState
			,ISNULL(@LandlordCity, '')
			,ISNULL(@LandlordZip, '')
			,ISNULL(@LandlordBedrooms, 0)
			,ISNULL(@LandlordBathrooms, 0)
			,@LandlordMinPrice
			,@LandlordMaxPrice
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddUpdateLanlordPreference
	TO [crm]