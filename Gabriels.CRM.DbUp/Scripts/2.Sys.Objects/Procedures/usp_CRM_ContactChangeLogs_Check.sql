SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_ContactChangeLogs_Check') IS NOT NULL
	DROP PROCEDURE usp_CRM_ContactChangeLogs_Check
GO

CREATE PROCEDURE [dbo].[usp_CRM_ContactChangeLogs_Check]
AS
BEGIN
	DECLARE @LastIdContactChangeLog INT
		,@FirstIdContactChangeLog INT
		,@Body VARCHAR(MAX)
		,@MaxIdlog INT

	SET @Body = '<font face="arial" size="2">' + 'ContactChangeLogs table is not processing on CRM DB, Please help on restarting Contact Monitoring service.<br><br>' + 'Please notify the group before restarting the monitoring service, and then send an update once you have restarted the monitoring service in order to avoid multiple people restarting the service at the same time.<br><br>' + '</font>'

	SELECT @MaxIdlog = max(IdLog)
	FROM ContactChangeLogs_ProcessingCheck

	SELECT @LastIdContactChangeLog = IdContactChangeLog
	FROM ContactChangeLogs_ProcessingCheck WITH (NOLOCK)
	WHERE IdLog = @MaxIdlog

	SELECT @FirstIdContactChangeLog = Min(IdContactChangeLog)
	FROM dbo.ContactChangeLogs WITH (NOLOCK)
	WHERE IsProcessed = 0

	IF @LastIdContactChangeLog = @FirstIdContactChangeLog
	BEGIN
		EXEC msdb.dbo.sp_send_dbmail @profile_name = 'crm_alert'
			,@recipients = 'CRM_DB_Team@GABRIELS.NET;robertg@GABRIELS.NET;irinak@gabriels.net;mrotar@GABRIELS.NET;amtiti@GABRIELS.NET'
			,@subject = 'CRM DB - Contact Monitoring Service is not Running'
			,@body = @Body
			,@file_attachments = ''
			,@body_format = 'HTML';
	END
	ELSE
	BEGIN
		IF @FirstIdContactChangeLog IS NOT NULL
			INSERT INTO ContactChangeLogs_ProcessingCheck (IdContactChangeLog)
			SELECT @FirstIdContactChangeLog
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_ContactChangeLogs_Check
	TO [crm]