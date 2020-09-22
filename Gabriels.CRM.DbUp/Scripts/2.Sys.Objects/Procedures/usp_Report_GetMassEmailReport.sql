SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetMassEmailReport') IS NOT NULL
	DROP PROCEDURE usp_Report_GetMassEmailReport
GO

CREATE PROCEDURE [dbo].[usp_Report_GetMassEmailReport]
AS
BEGIN
	DECLARE @MassEmail TABLE (
		ClientName VARCHAR(300)
		,SentBy VARCHAR(300)
		,[Mass Email Campaign Name] VARCHAR(MAX)
		,TotalRecipients VARCHAR(100)
		,[Open] VARCHAR(100)
		,Click VARCHAR(100)
		,Bounce VARCHAR(100)
		,Unsubscribe VARCHAR(100)
		)
	DECLARE @Body VARCHAR(MAX)
		,@FromAddress VARCHAR(4000) = 'gts.xcelerate@gmail.com'
		,@ToAddress VARCHAR(4000) = 'ragul@gabriels.net'
		,@CCAddress VARCHAR(4000) = ''
		,@Subject VARCHAR(200) = 'Mass Email Report'

	SET @Body = '<html><head></head><style  type="text/css">.thborder {      background:#C0C0C0;     font:bold 12px Arial;   color:black;      padding:0px 5px;      
		height:22px;      text-align:center;      border-bottom: 1px solid #000;      border-left
		: 1px solid #000;}.border{      border-top: 1px solid #000; border-right: 1px solid #000;}.borderleft{      border-bottom: 1px solid #000;      
		border-left: 1px solid #000;font:12px Arial; height:23px; padding:0px 5px}</style><body>Hi Ragul,'
	SET @BODY = @BODY + '<table border="0" cellspacing="0" cellpadding="0"  style="font-size:14pt"><tr><td></td></tr></table>
		<br>' + '<table border="0"   cellspacing="0" cellpadding="0" class="border">' + '<tr><th class="thborder">LeadTypeName</th><th class="thborder">LeadCount</th>'

	SELECT IdCampaign = a.IdCampaign
		,ValidationStatus = a.ValidationStatus
		,Createdby = b.createdby
		,IdAppuser = ISNULL(b.IdAppuser, '')
		,Idaccountgroup = ISNULL(CONVERT(VARCHAR, b.Idaccountgroup), '')
		,CNT = COUNT(*)
	INTO #T
	FROM dbo.CampaignEmail a
	INNER JOIN dbo.Campaign b ON a.IdCampaign = b.IdCampaign
	WHERE b.idcampaigntype = 1000
		AND b.Active = 'Y'
		AND convert(DATE, a.DateCreated) = CONVERT(DATE, getdate() - 1)
	GROUP BY a.IdCampaign
		,a.ValidationStatus
		,b.createdby
		,b.Idaccountgroup
		,IdAppuser

	SELECT IdCampaign = a.IdCampaign
		,ValidationStatus = a.ValidationStatus
		,CNT = a.CNT
		,IdAccountGroup = b.IdAccountGroup
		,IdAccount = b.IdAccount
		,Sentby = (b.firstname + ' ' + b.lastname)
	INTO #U
	FROM #T a
	LEFT JOIN vw_AppUser_AppUserContexts b ON a.CreatedBy = b.IdAgent
		AND a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAppuser = b.IdAppUser
	WHERE b.IdAccountGroup IS NOT NULL

	SELECT A.IdCampaign
		,B.AccountName AS AccountName
		,b.IdAccount AS IdAccount
		,b.IdAccountGroup AS IdAccountGroup
	INTO #v
	FROM #U A
	INNER JOIN Cache_ParentAccounts b ON A.IdAccount = b.IdAccount
		AND A.IdAccountGroup = b.IdAccountGroup

	INSERT INTO @MassEmail (
		ClientName
		,SentBy
		,[Mass Email Campaign Name]
		,TotalRecipients
		,[Open]
		,Click
		,Bounce
		,Unsubscribe
		)
	SELECT a.Clientname
		,a.SentBy
		,a.CampaignName
		,a.EmailSent
		,a.EmailOpened
		,a.EmailClicked
		,a.EmailBounced
		,a.EmailUnsubscribed
	FROM (
		SELECT DISTINCT IdCampaign = a.IdCampaign
			,Clientname = h.AccountName
			,CampaignName = a.Name
			,SentBy = g.sentBy
			,EmailSent = ISNULL(c.CNT, 0) + ISNULL(d.CNT, 0) + ISNULL(e.CNT, 0) + ISNULL(f.CNT, 0)
			,EmailOpened = ISNULL(d.CNT, 0) + ISNULL(e.CNT, 0) + ISNULL(f.CNT, 0)
			,EmailClicked = ISNULL(e.CNT, 0)
			,EmailBounced = ISNULL(c.CNT, 0)
			,EmailUnsubscribed = ISNULL(f.CNT, 0)
		FROM dbo.Campaign a
		LEFT JOIN #T c ON a.IdCampaign = c.IdCampaign
			AND c.ValidationStatus = - 100
		LEFT JOIN #T d ON a.IdCampaign = d.IdCampaign
			AND d.ValidationStatus = 1
		LEFT JOIN #T e ON a.IdCampaign = e.IdCampaign
			AND e.ValidationStatus = 10
		LEFT JOIN #T f ON a.IdCampaign = f.IdCampaign
			AND f.ValidationStatus = - 1
		LEFT JOIN #U g ON a.IdCampaign = g.IdCampaign
		LEFT JOIN #v h ON a.IdCampaign = h.IdCampaign
		) a
	LEFT JOIN dbo.Campaign_MassEmail b ON a.IdCampaign = b.IdCampaign
	WHERE a.Clientname IS NOT NULL

	SELECT @Body = @Body + '<tr ' + 'bgcolor=white' + '><td class="borderleft">' + ClientName + '</td><td class="borderleft">' + SentBy + '</td><td class="borderleft">' + [Mass Email Campaign Name] + '</td><td class="borderleft">' + TotalRecipients + '</td><td class="borderleft">' + [Open] + '</td><td class="borderleft">' + Click + '</td><td class="borderleft">' + '</td><td class="borderleft">' + Bounce + '</td><td class="borderleft">' + Unsubscribe + '</td></tr>'
	FROM @MassEmail

	SET @BODY = @Body + '</table><br />Thanks,<br />Xcelerate CRM</body></html>'

	-----------------------------------------------------------
	---- Sending Mail
	-----------------------------------------------------------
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
		,''
		,''
		,@Subject
		,@Body
		,''
		,''
		,GETDATE()
		,0
		)
END
GO

GRANT EXEC
	ON [dbo].[usp_Report_GetMassEmailReport]
	TO [crm]