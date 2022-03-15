SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROC usp_AutoCreateNewlyAddedDripEmailForExistingRecipients
AS
BEGIN
	DECLARE @IdLead INT
		,@DripIdCampaign INT
		,@DripIdContacts VARCHAR(MAX)
		,@DripIdStatusGroups VARCHAR(MAX)
		,@DripIdTagGroups VARCHAR(MAX)
		,@DripIdLeadTypeGroups VARCHAR(MAX)
		,@DripAuthenticationToken VARCHAR(500)
		,@DripActivityComments VARCHAR(MAX)
		,@DripSubject VARCHAR(200)
		,@DripBody VARCHAR(MAX)
		,@DripFromAddress VARCHAR(500)
		,@DripCCAddress VARCHAR(4000)
		,@DripBCCAddress VARCHAR(4000)
		,@BCCAddress VARCHAR(4000)
		,@DripReplyToAddress VARCHAR(4000)
		,@DripIdRecords VARCHAR(MAX)
		,@DripScheduledDateTime DATETIME = NULL
		,@DripIdDripMarketingWorkflowTask INT
		,@DateIdDripMarketingWorkflowTask INT
		,@IdAccountGroup INT = NULL
		,@IdAccount INT = NULL
		,@IdAppUser INT
		,@Comments NVARCHAR(MAX)
		,@IdContact INT
		,@IdAgent VARCHAR(50)
		,@CreatedBy VARCHAR(50)
		,@IdDripMarketingWorkflow INT
		,@IdDripMarketingWorkflowTask INT
		,@MinNum INT
		,@MaxNum INT
		,@IdCampaign INT
		,@StartDate DATE
		,@AuthenticationToken VARCHAR(100)
		,@IsValidateDrip BIT = 0
		,@IsValidateCalEvent BIT = 0

	CREATE TABLE #EmailEvents (
		Id INT Identity
		,IdDripMarketingWorkflow INT
		,IdDripMarketingWorkflOWtask INT
		,IdCampaign INT
		,IdContact INT
		,IdLead INT
		,AuthenticationToken VARCHAR(100)
		,SequenceNum INT
		,DealyInDays INT
		,ScheduleDate DATE
		)

	CREATE TABLE #ValidDrip (
		Id INT identity
		,IdDripMarketingWorkflowTask INT
		,IdDripMarketingWorkflow INT
		,IdCampaign INT
		,IdContact INT
		,AuthenticationToken VARCHAR(100)
		,DateCreated DATE
		)

	/*===========================================================
		               Get Temp Data
		=============================================================*/
	SELECT IdEventStatus
		,IdCampaign
		,IdContact
		,IdLead
		,IdDripMarketingWorkflowTask
		,StartDate
		,IdAppUser
	INTO #CalendarEvent
	FROM CalendarEvent
	WHERE Isnull(IdCampaign, '') <> ''
		AND IdEventStatus <> - 10

	SELECT IdDripMarketingWorkflow
		,IdDripMarketingWorkflowTask
		,TaskType
		,DelayInDays
		,Sequence
		,ScheduledDate
		,Email_Subject
		,CalendarEvent_Title
	INTO #DripMarketingWorkflowTask
	FROM DripMarketingWorkflowTask
	WHERE Active = 'Y'

	SELECT IdContacts
		,AuthenticationToken
		,ProcessStatus
		,IdDripMarketingWorkflowTask
		,IdCampaign
		,ScheduledDateTime
	INTO #Queue_DripEmail
	FROM Queue_DripEmail
	WHERE ProcessStatus <> - 10
		AND ISNULL(IdCampaign, '') <> ''
		AND ISNULL(IdDripMarketingWorkflowTask, '') <> ''
		/*
	==============================================================================
	  Checking Email Drip_task OrininalCount for Drip Workflow 
	============================================================================ 
	*/
		;

	WITH cte_ActualDripMarketingWorkflowEmailTaskCount
	AS (
		SELECT t.IdDripMarketingWorkflow
			,COUNT(t.IdDripMarketingWorkflow) AS DripMarketingWorkflowTaskOriginalCount
		FROM #DripMarketingWorkflowTask t
		INNER JOIN DripMarketingWorkflow f ON f.IdDripMarketingWorkflow = t.IdDripMarketingWorkflow
		WHERE f.STATUS = 10
			AND t.TaskType = 10
			AND 1 = CASE 
				WHEN f.FixedDate = 'Y'
					AND t.ScheduledDate > GETDATE()
					THEN 1
				WHEN ISNULL(f.FixedDate, 'N') = 'N'
					THEN 1
				END
		GROUP BY t.IdDripMarketingWorkflow
		)
		,cte_diffDripMarketingWorkflowTaskEmail
	AS (
		SELECT c.IdDripMarketingWorkflow
			,dc.DripMarketingWorkflowTaskOriginalCount
			,d.IdContacts
			,cc.IdLead
			,COUNT(d.IdContacts) EmailSentCount
			,d.IdCampaign
			,d.AuthenticationToken
		FROM #Queue_DripEmail d
		INNER JOIN Campaign_DripMarketing c WITH (NOLOCK) ON d.IdCampaign = c.IdCampaign
		INNER JOIN Campaign cc WITH (NOLOCK) ON cc.IdCampaign = d.IdCampaign
		INNER JOIN cte_ActualDripMarketingWorkflowEmailTaskCount dc ON dc.IdDripMarketingWorkflow = c.IdDripMarketingWorkflow
		WHERE cc.Active = 'Y'
			AND ProcessStatus <> - 10
		GROUP BY dc.DripMarketingWorkflowTaskOriginalCount
			,c.IdDripMarketingWorkflow
			,d.IdContacts
			,d.IdCampaign
			,d.AuthenticationToken
			,cc.IdLead
		HAVING COUNT(d.IdContacts) < DripMarketingWorkflowTaskOriginalCount
		)
	SELECT *
		,ROW_NUMBER() OVER (
			ORDER BY Idcontacts
			) RN
	INTO #diffDripMarketingWorkflowTaskEmail /* Get Difference of Existing Recipients Email sent Count */
	FROM cte_diffDripMarketingWorkflowTaskEmail

	IF EXISTS (
			SELECT TOP 1 1
			FROM #diffDripMarketingWorkflowTaskEmail
			)
	BEGIN
		SELECT @MinNum = MIN(RN)
			,@MaxNum = MAX(RN)
		FROM #diffDripMarketingWorkflowTaskEmail

		WHILE @MinNum <= @MaxNum
		BEGIN
			SELECT @IdDripMarketingWorkflow = IdDripMarketingWorkflow
				,@IdContact = IdContacts
				,@IdCampaign = IdCampaign
				,@AuthenticationToken = AuthenticationToken
			FROM #diffDripMarketingWorkflowTaskEmail
			WHERE Rn = @MinNum

			INSERT INTO #EmailEvents (
				IdDripMarketingWorkflow
				,IdDripMarketingWorkflowtask
				,IdCampaign
				,IdContact
				,IdLead
				,AuthenticationToken
				,SequenceNum
				,DealyInDays
				,ScheduleDate
				)
			SELECT DISTINCT @IdDripMarketingWorkflow AS IdDripMarketingWorkflow
				,IdDripMarketingWorkflOWtask
				,@IdCampaign AS IdCampaign
				,@IdContact AS IdContact
				,IdLead
				,@AuthenticationToken
				,a.Sequence
				,a.DelayInDays
				,a.ScheduledDate
			FROM #DripMarketingWorkflowTask a
			INNER JOIN #diffDripMarketingWorkflowTaskEmail b ON b.IdDripMarketingWorkflow = a.IdDripMarketingWorkflow
			WHERE a.IdDripMarketingWorkflow = @IdDripMarketingWorkflow
				AND IdDripMarketingWorkflOWtask NOT IN (
					SELECT IdDripMarketingWorkflOWtask
					FROM Queue_DripEmail
					WHERE IdContacts = @IdContact
						AND IdCampaign = @IdCampaign
					)
				AND TaskType = 10
				AND b.RN = @MinNum

			SET @MinNum = @MinNum + 1
		END

		/*
	============================================================
	     Get Valid DripEmails  
    ============================================================	
	*/
		SELECT @MinNum = MIN(Id)
			,@maxNum = MAX(Id)
		FROM #EmailEvents

		WHILE @MinNum <= @maxnum
		BEGIN
			SELECT @IdCampaign = IdCampaign
				,@IdContact = IdContact
				,@IdLead = IdLead
				,@IdDripMarketingWorkflow = IdDripMarketingWorkflow
				,@IdDripMarketingWorkflowTask = IdDripMarketingWorkflowTask
			FROM #EmailEvents
			WHERE Id = @minNum

			SELECT TOP 1 @DateIdDripMarketingWorkflowTask = IdDripMarketingWorkflowTask
			FROM #DripMarketingWorkflowTask
			WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
				AND TaskType = 10
			ORDER BY Delayindays

			SET @StartDate = (
					SELECT CONVERT(DATE, DATEADD(DAY, - DAY(t.delayindays) + 1, ScheduledDateTime)) StartDate
					FROM #Queue_DripEmail a
					INNER JOIN #DripMarketingWorkflowTask t ON t.IdDripMarketingWorkflowtask = a.IdDripMarketingWorkflowtask
					WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
						AND a.IdContacts = @IdContact
						AND IdCampaign = @IdCampaign
						AND t.IdDripMarketingWorkflowtask = @DateIdDripMarketingWorkflowTask
					)

			IF ISNULL(@StartDate, '') = ''
			BEGIN
				SET @StartDate = (
						SELECT TOP 1 CONVERT(DATE, DATEADD(DAY, - DAY(t.delayindays) + 1, a.StartDate)) StartDate
						FROM #CalendarEvent a
						INNER JOIN DripMarketingWorkflowTask t ON t.IdDripMarketingWorkflowTASK = a.IdDripMarketingWorkflowTASK
						WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
							AND (
								a.IdContact = @IdContact
								OR a.IdLead = @IdLead
								)
							AND IdCampaign = @IdCampaign
						ORDER BY DelayInDays
						)
			END

			SET @IsValidateDrip = (
					SELECT TOP 1 CASE 
							WHEN c.ProcessStatus = 10
								THEN 1
							ELSE 0
							END AS PStatus
					FROM #DripMarketingWorkflowTask a
					INNER JOIN #EmailEvents b ON b.IdDripMarketingWorkflow = a.IdDripMarketingWorkflow
					INNER JOIN #Queue_DripEmail c ON c.IdDripMarketingWorkflowTask = a.IdDripMarketingWorkflowTask
						AND b.IdCampaign = c.IdCampaign
					WHERE a.IdDripMarketingWorkflow = @IdDripMarketingWorkflow
						AND c.IdCampaign = @IdCampaign
						AND c.IdContacts = @IdContact
						AND b.IdDripMarketingWorkflowTask = @IdDripMarketingWorkflowTask
						AND (
							b.DealyInDays < a.DelayInDays
							OR b.ScheduleDate < a.scheduleddate
							)
					ORDER BY a.DelayInDays
						,a.scheduleddate
					)
			SET @IsValidateCalEvent = (
					SELECT TOP 1 CASE 
							WHEN c.IdEventStatus = 10
								THEN 1
							ELSE 0
							END AS PStatus
					FROM #DripMarketingWorkflowTask a
					INNER JOIN #EmailEvents b ON b.IdDripMarketingWorkflow = a.IdDripMarketingWorkflow
					INNER JOIN #CalendarEvent c ON c.IdDripMarketingWorkflowTask = a.IdDripMarketingWorkflowTask
						AND b.IdCampaign = c.IdCampaign
					WHERE a.IdDripMarketingWorkflow = @IdDripMarketingWorkflow
						AND c.IdCampaign = @IdCampaign
						AND c.IdContact = @IdContact
						AND b.IdDripMarketingWorkflowTask = @IdDripMarketingWorkflowTask
						AND (
							b.DealyInDays < a.DelayInDays
							OR b.ScheduleDate < a.scheduleddate
							)
					ORDER BY a.DelayInDays
						,a.scheduleddate
					)

			IF 1 = ISNULL(@IsValidateDrip, 1)
				AND 1 = ISNULL(@IsValidateCalEvent, 1)
			BEGIN
				INSERT INTO #ValidDrip (
					IdDripMarketingWorkflow
					,IdDripMarketingWorkflowTask
					,IdCampaign
					,IdContact
					,AuthenticationToken
					,DateCreated
					)
				SELECT IdDripMarketingWorkflow
					,IdDripMarketingWorkflOWtask
					,IdCampaign
					,IdContact
					,AuthenticationToken
					,@StartDate
				FROM #EmailEvents
				WHERE Id = @MinNum
			END

			SET @MinNum = @MinNum + 1
		END

		/*
	-----------------------------------------------------------------------------------------------------  
	 Get Final Email Events  
	----------------------------------------------------------------------------------------------------- 
	*/
		IF EXISTS (
				SELECT TOP 1 1
				FROM #ValidDrip
				)
		BEGIN
			SELECT a.FixedDate
				,b.IdDripMarketingWorkflowTask
				,b.Sequence
				,b.DelayInDays
				,b.DelayUnit
				,b.DelayValue
				,b.ScheduledDate
				,b.Email_Subject
				,b.Email_Body
				,b.Email_From
				,b.Email_BCC
				,e.IdCampaign
				,e.IdContact
				,e.AuthenticationToken
				,e.DateCreated
				,ROW_NUMBER() OVER (
					ORDER BY E.IdContact
					) RN
			INTO #EmailEventsFinal
			FROM DripMarketingWorkflow a WITH (NOLOCK)
			INNER JOIN DripMarketingWorkflowTask b WITH (NOLOCK) ON a.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
			INNER JOIN #ValidDrip e ON e.IdDripMarketingWorkflow = a.IdDripMarketingWorkflow
				AND e.IdDripMarketingWorkflowTask = b.IdDripMarketingWorkflowTask
			WHERE isnull(e.DateCreated, '') <> ''
				AND DATEPART(YY, e.DateCreated) > 2020

			/*
  ========================================================
      Adding Email Queue newly added Email Task
  ========================================================
  */
			SELECT @MinNum = MIN(RN)
				,@MaxNum = MAX(RN)
			FROM #EmailEventsFinal

			WHILE @MinNum <= @MaxNum
			BEGIN
				SET @DripIdStatusGroups = ''
				SET @DripIdTagGroups = ''
				SET @DripIdLeadTypeGroups = ''
				SET @DripIdRecords = ''

				SELECT @DripActivityComments = 'Template: [' + a.Email_Subject + ']'
					,@DripIdContacts = CONVERT(VARCHAR, ISNULL(a.IdContact, ''))
					,@DripSubject = a.Email_Subject
					,@DripBody = a.Email_Body
					,@DripFromAddress = ISNULL(A.Email_From, '')
					,@DripCCAddress = ''
					,@DripBCCAddress = COALESCE(@BCCAddress, a.Email_BCC, '')
					,@DripReplyToAddress = ''
					,@DripScheduledDateTime = CASE 
						WHEN A.FixedDate = 'Y'
							THEN CONVERT(DATETIME, CONVERT(VARCHAR(10), A.ScheduledDate, 126) + ' 09:00:00')
						ELSE CASE 
								WHEN CONVERT(DATE, GETDATE()) > DATEADD(D, a.DelayInDays, CONVERT(DATETIME, CONVERT(VARCHAR, a.DateCreated)))
									THEN CONVERT(DATETIME, CONVERT(VARCHAR, CONVERT(DATE, GETDATE())) + ' 09:00:00')
								ELSE DATEADD(D, a.DelayInDays, CONVERT(DATETIME, CONVERT(VARCHAR, a.DateCreated) + ' 09:00:00'))
								END
						END
					,@DripIdDripMarketingWorkflowTask = a.IdDripMarketingWorkflowTask
					,@DripIdCampaign = IdCampaign
					,@DripAuthenticationToken = a.AuthenticationToken
				FROM #EmailEventsFinal a
				WHERE a.RN = @MinNum

				EXEC usp_Utility_PushDripCampaignQueue @IdContacts = @DripIdContacts
					,@IdStatusGroups = @DripIdStatusGroups
					,@IdTagGroups = @DripIdTagGroups
					,@IdLeadTypeGroups = @DripIdLeadTypeGroups
					,@IncludeChildrenContactsOnly = 'N'
					,@AuthenticationToken = @DripAuthenticationToken
					,@IdCampaign = @DripIdCampaign
					,@ActivityComments = @DripActivityComments
					,@Subject = @DripSubject
					,@Body = @DripBody
					,@FromAddress = @DripFromAddress
					,@CCAddress = @DripCCAddress
					,@BCCAddress = @DripBCCAddress
					,@ReplyToAddress = @DripReplyToAddress
					,@IdRecords = @DripIdRecords
					,@ScheduledDateTime = @DripScheduledDateTime
					,@IdDripMarketingWorkflowTask = @DripIdDripMarketingWorkflowTask

				SET @MinNum = @MinNum + 1
			END
		END
	END

	/*
=========================================================================================================================
           If not exists recipients in Queue_dripEmail table then Finding recipients for newly added Drip Email
=========================================================================================================================
*/
	CREATE TABLE #GetActiveCampgain (
		Id INT IDENTITY(1, 1)
		,IdCampaign INT
		,IdLead INT
		,IdAppUserContext INT
		,IdAppuser INT
		)

	CREATE TABLE #NotexistingRecipientsInDripEmail (
		Id INT IDENTITY
		,IdDripMarketingWorkflowTask INT
		,IdContact INT
		,IdLead INT
		,Idcampaign INT
		,IdDripMarketingWorkflow INT
		,AuthenticationToken VARCHAR(100)
		,IdAppUserContext INT
		,IdAppuser INT
		,DelayInDays INT
		,ScheduledDate DATE
		)

	CREATE TABLE #ValidDripEmailOne (
		Id INT IDENTITY
		,IdDripMarketingWorkflowTask INT
		,IdDripMarketingWorkflow INT
		,IdCampaign INT
		,IdContact INT
		,IdLead INT
		,IdAppusercontext INT
		,IdAppuser INT
		,DateCreated DATE
		)

	INSERT INTO #GetActiveCampgain (
		IdCampaign
		,IdLead
		,IdAppUserContext
		,IdAppuser
		)
	SELECT IdCampaign
		,IdLead
		,IdAppUserContext
		,IdAppuser
	FROM Campaign
	WHERE Active = 'Y'
		AND IdCampaignType = 50;

	WITH cte_ActualDripMarketingWorkflowEmailTaskCount
	AS (
		SELECT t.IdDripMarketingWorkflow
			,COUNT(t.IdDripMarketingWorkflow) AS DripMarketingWorkflowTaskOriginalCount
		FROM #DripMarketingWorkflowTask t
		INNER JOIN DripMarketingWorkflow f ON f.IdDripMarketingWorkflow = t.IdDripMarketingWorkflow
		WHERE f.STATUS = 10
			AND t.TaskType = 10
			AND 1 = CASE 
				WHEN f.FixedDate = 'Y'
					AND t.ScheduledDate > GETDATE()
					THEN 1
				WHEN ISNULL(f.FixedDate, 'N') = 'N'
					THEN 1
				END
		GROUP BY t.IdDripMarketingWorkflow
		)
		,cte_diffDripMarketingWorkflowTaskEmail
	AS (
		SELECT c.IdDripMarketingWorkflow
			,d.IdContact
			,COUNT(d.IdContact) EmailSentCount
			,d.IdCampaign
			,IdAppUserContext
			,d.IdLead
			,cc.IdAppuser
		FROM #CalendarEvent d
		INNER JOIN Campaign_DripMarketing c ON d.IdCampaign = c.IdCampaign
		INNER JOIN #GetActiveCampgain cc ON cc.IdCampaign = d.IdCampaign
		INNER JOIN cte_ActualDripMarketingWorkflowEmailTaskCount dc ON dc.IdDripMarketingWorkflow = c.IdDripMarketingWorkflow
		GROUP BY dc.DripMarketingWorkflowTaskOriginalCount
			,c.IdDripMarketingWorkflow
			,d.IdContact
			,d.IdCampaign
			,IdAppUserContext
			,d.IdLead
			,cc.IdAppuser
		)
	SELECT *
		,ROW_NUMBER() OVER (
			ORDER BY Idcontact
			) RN
	INTO #diffDripMarketingWorkEmail /* Get Difference of Existing Recipients Email sent task */
	FROM cte_diffDripMarketingWorkflowTaskEmail
	WHERE IdCampaign NOT IN (
			SELECT IdCampaign
			FROM Queue_DripEmail
			WHERE ISNULL(IdCampaign, '') <> ''
			)

	SELECT @MinNum = MIN(RN)
		,@MaxNum = MAX(RN)
	FROM #diffDripMarketingWorkEmail

	WHILE @MinNum <= @MaxNum
	BEGIN
		SELECT @IdDripMarketingWorkflow = IdDripMarketingWorkflow
			,@IdCampaign = IdCampaign
			,@IdContact = IdContact
		FROM #diffDripMarketingWorkEmail
		WHERE RN = @MinNum

		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM #Queue_DripEmail c
				WHERE c.IdDripMarketingWorkflowTask IN (
						SELECT IdDripMarketingWorkflowTask
						FROM #DripMarketingWorkflowTask
						WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
							AND TaskType = 10
						)
					AND IdCampaign = @IdCampaign
					AND IdContacts = @IdContact
				)
		BEGIN
			INSERT INTO #NotexistingRecipientsInDripEmail (
				IdDripMarketingWorkflow
				,IdDripMarketingWorkflowTask
				,Idcontact
				,IdLead
				,Idcampaign
				,IdAppUserContext
				,IdAppuser
				,DelayInDays
				,ScheduledDate
				)
			SELECT e.IdDripMarketingWorkflow
				,d.IdDripMarketingWorkflowTask
				,Idcontact
				,IdLead
				,Idcampaign
				,e.IdAppUserContext
				,e.IdAppuser
				,d.DelayInDays
				,d.ScheduledDate
			FROM #diffDripMarketingWorkEmail e
			JOIN #DripMarketingWorkflowTask d ON d.IdDripMarketingWorkflow = e.IdDripMarketingWorkflow
			WHERE e.RN = @MinNum
				AND d.TaskType = 10
		END

		SET @MinNum = @MinNum + 1
	END

	SELECT @MinNum = MIN(Id)
		,@MaxNum = Max(Id)
	FROM #NotexistingRecipientsInDripEmail

	WHILE @MinNum <= @MaxNum
	BEGIN
		SELECT @IdCampaign = IdCampaign
			,@IdContact = IdContact
			,@IdLead = IdLead
			,@IdDripMarketingWorkflow = IdDripMarketingWorkflow
			,@IdDripMarketingWorkflowTask = IdDripMarketingWorkflowTask
		FROM #NotexistingRecipientsInDripEmail
		WHERE Id = @MinNum

		SELECT TOP 1 @DateIdDripMarketingWorkflowTask = IdDripMarketingWorkflowTask
		FROM #DripMarketingWorkflowTask
		WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
			AND TaskType = 20
		ORDER BY Delayindays

		SET @StartDate = (
				SELECT CONVERT(DATE, DATEADD(DAY, - DAY(t.delayindays) + 1, a.StartDate)) StartDate
				FROM #CalendarEvent a
				INNER JOIN #DripMarketingWorkflowTask t ON t.IdDripMarketingWorkflowTASK = a.IdDripMarketingWorkflowTASK
				WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
					AND (
						a.IdContact = @IdContact
						OR a.IdLead = @IdLead
						)
					AND IdCampaign = @IdCampaign
					AND t.IdDripMarketingWorkflowtask = @DateIdDripMarketingWorkflowTask
				)
		SET @IsValidateDrip = (
				SELECT TOP 1 CASE 
						WHEN c.processstatus = 10
							THEN 1
						ELSE 0
						END AS PStatus
				FROM #DripMarketingWorkflowTask a
				INNER JOIN #NotexistingRecipientsInDripEmail b ON b.IdDripMarketingWorkflow = a.IdDripMarketingWorkflow
				INNER JOIN #Queue_DripEmail c ON c.IdDripMarketingWorkflowTask = a.IdDripMarketingWorkflowTask
					AND b.IdCampaign = c.IdCampaign
				WHERE a.IdDripMarketingWorkflow = @IdDripMarketingWorkflow
					AND c.IdCampaign = @IdCampaign
					AND c.IdContacts = @IdContact
					AND b.IdDripMarketingWorkflowTask = @IdDripMarketingWorkflowTask
					AND (
						b.DelayInDays < a.DelayInDays
						OR b.ScheduledDate < a.scheduleddate
						)
				ORDER BY a.DelayInDays
					,a.scheduleddate
				)

		IF 1 = ISNULL(@IsValidateDrip, 1)
		BEGIN
			INSERT INTO #ValidDripEmailOne (
				IdDripMarketingWorkflow
				,IdDripMarketingWorkflOWtask
				,IdCampaign
				,IdContact
				,IdAppusercontext
				,IdAppuser
				,DateCreated
				)
			SELECT IdDripMarketingWorkflow
				,IdDripMarketingWorkflOWtask
				,IdCampaign
				,IdContact
				,IdAppuserContext
				,IdAppuser
				,@StartDate
			FROM #NotexistingRecipientsInDripEmail
			WHERE Id = @MinNum
		END

		SET @MinNum = @MinNum + 1
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM #ValidDripEmailOne
			)
	BEGIN
		SELECT a.FixedDate
			,b.IdDripMarketingWorkflowTask
			,b.Sequence
			,b.DelayInDays
			,b.DelayUnit
			,b.DelayValue
			,b.ScheduledDate
			,b.Email_Subject
			,b.Email_Body
			,b.Email_From
			,b.Email_BCC
			,e.IdCampaign
			,e.IdContact
			,e.DateCreated
			,e.IdAppusercontext
			,e.IdAppUser
			,ROW_NUMBER() OVER (
				ORDER BY E.IdContact
				) RN
		INTO #EmailEventsFinalOne
		FROM DripMarketingWorkflow a WITH (NOLOCK)
		INNER JOIN DripMarketingWorkflowTask b WITH (NOLOCK) ON a.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
		INNER JOIN #ValidDripEmailOne e ON e.IdDripMarketingWorkflow = a.IdDripMarketingWorkflow
			AND e.IdDripMarketingWorkflowTask = b.IdDripMarketingWorkflowTask
		WHERE isnull(e.DateCreated, '') <> ''
			AND DATEPART(YY, e.DateCreated) > 2020

		/*
  ========================================================
      Add Email Queue newly added Email Task
  ========================================================
  */
		SELECT @MinNum = MIN(RN)
			,@MaxNum = MAX(RN)
		FROM #EmailEventsFinalOne

		WHILE @MinNum <= @MaxNum
		BEGIN
			DECLARE @IdAppUserContext INT

			SET @DripIdStatusGroups = ''
			SET @DripIdTagGroups = ''
			SET @DripIdLeadTypeGroups = ''
			SET @DripIdRecords = ''

			SELECT @IdAppUserContext = IdAppusercontext
				,@IdAppUser = IdAppUser
			FROM #EmailEventsFinalOne
			WHERE RN = @MinNum

			SELECT @DripAuthenticationToken = AuthenticationToken
			FROM vw_AppUser_AppUserContexts
			WHERE (
					IdAppUserContext = @IdAppUserContext
					OR IdAppUser = @IdAppUser
					)
				AND DefaultContext = 1

			SELECT @DripActivityComments = 'Template: [' + a.Email_Subject + ']'
				,@DripIdContacts = CONVERT(VARCHAR, ISNULL(a.IdContact, ''))
				,@DripSubject = a.Email_Subject
				,@DripBody = a.Email_Body
				,@DripFromAddress = ISNULL(A.Email_From, '')
				,@DripCCAddress = ''
				,@DripBCCAddress = COALESCE(@BCCAddress, a.Email_BCC, '')
				,@DripReplyToAddress = ''
				,@DripScheduledDateTime = CASE 
					WHEN A.FixedDate = 'Y'
						THEN CONVERT(DATETIME, CONVERT(VARCHAR(10), A.ScheduledDate, 126) + ' 09:00:00')
					ELSE CASE 
							WHEN CONVERT(DATE, GETDATE()) > DATEADD(D, a.DelayInDays, CONVERT(DATETIME, CONVERT(VARCHAR, a.DateCreated)))
								THEN CONVERT(DATETIME, CONVERT(VARCHAR, CONVERT(DATE, GETDATE())) + ' 09:00:00')
							ELSE DATEADD(D, a.DelayInDays, CONVERT(DATETIME, CONVERT(VARCHAR, a.DateCreated) + ' 09:00:00'))
							END
					END
				,@DripIdDripMarketingWorkflowTask = a.IdDripMarketingWorkflowTask
				,@DripIdCampaign = IdCampaign
			FROM #EmailEventsFinalOne a
			WHERE a.RN = @MinNum

			EXEC usp_Utility_PushDripCampaignQueue @IdContacts = @DripIdContacts
				,@IdStatusGroups = @DripIdStatusGroups
				,@IdTagGroups = @DripIdTagGroups
				,@IdLeadTypeGroups = @DripIdLeadTypeGroups
				,@IncludeChildrenContactsOnly = 'N'
				,@AuthenticationToken = @DripAuthenticationToken
				,@IdCampaign = @DripIdCampaign
				,@ActivityComments = @DripActivityComments
				,@Subject = @DripSubject
				,@Body = @DripBody
				,@FromAddress = @DripFromAddress
				,@CCAddress = @DripCCAddress
				,@BCCAddress = @DripBCCAddress
				,@ReplyToAddress = @DripReplyToAddress
				,@IdRecords = @DripIdRecords
				,@ScheduledDateTime = @DripScheduledDateTime
				,@IdDripMarketingWorkflowTask = @DripIdDripMarketingWorkflowTask

			SET @MinNum = @MinNum + 1
		END
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_AutoCreateNewlyAddedDripEmailForExistingRecipients]
	TO [crm]