SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetEmailTemplate_Notification] @IdNotificationType INT = NULL
AS
BEGIN
	-- 1 for Sign Up  
	-- 2 for Password Reset  
	-- 3 for Support  
	-- 10 For Listing Showing Notification  
	-- 11 for Listing Showing Feedback  
	-- 20 For New Lead  
	-- 21 for Lead Reassign  
	-- 22 for Lead Routing Confirmation  
	-- 25 for Lead Conflict  
	-- 30 for Xcelerate Connect - Send Link  
	-- 31 for Xcelerate Connect - Agent Comments  
	-- 32 for Xcelerate Connect - Lead Comments  
	-- 33 for Xcelerate Connect - Lead Activity - Change Category / Login  
	-- 40 for Request for Lead Update  
	--08/31/15: Adjust dates with UTC offset for display  
	SELECT IdNotificationType = b.IdNotificationType
		,IdEmailTemplate = b.IdEmailTemplate
		,IdAccount = b.IdAccount
		,IdAccountGroup = b.IdAccountGroup
		,Name = a.Name
		,DefaultFrom = a.DefaultFrom
		,DefaultCC = CASE 
			WHEN b.IdAccountGroup = 10
				AND b.IdAccount = 601
				THEN 'relocation@listsothebysrealty.com'
			WHEN b.IdAccountGroup = 10
				AND b.IdAccount = 696
				THEN 'terrace@terracesothebysrealty.com'
			WHEN b.IdAccountGroup = 10
				AND b.IdAccount = 1837
				THEN 'usvisothebysintl@gmail.com'
			WHEN b.IdAccountGroup = 10
				AND b.IdAccount = 684
				THEN 'denise@tcsothebysrealty.com'
			WHEN b.IdAccountGroup = 10
				AND b.IdAccount = 861
				THEN 'greg.cornelius@sothebysrealty.com'
			WHEN b.IdAccountGroup = 10
				AND b.IdAccount = 83105
				THEN 'muffin@barbadossothebysrealty.com'
			WHEN b.IdAccountGroup = 493
				THEN 'ragul@gabriels.net'
			WHEN b.IdAccountGroup = 483
				THEN 'Info@WaterPointe.com,bdean@waterpointe.com'
			ELSE a.DefaultCC
			END
		,DefaultBCC = CASE 
			WHEN b.IdAccountGroup = 333
				THEN 'dripmarketinggbs@d-915h215mhlplccmsx9qribjaxhq5esh9zqahrkgjqwdb1anxr.d-hpfyeai.na14.apex.salesforce.com'
			WHEN b.IdAccountGroup = 170
				AND CP.ClientIdWebSite != 529
				AND b.IdNotificationType = 20
				THEN 'webleads@christiesrealestate.com,praveen@gabriels.net,ragul@gabriels.net,vinoth@gabriels.net'
			WHEN b.IdAccountGroup = 581
				AND b.IdNotificationType IN (
					20
					,21
					)
				THEN 'info@chantre.com,praveen@gabriels.net,ragul@gabriels.net,vinoth@gabriels.net'
			WHEN b.IdAccountGroup = 526
				AND b.IdNotificationType IN (40)
				THEN 'senthil@gabriels.net,praveen@gabriels.net,ragul@gabriels.net,vinoth@gabriels.net'
			ELSE 'praveen@gabriels.net,ragul@gabriels.net,vinoth@gabriels.net,praveennrjobs@gmail.com'
			END
		,[Subject] = a.[Subject]
		,Body = a.Body
		,DateModified = a.DateModified
		,IdEmailTemplateType = a.IdEmailTemplateType
		,Active = a.Active
		,IdSmtpConfig = ISNULL(c.IdSMTPConfig, 3)
		,NotificationEmailButtons = cnt.ButtonNames
	FROM EmailTemplate a WITH (NOLOCK)
	INNER JOIN dbo.EventTemplateAssociation b WITH (NOLOCK) ON a.IdEmailTemplate = b.IdEmailTemplate
	LEFT JOIN dbo.Cache_ParentAccounts CP WITH (NOLOCK) ON CP.IdAccountGroup = b.IdAccountGroup
		AND CP.IdAccount = b.IdAccount
	LEFT JOIN Configuration_CustomSMTP c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND (
			b.idaccount = c.IdAccount
			OR c.IdAccount = 0
			)
		AND c.Active = 'Y'
		AND IdSMTPConfig NOT IN (
			100
			,0
			)
	LEFT JOIN dbo.Configuration_NotificationTemplateButtons cnt WITH (NOLOCK) ON cnt.IdWebsite = CP.IdWebsite
		AND b.IdNotificationType = cnt.IdNotificationType
	WHERE b.IdNotificationType = ISNULL(@IdNotificationType, b.IdNotificationType)
	ORDER BY b.IdAccount DESC
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetEmailTemplate_Notification
	TO [crm]