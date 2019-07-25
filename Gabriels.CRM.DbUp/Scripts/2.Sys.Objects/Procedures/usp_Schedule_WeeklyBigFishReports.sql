SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Schedule_WeeklyBigFishReports') IS NOT NULL
	DROP PROCEDURE usp_Schedule_WeeklyBigFishReports
GO

CREATE PROCEDURE [dbo].[usp_Schedule_WeeklyBigFishReports]
AS
BEGIN

	DECLARE @BigFish TABLE(CompanyName [VARCHAR](300),AgentCount [VARCHAR](100),LastActivity VARCHAR(MAX))
	DECLARE @FromAddress VARCHAR(4000) = 'gts.xcelerate@gmail.com',
			@ToAddress VARCHAR(4000) = 'michael@gabriels.net,tmorgan@gabriels.net',
			@Subject VARCHAR(200) = '"Hard-to-Catch" Big Fish',
			@Body VARCHAR(MAX) = ''
			
			
		----------------------------------------------------------------
		--- Get the Lead details and Extrainfo values
		----------------------------------------------------------------
	
		SELECT 

			'<a target="_blank" href="http://gtscrm.gabriels.net/LeadDetail/'+CONVERT(VARCHAR(20),ISNULL(a.Idlead,''))+'">'+ISNULL(b.Firstname,'')+' '+ISNULL(b.LastName,'')+'</a>'  as CompanyName,  
			DATEDIFF(DAY, a.DateLastActive, GETDATE()) AS LastActiveDaysElapsed, 
			b.ExtraInfo,
			CONVERT(VARCHAR,a.DateLastActive,101) + ' ' + '-' + ' ' + '[' + d.AgentNameFirst+' '+d.AgentNameLast + ']' + ' ' + '-' + ' ' + '[' + e.[Description] + ']' + ' ' +  '-' + ' ' + c.[Comments]  as  LastActivity
			INTO #Temp 
			FROM dbo.Lead a 
			INNER JOIN dbo.Contact b 
			ON a.IdContact = b.IdContact 
			INNER JOIN dbo.LeadActivity c
			ON a.IdLead = c.IdLead and a.DateLastActive = c.DateCreated
			INNER JOIN dbo.ActivityType e
			ON c.ActivityType = e.ActivityType
			INNER JOIN dbo.Cache_Agent d
			ON b.IdAgent = d.IdAgent
			WHERE IdLeadStatus Not in(10,-10) AND IdLeadStatus < 1000 
			AND NOT EXISTS (SELECT *
       FROM dbo.LeadActivity
       WHERE IdLead = c.IdLead AND IdLeadActivity > c.IdLeadActivity) 
			
		
	 
		 --------------------------------------------------------------------
		 --- Parse the Extrainfo Values
		 --------------------------------------------------------------------
	 
		 SELECT  
	
			CompanyName , 
			LastActiveDaysElapsed,
			ExtraInfo,
			dbo.udf_CRM_GetExtraInfoKeyValue(ExtraInfo,'Agents') as AgentCount,
			LastActivity
			INTO #Temp1 
			FROM #Temp 
			where ISNUMERIC(dbo.udf_CRM_GetExtraInfoKeyValue(ExtraInfo,'Agents'))=1
			
		--------------------------------------------------------------
		--- HTML Coding for Table Border 
		--------------------------------------------------------------		
			
			
		SET @BODY='<html><head></head><style  type="text/css">.thborder {      background:#C0C0C0;     font:bold 12px Arial;   color:black;      padding:0px 5px;      
		height:22px;      text-align:center;      border-bottom: 1px solid #000;      border-left
		: 1px solid #000;}.border{      border-top: 1px solid #000; border-right: 1px solid #000;}.borderleft{      border-bottom: 1px solid #000;      
		border-left: 1px solid #000;font:12px Arial; height:23px; padding:0px 5px}</style><body>Hi '+'Michael/Tom'+',<br /><br />
		Please find the "Hard-to-Catch" Big Fish lead list below.' 		
		
		SET @BODY=@BODY+'<table border="0" cellspacing="0" cellpadding="0"  style="font-size:14pt"><tr><td></td></tr></table>
		<br>'+                           
		'<table border="0"   cellspacing="0" cellpadding="0" class="border">'+  
		'<tr><th class="thborder">CompanyName</th><th class="thborder">AgentCount</th><th class="thborder">LastActivity</th>'		
	 
	
		-----------------------------------------------------------------------
		--- Checking AgentCount AND Lease 3 Months
		------------------------------------------------------------------------ 
	
		INSERT INTO @BigFish
		SELECT 
			
			CompanyName,
			AgentCount,
			LastActivity
			FROM #Temp1  
			WHERE AgentCount > 200 AND  DATEDIFF(DD,LastActiveDaysElapsed,GETDATE()) > 90
			ORDER BY CompanyName
			
		-----------------------------------------------------------------------------
		--- Get the Results 
		------------------------------------------------------------------------------	
			
		SELECT @Body =@Body+'<tr '+ 'bgcolor=white' +'><td class="borderleft">'+ CompanyName + '</td><td class="borderleft">'+ AgentCount +  
		'</td><td class="borderleft">'+ CONVERT(VARCHAR(1000),LastActivity,101) +  '</td></tr>'
		FROM   @BigFish


		SET @BODY	= @Body +'</table><br />Thanks,<br />Xcelerate CRM</body></html>'
		
		-----------------------------------------------------------
		---- Sending Mail
		-----------------------------------------------------------
	
		INSERT INTO dbo.Queue_Email
		(
			FromAddress, ReplyToAddress, ToAddress, CCAddress, BCCAddress, [Subject], Body, Headers, Attachments, DateCreated, IdSMTPConfig
		)
		VALUES
		(
			@FromAddress, '', @ToAddress, '', '', @Subject, @Body, '', '', GETDATE(), 0
		)

			
	
END		

GO

GRANT EXEC
	ON [dbo].usp_Schedule_WeeklyBigFishReports
	TO [crm]
	 
	
	 
	 
	 
	 
	 
	 
	
	