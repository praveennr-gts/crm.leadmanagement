SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE usp_CRM_AddUpdateContactListingPreference (
	@IdContact INT
	,@PreferenceType NVARCHAR(40)
	,@ContactListingPreference ContactListingPreferenceTVP READONLY
	)
AS
BEGIN
	IF (@PreferenceType = 'Landlord')
	BEGIN
		UPDATE M
		SET M.Bedrooms = ISNULL(T.Bedrooms, M.Bedrooms)
			,M.Bathrooms = ISNULL(T.Bathrooms, M.Bathrooms)
			,M.MinPrice = CASE 
				WHEN T.MinPrice >= 0
					THEN ISNULL(T.MinPrice, M.MinPrice)
				ELSE NULL
				END
			,M.MaxPrice = CASE 
				WHEN T.MaxPrice >= 0
					THEN ISNULL(T.MaxPrice, M.MaxPrice)
				ELSE NULL
				END
			,M.IdListing = ISNULL(T.IdListing, M.IdListing)
			,M.Address1 = ISNULL(T.Address1, M.Address1)
			,M.Address2 = ISNULL(T.Address2, M.Address2)
			,M.Country = ISNULL(T.Country, M.Country)
			,M.STATE = ISNULL(T.STATE, M.STATE)
			,M.City = ISNULL(T.City, M.City)
			,M.Zip = ISNULL(T.Zip, M.Zip)
		FROM LandlordListingPreference M
		INNER JOIN @ContactListingPreference T ON M.IdListingPreference = T.IdListingPreference

		INSERT INTO LandlordListingPreference (
			IdContact
			,IdListing
			,Address1
			,Address2
			,Country
			,[State]
			,City
			,Zip
			,Bedrooms
			,Bathrooms
			,MinPrice
			,MaxPrice
			)
		SELECT @IdContact
			,T.IdListing
			,ISNULL(T.Address1, '')
			,T.Address2
			,ISNULL(T.Country, '')
			,ISNULL(T.STATE, '')
			,ISNULL(T.City, '')
			,ISNULL(T.Zip, '')
			,ISNULL(T.Bedrooms, 0)
			,ISNULL(T.Bathrooms, 0)
			,T.MinPrice
			,T.MaxPrice
		FROM @ContactListingPreference T
		WHERE ISNULL(T.IdListingPreference, 0) = 0
	END
	ELSE IF (@PreferenceType = 'Seller')
	BEGIN
		UPDATE M
		SET M.Bedrooms = ISNULL(T.Bedrooms, M.Bedrooms)
			,M.Bathrooms = ISNULL(T.Bathrooms, M.Bathrooms)
			,M.MinPrice = CASE 
				WHEN T.MinPrice >= 0
					THEN ISNULL(T.MinPrice, M.MinPrice)
				ELSE NULL
				END
			,M.MaxPrice = CASE 
				WHEN T.MaxPrice >= 0
					THEN ISNULL(T.MaxPrice, M.MaxPrice)
				ELSE NULL
				END
			,M.IdListing = ISNULL(T.IdListing, M.IdListing)
			,M.Address1 = ISNULL(T.Address1, M.Address1)
			,M.Address2 = ISNULL(T.Address2, M.Address2)
			,M.Country = ISNULL(T.Country, M.Country)
			,M.STATE = ISNULL(T.STATE, M.STATE)
			,M.City = ISNULL(T.City, M.City)
			,M.Zip = ISNULL(T.Zip, M.Zip)
		FROM SellerListingPreference M
		INNER JOIN @ContactListingPreference T ON M.IdListingPreference = T.IdListingPreference

		INSERT INTO SellerListingPreference (
			IdContact
			,IdListing
			,Address1
			,Address2
			,Country
			,[State]
			,City
			,Zip
			,Bedrooms
			,Bathrooms
			,MinPrice
			,MaxPrice
			)
		SELECT @IdContact
			,T.IdListing
			,ISNULL(T.Address1, '')
			,T.Address2
			,ISNULL(T.Country, '')
			,ISNULL(T.STATE, '')
			,ISNULL(T.City, '')
			,ISNULL(T.Zip, '')
			,ISNULL(T.Bedrooms, 0)
			,ISNULL(T.Bathrooms, 0)
			,T.MinPrice
			,T.MaxPrice
		FROM @ContactListingPreference T
		WHERE ISNULL(T.IdListingPreference, 0) = 0
	END
	ELSE IF (@PreferenceType = 'Renter')
	BEGIN
		UPDATE M
		SET M.Bedrooms = ISNULL(T.Bedrooms, M.Bedrooms)
			,M.Bathrooms = ISNULL(T.Bathrooms, M.Bathrooms)
			,M.MinPrice = CASE 
				WHEN T.MinPrice >= 0
					THEN ISNULL(T.MinPrice, M.MinPrice)
				ELSE NULL
				END
			,M.MaxPrice = CASE 
				WHEN T.MaxPrice >= 0
					THEN ISNULL(T.MaxPrice, M.MaxPrice)
				ELSE NULL
				END
			,M.IdListing = ISNULL(T.IdListing, M.IdListing)
			,M.Address1 = ISNULL(T.Address1, M.Address1)
			,M.Address2 = ISNULL(T.Address2, M.Address2)
			,M.Country = ISNULL(T.Country, M.Country)
			,M.STATE = ISNULL(T.STATE, M.STATE)
			,M.City = ISNULL(T.City, M.City)
			,M.Zip = ISNULL(T.Zip, M.Zip)
		FROM RenterListingPreference M
		INNER JOIN @ContactListingPreference T ON M.IdListingPreference = T.IdListingPreference

		INSERT INTO RenterListingPreference (
			IdContact
			,IdListing
			,Address1
			,Address2
			,Country
			,[State]
			,City
			,Zip
			,Bedrooms
			,Bathrooms
			,MinPrice
			,MaxPrice
			)
		SELECT @IdContact
			,T.IdListing
			,ISNULL(T.Address1, '')
			,T.Address2
			,ISNULL(T.Country, '')
			,ISNULL(T.STATE, '')
			,ISNULL(T.City, '')
			,ISNULL(T.Zip, '')
			,ISNULL(T.Bedrooms, 0)
			,ISNULL(T.Bathrooms, 0)
			,T.MinPrice
			,T.MaxPrice
		FROM @ContactListingPreference T
		WHERE ISNULL(T.IdListingPreference, 0) = 0
	END
END
GO

GRANT EXEC
	ON usp_CRM_AddUpdateContactListingPreference
	TO CRM