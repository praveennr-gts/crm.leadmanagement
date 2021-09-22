--We need to execute this script manually, So the script has been commanded.
--UPDATE EmailTemplate
--SET Body = REPLACE(Body, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE Body LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE EmailTemplate
--SET Body = REPLACE(Body, '/xcelerate.media/', '/gabriels-velocity.media/')
--WHERE Body LIKE '%/xcelerate.media/%'
--GO


--UPDATE EmailTemplate
--SET Body = REPLACE(Body, '/xcelerate.crm/', '/gabriels-velocity.crm/')
--WHERE Body LIKE '%/xcelerate.crm/%'
--GO

--UPDATE EmailTemplate
--SET Body = REPLACE(Body, '/xcelerate.listings/', '/gabriels-velocity.listings/')
--WHERE Body LIKE '%/xcelerate.listings/%'
--GO

--UPDATE EmailTemplate
--SET PreviewImageUrl = REPLACE(PreviewImageUrl, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE PreviewImageUrl LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE PrintDocuments
--SET DocumentContent = REPLACE(DocumentContent, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE DocumentContent LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE PrintDocuments
--SET DocumentContent = REPLACE(DocumentContent, '/xcelerate.listings/', '/gabriels-velocity.listings/')
--WHERE DocumentContent LIKE '%/xcelerate.listings/%'
--GO

--UPDATE PrintDocuments
--SET DocumentContent = REPLACE(DocumentContent, '/xcelerate.media/', '/gabriels-velocity.media/')
--WHERE DocumentContent LIKE '%/xcelerate.media/%'
--GO

--UPDATE File_Public
--SET [Url] = REPLACE([Url], '/xcelerate.media/', '/gabriels-velocity.media/')
--WHERE [Url] LIKE '%/xcelerate.media/%'
--GO

--UPDATE File_Public
--SET [Url] = REPLACE([Url], '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE [Url] LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE Configuration_Feature
--SET TemplateHeaderLogo = REPLACE(TemplateHeaderLogo, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE TemplateHeaderLogo LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE Configuration_Feature
--SET BrokerPhoto = REPLACE(BrokerPhoto, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE BrokerPhoto LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE Configuration_Feature
--SET BrokerPhoto = REPLACE(BrokerPhoto, '/xcelerate.media/', '/gabriels-velocity.media/')
--WHERE BrokerPhoto LIKE '%/xcelerate.media/%'
--GO

--UPDATE Configuration_Website_Settings
--SET LogoUrl = REPLACE(LogoUrl, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE LogoUrl LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE Configuration_Website_Settings
--SET LoginBackgroundImageUrl = REPLACE(LoginBackgroundImageUrl, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE LoginBackgroundImageUrl LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE Configuration_Website_Settings
--SET FavIconURL = REPLACE(FavIconURL, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE FavIconURL LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE AppUser_ProfileInfo
--SET ProfileImageUrl = REPLACE(ProfileImageUrl, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE ProfileImageUrl LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE AppUser_ProfileInfo
--SET ProfileRoundelImageUrl = REPLACE(ProfileRoundelImageUrl, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE ProfileRoundelImageUrl LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE AppUser_ProfileInfo
--SET ProfileImageUrl = REPLACE(ProfileImageUrl, '/xcelerate.media/', '/gabriels-velocity.media/')
--WHERE ProfileImageUrl LIKE '%/xcelerate.media/%'
--GO

--UPDATE AppUser_ProfileInfo
--SET ProfileRoundelImageUrl = REPLACE(ProfileRoundelImageUrl, '/xcelerate.media/', '/gabriels-velocity.media/')
--WHERE ProfileRoundelImageUrl LIKE '%/xcelerate.media/%'
--GO

--UPDATE TemplateTheme
--SET PreviewImageUrl = REPLACE(PreviewImageUrl, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE PreviewImageUrl LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE Configuration_Region_Feature
--SET TemplateHeaderLogo = REPLACE(TemplateHeaderLogo, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE TemplateHeaderLogo LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE Configuration_TemplateFooter
--SET TemplateFooterHtml = REPLACE(TemplateFooterHtml, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE TemplateFooterHtml LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE DripMarketingWorkflowtask
--SET Email_Body = REPLACE(Email_Body, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE Email_Body LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE DripMarketingWorkflowtask
--SET Email_Body = REPLACE(Email_Body, '/xcelerate.media/', '/gabriels-velocity.media/')
--WHERE Email_Body LIKE '%/xcelerate.media/%'
--GO

--UPDATE Campaign_MassEmail
--SET PreviewEmailHTML = REPLACE(PreviewEmailHTML, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE PreviewEmailHTML LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE Campaign_MassEmail
--SET PreviewImageUrl = REPLACE(PreviewImageUrl, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE PreviewImageUrl LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE Campaign_MassEmail
--SET PreviewEmailHTML = REPLACE(PreviewEmailHTML, '/xcelerate.media/', '/gabriels-velocity.media/')
--WHERE PreviewEmailHTML LIKE '%/xcelerate.media/%'
--GO

--UPDATE Campaign_MassEmail
--SET PreviewEmailHTML = REPLACE(PreviewEmailHTML, '/xcelerate.crm/', '/gabriels-velocity.crm/')
--WHERE PreviewEmailHTML LIKE '%/xcelerate.crm/%'
--GO

--UPDATE Campaign_MassEmail
--SET PreviewEmailHTML = REPLACE(PreviewEmailHTML, '/xcelerate.listings/', '/gabriels-velocity.listings/')
--WHERE PreviewEmailHTML LIKE '%/xcelerate.listings/%'
--GO

--UPDATE Templates
--SET Content = REPLACE(Content, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE Content LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE Templates
--SET PreviewImageUrl = REPLACE(PreviewImageUrl, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE PreviewImageUrl LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE AE_Attachments
--SET FileUrl = REPLACE(FileUrl, '/xcelerate.media/', '/gabriels-velocity.media/')
--WHERE FileUrl LIKE '%/xcelerate.media/%'
--GO

--UPDATE AE_Attachments
--SET PreviewImageUrl = REPLACE(PreviewImageUrl, '/xcelerate.media/', '/gabriels-velocity.media/')
--WHERE PreviewImageUrl LIKE '%/xcelerate.media/%'
--GO

--UPDATE Project_Attachments
--SET FileUrl = REPLACE(FileUrl, '/xcelerate.media/', '/gabriels-velocity.media/')
--WHERE FileUrl LIKE '%/xcelerate.media/%'
--GO

--UPDATE Project_Attachments
--SET PreviewImageUrl = REPLACE(PreviewImageUrl, '/xcelerate.media/', '/gabriels-velocity.media/')
--WHERE PreviewImageUrl LIKE '%/xcelerate.media/%'
--GO

--UPDATE PropertyMarketing_Packages_ListingDocuments
--SET DocumentUrl = REPLACE(DocumentUrl, '/xcelerate.media/', '/gabriels-velocity.media/')
--WHERE DocumentUrl LIKE '%/xcelerate.media/%'
--GO

--UPDATE PropertyWebsite_Themes
--SET PreviewThumbnail = REPLACE(PreviewThumbnail, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE PreviewThumbnail LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE Queue_Email
--SET Body = REPLACE(Body, '/xcelerate.xcelerate-us/', '/gabriels-velocity.xcelerate-us/')
--WHERE Body LIKE '%/xcelerate.xcelerate-us/%'
--GO

--UPDATE Queue_Email
--SET Body = REPLACE(Body, '/xcelerate.media/', '/gabriels-velocity.media/')
--WHERE Body LIKE '%/xcelerate.media/%'
--GO