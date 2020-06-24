UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'restrictedPrintMarketingTemplates', '"393^349"')
WHERE IdAccountGroup = 526
GO

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(Features, 'availablePrintMarketingTemplates', '"393^349"')
FROM AppUser_Features AF
INNER JOIN AppUser AU ON AF.IdAppUser = AU.IdAppUser
WHERE AU.Email = 'will.kwan@elliman.com'
	AND AU.IdAccountGroup = 526
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'restrictedMultipleListingPrintMarketingTemplates', '"003^010"')
WHERE IdAccountGroup = 526
GO

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(Features, 'availableMultipleListingPrintMarketingTemplates', '"003^010"')
FROM AppUser_Features AF
INNER JOIN AppUser AU ON AF.IdAppUser = AU.IdAppUser
WHERE AU.Email = 'will.kwan@elliman.com'
	AND AU.IdAccountGroup = 526
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'restrictedEmailMarketingTemplates', '"219^298"')
WHERE IdAccountGroup = 526
GO

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(Features, 'availableEmailMarketingTemplates', '"219^298"')
FROM AppUser_Features AF
INNER JOIN AppUser AU ON AF.IdAppUser = AU.IdAppUser
WHERE AU.Email = 'will.kwan@elliman.com'
	AND AU.IdAccountGroup = 526
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'restrictedMultipleListingEmailMarketingTemplates', '"001^002"')
WHERE IdAccountGroup = 526
GO

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(Features, 'availableMultipleListingEmailMarketingTemplates', '"001^002"')
FROM AppUser_Features AF
INNER JOIN AppUser AU ON AF.IdAppUser = AU.IdAppUser
WHERE AU.Email = 'will.kwan@elliman.com'
	AND AU.IdAccountGroup = 526
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'restrictedSocialMediaMarketingTemplates', '"380^381"')
WHERE IdAccountGroup = 526
GO

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(Features, 'availableSocialMediaEmailMarketingTemplates', '"380^381"')
FROM AppUser_Features AF
INNER JOIN AppUser AU ON AF.IdAppUser = AU.IdAppUser
WHERE AU.Email = 'will.kwan@elliman.com'
	AND AU.IdAccountGroup = 526
GO
