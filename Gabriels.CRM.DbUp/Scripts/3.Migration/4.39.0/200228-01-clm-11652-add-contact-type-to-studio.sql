IF NOT EXISTS(SELECT 1 FROM Configuration_Website_ContactTypes 
	WHERE IdWebsite = 526 AND Name = 'Vendor')
BEGIN
 INSERT INTO Configuration_Website_ContactTypes(IdWebsite, IdContactType, Name, Enabled) 
 VALUES (526, 18, 'Vendor', 1)
END