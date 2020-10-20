SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AddUpdateLandlordPreference') IS NOT NULL
	DROP PROCEDURE usp_CRM_AddUpdateLandlordPreference
GO

CREATE PROCEDURE usp_CRM_AddUpdateLandlordPreference (
	@IdContact INT
	,@LandlordPreference LandlordPreferenceTVP READONLY
	)
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM @LandlordPreference
			WHERE [Action] = 'update'
			)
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
		FROM LandlordPreference M
		INNER JOIN @LandlordPreference T ON T.[Action] = 'update'
			AND M.IdLandlordPreference = T.IdLandlordPreference

	IF EXISTS (
			SELECT TOP 1 1
			FROM @LandlordPreference
			WHERE [Action] = 'insert'
			)
		INSERT INTO LandlordPreference (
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
		FROM @LandlordPreference T
		WHERE T.[Action] = 'insert'

	IF EXISTS (
			SELECT TOP 1 1
			FROM @LandlordPreference
			WHERE [Action] = 'delete'
			)
		DELETE M
		FROM LandlordPreference M
		INNER JOIN @LandlordPreference T ON M.IdLandlordPreference = T.IdLandlordPreference
		WHERE [Action] = 'delete'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddUpdateLandlordPreference
	TO [crm]