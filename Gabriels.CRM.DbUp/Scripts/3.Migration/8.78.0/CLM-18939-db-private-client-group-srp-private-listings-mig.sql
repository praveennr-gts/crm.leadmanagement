IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Enterlistings_IdAccount
		WHERE IdWebsite = 852
			AND ListingStatus_Code = 3
		)
BEGIN
	INSERT INTO Configuration_Enterlistings_IdAccount (
		IdWebsite
		,ListingStatus_Code
		,IdAccount
		)
	SELECT 852
		,3
		,2859545
END
GO