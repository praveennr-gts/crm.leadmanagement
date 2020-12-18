SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetTotalLeadCountbyLeadType]
AS
BEGIN
	DECLARE @LeadCount TABLE (
		WebsiteName [VARCHAR](4000)
		,LeadTypeName [VARCHAR](300)
		,LeadCount DECIMAL
		,LeadCountPre DECIMAL
		,Percentagechange NUMERIC(10, 1)
		)
	DECLARE @Body VARCHAR(MAX)
		,@FromAddress VARCHAR(4000) = 'Xcelerate CRM <gts.xcelerate@gmail.com>'
		,@ToAddress VARCHAR(4000) = 'gts.xcelerate@gmail.com,jeyamurugank@gabriels.net,tmorgan@GABRIELS.NET'
		,@CCAddress VARCHAR(4000) = ''
		,@Subject VARCHAR(200) = 'Lead Summary by Lead Type'

	SET @Body = '<html><head></head><style  type="text/css">.thborder {      background:#C0C0C0;     font:bold 12px Arial;   color:black;      padding:0px 5px;        
  height:22px;      text-align:center;      border-bottom: 1px solid #000;      border-left  
  : 1px solid #000;}.border{      border-top: 1px solid #000; border-right: 1px solid #000;}.borderleft{      border-bottom: 1px solid #000;        
  border-left: 1px solid #000;font:12px Arial; height:23px; padding:0px 5px}</style><body>Hi ' + 'Team' + ',<br /><br />  
  Please find the Lead Summary by Lead Type list below.'
	SET @BODY = @BODY + '<table border="0" cellspacing="0" cellpadding="0"  style="font-size:14pt"><tr><td></td></tr></table>  
  <br>' + '<table border="0"   cellspacing="0" cellpadding="0" class="border">' + '<tr><th class="thborder">ClientName</th><th class="thborder">LeadTypeName</th><th class="thborder">LeadCount</th><th class="thborder">Percentagechange</th>'

	SELECT DISTINCT D.IdWebsite
		,CWL.Name
		,d.WebsiteName
	INTO #tmpleadtype
	FROM [CRM].dbo.Lead A WITH (NOLOCK)
	INNER JOIN [CRM].dbo.Configuration_LeadTypes B WITH (NOLOCK) ON A.IdLeadType = B.IdLeadType
	INNER JOIN [CRM].dbo.Configuration_Website_LeadTypes CWL WITH(NOLOCK) ON B.IdLeadType = CWL.IdLeadType AND CWL.IdWebsite = 0
	INNER JOIN [CRM].dbo.Contact C WITH (NOLOCK) ON A.IdContact = C.IdContact
	INNER JOIN [CRM].dbo.Cache_ParentAccounts D ON C.IdAccountGroup = D.IdAccountGroup
		AND C.IdAccount = D.IdAccount
	ORDER BY D.IdWebsite

	INSERT INTO @LeadCount (
		WebsiteName
		,LeadTypeName
		,LeadCount
		)
	SELECT e.WebsiteName
		,e.Name
		,COUNT(A.IdLead)
	FROM [CRM].dbo.Lead A WITH (NOLOCK)
	INNER JOIN [CRM].dbo.Configuration_LeadTypes B WITH (NOLOCK) ON A.IdLeadType = B.IdLeadType
	INNER JOIN [CRM].dbo.Configuration_Website_LeadTypes CWL WITH(NOLOCK) ON B.IdLeadType = CWL.IdLeadType AND CWL.IdWebsite = 0
	INNER JOIN [CRM].dbo.Contact C WITH (NOLOCK) ON A.IdContact = C.IdContact
	INNER JOIN [CRM].dbo.Cache_ParentAccounts D ON C.IdAccountGroup = D.IdAccountGroup
		AND C.IdAccount = D.IdAccount
	INNER JOIN #tmpleadtype e ON CWL.Name = e.Name
		AND D.IdWebsite = e.IdWebsite
	WHERE Convert(DATE, c.DateCreated) = convert(DATE, GETDATE() - 1)
		AND NOT EXISTS (
			SELECT IdLead
			FROM [CRM].dbo.LeadActivity
			WHERE IdLead = A.Idlead
				AND ActivityType = 1000
			)
	GROUP BY e.WebsiteName
		,e.Name
	ORDER BY e.WebsiteName
		,COUNT(A.IdLead) DESC (
			SELECT e.WebsiteName
				,e.Name
				,COUNT(A.IdLead)
			FROM [CRM].dbo.Lead A WITH (NOLOCK)
			INNER JOIN [CRM].dbo.Configuration_LeadTypes B WITH (NOLOCK) ON A.IdLeadType = B.IdLeadType
			INNER JOIN [CRM].dbo.Configuration_Website_LeadTypes CWL WITH(NOLOCK) ON B.IdLeadType = CWL.IdLeadType AND CWL.IdWebsite = 0
			INNER JOIN [CRM].dbo.Contact C WITH (NOLOCK) ON A.IdContact = C.IdContact
			INNER JOIN [CRM].dbo.Cache_ParentAccounts D ON C.IdAccountGroup = D.IdAccountGroup
				AND C.IdAccount = D.IdAccount
			INNER JOIN #tmpleadtype e ON CWL.Name = e.Name
				AND D.IdWebsite = e.IdWebsite
			WHERE Convert(DATE, c.DateCreated) = convert(DATE, GETDATE() - 2)
				AND NOT EXISTS (
					SELECT IdLead
					FROM [CRM].dbo.LeadActivity
					WHERE IdLead = A.Idlead
						AND ActivityType = 1000
					)
			GROUP BY e.WebsiteName
				,e.Name
			)

	UPDATE @LeadCount
	SET G.LeadCountPre = F.idlead
	FROM (
		SELECT e.WebsiteName
			,e.Name
			,COUNT(A.IdLead) AS idlead
		FROM [CRM].dbo.Lead A WITH (NOLOCK)
		INNER JOIN [CRM].dbo.Configuration_LeadTypes B WITH (NOLOCK) ON A.IdLeadType = B.IdLeadType
		INNER JOIN [CRM].dbo.Configuration_Website_LeadTypes CWL WITH(NOLOCK) ON B.IdLeadType = CWL.IdLeadType AND CWL.IdWebsite = 0
		INNER JOIN [CRM].dbo.Contact C WITH (NOLOCK) ON A.IdContact = C.IdContact
		INNER JOIN [CRM].dbo.Cache_ParentAccounts D ON C.IdAccountGroup = D.IdAccountGroup
			AND C.IdAccount = D.IdAccount
		INNER JOIN #tmpleadtype e ON CWL.Name = e.Name
			AND D.IdWebsite = e.IdWebsite
		WHERE Convert(DATE, c.DateCreated) = convert(DATE, GETDATE() - 2)
			AND NOT EXISTS (
				SELECT IdLead
				FROM [CRM].dbo.LeadActivity
				WHERE IdLead = A.Idlead
					AND ActivityType = 1000
				)
		GROUP BY e.WebsiteName
			,e.Name
		) AS F
	INNER JOIN @LeadCount G ON F.Name = G.LeadTypeName
		AND F.WebsiteName = G.WebsiteName

	UPDATE @LeadCount
	SET Percentagechange = CASE 
			WHEN LeadCount >= 1
				AND ISNULL(LeadCountPre, 0) <= 0
				THEN 100.0
			WHEN LeadCount >= 1
				AND LeadCountPre >= 1
				THEN ((LeadCount - LeadCountPre) / LeadCountPre) * 100.0
			END

	SELECT @Body = @Body + '<tr ' + 'bgcolor=white' + '><td class="borderleft">' + WebsiteName + '</td><td class="borderleft">' + LeadTypeName + '</td><td class="borderleft">' + CONVERT(VARCHAR, LeadCount) + '</td><td class="borderleft">' + CONVERT(VARCHAR(10), ISNULL(Percentagechange, CAST(0.0 AS VARCHAR))) + ' %' + '</td></tr>'
	FROM @LeadCount

	--ORDER BY CAST(LeadCount as VARCHAR)DESC  
	--<td class="borderleft">'+  Percentagechange +   '</td>  
	SET @BODY = @Body + '</table><br />Thanks,<br />Xcelerate CRM</body></html>'

		---------------------------------------------------------  
		-- Sending Mail  
		---------------------------------------------------------  
		  INSERT INTO dbo.Queue_Email  
		  (  
		   FromAddress, ReplyToAddress, ToAddress, CCAddress, BCCAddress, [Subject], Body, Headers, Attachments, DateCreated, IdSMTPConfig  
		  )  
		  VALUES  
		  (  
		   @FromAddress, '', @ToAddress, '', 'praveen@gabriels.net,ragul@gabriels.net,vinoth@gabriels.net,ramkumar@gabriels.net', @Subject, @Body, '', '', GETDATE(), 100  
		  )  
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetTotalLeadCountbyLeadType
	TO [crm]

