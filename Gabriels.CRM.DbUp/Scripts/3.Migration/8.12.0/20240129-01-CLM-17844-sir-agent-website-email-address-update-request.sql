UPDATE Configuration_CustomSMTP
SET DefaultFromEmail = '@sothebysrealty.com'
WHERE IdAccountGroup = 10
	AND IdAccount = 11
	AND Active = 'Y'
GO

UPDATE EmailTemplate
SET DefaultFrom = 'Sotheby''s International Realty <concierge@gabrielstechnology.com>'
WHERE IdEmailTemplate = 83221
GO
