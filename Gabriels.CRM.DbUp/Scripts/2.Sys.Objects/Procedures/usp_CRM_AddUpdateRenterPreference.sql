SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AddUpdateRenterPreference') IS NOT NULL
	DROP PROCEDURE usp_CRM_AddUpdateRenterPreference
GO

CREATE PROCEDURE usp_CRM_AddUpdateRenterPreference (
	@IdContact INT
	,@RenterPreference RenterPreferenceTVP READONLY
	)
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM @RenterPreference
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
			,M.[State] = ISNULL(T.[State], M.[State])
			,M.City = ISNULL(T.City, M.City)
			,M.Zip = ISNULL(T.Zip, M.Zip)
			,M.Budget = CASE 
				WHEN T.Budget >= 0
					THEN ISNULL(T.Budget, M.Budget)
				ELSE NULL
				END
		FROM RenterPreference M
		INNER JOIN @RenterPreference T ON M.IdRenterPreference = T.IdRenterPreference
			AND T.[Action] = 'update'

	IF EXISTS (
			SELECT TOP 1 1
			FROM @RenterPreference
			WHERE [Action] = 'insert'
			)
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
			,T.IdListing
			,ISNULL(T.Address1, '')
			,T.Address2
			,T.Country
			,T.STATE
			,T.City
			,ISNULL(T.Zip, '')
			,ISNULL(T.Bedrooms, 0)
			,ISNULL(T.Bathrooms, 0)
			,T.MinPrice
			,T.MaxPrice
			,T.Budget
		FROM @RenterPreference T
		WHERE [Action] = 'insert'

	IF EXISTS (
			SELECT TOP 1 1
			FROM @RenterPreference
			WHERE [Action] = 'delete'
			)
		DELETE M
		FROM RenterPreference M
		INNER JOIN @RenterPreference T ON T.IdRenterPreference = M.IdRenterPreference
			AND [Action] = 'delete'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddUpdateRenterPreference
	TO [crm]