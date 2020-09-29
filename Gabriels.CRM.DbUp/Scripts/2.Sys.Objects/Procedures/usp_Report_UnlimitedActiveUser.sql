SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_UnlimitedActiveUser') IS NOT NULL
	DROP PROCEDURE usp_Report_UnlimitedActiveUser
GO

CREATE PROCEDURE [dbo].[usp_Report_UnlimitedActiveUser]
AS
BEGIN
	DECLARE @ActiveUser TABLE (
		Email [VARCHAR](300)
		,UserName [VARCHAR](300)
		,UserRole VARCHAR(100)
		)
	DECLARE @FromAddress VARCHAR(4000) = 'gts.xcelerate@gmail.com'
		,@ToAddress VARCHAR(4000) = 'amelia.egan@unlimitedsir.com,chelsea.hewitt@unlimitedsir.com'
		,@Subject VARCHAR(200) = 'Active User Report'
		,@Body VARCHAR(MAX) = ''
		,@StartDate DATETIME
		,@EndDate DATETIME

	SET @StartDate = CONVERT(VARCHAR(10), DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()) - 1, 0), 121)
	SET @EndDate = CONVERT(VARCHAR(10), DATEADD(MONTH, DATEDIFF(MONTH, - 1, GETDATE()) - 1, - 1), 121)

	--------------------------------------------------------
	-- Get Active User List
	--------------------------------------------------------
	INSERT INTO @ActiveUser
	SELECT Email
		,Firstname + ' ' + Lastname
		,CASE 
			WHEN (RecordType = 3)
				THEN 'Admin'
			WHEN (RecordType = 2)
				THEN 'Agent'
			ELSE 'Master Admin'
			END
	FROM vw_AppUser_AppUserContexts A
	WHERE IdAccountGroup = 10
		AND IdAccount IN (
			SELECT IdAccount
			FROM Cache_ParentAccounts
			WHERE IdWebsite = 449
			)
		AND (
			A.Active = 'Y'
			OR (
				A.Active = 'N'
				AND Datepart(mm, dateadd(mm, 0, dateadd(dd, - DAY(@StartDate) + 1, @StartDate))) = Datepart(mm, dateadd(mm, 0, dateadd(dd, - DAY(DeactivatedDate) + 1, DeactivatedDate)))
				AND Datepart(YY, dateadd(mm, 0, dateadd(dd, - DAY(@StartDate) + 1, @StartDate))) = Datepart(YY, dateadd(mm, 0, dateadd(dd, - DAY(DeactivatedDate) + 1, DeactivatedDate)))
				)
			--OR DATEADD(s,-1,DATEADD(mm, DATEDIFF(m,0,@StartDate)+1,0))<a.DeactivatedDate 
			)
		AND a.DateCreated < convert(DATE, dateadd(mm, 1, dateadd(dd, - DAY(@StartDate) + 1, @StartDate)))

	--------------------------------------------------------------
	--- HTML Coding for Table Border
	--------------------------------------------------------------
	SET @BODY = '<html><head></head><style type="text/css">.thborder { background:#C0C0C0; font:bold 12px Arial; color:black; padding:0px 5px;
 	height:22px; text-align:center; border-bottom: 1px solid #000; border-left
 	: 1px solid #000;}.border{ border-top: 1px solid #000; border-right: 1px solid #000;}.borderleft{ border-bottom: 1px solid #000;
 	border-left: 1px solid #000;font:12px Arial; height:23px; padding:0px 5px}</style><body>Hi ' + 'UnlimitedSIR' + ',<br /><br />
 	Please find the Active User Report.'
	SET @BODY = @BODY + '<table border="0" cellspacing="0" cellpadding="0" style="font-size:14pt"><tr><td></td></tr></table>
 	<br>' + '<table border="0" cellspacing="0" cellpadding="0" class="border">' + '<tr><th class="thborder">Email</th><th class="thborder">UserName</th><th class="thborder">UserRole</th>'

	-----------------------------------------------------------------------------
	--- Get the Results
	------------------------------------------------------------------------------
	SELECT @Body = @Body + '<tr ' + 'bgcolor=white' + '><td class="borderleft">' + Email + '</td><td class="borderleft">' + UserName + '</td><td class="borderleft">' + UserRole + '</td></tr>'
	FROM @ActiveUser

	SET @BODY = @Body + '</table><br />Thanks,<br />Xcelerate CRM</body></html>'

	-----------------------------------------------------------
	---- Sending Mail
	-----------------------------------------------------------
	----set @ToAddress='praveen@gabriels.net'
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
		,'sureshk@GABRIELS.NET,praveen@gabriels.net,ragul@gabriels.net,saranraj@gabriels.net,vinoth@gabriels.net,praveennrjobs@gmail.com'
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
	ON [dbo].[usp_Report_UnlimitedActiveUser]
	TO [crm]