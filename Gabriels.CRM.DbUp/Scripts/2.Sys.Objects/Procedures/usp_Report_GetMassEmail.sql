
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetMassEmail') IS NOT NULL
    DROP PROCEDURE usp_Report_GetMassEmail
GO

CREATE PROCEDURE [dbo].[usp_Report_GetMassEmail]

AS
 BEGIN	
 
      DECLARE @MassEmail TABLE (Datecreated VARCHAR(50),ClientName VARCHAR(300), SentBy VARCHAR(300), [Mass Email Campaign Name] VARCHAR(MAX), TotalRecipients VARCHAR(100), [Open] VARCHAR(100),ValidationStatus INT,
                          Click VARCHAR(100), Bounce VARCHAR(100), Unsubscribe VARCHAR(100))
                        
                                                    
      DECLARE @Body VARCHAR(MAX),
              @FromAddress VARCHAR(4000) = 'Xcelerate CRM <gts.xcelerate@gmail.com>',
              @ToAddress   VARCHAR(4000) = 'gts.xcelerate@gmail.com',
              @CCAddress VARCHAR(4000) = '',
			  @Subject VARCHAR(200) = 'Mass Email Report',
			  @Date VARCHAR(50),
			  @ServiceEmail  VARCHAR(100) 
		
		SELECT @ServiceEmail= dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')
			          
			  
			  SET @Date = (SELECT CONVERT(date,GETDATE()-1))	
			  

	   SET @Body = '<html><head></head><style  type="text/css">.thborder {      background:#C0C0C0;     font:bold 12px Arial;   color:black;      padding:0px 5px;      
		height:22px;      text-align:center;      border-bottom: 1px solid #000;      border-left
		: 1px solid #000;}.border{      border-top: 1px solid #000; border-right: 1px solid #000;}.borderleft{      border-bottom: 1px solid #000;      
		border-left: 1px solid #000;font:12px Arial; height:23px; padding:0px 5px}</style><body>Dear Team,</br></br>Please find the Mass Email Campaign sent report for the last three days.'
	
		
		SET @BODY=@BODY+'<table border="0" cellspacing="0" cellpadding="0"  style="font-size:14pt"><tr><td></td></tr></table>
		<br>'+                           
		'<table border="0"   cellspacing="0" cellpadding="0" class="border">'+  
		'<tr><th class="thborder">Date created</th><th class="thborder">Client Name</th><th class="thborder">Sent By</th><th class="thborder">Mass Email Campaign Name</th><th class="thborder">Total Recipients</th>
		<th class="thborder">Open</th><th class="thborder">Click</th><th class="thborder">Bounce</th><th class="thborder">Unsubscribe</th>'
        
        
        
        	  
	
		SELECT
			IdCampaign			= a.IdCampaign,
			ValidationStatus	= a.ValidationStatus,
			Createdby           = b.createdby,
			Idaccountgroup      = ISNULL(CONVERT(varchar,b.Idaccountgroup),''),
			Datecreated         = CONVERT(DATE,b.DateCreated),
			CNT					= COUNT(*) 
		INTO #T
		FROM dbo.CampaignEmail a WITH (NOLOCK)
			INNER JOIN dbo.Campaign b WITH (NOLOCK)
				ON a.IdCampaign = b.IdCampaign  
		WHERE b.idcampaigntype = 1000 
		AND b.Active = 'Y' 
		AND  CONVERT(date,a.DateCreated)>=CONVERT(date,getdate()-3) AND convert(date,a.DateCreated)<>CONVERT(date,getdate())
		--AND b.CreatedBy in(Select IdRecord from appuser where IdAccountGroup=10 and idaccount in(select idaccount from Cache_ParentAccounts where IdWebsite=288))
		GROUP BY a.IdCampaign, a.ValidationStatus,b.createdby, b.Idaccountgroup,CONVERT(date,b.Datecreated)

		


		select Distinct Sentby           =  CASE WHEN A.Createdby like '%admin%' THEN 'Admin'
			                                      ELSE (b.firstname+' '+b.lastname) END,
			   IdCampaign	    = a.IdCampaign,
			   ValidationStatus	= a.ValidationStatus,
			   CNT              =  a.CNT,
			   IdAccountGroup   = b.IdAccountGroup, 
			   IdAccount        = b.IdAccount
			 
	    INTO  #U 
		from #T a
		LEFT JOIN appuser b WITH (NOLOCK) 
		ON a.CreatedBy = b.IdRecord 
		AND a.IdAccountGroup   = b.IdAccountGroup
		WHERE b.IdAccountGroup IS NOT NULL


        SELECT X.IdCampaign, X.Idwebsite, X.IdAccount, X.IdAccountGroup, Y.Websitename, x.ValidationStatus INTO #V
        FROM (
		SELECT  A.IdCampaign ,B.Idwebsite, b.IdAccount,b.IdAccountGroup, A.ValidationStatus
		FROM #U A
		INNER JOIN Cache_ParentAccounts b WITH (NOLOCK) 
		ON A.IdAccount = b.IdAccount 
		AND A.IdAccountGroup = b.IdAccountGroup) X
		INNER JOIN vw_Admin_Website Y WITH (NOLOCK)
		ON X.Idwebsite = Y.Idwebsite
		
                             
            INSERT INTO @MassEmail (Datecreated,
                                    ClientName,
                                    SentBy, 
                                    [Mass Email Campaign Name], 
                                    TotalRecipients, 
                                    [Open],
                                    Click, 
                                    Bounce, 
                                    Unsubscribe)
			SELECT
			    a.Datecreated,
				a.Clientname,
				a.SentBy,
		        '<a href="'+@ServiceEmail+'/viewInBrowser?accesstoken='+b.PublicAccessToken+'" target="_blank" style="text-decoration:none;">'+a.CampaignName+'</a>',
		        a.EmailSent,
		        a.EmailOpened,
		        a.EmailClicked,
		        a.EmailBounced, 
		        a.EmailUnsubscribed 
		     
			FROM
			(
				SELECT DISTINCT
				    IdCampaign         = a.IdCampaign,
					Clientname			= i.Websitename,
					Datecreated         = CONVERT(Date,a.Datecreated),
					CampaignName		= a.Name,
					SentBy			    = h.sentBy,
					EmailSent			= ISNULL(c.CNT, 0) + ISNULL(d.CNT, 0) + ISNULL(e.CNT, 0) + ISNULL(f.CNT, 0) + ISNULL(g.CNT, 0),
					EmailOpened			= ISNULL(d.CNT, 0),
					EmailClicked		= ISNULL(e.CNT, 0),
					EmailBounced        = ISNULL(c.CNT, 0),
					EmailUnsubscribed	= ISNULL(f.CNT, 0) 
				FROM dbo.Campaign a WITH (NOLOCK)
					LEFT JOIN #T c
						ON a.IdCampaign = c.IdCampaign AND c.ValidationStatus = -100
					LEFT JOIN #T d
						ON a.IdCampaign = d.IdCampaign AND d.ValidationStatus = 1
					LEFT JOIN #T e
						ON a.IdCampaign = e.IdCampaign AND e.ValidationStatus = 10
					LEFT JOIN #T f
						ON a.IdCampaign = f.IdCampaign AND f.ValidationStatus = -1
					LEFT JOIN #T g
						ON a.IdCampaign = g.IdCampaign AND g.ValidationStatus = 0
					LEFT JOIN #U h
					    ON a.IdCampaign = h.IdCampaign  
					LEFT JOIN #v i
					    ON a.IdCampaign  = i.IdCampaign 
					      
				   
										
			) a 
			LEFT JOIN dbo.Campaign_MassEmail b WITH (NOLOCK)
				ON a.IdCampaign = b.IdCampaign
				WHERE a.Clientname is not null
		   ORDER BY a.Datecreated DESC
		
		SELECT @Body = @Body+'<tr '+ 'bgcolor=white' +'><td class="borderleft">'+ Datecreated + '</td><td class="borderleft">' + ClientName + '</td><td class="borderleft">' + SentBy + 
		              '</td><td class="borderleft">' + [Mass Email Campaign Name] + '</td><td class="borderleft">' + TotalRecipients + 
		              '</td><td class="borderleft">' + [Open] + '</td><td class="borderleft">' + Click +
		              '</td><td class="borderleft">' + Bounce + '</td><td class="borderleft">' + Unsubscribe + '</td></tr>'
	   FROM @MassEmail  
	   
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
			@FromAddress, '', @ToAddress, 'tmorgan@GABRIELS.NET', '', @Subject, @Body, '', '', GETDATE(), 100
		)
		
		
END			


GO

GRANT EXEC ON [dbo].usp_Report_GetMassEmail TO [crm]