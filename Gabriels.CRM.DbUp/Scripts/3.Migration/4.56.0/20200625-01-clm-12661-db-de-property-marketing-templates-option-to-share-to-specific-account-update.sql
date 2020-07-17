UPDATE AF
SET AF.Features = [dbo].[udf_CRM_CLR_RemovePropertyFromJSON](Features, 'availablePrintMarketingTemplates')
FROM AppUser_Features AF
INNER JOIN AppUser AU ON AF.IdAppUser = AU.IdAppUser
WHERE AU.Email = 'will.kwan@elliman.com'
	AND AU.IdAccountGroup = 526
GO

UPDATE AF
SET AF.Features = [dbo].[udf_CRM_CLR_RemovePropertyFromJSON](Features, 'availableMultipleListingPrintMarketingTemplates')
FROM AppUser_Features AF
INNER JOIN AppUser AU ON AF.IdAppUser = AU.IdAppUser
WHERE AU.Email = 'will.kwan@elliman.com'
	AND AU.IdAccountGroup = 526
GO

UPDATE AF
SET AF.Features = [dbo].[udf_CRM_CLR_RemovePropertyFromJSON](Features, 'availableEmailMarketingTemplates')
FROM AppUser_Features AF
INNER JOIN AppUser AU ON AF.IdAppUser = AU.IdAppUser
WHERE AU.Email = 'will.kwan@elliman.com'
	AND AU.IdAccountGroup = 526
GO

UPDATE AF
SET AF.Features = [dbo].[udf_CRM_CLR_RemovePropertyFromJSON](Features, 'availableMultipleListingEmailMarketingTemplates')
FROM AppUser_Features AF
INNER JOIN AppUser AU ON AF.IdAppUser = AU.IdAppUser
WHERE AU.Email = 'will.kwan@elliman.com'
	AND AU.IdAccountGroup = 526
GO

UPDATE AF
SET AF.Features = [dbo].[udf_CRM_CLR_RemovePropertyFromJSON](Features, 'availableSocialMediaMarketingTemplates')
FROM AppUser_Features AF
INNER JOIN AppUser AU ON AF.IdAppUser = AU.IdAppUser
WHERE AU.Email = 'will.kwan@elliman.com'
	AND AU.IdAccountGroup = 526
GO

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(Features, 'restrictedPrintMarketingTemplates', '"none"')
FROM AppUser_Features AF
INNER JOIN AppUser AU ON AF.IdAppUser = AU.IdAppUser
WHERE AU.Email = 'will.kwan@elliman.com'
	AND AU.IdAccountGroup = 526
GO

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(Features, 'restrictedMultipleListingPrintMarketingTemplates', '"none"')
FROM AppUser_Features AF
INNER JOIN AppUser AU ON AF.IdAppUser = AU.IdAppUser
WHERE AU.Email = 'will.kwan@elliman.com'
	AND AU.IdAccountGroup = 526
GO

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(Features, 'restrictedEmailMarketingTemplates', '"none"')
FROM AppUser_Features AF
INNER JOIN AppUser AU ON AF.IdAppUser = AU.IdAppUser
WHERE AU.Email = 'will.kwan@elliman.com'
	AND AU.IdAccountGroup = 526
GO

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(Features, 'restrictedMultipleListingEmailMarketingTemplates', '"none"')
FROM AppUser_Features AF
INNER JOIN AppUser AU ON AF.IdAppUser = AU.IdAppUser
WHERE AU.Email = 'will.kwan@elliman.com'
	AND AU.IdAccountGroup = 526
GO

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(Features, 'restrictedSocialMediaMarketingTemplates', '"none"')
FROM AppUser_Features AF
INNER JOIN AppUser AU ON AF.IdAppUser = AU.IdAppUser
WHERE AU.Email = 'will.kwan@elliman.com'
	AND AU.IdAccountGroup = 526
GO