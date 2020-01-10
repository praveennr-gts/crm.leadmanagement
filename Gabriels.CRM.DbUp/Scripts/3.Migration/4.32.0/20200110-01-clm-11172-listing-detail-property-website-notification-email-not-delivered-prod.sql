UPDATE EmailTemplate
SET DefaultFrom = 'Elliman Studio <crm@gabriels.net>'
WHERE IdAccountGroup = 526
	AND IdAccount = 537
	AND IdEmailTemplateType = 200
	AND Active = 'Y'
	AND [Subject] = 'Property Website Request'
GO
