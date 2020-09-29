SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_Project_ProcessNotificationEmail') IS NOT NULL
	DROP PROCEDURE usp_Utility_Project_ProcessNotificationEmail
GO

CREATE PROCEDURE [dbo].[usp_Utility_Project_ProcessNotificationEmail]
AS
BEGIN
	
	SET NOCOUNT ON;

	SELECT * 
	INTO #Project_Queue_EmailNotification
	FROM Project_Queue_EmailNotification
	WHERE IsProcessed = 0;
	
	--Get notification template IdAccountGroup & IdAccount
	UPDATE Q SET
		Q.IdAccountGroup = CASE WHEN ETA.IdNotificationType IS NULL THEN 0 ELSE ETA.IdAccountGroup END
		,Q.IdAccount =  CASE WHEN ETA.IdNotificationType IS NULL THEN 0 ELSE ETA.IdAccount END
	FROM #Project_Queue_EmailNotification Q
		INNER JOIN Cache_Internal_AccountWebsiteLink AWL
			ON Q.IdWebsite = AWL.IdWebsite
		INNER JOIN Configuration_WebsitePrimaryAccount PA
			ON AWL.IdWebsite = PA.IdWebsite
			AND AWL.IdAccount = PA.IdAccountPrimary
		LEFT JOIN EventTemplateAssociation ETA
			ON AWL.IdAccountGroup = ETA.IdAccountGroup
			AND AWL.IdAccount = ETA.IdAccount
			AND Q.IdNotificationType = ETA.IdNotificationType;
	
	
	-- Create temp table for Queue_Email	
	SELECT * INTO #Queue_Email FROM Queue_Email WHERE 1=2;
	ALTER TABLE #Queue_Email ADD IdTask INT;
	
	BEGIN -- Notification for Confirmation email to Agent when a ticket is submitted --> IdNotificationType = 100 
		INSERT INTO #Queue_Email
		(IdTask, FromAddress, ToAddress, CCAddress, BCCAddress, Subject, Body, DateCreated, IdSMTPConfig)
		SELECT 
			T.IdTask
			,'"Xcelerate CRM <gts.xcelerate@gmail.com>"'
			,AP.Email		
			,'' 
			,''
			,REPLACE(ET.Subject,'{{IdTask}}',CAST(T.IdTask AS VARCHAR(10)))
			,REPLACE(
				REPLACE(
					REPLACE(
						REPLACE(ET.Body,'{{IdTask}}',CAST(T.IdTask AS VARCHAR(10)))
						,'{{ContactFirstName}}'
						,AP.FirstName),
					'{{CreatedTime}}',
					CAST(T.DateCreated AS VARCHAR)),			
				'{{TicketLink}}',
				'http://www.google.com'
			)
			,GETDATE()
			,0
		FROM EventTemplateAssociation ETA
			INNER JOIN EmailTemplate ET
			ON ETA.IdEmailTemplate = ET.IdEmailTemplate
			AND ETA.IdAccountGroup = ET.IdAccountGroup
			AND ETA.IdAccount = ET.IdAccount
			INNER JOIN #Project_Queue_EmailNotification Q
			ON ETa.IdNotificationType = Q.IdNotificationType		
			AND ETA.IdAccountGroup = Q.IdAccountGroup
			AND ETA.IdAccount = Q.IdAccount
			INNER JOIN Project_Tasks T
			ON Q.IdTask = T.IdTask		
			INNER JOIN dbo.Cache_Agent CA
			ON T.IdAgent = CA.IdAgent AND CA.IdWebsite = T.IdWebsite
			INNER JOIN dbo.vw_AppUser_AppUserContexts AP
			ON CA.IdAgent = AP.IdAgent
			AND CA.IdAccountGroup = AP.IdAccountGroup
			AND CA.IdAccount = AP.IdAccount
			AND Ap.DefaultContext = 1
			WHERE Q.IdNotificationType = 100;
		
    END
    
    BEGIN -- Notification to watchers for ticket creation --> IdNotificationType = 115 
    
		CREATE TABLE #UsersToNotify(IdTask INT, IdSubmission INT, IdAppUser INT, Email VARCHAR(300),ContactFirstName VARCHAR(100));
		
		INSERT INTO #UsersToNotify(IdTask, IdAppUser, Email, ContactFirstName)
		SELECT DISTINCT
			T.IdTask
			,AP.IdAppUser
			,AP.Email		
			,AP.FirstName AS ContactFirstName		
		FROM Project_Tasks T
			CROSS APPLY dbo.Split(ISNULL(T.Watchers+',','')+ CAST(T.Assignee AS VARCHAR(10))+ ',' + CAST(T.CreatedBy AS VARCHAR(10)),',') SPL
			INNER JOIN dbo.AppUser AP
			ON SPL.Value = AP.IdAppUser
			INNER JOIN #Project_Queue_EmailNotification Q
			ON T.IdTask = Q.IdTask
		WHERE Q.IdNotificationType = 115;
			
		INSERT INTO #Queue_Email
		(IdTask, FromAddress, ToAddress, CCAddress, BCCAddress, Subject, Body, DateCreated, IdSMTPConfig)
		SELECT 
			T.IdTask
			,'"Xcelerate CRM <gts.xcelerate@gmail.com>"'
			,UN.Email		
			,''
			,'' 
			,REPLACE(ET.Subject,'{{IdTask}}',CAST(T.IdTask AS VARCHAR(10)))
			,REPLACE(
				REPLACE(
					REPLACE(
						REPLACE(
							REPLACE(ET.Body,'{{IdTask}}',CAST(T.IdTask AS VARCHAR(10)))
							,'{{ContactFirstName}}'
							,UN.ContactFirstName),
						'{{CreatedTime}}',
						CAST(T.DateCreated AS VARCHAR)),			
					'{{TicketLink}}',
					'http://www.google.com'),
				'{{CreatedBy}}',
				AP.FirstName
			)
			,GETDATE()
			,0
		FROM EventTemplateAssociation ETA
			INNER JOIN EmailTemplate ET
			ON ETA.IdEmailTemplate = ET.IdEmailTemplate
			AND ETA.IdAccountGroup = ET.IdAccountGroup
			AND ETA.IdAccount = ET.IdAccount
			INNER JOIN #Project_Queue_EmailNotification Q
			ON ETa.IdNotificationType = Q.IdNotificationType		
			AND ETA.IdAccountGroup = Q.IdAccountGroup
			AND ETA.IdAccount = Q.IdAccount
			INNER JOIN Project_Tasks T
			ON Q.IdTask = T.IdTask				
			INNER JOIN dbo.AppUser AP
			ON T.CreatedBy = AP.IdAppUser
			INNER JOIN #UsersToNotify UN
			ON T.IdTask = UN.IdTask
			WHERE Q.IdNotificationType = 115
				AND NOT EXISTS( -- Exclude Agent from being notified since they've already included in the confirmation receipt notification
					SELECT 1 FROM #Queue_Email QE
					WHERE QE.ToAddress = UN.Email	
						AND QE.IdTask = UN.IdTask	
						);
						
	END	
	
	BEGIN -- Notification to watchers for submissions --> IdNotificationType = 110 
		
		TRUNCATE TABLE #UsersToNotify;
		
		INSERT INTO #UsersToNotify(IdTask, IdSubmission, IdAppUser, Email, ContactFirstName)
		SELECT DISTINCT
			T.IdTask
			,Q.IdSubmission
			,AP.IdAppUser
			,AP.Email		
			,AP.FirstName AS ContactFirstName		
		FROM Project_Tasks T
			CROSS APPLY dbo.Split(ISNULL(T.Watchers+',','')+ CAST(T.Assignee AS VARCHAR(10))+ ',' + CAST(T.CreatedBy AS VARCHAR(10)),',') SPL
			INNER JOIN dbo.AppUser AP
			ON SPL.Value = AP.IdAppUser
			INNER JOIN #Project_Queue_EmailNotification Q
			ON T.IdTask = Q.IdTask			
		WHERE Q.IdNotificationType = 110
		AND NOT EXISTS(SELECT 1 FROM Project_Submissions S
						WHERE Q.IdTask = S.IdTask
						AND Q.IdSubmission = S.IdSubmission
						AND AP.IdAppUser = S.CreatedBy);
		
		INSERT INTO #Queue_Email
		(IdTask, FromAddress, ToAddress, CCAddress, BCCAddress, Subject, Body, DateCreated, IdSMTPConfig)
		SELECT 
			S.IdTask
			,'"Xcelerate CRM <gts.xcelerate@gmail.com>"'
			,UN.Email		
			,''
			,'' 
			,REPLACE(ET.Subject,'{{IdTask}}',CAST(S.IdTask AS VARCHAR(10)))
			,REPLACE(
				REPLACE(
					REPLACE(
						REPLACE(
							REPLACE(
								REPLACE(
									REPLACE(ET.Body,'{{IdTask}}',CAST(S.IdTask AS VARCHAR(10)))
									,'{{ContactFirstName}}'
									,UN.ContactFirstName),
								'{{Comment}}',
								S.Comments),			
							'{{TicketLink}}',
							'http://www.google.com'),
						'{{CreatedBy}}',
						AP.FirstName
					),
					'{{Status}}',
					TS.StatusName
				),
				'{{Attachment}}',
				AT.AttachmentURL
			)
			,GETDATE()
			,0
		FROM EventTemplateAssociation ETA
			INNER JOIN EmailTemplate ET
				ON ETA.IdEmailTemplate = ET.IdEmailTemplate
				AND ETA.IdAccountGroup = ET.IdAccountGroup
				AND ETA.IdAccount = ET.IdAccount
			INNER JOIN #Project_Queue_EmailNotification Q
				ON ETa.IdNotificationType = Q.IdNotificationType		
				AND ETA.IdAccountGroup = Q.IdAccountGroup
				AND ETA.IdAccount = Q.IdAccount
			INNER JOIN Project_Tasks T
				ON Q.IdTask = T.IdTask		
			INNER JOIN Project_TaskStatuses TS
				ON T.Status = TS.IdStatus	
			INNER JOIN Project_Submissions S
				ON Q.IdTask = S.IdTask		
				AND Q.IdSubmission = S.IdSubmission		
			INNER JOIN dbo.AppUser AP
				ON S.CreatedBy = AP.IdAppUser
			INNER JOIN #UsersToNotify UN
				ON S.IdTask = UN.IdTask
				AND S.IdSubmission = UN.IdSubmission	
			LEFT JOIN (
				SELECT 
					IdTask
					,IdSubmission
					,REPLACE(REPLACE(
						STUFF( (SELECT '<br/>' + '<a href="'+ISNULL(FileURL,'')+'">'+ISNULL(FileURL,'None')+'</a>' FROM Project_Attachments WHERE IdTask = a.IdTask AND IdSubmission = a.IdSubmission 
						FOR XML PATH ('')), 1, 11, '')
						,'&lt;','<'),'&gt;','>') AS AttachmentURL
					FROM Project_Attachments a
					GROUP BY IdTask,IdSubmission) AT
				ON S.IdSubmission = AT.IdSubmission
			WHERE Q.IdNotificationType = 110;
	
	END
	
	BEGIN -- Notification to watchers for ticket reassignment --> IdNotificationType = 105 
	
		TRUNCATE TABLE #UsersToNotify;
		
		INSERT INTO #UsersToNotify(IdTask, IdAppUser, Email, ContactFirstName)
		SELECT DISTINCT
			T.IdTask
			,AP.IdAppUser
			,AP.Email		
			,AP.FirstName AS ContactFirstName				
		FROM Project_Tasks T
			CROSS APPLY dbo.Split(ISNULL(T.Watchers+',','')+ CAST(T.Assignee AS VARCHAR(10))+ ',' + CAST(T.CreatedBy AS VARCHAR(10)),',') SPL
			INNER JOIN AppUser AP
			ON SPL.Value = AP.IdAppUser
			INNER JOIN #Project_Queue_EmailNotification Q
			ON T.IdTask = Q.IdTask
		WHERE Q.IdNotificationType = 105 
			AND NOT EXISTS(SELECT 1 FROM Project_Tasks TU
				WHERE TU.IdTask = T.IdTask
				AND TU.UpdatedBy = AP.IdAppUser);	
	
		INSERT INTO #Queue_Email
		(IdTask, FromAddress, ToAddress, CCAddress, BCCAddress, Subject, Body, DateCreated, IdSMTPConfig)
		SELECT 
			T.IdTask
			,'"Xcelerate CRM <gts.xcelerate@gmail.com>"'
			,UN.Email		
			,''
			,'' 
			,REPLACE(ET.Subject,'{{IdTask}}',CAST(T.IdTask AS VARCHAR(10)))
			,REPLACE(
				REPLACE(
					REPLACE(
						REPLACE(ET.Body,'{{IdTask}}',CAST(T.IdTask AS VARCHAR(10)))
						,'{{ContactFirstName}}'
						,UN.ContactFirstName),
					'{{Assignee}}',
					CASE WHEN UN.ContactFirstName = AP.FirstName THEN 'you' ELSE AP.FirstName END),	
				'{{TicketLink}}',
				'http://www.google.com'
			)
			,GETDATE()
			,0
		FROM EventTemplateAssociation ETA
			INNER JOIN EmailTemplate ET
			ON ETA.IdEmailTemplate = ET.IdEmailTemplate
			AND ETA.IdAccountGroup = ET.IdAccountGroup
			AND ETA.IdAccount = ET.IdAccount
			INNER JOIN #Project_Queue_EmailNotification Q
			ON ETa.IdNotificationType = Q.IdNotificationType		
			AND ETA.IdAccountGroup = Q.IdAccountGroup
			AND ETA.IdAccount = Q.IdAccount
			INNER JOIN Project_Tasks T
			ON Q.IdTask = T.IdTask				
			INNER JOIN AppUser AP
			ON T.Assignee = AP.IdAppUser
			INNER JOIN #UsersToNotify UN
			ON T.IdTask = UN.IdTask
			WHERE Q.IdNotificationType = 105;
	
	END
		
	BEGIN -- Notification to watchers for ticket update --> IdNotificationType = 120 
	
		TRUNCATE TABLE #UsersToNotify;
		
		INSERT INTO #UsersToNotify(IdTask, IdAppUser, Email, ContactFirstName)
		SELECT DISTINCT
			T.IdTask
			,AP.IdAppUser
			,AP.Email		
			,AP.FirstName AS ContactFirstName				
		FROM Project_Tasks T
			CROSS APPLY dbo.Split(ISNULL(T.Watchers+',','')+ CAST(T.Assignee AS VARCHAR(10))+ ',' + CAST(T.CreatedBy AS VARCHAR(10)),',') SPL
			INNER JOIN AppUser AP
			ON SPL.Value = AP.IdAppUser
			INNER JOIN #Project_Queue_EmailNotification Q
			ON T.IdTask = Q.IdTask
		WHERE Q.IdNotificationType = 120 
			AND NOT EXISTS(SELECT 1 FROM Project_Tasks TU
				WHERE TU.IdTask = T.IdTask
				AND TU.UpdatedBy = AP.IdAppUser);	
	
		INSERT INTO #Queue_Email
		(IdTask, FromAddress, ToAddress, CCAddress, BCCAddress, Subject, Body, DateCreated, IdSMTPConfig)
		SELECT 
			T.IdTask
			,'"Xcelerate CRM <gts.xcelerate@gmail.com>"'
			,UN.Email		
			,''
			,'' 
			,REPLACE(ET.Subject,'{{IdTask}}',CAST(T.IdTask AS VARCHAR(10)))
			,REPLACE(
				REPLACE(
					REPLACE(
						REPLACE(
							REPLACE(
								REPLACE(ET.Body,'{{IdTask}}',CAST(T.IdTask AS VARCHAR(10)))
								,'{{ContactFirstName}}'
								,UN.ContactFirstName),
							'{{Assignee}}',
							CASE WHEN UN.ContactFirstName = AP.FirstName THEN 'You' ELSE AP.FirstName END),	
						'{{TicketLink}}',
						'http://www.google.com'
					),
					'{{UpdatedBy}}',
					AP1.FirstName),
					'{{Status}}',
					TS.StatusName
			)
			,GETDATE()
			,0
		FROM EventTemplateAssociation ETA
			INNER JOIN EmailTemplate ET
			ON ETA.IdEmailTemplate = ET.IdEmailTemplate
			AND ETA.IdAccountGroup = ET.IdAccountGroup
			AND ETA.IdAccount = ET.IdAccount
			INNER JOIN #Project_Queue_EmailNotification Q
			ON ETa.IdNotificationType = Q.IdNotificationType		
			AND ETA.IdAccountGroup = Q.IdAccountGroup
			AND ETA.IdAccount = Q.IdAccount
			INNER JOIN Project_Tasks T
			ON Q.IdTask = T.IdTask				
			INNER JOIN AppUser AP
			ON T.Assignee = AP.IdAppUser
			INNER JOIN AppUser AP1
			ON T.UpdatedBy = AP1.IdAppUser
			INNER JOIN Project_TaskStatuses TS
			ON T.Status = TS.IdStatus
			INNER JOIN #UsersToNotify UN
			ON T.IdTask = UN.IdTask
			WHERE Q.IdNotificationType = 120;
	
	END
	
	BEGIN -- Notification to Staffs for Routing Confirmation --> IdNotificationType = 106
	
		INSERT INTO #Queue_Email
		(IdTask, FromAddress, ToAddress, CCAddress, BCCAddress, Subject, Body, DateCreated, IdSMTPConfig)
		SELECT 
			T.IdTask
			,'"Xcelerate CRM <gts.xcelerate@gmail.com>"'
			,AP.Email		
			,''
			,'' 
			,REPLACE(ET.Subject,'{{IdTask}}',CAST(T.IdTask AS VARCHAR(10)))
			,REPLACE(
				REPLACE(
					REPLACE(
						REPLACE(
							REPLACE(
								REPLACE(ET.Body,'{{IdTask}}',CAST(T.IdTask AS VARCHAR(10)))
								,'{{ContactFirstName}}'
								,AP.FirstName),
							'{{Title}}',
							T.Title),			
						'{{TicketLink}}',
						'http://www.google.com'),
					'{{Description}}',
					T.Description
				),
				'{{ConfirmationURL}}',
				'http://www.google.com'
			)
			,GETDATE()
			,0
		FROM EventTemplateAssociation ETA
			INNER JOIN EmailTemplate ET
				ON ETA.IdEmailTemplate = ET.IdEmailTemplate
				AND ETA.IdAccountGroup = ET.IdAccountGroup
				AND ETA.IdAccount = ET.IdAccount
			INNER JOIN #Project_Queue_EmailNotification Q
				ON ETa.IdNotificationType = Q.IdNotificationType		
				AND ETA.IdAccountGroup = Q.IdAccountGroup
				AND ETA.IdAccount = Q.IdAccount
			INNER JOIN Project_Tasks T
				ON Q.IdTask = T.IdTask											
			INNER JOIN Project_Process_StaffRouting SR
				ON T.IdTask = SR.IdTask								
			INNER JOIN AppUser AP
				ON SR.LatestNotifiedStaff = AP.IdAppUser			
			WHERE Q.IdNotificationType = 106;
	
	END
	
	-- Patch for testing
	--UPDATE #Queue_Email SET ToAddress = 'mariselvam@gabriels.net';
		
	--Queue Email
	INSERT INTO Queue_Email
	(FromAddress, ToAddress, Subject, Body, DateCreated)
	SELECT 
		FromAddress, ToAddress, Subject, Body, DateCreated
	FROM #Queue_Email;
	
	UPDATE B SET
		B.IsProcessed = 1
	FROM #Project_Queue_EmailNotification A
	INNER JOIN Project_Queue_EmailNotification B
	ON A.IdNotificationEmail = B.IdNotificationEmail;
		
    
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_Project_ProcessNotificationEmail
	TO [crm]