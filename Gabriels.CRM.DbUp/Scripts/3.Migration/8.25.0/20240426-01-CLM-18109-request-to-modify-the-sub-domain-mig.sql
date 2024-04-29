IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_PropertyWebsite_Subdomains
		WHERE IdWebsite = 180
		)
BEGIN
	INSERT INTO Configuration_PropertyWebsite_Subdomains (
		IdWebsite
		,DomainName
		)
	SELECT 180
		,'home.sothebysrealty.com'
END
GO