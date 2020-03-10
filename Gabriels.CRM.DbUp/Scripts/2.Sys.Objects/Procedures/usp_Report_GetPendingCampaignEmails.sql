SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetPendingCampaignEmails') IS NOT NULL
	DROP PROCEDURE usp_Report_GetPendingCampaignEmails
GO

CREATE PROCEDURE [dbo].[usp_Report_GetPendingCampaignEmails]
AS
BEGIN
	--SET NOCOUNT ON
	SET ANSI_WARNINGS OFF

	DECLARE @FromAddress VARCHAR(4000) = 'Xcelerate CRM <gts.xcelerate@gmail.com>'
		,@ToAddress VARCHAR(4000) = 'praveen@gabriels.net,ragul@gabriels.net,saranraj@gabriels.net,vinoth@gabriels.net'
		,@CCAddress VARCHAR(4000) = ''
		,@Subject VARCHAR(200) = 'Pending Campaing Emails'
		,@Body NVARCHAR(MAX) = ''

	CREATE TABLE #TEMP (
		Id INT Identity
		,IdCampaign INT
		,CampaignName VARCHAR(500)
		,CreatedBy VARCHAR(50)
		,DateCreated DATETIME
		,ProcessStatus INT
		,ScheduledDateTime DATETIME
		,Subject VARCHAR(MAX)
		,IdEmailTemplate INT
		,SentCountOfIdcontact INT
		)

	INSERT INTO #TEMP (
		IdCampaign
		,CampaignName
		,CreatedBy
		,DateCreated
		,ProcessStatus
		,ScheduledDateTime
		,Subject
		,IdEmailTemplate
		,SentCountOfIdcontact
		)
	SELECT A.IdCampaign
		,A.Name
		,A.CreatedBy
		,A.datecreated
		,B.ProcessStatus
		,B.ScheduledDateTime
		,B.[Subject]
		,B.IdEmailTemplate
		,COUNT(C.IdContact)
	FROM Campaign A WITH (NOLOCK)
	INNER JOIN Queue_DripEmail B WITH (NOLOCK) ON A.IdCampaign = B.IdCampaign
	LEFT JOIN CampaignEmail C WITH (NOLOCK) ON B.IdDripEmail = C.IdDripEmail
	WHERE A.IdCampaignType = 1000
		AND B.ProcessStatus <> (
			SELECT IdEmailProcessStatus
			FROM Configuration_EmailProcessStatus
			WHERE [NAME] = 'Sent'
			)
		--AND ISNULL(B.ScheduledDateTime,'') = ''
		AND CONVERT(VARCHAR, A.DateCreated, 126) > CONVERT(VARCHAR, GETDATE() - 4, 126)
	GROUP BY A.IdCampaign
		,A.Name
		,A.CreatedBy
		,B.ProcessStatus
		,B.ScheduledDateTime
		,A.DateCreated
		,B.[Subject]
		,B.IdEmailTemplate
	ORDER BY A.DateCreated DESC

	SET @BODY = '<html><head></head><style  type="text/css">.thborder {      background:#C0C0C0;     font:bold 12px Arial;   color:black;      padding:0px 5px;      
		height:22px;      text-align:center;      border-bottom: 1px solid #000;      border-left
		: 1px solid #000;}.border{      border-top: 1px solid #000; border-right: 1px solid #000;}.borderleft{      border-bottom: 1px solid #000;      
		border-left: 1px solid #000;font:12px Arial; height:23px; padding:0px 5px}</style><body>Hi ' + 'Team' + ',<br /><br />
		Please find the "Pending Campaign Emails" '
	SET @BODY = @BODY + '<table border="0" cellspacing="0" cellpadding="0"  style="font-size:14pt"><tr><td></td></tr></table>
		<br>' + '<table border="0"   cellspacing="0" cellpadding="0" class="border">' + '<tr><th class="thborder">IdCampaign</th><th class="thborder">CampaignName</th><th class="thborder">CreatedBy</th><th class="thborder">DateCreated</th>
		<th class="thborder">ProcessStatus</th><th class="thborder">ScheduledDateTime</th><th class="thborder">Subject</th><th class="thborder">IdEmailTemplate</th><th class="thborder">SentCountOfIdcontact</th>'

	SELECT @Body = @Body + '<tr ' + 'bgcolor=white' + '><td class="borderleft">' + CAST(IdCampaign AS VARCHAR) + '</td><td class="borderleft">' + CampaignName + '</td><td class="borderleft">' + CreatedBy + '</td><td class="borderleft">' + CAST(DateCreated AS VARCHAR) + '</td><td class="borderleft">' + CAST(ProcessStatus AS VARCHAR) + '</td>
		<td class="borderleft">' + ISNULL(CAST(ScheduledDateTime AS VARCHAR), '') + '</td><td class="borderleft">' + [Subject] + '</td><td class="borderleft">' + CAST(IdEmailTemplate AS VARCHAR) + '</td><td class="borderleft">' + CAST(SentCountOfIdcontact AS VARCHAR) + '</td></tr>'
	FROM #TEMP

	SET @BODY = @Body + '</table><br />Thanks,<br />Xcelerate CRM</body></html>'

	-----------------------------------------------------------
	---- Sending Mail
	-----------------------------------------------------------
	--IF EXISTS(SELECT 1 FROM #TEMP)
	--BEGIN
	INSERT INTO dbo.Queue_Email (
		FromAddress
		,ReplyToAddress
		,ToAddress
		,CCAddress
		,BCCAddress
		,[Subject]
		,Body
		,Headers
		,Attachments
		,DateCreated
		,IdSMTPConfig
		)
	VALUES (
		@FromAddress
		,''
		,@ToAddress
		,@CCAddress
		,''
		,@Subject
		,@Body
		,''
		,''
		,GETDATE()
		,100
		)
		--END
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetPendingCampaignEmails
	TO [crm]