SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROC usp_AutoCreateCalendarEventsForExistingRecipients
AS
BEGIN
	DECLARE @IdLead INT
		,@ContactName VARCHAR(500)
		,@CalIdCampaign INT
		,@CalIdAccountGroup INT
		,@CalIdAccount INT
		,@CalIdAgent VARCHAR(200)
		,@CalIdEventType INT
		,@CalTitle VARCHAR(500)
		,@CalDescription VARCHAR(MAX)
		,@CalIsAllDay CHAR(1)
		,@CalStartDate DATETIME
		,@CalEndDate DATETIME
		,@CalIsPrivate CHAR(1)
		,@CalIdLead INT = NULL
		,@CalIdContact INT = NULL
		,@CalIdDripMarketingWorkflowTask INT = NULL
		,@ContactPhone VARCHAR(100)
		,@ContactEmail VARCHAR(100)
		,@ValidDripCampaignCheck INT = 1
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
		,@CalIdAppuserContext INT

	CREATE TABLE #CalendarEvents (
		Id INT identity
		,IdDripMarketingWorkflow INT
		,IdDripMarketingWorkflOWtask INT
		,IdCampaign INT
		,IdContact INT
		,IdLead INT
		,IdAppuser INT
		,IdAppuserContext INT
		,DelayInDays INT
		,ScheduledDate DATE
		)

	CREATE TABLE #ValidCalEvent (
		Id INT identity
		,IdDripMarketingWorkflowTask INT
		,IdDripMarketingWorkflow INT
		,IdCampaign INT
		,IdContact INT
		,IdLead INT
		,IdAppusercontext INT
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
	--===========================================================
	  Checking Calendar Event OrininalCount of Drip 
	--=========================================================== 
	*/;

	WITH cte_ActualDripMarketingWorkflowTaskCalendarEventCount
	AS (
		SELECT Count(t.IdDripMarketingWorkflow) DripMarketingWorkflowTaskOriginalCount
			,t.IdDripMarketingWorkflow
		FROM #DripMarketingWorkflowTask t WITH (NOLOCK)
		INNER JOIN DripMarketingWorkflow f WITH (NOLOCK) ON f.IdDripMarketingWorkflow = t.IdDripMarketingWorkflow
		WHERE f.STATUS = 10
			AND t.TaskType = 20
			AND ISNULL(t.CalendarEvent_Title, '') <> ''
			AND 1 = CASE 
				WHEN f.FixedDate = 'Y'
					AND t.ScheduledDate > GETDATE()
					THEN 1
				WHEN ISNULL(f.FixedDate, 'N') = 'N'
					THEN 1
				END
		GROUP BY t.IdDripMarketingWorkflow
		)
		,cte_diffDripMarketingWorkflowTaskCalEvent
	AS (
		SELECT dc.IdDripMarketingWorkflow
			,dc.DripMarketingWorkflowTaskOriginalCount
			,d.IdContact
			,Count(d.IdCampaign) CalendarEventSentCount
			,cc.IdCampaign
			,IdAppuser = ISNULL(cc.IdAppuser, d.IdAppUser)
			,ISNULL(cc.IdLead, d.IdLead) IdLead
			,IdAppUserContext
		FROM #DripMarketingWorkflowTask a
		JOIN cte_ActualDripMarketingWorkflowTaskCalendarEventCount dc ON dc.IdDripMarketingWorkflow = a.IdDripMarketingWorkflow
		JOIN #CalendarEvent d ON d.IdDripMarketingWorkflowTask = a.IdDripMarketingWorkflowTask
		JOIN Campaign cc WITH (NOLOCK) ON cc.IdCampaign = d.IdCampaign
		WHERE cc.Active = 'Y'
			AND TaskType = 20
			AND ISNULL(CalendarEvent_Title, '') <> ''
			AND IdCampaignType = 50
		GROUP BY dc.DripMarketingWorkflowTaskOriginalCount
			,dc.IdDripMarketingWorkflow
			,d.IdContact
			,cc.IdCampaign
			,cc.IdAppuser
			,ISNULL(cc.IdLead, d.IdLead)
			,d.IdAppUser
			,IdAppUserContext
		HAVING COUNT(cc.IdCampaign) < DripMarketingWorkflowTaskOriginalCount
		)
	SELECT *
		,ROW_NUMBER() OVER (
			ORDER BY Idcontact
			) RN
	INTO #diffDripMarketingWorkflowTaskCalendarEvent /* Get Diff of Existing Recipients Calendar Events */
	FROM cte_diffDripMarketingWorkflowTaskCalEvent

	IF EXISTS (
			SELECT TOP 1 1
			FROM #diffDripMarketingWorkflowTaskCalendarEvent
			)
	BEGIN
		SELECT @MinNum = MIN(RN)
			,@MaxNum = MAX(RN)
		FROM #diffDripMarketingWorkflowTaskCalendarEvent

		WHILE @MinNum <= @MaxNum
		BEGIN
			SELECT @IdDripMarketingWorkflow = IdDripMarketingWorkflow
				,@IdContact = IdContact
				,@IdCampaign = IdCampaign
				,@IdLead = IdLead
			FROM #diffDripMarketingWorkflowTaskCalendarEvent
			WHERE Rn = @MinNum

			INSERT INTO #CalendarEvents (
				IdDripMarketingWorkflow
				,IdDripMarketingWorkflOWtask
				,IdCampaign
				,IdContact
				,Idlead
				,IdAppuser
				,IdAppuserContext
				,DelayInDays
				,ScheduledDate
				)
			SELECT DISTINCT @IdDripMarketingWorkflow AS IdDripMarketingWorkflow
				,a.IdDripMarketingWorkflOWtask
				,@IdCampaign AS IdCampaign
				,@IdContact AS IdContact
				,@IdLead
				,B.IdAppuser
				,B.IdAppUserContext
				,a.DelayInDays
				,a.ScheduledDate
			FROM #DripMarketingWorkflowTask a
			INNER JOIN #diffDripMarketingWorkflowTaskCalendarEvent b ON b.IdDripMarketingWorkflow = a.IdDripMarketingWorkflow
			WHERE a.IdDripMarketingWorkflowTask NOT IN (
					SELECT IdDripMarketingWorkflowTask
					FROM CalendarEvent
					WHERE (
							IdContact = @IdContact
							OR IdLead = @IdLead
							)
						AND IdCampaign = @IdCampaign
					)
				AND TaskType = 20
				AND b.RN = @MinNum

			SET @MinNum = @MinNum + 1
		END

		/*
	===================================================================
	    Get Valid Cal Event Drip
	==================================================================
	*/
		SELECT @MinNum = MIN(Id)
			,@maxNum = MAX(Id)
		FROM #CalendarEvents

		WHILE @MinNum <= @maxnum
		BEGIN
			SELECT @IdCampaign = IdCampaign
				,@IdContact = IdContact
				,@IdDripMarketingWorkflow = IdDripMarketingWorkflow
				,@IdDripMarketingWorkflowTask = IdDripMarketingWorkflowTask
			FROM #CalendarEvents
			WHERE Id = @minNum

			DECLARE @DateIdDripMarketingWorkflowTask INT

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
						INNER JOIN #DripMarketingWorkflowTask t ON t.IdDripMarketingWorkflowTask = a.IdDripMarketingWorkflowTask
						WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
							AND a.IdContact = @IdContact
							AND IdCampaign = @IdCampaign
						ORDER BY DelayInDays
						)
			END

			SET @IsValidateDrip = (
					SELECT TOP 1 CASE 
							WHEN c.processstatus = 10
								THEN 1
							ELSE 0
							END AS PStatus
					FROM #DripMarketingWorkflowTask a
					INNER JOIN #CalendarEvents b ON b.IdDripMarketingWorkflow = a.IdDripMarketingWorkflow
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
			SET @IsValidateCalEvent = (
					SELECT TOP 1 CASE 
							WHEN c.IdEventStatus = 10
								THEN 1
							ELSE 0
							END AS PStatus
					FROM #DripMarketingWorkflowTask a
					INNER JOIN #CalendarEvents b ON b.IdDripMarketingWorkflow = a.IdDripMarketingWorkflow
					INNER JOIN #CalendarEvent c ON c.IdDripMarketingWorkflowTask = a.IdDripMarketingWorkflowTask
						AND b.IdCampaign = c.IdCampaign
					WHERE a.IdDripMarketingWorkflow = @IdDripMarketingWorkflow
						AND c.IdCampaign = @IdCampaign
						AND c.IdContact = @IdContact
						AND b.IdDripMarketingWorkflowTask = @IdDripMarketingWorkflowTask
						AND (
							b.DelayInDays < a.DelayInDays
							OR b.ScheduledDate < a.scheduleddate
							)
					ORDER BY a.DelayInDays
						,a.scheduleddate
					)

			IF 1 = ISNULL(@IsValidateDrip, 1)
				AND 1 = ISNULL(@IsValidateCalEvent, 1)
			BEGIN
				INSERT INTO #ValidCalEvent (
					IdDripMarketingWorkflow
					,IdDripMarketingWorkflOWtask
					,IdCampaign
					,IdContact
					,IdLead
					,IdAppusercontext
					,DateCreated
					)
				SELECT IdDripMarketingWorkflow
					,IdDripMarketingWorkflOWtask
					,IdCampaign
					,IdContact
					,IdLead
					,IdAppuserContext
					,@StartDate
				FROM #CalendarEvents
				WHERE Id = @MinNum
			END

			SET @MinNum = @MinNum + 1
		END

		/*
	==============================================================
	          Get Newly added Calendar Events 
	==============================================================
	
	*/
		IF EXISTS (
				SELECT TOP 1 1
				FROM #ValidCalEvent
				)
		BEGIN
			SELECT a.FixedDate
				,b.IdDripMarketingWorkflowTask
				,b.Sequence
				,b.DelayInDays
				,b.DelayUnit
				,b.DelayValue
				,b.ScheduledDate
				,b.CalendarEvent_Title
				,b.CalendarEvent_Description
				,IdAppuserContext
				,IdContact
				,IdLead
				,IdCampaign
				,c.DateCreated
				,ROW_NUMBER() OVER (
					ORDER BY Idcontact
					) Rn
			INTO #CalendarEventsFinal
			FROM DripMarketingWorkflow a WITH (NOLOCK)
			INNER JOIN DripMarketingWorkflowTask b WITH (NOLOCK) ON a.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
			INNER JOIN #ValidCalEvent c ON c.IdDripMarketingWorkflOWtask = b.IdDripMarketingWorkflowTask
				AND c.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
			WHERE ISNULL(c.DateCreated, '') <> ''
				AND DATEPART(YY, c.DateCreated) > 2020

			/*
		  =========================================================================
		           Create Calendar Events for existing Recipients
		  =========================================================================		  
		  */
			SELECT @MinNum = MIN(Rn)
				,@MaxNum = MAX(Rn)
			FROM #CalendarEventsFinal

			WHILE @MinNum <= @MaxNum
			BEGIN
				SELECT @CalIdAppuserContext = IdAppuserContext
					,@IdContact = IdContact
				FROM #CalendarEventsFinal
				WHERE Rn = @MinNum

				SELECT @CalIdAccountGroup = b.IdAccountGroup
					,@CalIdAccount = b.IdAccount
					,@CalIdAgent = ISNULL(b.IdAgent, '')
					,@ContactName = ISNULL(b.FirstName, '') + ' ' + ISNULL(b.LastName, '')
					,@ContactPhone = ISNULL(cp.Phone, '')
					,@ContactEmail = ISNULL(ce.email, '')
				FROM Contact b
				LEFT JOIN ContactEmails ce WITH (NOLOCK) ON b.IdContact = ce.IdContact
					AND ce.[Primary] = 1
				LEFT JOIN ContactPhones cp WITH (NOLOCK) ON b.IdContact = cp.IdContact
					AND cp.[Primary] = 1
				WHERE b.IdContact = @IdContact

				SELECT @CalTitle = CalendarEvent_Title
					,@CalDescription = CalendarEvent_Description + ' ' + '[' + @ContactName + ' ' + @ContactPhone + ' ' + @ContactEmail + ']'
					,@CalIdEventType = 10
					,@CalIdLead = IdLead
					,@CalIdContact = IdContact
					,@CalIsAllDay = 'N'
					,@CalStartDate = CASE 
						WHEN FixedDate = 'Y'
							THEN CONVERT(DATETIME, CONVERT(VARCHAR(10), ScheduledDate, 126) + ' 09:00:00')
						ELSE CASE 
								WHEN CONVERT(DATE, GETDATE()) > DATEADD(D, DelayInDays, CONVERT(DATETIME, CONVERT(VARCHAR, DateCreated)))
									THEN CONVERT(DATETIME, CONVERT(VARCHAR, CONVERT(DATE, GETDATE())) + ' 09:00:00')
								ELSE DATEADD(D, DelayInDays, CONVERT(DATETIME, CONVERT(VARCHAR, DateCreated) + ' 09:00:00'))
								END
						END
					,@CalEndDate = CASE 
						WHEN FixedDate = 'Y'
							THEN CONVERT(DATETIME, CONVERT(VARCHAR(10), ScheduledDate, 126) + ' 09:30:00')
						ELSE CASE 
								WHEN CONVERT(DATE, GETDATE()) > DATEADD(D, DelayInDays, CONVERT(DATETIME, CONVERT(VARCHAR, DateCreated)))
									THEN CONVERT(DATETIME, CONVERT(VARCHAR, CONVERT(DATE, GETDATE())) + ' 09:30:00')
								ELSE DATEADD(D, DelayInDays, CONVERT(DATETIME, CONVERT(VARCHAR, DateCreated) + ' 09:30:00'))
								END
						END
					,@CalIsPrivate = 'N'
					,@CalIdDripMarketingWorkflowTask = IdDripMarketingWorkflowTask
					,@CalIdCampaign = IdCampaign
				FROM #CalendarEventsFinal
				WHERE Rn = @MinNum

				EXEC usp_CRM_CreateCalendarEvent @IdAccountGroup = @CalIdAccountGroup
					,@IdAccount = @CalIdAccount
					,@IdAgent = @CalIdAgent
					,@IdAppUserContext = @CalIdAppuserContext
					,@IdEventType = @CalIdEventType
					,@Title = @CalTitle
					,@Description = @CalDescription
					,@IsAllDay = @CalIsAllDay
					,@StartDate = @CalStartDate
					,@EndDate = @CalEndDate
					,@IsPrivate = @CalIsPrivate
					,@IdLead = @CalIdLead
					,@IdCampaign = @CalIdCampaign
					,@IdDripMarketingWorkflowTask = @CalIdDripMarketingWorkflowTask
					,@IdListing = ''
					,@Return = 0

				SET @MinNum = @MinNum + 1
			END
		END
	END

	/*
--=========================================================================================================================
--           Finding recipients,if not exists recipients in calendar event table for new added calendar event.
--=========================================================================================================================
*/
	CREATE TABLE #GetActiveCampgain (
		Id INT IDENTITY(1, 1)
		,IdCampaign INT
		,IdLead INT
		,IdAppUserContext INT
		,IdAppuser INT
		)

	CREATE TABLE #ValidCalEventOne (
		Id INT IDENTITY
		,IdDripMarketingWorkflowTask INT
		,IdDripMarketingWorkflow INT
		,IdCampaign INT
		,IdContact INT
		,IdAppUserContext INT
		,DateCreated DATE
		)

	CREATE TABLE #NotExistingRecipientsInCalEvent (
		Id INT IDENTITY
		,IdDripMarketingWorkflow INT
		,IdDripMarketingWorkflowTask INT
		,IdContact INT
		,Idcampaign INT
		,AuthenticationToken VARCHAR(100)
		,IdAppUserContext INT
		,DelayInDays INT
		,ScheduledDate DATE
		)

	INSERT INTO #GetActiveCampgain (
		IdCampaign
		,IdLead
		,IdAppUserContext
		)
	SELECT IdCampaign
		,IdLead
		,IdAppUserContext
	FROM Campaign WITH (NOLOCK)
	WHERE Active = 'Y'
		AND IdCampaignType = 50;

	WITH cte_ActualDripMarketingWorkflowEmailTaskCount
	AS (
		SELECT t.IdDripMarketingWorkflow
			,COUNT(t.IdDripMarketingWorkflow) AS DripMarketingWorkflowTaskOriginalCount
		FROM #DripMarketingWorkflowTask t
		INNER JOIN DripMarketingWorkflow f WITH (NOLOCK) ON f.IdDripMarketingWorkflow = t.IdDripMarketingWorkflow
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
			,d.IdContacts
			,COUNT(d.IdContacts) EmailSentCount
			,d.IdCampaign
			,d.AuthenticationToken
			,g.IdAppUserContext
		FROM #Queue_DripEmail d
		JOIN Campaign_DripMarketing c WITH (NOLOCK) ON d.IdCampaign = c.IdCampaign
		JOIN #GetActiveCampgain g ON g.IdCampaign = d.IdCampaign
		JOIN cte_ActualDripMarketingWorkflowEmailTaskCount dc ON dc.IdDripMarketingWorkflow = c.IdDripMarketingWorkflow
		WHERE d.ProcessStatus <> - 10
		GROUP BY dc.DripMarketingWorkflowTaskOriginalCount
			,c.IdDripMarketingWorkflow
			,d.IdContacts
			,d.IdCampaign
			,d.AuthenticationToken
			,g.IdAppUserContext
		)
	SELECT *
		,ROW_NUMBER() OVER (
			ORDER BY Idcontacts
			) RN
	INTO #diffDripMarketingWorkflowTaskEmail /* Get Difference of Existing Recipients Email sent task */
	FROM cte_diffDripMarketingWorkflowTaskEmail
	WHERE IdCampaign NOT IN (
			SELECT IdCampaign
			FROM CalendarEvent
			WHERE IdEventStatus = 10
				AND ISNULL(IdCampaign, '') <> ''
			)

	SELECT @MinNum = MIN(RN)
		,@MaxNum = MAX(RN)
	FROM #diffDripMarketingWorkflowTaskEmail

	WHILE @MinNum <= @MaxNum
	BEGIN
		SELECT @IdDripMarketingWorkflow = IdDripMarketingWorkflow
			,@CalIdCampaign = IdCampaign
		FROM #diffDripMarketingWorkflowTaskEmail
		WHERE RN = @MinNum

		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM #CalendarEvent c
				WHERE c.IdDripMarketingWorkflowTask IN (
						SELECT IdDripMarketingWorkflowTask
						FROM #DripMarketingWorkflowTask
						WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
							AND TaskType = 20
							AND ISNULL(CalendarEvent_Title, '') <> ''
						)
					AND IdCampaign = @CalIdCampaign
				)
		BEGIN
			INSERT INTO #NotExistingRecipientsInCalEvent (
				IdDripMarketingWorkflow
				,IdDripMarketingWorkflowTask
				,Idcontact
				,Idcampaign
				,IdAppUserContext
				,AuthenticationToken
				,DelayInDays
				,ScheduledDate
				)
			SELECT a.IdDripMarketingWorkflow
				,d.IdDripMarketingWorkflowTask
				,a.Idcontacts
				,a.Idcampaign
				,a.IdAppUserContext
				,a.AuthenticationToken
				,d.DelayInDays
				,d.ScheduledDate
			FROM #diffDripMarketingWorkflowTaskEmail a
			JOIN #DripMarketingWorkflowTask d ON d.IdDripMarketingWorkflow = a.IdDripMarketingWorkflow
			WHERE RN = @MinNum
				AND d.TaskType = 20
		END

		SET @MinNum = @MinNum + 1
	END

	/*
==========================================================
         Validating Cal Events
=========================================================
*/
	SELECT @MinNum = MIN(Id)
		,@MaxNum = Max(Id)
	FROM #NotExistingRecipientsInCalEvent

	WHILE @MinNum <= @MaxNum
	BEGIN
		SELECT @IdCampaign = IdCampaign
			,@IdContact = IdContact
			,@IdDripMarketingWorkflow = IdDripMarketingWorkflow
			,@IdDripMarketingWorkflowTask = IdDripMarketingWorkflowTask
		FROM #NotExistingRecipientsInCalEvent
		WHERE Id = @MinNum

		SET @StartDate = (
				SELECT TOP 1 CONVERT(DATE, DATEADD(DAY, - DAY(t.delayindays) + 1, a.ScheduledDateTime)) StartDate
				FROM #Queue_DripEmail a
				INNER JOIN #DripMarketingWorkflowTask t ON t.IdDripMarketingWorkflowTASK = a.IdDripMarketingWorkflowTASK
				WHERE t.IdDripMarketingWorkflow = @IdDripMarketingWorkflow
					AND a.IdContacts = @IdContact
					AND IdCampaign = @IdCampaign
				ORDER BY t.delayindays
				)
		SET @IsValidateDrip = (
				SELECT TOP 1 CASE 
						WHEN c.processstatus = 10
							THEN 1
						ELSE 0
						END AS PStatus
				FROM #DripMarketingWorkflowTask a
				INNER JOIN #NotExistingRecipientsInCalEvent b ON b.IdDripMarketingWorkflow = a.IdDripMarketingWorkflow
				JOIN #Queue_DripEmail c ON c.IdDripMarketingWorkflowTask = a.IdDripMarketingWorkflowTask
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
			INSERT INTO #ValidCalEventOne (
				IdDripMarketingWorkflow
				,IdDripMarketingWorkflOWtask
				,IdCampaign
				,IdContact
				,IdAppUserContext
				,DateCreated
				)
			SELECT IdDripMarketingWorkflow
				,IdDripMarketingWorkflOWtask
				,IdCampaign
				,IdContact
				,IdAppUserContext
				,@StartDate
			FROM #NotExistingRecipientsInCalEvent
			WHERE Id = @MinNum
		END

		SET @MinNum = @MinNum + 1
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM #ValidCalEventOne
			)
	BEGIN
		SELECT a.FixedDate
			,b.IdDripMarketingWorkflowTask
			,b.Sequence
			,b.DelayInDays
			,b.DelayUnit
			,b.DelayValue
			,b.ScheduledDate
			,b.CalendarEvent_Title
			,b.CalendarEvent_Description
			,c.IdAppuserContext
			,c.IdContact
			,c.IdCampaign
			,c.DateCreated
			,ROW_NUMBER() OVER (
				ORDER BY Idcontact
				) Rn
		INTO #CalendarEventsFinalOne
		FROM DripMarketingWorkflow a WITH (NOLOCK)
		INNER JOIN DripMarketingWorkflowTask b WITH (NOLOCK) ON a.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
		INNER JOIN #ValidCalEventOne c ON c.IdDripMarketingWorkflOWtask = b.IdDripMarketingWorkflowTask
			AND c.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
		WHERE ISNULL(c.DateCreated, '') <> ''
			AND DATEPART(YY, c.DateCreated) > 2020

		/*
		  =========================================================================
		           Create Calendar Events
		  =========================================================================		  
		  */
		SELECT @MinNum = MIN(Rn)
			,@MaxNum = MAX(Rn)
		FROM #CalendarEventsFinalOne

		WHILE @MinNum <= @MaxNum
		BEGIN
			SELECT @CalIdAppuserContext = IdAppuserContext
				,@IdContact = IdContact
			FROM #CalendarEventsFinalOne
			WHERE Rn = @MinNum

			SELECT @CalIdAccountGroup = b.IdAccountGroup
				,@CalIdAccount = b.IdAccount
				,@CalIdAgent = ISNULL(b.IdAgent, '')
				,@ContactName = ISNULL(b.FirstName, '') + ' ' + ISNULL(b.LastName, '')
				,@ContactPhone = ISNULL(cp.Phone, '')
				,@ContactEmail = ISNULL(ce.email, '')
				,@CalIdLead = l.IdLead
			FROM Contact b
			INNER JOIN dbo.Lead l WITH (NOLOCK) ON l.IdContact = b.IdContact
			LEFT JOIN ContactEmails ce WITH (NOLOCK) ON b.IdContact = ce.IdContact
				AND ce.[Primary] = 1
			LEFT JOIN ContactPhones cp WITH (NOLOCK) ON b.IdContact = cp.IdContact
				AND cp.[Primary] = 1
			WHERE b.IdContact = @IdContact

			SELECT @CalTitle = CalendarEvent_Title
				,@CalDescription = CalendarEvent_Description + ' ' + '[' + @ContactName + ' ' + @ContactPhone + ' ' + @ContactEmail + ']'
				,@CalIdEventType = 10
				,@CalIdContact = IdContact
				,@CalIsAllDay = 'N'
				,@CalStartDate = CASE 
					WHEN FixedDate = 'Y'
						THEN CONVERT(DATETIME, CONVERT(VARCHAR(10), ScheduledDate, 126) + ' 09:00:00')
					ELSE CASE 
							WHEN CONVERT(DATE, GETDATE()) > DATEADD(D, DelayInDays, CONVERT(DATETIME, CONVERT(VARCHAR, DateCreated)))
								THEN CONVERT(DATETIME, CONVERT(VARCHAR, CONVERT(DATE, GETDATE())) + ' 09:00:00')
							ELSE DATEADD(D, DelayInDays, CONVERT(DATETIME, CONVERT(VARCHAR, DateCreated) + ' 09:00:00'))
							END
					END
				,@CalEndDate = CASE 
					WHEN FixedDate = 'Y'
						THEN CONVERT(DATETIME, CONVERT(VARCHAR(10), ScheduledDate, 126) + ' 09:30:00')
					ELSE CASE 
							WHEN CONVERT(DATE, GETDATE()) > DATEADD(D, DelayInDays, CONVERT(DATETIME, CONVERT(VARCHAR, DateCreated)))
								THEN CONVERT(DATETIME, CONVERT(VARCHAR, CONVERT(DATE, GETDATE())) + ' 09:30:00')
							ELSE DATEADD(D, DelayInDays, CONVERT(DATETIME, CONVERT(VARCHAR, DateCreated) + ' 09:30:00'))
							END
					END
				,@CalIsPrivate = 'N'
				,@CalIdDripMarketingWorkflowTask = IdDripMarketingWorkflowTask
				,@CalIdCampaign = IdCampaign
			FROM #CalendarEventsFinalOne
			WHERE Rn = @MinNum

			EXEC usp_CRM_CreateCalendarEvent @IdAccountGroup = @CalIdAccountGroup
				,@IdAccount = @CalIdAccount
				,@IdAgent = @CalIdAgent
				,@IdAppUserContext = @CalIdAppuserContext
				,@IdEventType = @CalIdEventType
				,@Title = @CalTitle
				,@Description = @CalDescription
				,@IsAllDay = @CalIsAllDay
				,@StartDate = @CalStartDate
				,@EndDate = @CalEndDate
				,@IsPrivate = @CalIsPrivate
				,@IdLead = @CalIdLead
				,@IdCampaign = @CalIdCampaign
				,@IdDripMarketingWorkflowTask = @CalIdDripMarketingWorkflowTask
				,@IdListing = ''
				,@Return = 0

			SET @MinNum = @MinNum + 1
		END
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_AutoCreateCalendarEventsForExistingRecipients]
	TO [crm]