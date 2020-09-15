SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AddUpdateRenterPreference') IS NOT NULL
	DROP PROCEDURE usp_CRM_AddUpdateRenterPreference
GO

CREATE PROCEDURE usp_CRM_AddUpdateRenterPreference (
	@IdContact INT
	,@RenterIdListing NVARCHAR(25) = NULL
	,@RenterAddress1 NVARCHAR(150) = NULL
	,@RenterAddress2 NVARCHAR(150) = NULL
	,@RenterCountry NVARCHAR(30) = NULL
	,@RenterState NVARCHAR(50) = NULL
	,@RenterCity NVARCHAR(50) = NULL
	,@RenterZip NVARCHAR(20) = NULL
	,@RenterBedrooms INT = NULL
	,@RenterBathrooms INT = NULL
	,@RenterMinPrice DECIMAL(18, 0) = NULL
	,@RenterMaxPrice DECIMAL(18, 0) = NULL
	,@RenterBudget DECIMAL(14, 2) = 0
	)
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM RenterPreference
			WHERE IdContact = @IdContact
			)
	BEGIN
		UPDATE RenterPreference
		SET Bedrooms = ISNULL(@RenterBedrooms, Bedrooms)
			,Bathrooms = ISNULL(@RenterBathrooms, Bathrooms)
			,MinPrice = CASE 
				WHEN @RenterMinPrice >= 0
					THEN ISNULL(@RenterMinPrice, MinPrice)
				ELSE NULL
				END
			,MaxPrice = CASE 
				WHEN @RenterMaxPrice >= 0
					THEN ISNULL(@RenterMaxPrice, MaxPrice)
				ELSE NULL
				END
			,IdListing = ISNULL(@RenterIdListing, IdListing)
			,Address1 = ISNULL(@RenterAddress1, Address1)
			,Address2 = ISNULL(@RenterAddress2, Address2)
			,Country = ISNULL(@RenterCountry, Country)
			,STATE = ISNULL(@RenterState, STATE)
			,City = ISNULL(@RenterCity, City)
			,Zip = ISNULL(@RenterZip, Zip)
			,Budget = CASE 
				WHEN @RenterBudget >= 0
					THEN ISNULL(@RenterBudget, Budget)
				ELSE NULL
				END
		WHERE IdContact = @IdContact
	END
	ELSE
	BEGIN
		INSERT INTO RenterPreference (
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
			,Budget
			)
		SELECT @IdContact
			,@RenterIdListing
			,ISNULL(@RenterAddress1, '')
			,@RenterAddress2
			,@RenterCountry
			,@RenterState
			,@RenterCity
			,ISNULL(@RenterZip, '')
			,ISNULL(@RenterBedrooms, 0)
			,ISNULL(@RenterBathrooms, 0)
			,@RenterMinPrice
			,@RenterMaxPrice
			,@RenterBudget
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddUpdateRenterPreference
	TO [crm]