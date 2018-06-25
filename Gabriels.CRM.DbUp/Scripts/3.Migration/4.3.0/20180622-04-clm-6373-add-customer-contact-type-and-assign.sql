IF NOT EXISTS (SELECT 1 FROM Contact_ContactTypes WHERE Name = 'Customer')
	INSERT INTO Contact_ContactTypes (Name, LeadType)
		VALUES ('Customer', NULL)
GO

DECLARE @CustomerIdContactType INT
SELECT @CustomerIdContactType = IdContactType FROM Contact_ContactTypes WHERE Name = 'Customer'

-- 434 is GTS
IF NOT EXISTS (SELECT 1 FROM Configuration_Website_ContactTypes WHERE IdContactType = @CustomerIdContactType AND (IdWebsite = 0 OR IdWebsite = 434))
	INSERT INTO Configuration_Website_ContactTypes (IdWebsite, IdContactType, Name, Enabled)
		VALUES (434, @CustomerIdContactType, 'Customers', 1)		
GO

INSERT INTO ContactTypes
	SELECT a.IdContact, @CustomerIdContactType
	FROM Contact a
		INNER JOIN Lead b
			ON a.IdContact = b.IdContact
	WHERE a.Active = 1
		AND b.IdLeadStatus >= 1000
		AND NOT EXISTS (SELECT 1 FROM ContactTypes WHERE IdContact = a.IdContact AND IdContactType = @CustomerIdContactType)

GO