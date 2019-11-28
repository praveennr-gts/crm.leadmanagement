CREATE TABLE #tmp_DERegionIdwebsite (IdWebsite INT)

INSERT INTO #tmp_DERegionIdwebsite (IdWebsite)
VALUES (510)
	,(512)
	,(527)
	,(591)
	,(593)
	,(594)
	,(595)
	,(611)
	,(612)
GO

CREATE TABLE #tmp_CIRERegionIdwebsite (IdWebsite INT)

INSERT INTO #tmp_CIRERegionIdwebsite (IdWebsite)
VALUES (607)
	,(600)
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Website_Settings
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_Website_Settings (
		IdWebsite
		,[Name]
		,IdAccountGroup
		,IdAccount
		,Title
		,ThemeName
		,LogoUrl
		,LoginBackgroundImageUrl
		,LoginPageLayout
		,FavIconURL
		,InstagramUrl
		,FacebookUrl
		,TwitterUrl
		,LinkedInUrl
		,DefaultNotificationPreference
		,UserDefaultRole
		,PropertyWebsiteServiceURL
		,UserSignupNotification
		,PropertyWebsiteComingSoonServiceURL
		,RemovePortFolioUsers
		,ListingMarketingAutomation
		)
	SELECT A.IdWebsite
		,B.[Name]
		,B.IdAccountGroup
		,B.IdAccount
		,B.Title
		,B.ThemeName
		,B.LogoUrl
		,B.LoginBackgroundImageUrl
		,B.LoginPageLayout
		,B.FavIconURL
		,B.InstagramUrl
		,B.FacebookUrl
		,B.TwitterUrl
		,B.LinkedInUrl
		,B.DefaultNotificationPreference
		,B.UserDefaultRole
		,B.PropertyWebsiteServiceURL
		,B.UserSignupNotification
		,B.PropertyWebsiteComingSoonServiceURL
		,B.RemovePortFolioUsers
		,B.ListingMarketingAutomation
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_Website_Settings B ON B.IdWebsite = 526
	LEFT JOIN Configuration_Website_Settings C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_AgentData
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_AgentData (
		IdWebsite
		,AgentPhotoTable
		,AgentUrlTable
		,AgentUrlAppendValue
		)
	SELECT A.IdWebsite
		,B.AgentPhotoTable
		,B.AgentUrlTable
		,B.AgentUrlAppendValue
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_AgentData B ON B.IdWebsite = 526
	LEFT JOIN Configuration_AgentData C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_AmazonS3
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_AmazonS3 (
		IdWebsite
		,[Configuration]
		)
	SELECT A.IdWebsite
		,B.[Configuration]
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_AmazonS3 B ON B.IdWebsite = 526
	LEFT JOIN Configuration_AmazonS3 C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_AQApprovers
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_AQApprovers (
		IdWebsite
		,IdAppUser
		,IdDocumentType
		)
	SELECT A.IdWebsite
		,B.IdAppUser
		,B.IdDocumentType
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_AQApprovers B ON B.IdWebsite = 526
	LEFT JOIN Configuration_AQApprovers C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ContactSecondaryOwners
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_ContactSecondaryOwners (
		IdWebsite
		,AssignmentType
		,IdRole
		)
	SELECT A.IdWebsite
		,B.AssignmentType
		,B.IdRole
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_ContactSecondaryOwners B ON B.IdWebsite = 526
	LEFT JOIN Configuration_ContactSecondaryOwners C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ContactStatus
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_ContactStatus (
		IdWebsite
		,IdContactStatus
		,[Name]
		,[Description]
		,IsCommon
		,[Key]
		)
	SELECT A.IdWebsite
		,B.IdContactStatus
		,B.[Name]
		,B.[Description]
		,B.IsCommon
		,B.[Key]
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_ContactStatus B ON B.IdWebsite = 526
	LEFT JOIN Configuration_ContactStatus C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_DealStatuses
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_DealStatuses (
		IdWebsite
		,IdDealStatus
		,[Name]
		,[Description]
		)
	SELECT A.IdWebsite
		,B.IdDealStatus
		,B.[Name]
		,B.[Description]
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_DealStatuses B ON B.IdWebsite = 526
	LEFT JOIN Configuration_DealStatuses C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_DealTypes
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_DealTypes (
		IdWebsite
		,IdDealType
		,[Name]
		,[Description]
		)
	SELECT A.IdWebsite
		,B.IdDealType
		,B.[Name]
		,B.[Description]
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_DealTypes B ON B.IdWebsite = 526
	LEFT JOIN Configuration_DealTypes C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_DealTypesStatuses
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_DealTypesStatuses (
		IdWebsite
		,IdDealType
		,IdDealStatus
		)
	SELECT A.IdWebsite
		,B.IdDealType
		,B.IdDealStatus
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_DealTypesStatuses B ON B.IdWebsite = 526
	LEFT JOIN Configuration_DealTypesStatuses C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_DocuSign
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_DocuSign (
		IdWebsite
		,LoginUrl
		)
	SELECT A.IdWebsite
		,B.LoginUrl
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_DocuSign B ON B.IdWebsite = 526
	LEFT JOIN Configuration_DocuSign C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_EmailTemplates
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_EmailTemplates (
		IdWebsite
		,IdEmailTemplateType
		,ShowDefaultTemplates
		,ShowDefaultTemplatesForAgents
		)
	SELECT A.IdWebsite
		,B.IdEmailTemplateType
		,B.ShowDefaultTemplates
		,B.ShowDefaultTemplatesForAgents
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_EmailTemplates B ON B.IdWebsite = 526
	LEFT JOIN Configuration_EmailTemplates C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Files
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_Files (
		IdWebsite
		,IdFileType
		,ShareAdminFiles
		,ShareAdminTemplateStudioFiles
		,ShareAdminChartFiles
		,ShareAgentHeadShots
		,ShareCompanyTagFiles
		)
	SELECT A.IdWebsite
		,B.IdFileType
		,B.ShareAdminFiles
		,B.ShareAdminTemplateStudioFiles
		,B.ShareAdminChartFiles
		,B.ShareAgentHeadShots
		,B.ShareCompanyTagFiles
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_Files B ON B.IdWebsite = 526
	LEFT JOIN Configuration_Files C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_FollowUpLead
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_FollowUpLead (
		IdWebsite
		,Rules
		,DailyRunTime
		,WeeklyRunTime
		,MonthlyRunTime
		,[Configuration]
		)
	SELECT A.IdWebsite
		,B.Rules
		,B.DailyRunTime
		,B.WeeklyRunTime
		,B.MonthlyRunTime
		,B.[Configuration]
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_FollowUpLead B ON B.IdWebsite = 526
	LEFT JOIN Configuration_FollowUpLead C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_LeadActivity
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_LeadActivity (
		IdWebsite
		,Activitytype
		,[Description]
		,AllowLogActivity
		,Idcategory
		,IsleadActivitytype
		,IsCustomerActivitytype
		,SortOrder
		)
	SELECT A.IdWebsite
		,B.Activitytype
		,B.[Description]
		,B.AllowLogActivity
		,B.Idcategory
		,B.IsleadActivitytype
		,B.IsCustomerActivitytype
		,B.SortOrder
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_LeadActivity B ON B.IdWebsite = 526
	LEFT JOIN Configuration_LeadActivity C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ListingDocumentCreationApprovalStatus
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_ListingDocumentCreationApprovalStatus (
		IdWebsite
		,IdApprovalStatus
		)
	SELECT A.IdWebsite
		,B.IdApprovalStatus
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_ListingDocumentCreationApprovalStatus B ON B.IdWebsite = 526
	LEFT JOIN Configuration_ListingDocumentCreationApprovalStatus C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_PrintProviders_XpressDocsPrintProviders
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_PrintProviders_XpressDocsPrintProviders (
		IdWebsite
		,PrintApiEndpointUri
		)
	SELECT A.IdWebsite
		,B.PrintApiEndpointUri
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_PrintProviders_XpressDocsPrintProviders B ON B.IdWebsite = 526
	LEFT JOIN Configuration_PrintProviders_XpressDocsPrintProviders C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_PropertyWebsites_Themes
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_PropertyWebsites_Themes (
		IdWebsite
		,IdPropertyWebsiteTheme
		,ThemeName
		)
	SELECT A.IdWebsite
		,B.IdPropertyWebsiteTheme
		,B.ThemeName
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_PropertyWebsites_Themes B ON B.IdWebsite = 526
	LEFT JOIN Configuration_PropertyWebsites_Themes C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_QuickSearch
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_QuickSearch (
		IdWebsite
		,[Json]
		)
	SELECT A.IdWebsite
		,B.[Json]
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_QuickSearch B ON B.IdWebsite = 526
	LEFT JOIN Configuration_QuickSearch C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_SAML_IdentityProviders
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_SAML_IdentityProviders (
		IdWebsite
		,IssuerId
		,ServiceProviderEntityId
		,[Certificate]
		,NameIdFormat
		,SSOHttpRedirectBinding
		,AllowUnsignedSamlResponse
		)
	SELECT A.IdWebsite
		,B.IssuerId
		,B.ServiceProviderEntityId
		,B.[Certificate]
		,B.NameIdFormat
		,B.SSOHttpRedirectBinding
		,B.AllowUnsignedSamlResponse
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_SAML_IdentityProviders B ON B.IdWebsite = 526
	LEFT JOIN Configuration_SAML_IdentityProviders C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_SAML_XpressDocsServiceProviders
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_SAML_XpressDocsServiceProviders (
		IdWebsite
		,IssuerId
		,CompanyId
		,SSOHttpRedirectBinding
		)
	SELECT A.IdWebsite
		,B.IssuerId
		,B.CompanyId
		,B.SSOHttpRedirectBinding
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_SAML_XpressDocsServiceProviders B ON B.IdWebsite = 526
	LEFT JOIN Configuration_SAML_XpressDocsServiceProviders C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_UnsubscribedEmails
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_UnsubscribedEmails (
		IdWebsite
		,Email
		,DateCreated
		,IdAgent
		)
	SELECT A.IdWebsite
		,B.Email
		,B.DateCreated
		,B.IdAgent
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_UnsubscribedEmails B ON B.IdWebsite = 526
	LEFT JOIN Configuration_UnsubscribedEmails C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Website_ContactTypes
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_Website_ContactTypes (
		IdWebsite
		,IdContactType
		,[Name]
		,[Enabled]
		)
	SELECT A.IdWebsite
		,B.IdContactType
		,B.[Name]
		,B.[Enabled]
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_Website_ContactTypes B ON B.IdWebsite = 526
	LEFT JOIN Configuration_Website_ContactTypes C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Website_Domains
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_Website_Domains (
		IdWebsite
		,WebsiteUrl
		)
	SELECT A.IdWebsite
		,B.WebsiteUrl
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_Website_Domains B ON B.IdWebsite = 526
	LEFT JOIN Configuration_Website_Domains C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO



IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_WebsiteLeadTypes
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_WebsiteLeadTypes (
		IdWebsite
		,IdLeadType
		,[Name]
		,[Key]
		,[Enabled]
		)
	SELECT A.IdWebsite
		,B.IdLeadType
		,B.[Name]
		,B.[Key]
		,B.[Enabled]
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_WebsiteLeadTypes B ON B.IdWebsite = 526
	LEFT JOIN Configuration_WebsiteLeadTypes C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_WebsitePrimaryAccount
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_WebsitePrimaryAccount (
		IdWebsite
		,IdAccountPrimary
		)
	SELECT A.IdWebsite
		,B.IdAccountPrimary
	FROM #tmp_DERegionIdwebsite A
	INNER JOIN Configuration_WebsitePrimaryAccount B ON B.IdWebsite = 526
	LEFT JOIN Configuration_WebsitePrimaryAccount C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Website_Settings
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_Website_Settings (
		IdWebsite
		,[Name]
		,IdAccountGroup
		,IdAccount
		,Title
		,ThemeName
		,LogoUrl
		,LoginBackgroundImageUrl
		,LoginPageLayout
		,FavIconURL
		,InstagramUrl
		,FacebookUrl
		,TwitterUrl
		,LinkedInUrl
		,DefaultNotificationPreference
		,UserDefaultRole
		,PropertyWebsiteServiceURL
		,UserSignupNotification
		,PropertyWebsiteComingSoonServiceURL
		,RemovePortFolioUsers
		,ListingMarketingAutomation
		)
	SELECT A.IdWebsite
		,B.[Name]
		,B.IdAccountGroup
		,B.IdAccount
		,B.Title
		,B.ThemeName
		,B.LogoUrl
		,B.LoginBackgroundImageUrl
		,B.LoginPageLayout
		,B.FavIconURL
		,B.InstagramUrl
		,B.FacebookUrl
		,B.TwitterUrl
		,B.LinkedInUrl
		,B.DefaultNotificationPreference
		,B.UserDefaultRole
		,B.PropertyWebsiteServiceURL
		,B.UserSignupNotification
		,B.PropertyWebsiteComingSoonServiceURL
		,B.RemovePortFolioUsers
		,B.ListingMarketingAutomation
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_Website_Settings B ON B.IdWebsite = 170
	LEFT JOIN Configuration_Website_Settings C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_AgentData
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_AgentData (
		IdWebsite
		,AgentPhotoTable
		,AgentUrlTable
		,AgentUrlAppendValue
		)
	SELECT A.IdWebsite
		,B.AgentPhotoTable
		,B.AgentUrlTable
		,B.AgentUrlAppendValue
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_AgentData B ON B.IdWebsite = 170
	LEFT JOIN Configuration_AgentData C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_AmazonS3
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_AmazonS3 (
		IdWebsite
		,[Configuration]
		)
	SELECT A.IdWebsite
		,B.[Configuration]
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_AmazonS3 B ON B.IdWebsite = 170
	LEFT JOIN Configuration_AmazonS3 C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_AQApprovers
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_AQApprovers (
		IdWebsite
		,IdAppUser
		,IdDocumentType
		)
	SELECT A.IdWebsite
		,B.IdAppUser
		,B.IdDocumentType
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_AQApprovers B ON B.IdWebsite = 170
	LEFT JOIN Configuration_AQApprovers C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ContactSecondaryOwners
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_ContactSecondaryOwners (
		IdWebsite
		,AssignmentType
		,IdRole
		)
	SELECT A.IdWebsite
		,B.AssignmentType
		,B.IdRole
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_ContactSecondaryOwners B ON B.IdWebsite = 170
	LEFT JOIN Configuration_ContactSecondaryOwners C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ContactStatus
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_ContactStatus (
		IdWebsite
		,IdContactStatus
		,[Name]
		,[Description]
		,IsCommon
		,[Key]
		)
	SELECT A.IdWebsite
		,B.IdContactStatus
		,B.[Name]
		,B.[Description]
		,B.IsCommon
		,B.[Key]
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_ContactStatus B ON B.IdWebsite = 170
	LEFT JOIN Configuration_ContactStatus C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_DealStatuses
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_DealStatuses (
		IdWebsite
		,IdDealStatus
		,[Name]
		,[Description]
		)
	SELECT A.IdWebsite
		,B.IdDealStatus
		,B.[Name]
		,B.[Description]
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_DealStatuses B ON B.IdWebsite = 170
	LEFT JOIN Configuration_DealStatuses C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_DealTypes
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_DealTypes (
		IdWebsite
		,IdDealType
		,[Name]
		,[Description]
		)
	SELECT A.IdWebsite
		,B.IdDealType
		,B.[Name]
		,B.[Description]
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_DealTypes B ON B.IdWebsite = 170
	LEFT JOIN Configuration_DealTypes C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_DealTypesStatuses
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_DealTypesStatuses (
		IdWebsite
		,IdDealType
		,IdDealStatus
		)
	SELECT A.IdWebsite
		,B.IdDealType
		,B.IdDealStatus
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_DealTypesStatuses B ON B.IdWebsite = 170
	LEFT JOIN Configuration_DealTypesStatuses C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_DocuSign
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_DocuSign (
		IdWebsite
		,LoginUrl
		)
	SELECT A.IdWebsite
		,B.LoginUrl
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_DocuSign B ON B.IdWebsite = 170
	LEFT JOIN Configuration_DocuSign C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_EmailTemplates
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_EmailTemplates (
		IdWebsite
		,IdEmailTemplateType
		,ShowDefaultTemplates
		,ShowDefaultTemplatesForAgents
		)
	SELECT A.IdWebsite
		,B.IdEmailTemplateType
		,B.ShowDefaultTemplates
		,B.ShowDefaultTemplatesForAgents
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_EmailTemplates B ON B.IdWebsite = 170
	LEFT JOIN Configuration_EmailTemplates C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Files
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_Files (
		IdWebsite
		,IdFileType
		,ShareAdminFiles
		,ShareAdminTemplateStudioFiles
		,ShareAdminChartFiles
		,ShareAgentHeadShots
		,ShareCompanyTagFiles
		)
	SELECT A.IdWebsite
		,B.IdFileType
		,B.ShareAdminFiles
		,B.ShareAdminTemplateStudioFiles
		,B.ShareAdminChartFiles
		,B.ShareAgentHeadShots
		,B.ShareCompanyTagFiles
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_Files B ON B.IdWebsite = 170
	LEFT JOIN Configuration_Files C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_FollowUpLead
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_FollowUpLead (
		IdWebsite
		,Rules
		,DailyRunTime
		,WeeklyRunTime
		,MonthlyRunTime
		,[Configuration]
		)
	SELECT A.IdWebsite
		,B.Rules
		,B.DailyRunTime
		,B.WeeklyRunTime
		,B.MonthlyRunTime
		,B.[Configuration]
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_FollowUpLead B ON B.IdWebsite = 170
	LEFT JOIN Configuration_FollowUpLead C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_LeadActivity
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_LeadActivity (
		IdWebsite
		,Activitytype
		,[Description]
		,AllowLogActivity
		,Idcategory
		,IsleadActivitytype
		,IsCustomerActivitytype
		,SortOrder
		)
	SELECT A.IdWebsite
		,B.Activitytype
		,B.[Description]
		,B.AllowLogActivity
		,B.Idcategory
		,B.IsleadActivitytype
		,B.IsCustomerActivitytype
		,B.SortOrder
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_LeadActivity B ON B.IdWebsite = 170
	LEFT JOIN Configuration_LeadActivity C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ListingDocumentCreationApprovalStatus
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_ListingDocumentCreationApprovalStatus (
		IdWebsite
		,IdApprovalStatus
		)
	SELECT A.IdWebsite
		,B.IdApprovalStatus
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_ListingDocumentCreationApprovalStatus B ON B.IdWebsite = 170
	LEFT JOIN Configuration_ListingDocumentCreationApprovalStatus C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_PrintProviders_XpressDocsPrintProviders
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_PrintProviders_XpressDocsPrintProviders (
		IdWebsite
		,PrintApiEndpointUri
		)
	SELECT A.IdWebsite
		,B.PrintApiEndpointUri
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_PrintProviders_XpressDocsPrintProviders B ON B.IdWebsite = 170
	LEFT JOIN Configuration_PrintProviders_XpressDocsPrintProviders C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_PropertyWebsites_Themes
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_PropertyWebsites_Themes (
		IdWebsite
		,IdPropertyWebsiteTheme
		,ThemeName
		)
	SELECT A.IdWebsite
		,B.IdPropertyWebsiteTheme
		,B.ThemeName
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_PropertyWebsites_Themes B ON B.IdWebsite = 170
	LEFT JOIN Configuration_PropertyWebsites_Themes C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_QuickSearch
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_QuickSearch (
		IdWebsite
		,[Json]
		)
	SELECT A.IdWebsite
		,B.[Json]
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_QuickSearch B ON B.IdWebsite = 170
	LEFT JOIN Configuration_QuickSearch C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_SAML_IdentityProviders
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_SAML_IdentityProviders (
		IdWebsite
		,IssuerId
		,ServiceProviderEntityId
		,[Certificate]
		,NameIdFormat
		,SSOHttpRedirectBinding
		,AllowUnsignedSamlResponse
		)
	SELECT A.IdWebsite
		,B.IssuerId
		,B.ServiceProviderEntityId
		,B.[Certificate]
		,B.NameIdFormat
		,B.SSOHttpRedirectBinding
		,B.AllowUnsignedSamlResponse
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_SAML_IdentityProviders B ON B.IdWebsite = 170
	LEFT JOIN Configuration_SAML_IdentityProviders C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_SAML_XpressDocsServiceProviders
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_SAML_XpressDocsServiceProviders (
		IdWebsite
		,IssuerId
		,CompanyId
		,SSOHttpRedirectBinding
		)
	SELECT A.IdWebsite
		,B.IssuerId
		,B.CompanyId
		,B.SSOHttpRedirectBinding
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_SAML_XpressDocsServiceProviders B ON B.IdWebsite = 170
	LEFT JOIN Configuration_SAML_XpressDocsServiceProviders C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_UnsubscribedEmails
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_UnsubscribedEmails (
		IdWebsite
		,Email
		,DateCreated
		,IdAgent
		)
	SELECT A.IdWebsite
		,B.Email
		,B.DateCreated
		,B.IdAgent
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_UnsubscribedEmails B ON B.IdWebsite = 170
	LEFT JOIN Configuration_UnsubscribedEmails C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Website_ContactTypes
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_Website_ContactTypes (
		IdWebsite
		,IdContactType
		,[Name]
		,[Enabled]
		)
	SELECT A.IdWebsite
		,B.IdContactType
		,B.[Name]
		,B.[Enabled]
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_Website_ContactTypes B ON B.IdWebsite = 170
	LEFT JOIN Configuration_Website_ContactTypes C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Website_Domains
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_Website_Domains (
		IdWebsite
		,WebsiteUrl
		)
	SELECT A.IdWebsite
		,B.WebsiteUrl
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_Website_Domains B ON B.IdWebsite = 170
	LEFT JOIN Configuration_Website_Domains C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_WebsiteLeadTypes
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_WebsiteLeadTypes (
		IdWebsite
		,IdLeadType
		,[Name]
		,[Key]
		,[Enabled]
		)
	SELECT A.IdWebsite
		,B.IdLeadType
		,B.[Name]
		,B.[Key]
		,B.[Enabled]
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_WebsiteLeadTypes B ON B.IdWebsite = 170
	LEFT JOIN Configuration_WebsiteLeadTypes C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_WebsitePrimaryAccount
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_WebsitePrimaryAccount (
		IdWebsite
		,IdAccountPrimary
		)
	SELECT A.IdWebsite
		,B.IdAccountPrimary
	FROM #tmp_CIRERegionIdwebsite A
	INNER JOIN Configuration_WebsitePrimaryAccount B ON B.IdWebsite = 170
	LEFT JOIN Configuration_WebsitePrimaryAccount C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

