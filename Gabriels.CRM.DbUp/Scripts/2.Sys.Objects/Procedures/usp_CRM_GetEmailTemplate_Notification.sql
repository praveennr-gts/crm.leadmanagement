SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetEmailTemplate_Notification] @IdNotificationType INT = NULL
AS
BEGIN
	DECLARE @DefaultBCC VARCHAR(500)

	SELECT @DefaultBCC = BCCAddress
	FROM Configuration_NotificationEmail_CarbonCopy_Recipients
	WHERE IdWebsite = 0
		AND IdNotificationType = 0

	SELECT IdNotificationType = b.IdNotificationType
		,IdEmailTemplate = b.IdEmailTemplate
		,IdAccount = b.IdAccount
		,IdAccountGroup = b.IdAccountGroup
		,Name = a.Name
		,DefaultFrom = a.DefaultFrom
		,DefaultCC = ISNULL(cncr.CCAddress, '')
		,DefaultBCC = ISNULL(cncr.BCCAddress, @DefaultBCC)
		,[Subject] = a.[Subject]
		,Body = a.Body
		,DateModified = a.DateModified
		,IdEmailTemplateType = a.IdEmailTemplateType
		,Active = a.Active
		,IdSmtpConfig = ISNULL(c.IdSMTPConfig, 3)
		,NotificationEmailButtons = cnt.ButtonNames
	FROM EmailTemplate a WITH (NOLOCK)
	INNER JOIN dbo.EventTemplateAssociation b WITH (NOLOCK) ON a.IdEmailTemplate = b.IdEmailTemplate
	LEFT JOIN dbo.Cache_ParentAccounts cp WITH (NOLOCK) ON cp.IdAccountGroup = b.IdAccountGroup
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
	LEFT JOIN dbo.Configuration_NotificationEmail_CarbonCopy_Recipients cncr WITH (NOLOCK) ON cp.IdWebsite = cncr.IdWebsite
		AND b.IdNotificationType = cncr.IdNotificationType
	WHERE b.IdNotificationType = ISNULL(@IdNotificationType, b.IdNotificationType)
	ORDER BY b.IdAccount DESC
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetEmailTemplate_Notification
	TO [crm]