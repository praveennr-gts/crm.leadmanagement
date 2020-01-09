UPDATE EmailTemplate
SET [Subject] = 'Your New Real Estate Listings'
WHERE IdAccountGroup = 279
	AND Active = 'Y'
	AND [Name] LIKE 'TTR SIR - Listing Alert%'
	AND [Subject] = 'TTR SIR - Listing Alert'
	AND IdEmailTemplateType = 25
GO

UPDATE EmailTemplate
SET [Subject] = 'Your New Real Estate Listings'
WHERE IdAccountGroup = 279
	AND Active = 'Y'
	AND [Name] = 'TTR SIR - Listing Alert'
	AND [Subject] = 'New Real Estate Listings Presented by'
	AND IdEmailTemplateType = 10
GO

UPDATE EmailTemplate
SET [Subject] = 'Your Open House Guide'
WHERE IdAccountGroup = 279
	AND Active = 'Y'
	AND [Name] LIKE '%TTR SIR - Open House Guide%'
	AND [Subject] = 'Open House Guide'
	AND IdEmailTemplateType = 25
GO

UPDATE EmailTemplate
SET [Subject] = 'Your Open House Guide'
WHERE IdAccountGroup = 279
	AND Active = 'Y'
	AND [Name] = 'TTR SIR - Open House Guide'
	AND [Subject] = 'Open House Guide'
	AND IdEmailTemplateType = 10
GO
