IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Website_ContactTypes
		WHERE [NAME] IN ('Sphere of Influence')
			AND Idwebsite = 170
		)
BEGIN
	INSERT INTO Configuration_Website_ContactTypes (
		Idwebsite
		,Idcontacttype
		,[Name]
		,[Enabled]
		)
	SELECT 170
		,Idcontacttype
		,[NAME]
		,1
	FROM Contact_ContactTypes
	WHERE [NAME] IN ('Sphere of Influence')
	
	END
GO

