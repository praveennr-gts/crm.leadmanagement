UPDATE AppUser_Features
SET Features = dbo.fn_UpdateConfiguration([Features], 'restrictedPrintMarketingTemplates', '"none"')
WHERE IdAppUser IN (
		SELECT IdAppUser
		FROM AppUser
		WHERE Email = 'acehan@gabriels.net'
		)

UPDATE AppUser_Features
SET Features = dbo.fn_UpdateConfiguration([Features], 'restrictedMultipleListingPrintMarketingTemplates', '"none"')
WHERE IdAppUser IN (
		SELECT IdAppUser
		FROM AppUser
		WHERE Email = 'acehan@gabriels.net'
		)

UPDATE AppUser_Features
SET Features = dbo.fn_UpdateConfiguration([Features], 'restrictedEmailMarketingTemplates', '"none"')
WHERE IdAppUser IN (
		SELECT IdAppUser
		FROM AppUser
		WHERE Email = 'acehan@gabriels.net'
		)

UPDATE AppUser_Features
SET Features = dbo.fn_UpdateConfiguration([Features], 'restrictedMultipleListingEmailMarketingTemplates', '"none"')
WHERE IdAppUser IN (
		SELECT IdAppUser
		FROM AppUser
		WHERE Email = 'acehan@gabriels.net'
		)

UPDATE AppUser_Features
SET Features = dbo.fn_UpdateConfiguration([Features], 'restrictedSocialMediaMarketingTemplates', '"none"')
WHERE IdAppUser IN (
		SELECT IdAppUser
		FROM AppUser
		WHERE Email = 'acehan@gabriels.net'
		)