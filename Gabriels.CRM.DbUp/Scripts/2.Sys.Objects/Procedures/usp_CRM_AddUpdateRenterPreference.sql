SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE usp_CRM_AddUpdateRenterPreference (
	@IdContact INT
	,@RenterBudget INT
	,@RenterPreference RenterPreferenceTVP READONLY
	)
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM RenterBudget
			WHERE IdContact = @IdContact
			)
	BEGIN
		UPDATE RenterBudget
		SET RenterBudget = ISNULL(@RenterBudget, RenterBudget)
	END
	ELSE
	BEGIN
		INSERT INTO RenterBudget (
			IdContact
			,RenterBudget
			)
		SELECT @IdContact
			,@RenterBudget
		WHERE @RenterBudget > 0
	END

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
	FROM RenterPreference M
	INNER JOIN @RenterPreference T ON M.IdPreference = T.IdPreference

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
	FROM @RenterPreference T
	WHERE ISNULL(T.IdPreference,0) = 0
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddUpdateRenterPreference
	TO [crm]