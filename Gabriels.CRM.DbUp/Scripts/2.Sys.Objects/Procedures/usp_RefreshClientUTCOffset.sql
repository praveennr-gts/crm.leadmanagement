SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_RefreshClientUTCOffset') IS NOT NULL
	DROP PROCEDURE usp_RefreshClientUTCOffset
GO

CREATE PROCEDURE [dbo].[usp_RefreshClientUTCOffset]
AS
BEGIN
	-----------------Update the offset time ----------------------------------------
	DECLARE @DSTStartdate DATETIME = GETDATE()
		,@DSTEnddate DATETIME = GETDATE()
		,@year INT
		,@NextYear DATETIME
		,@CurrMonth INT = MONTH(GETDATE())

	SET @year = (
			SELECT YEAR(GETDATE())
			)
	SET @DSTStartdate = CAST('3/8/' + CAST(@year AS VARCHAR(4)) AS DATETIME)
	SET @DSTStartdate = CASE 
			WHEN DATEPART(DW, @DSTStartdate) = 1
				THEN @DSTStartdate
			ELSE DATEADD(DD, 8 - DATEPART(DW, @DSTStartdate), @DSTStartdate)
			END
	SET @DSTEnddate = CAST('11/1/' + CAST(@year AS VARCHAR(4)) AS DATETIME)
	SET @DSTEnddate = CASE 
			WHEN DATEPART(DW, @DSTEnddate) = 1
				THEN @DSTEnddate
			ELSE DATEADD(DD, 8 - DATEPART(DW, @DSTEnddate), @DSTEnddate)
			END
	SET @NextYear = DATEADD(YY, 1, @DSTStartdate)

	IF (@CurrMonth = 3)
	BEGIN
		IF (CONVERT(VARCHAR(10), GETDATE(), 121) = CONVERT(VARCHAR(10), @DSTStartdate, 121))
		BEGIN
			UPDATE Configuration_Feature
			SET UTCOffSetMinutes = b.DST
			FROM Configuration_Feature a
			INNER JOIN Configuration_ClientUTCOffset b ON a.IdAccountGroup = b.Idaccountgroup
				AND a.IdAccount = b.idaccount

			DECLARE @MinId INT
				,@MaxId INT
				,@HoursDiff INT
				,@IdWebsite INT

			SET @MinId = 1
			SET @MaxId = (
					SELECT MAX(Id)
					FROM Configuration_ClientUTCOffset
					)

			WHILE (@MinId <= @MaxId)
			BEGIN
				SET @IdWebsite = (
						SELECT IdWebsite
						FROM Configuration_ClientUTCOffset
						WHERE Id = @MinId
						)
				SET @HoursDiff = (
						SELECT HoursDifference
						FROM Configuration_ClientUTCOffset
						WHERE Id = @MinId
						)

				SELECT *
				INTO #TEMP
				FROM (
					SELECT a.*
					FROM vw_AppUser_AppUserContexts a
					INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
						AND a.IdAccount = b.IdAccount
					WHERE b.IdWebsite = @IdWebsite
					) dd

				IF EXISTS (
						SELECT 1
						FROM #TEMP
						)
				BEGIN
					SELECT IdDripEmail
						,IdContacts
						,IdStatusGroups
						,IdcontactGroups
						,IdTagGroups
						,AuthenticationToken
						,IdCampaign
						,ProcessStatus
						,IdLeadtypeGroups
						,Iddripmarketingworkflowtask
						,DAtecreated
						,Idappuser
						,ScheduledDateTime
					INTO #History_Queue_DripEmail
					FROM Queue_DripEmail WITH (NOLOCK)
					WHERE ProcessStatus = 10
						AND CONVERT(VARCHAR(23), ScheduledDateTime, 121) BETWEEN CONVERT(VARCHAR(10), @DSTStartdate, 121) + ' 02:00:00.000'
							AND CONVERT(VARCHAR(10), @DSTEnddate, 121) + ' 02:00:00.000'
						AND AuthenticationToken IN (
							SELECT AuthenticationToken
							FROM #TEMP WITH (NOLOCK)
							WHERE Active = 'Y'
							)

					INSERT INTO History_Queue_DripEmail (
						IdDripEmail
						,IdContacts
						,IdStatusGroups
						,IdcontactGroups
						,IdTagGroups
						,AuthenticationToken
						,IdCampaign
						,ProcessStatus
						,IdLeadtypeGroups
						,Iddripmarketingworkflowtask
						,Datecreated
						,IdAppuser
						,ScheduledDateTime
						,ProcessDate
						)
					SELECT IdDripEmail
						,IdContacts
						,IdStatusGroups
						,IdcontactGroups
						,IdTagGroups
						,AuthenticationToken
						,IdCampaign
						,ProcessStatus
						,IdLeadtypeGroups
						,Iddripmarketingworkflowtask
						,Datecreated
						,IdAppuser
						,ScheduledDateTime
						,GETDATE()
					FROM #History_Queue_DripEmail

					UPDATE Queue_DripEmail
					SET ScheduledDateTime = DATEADD(hh, - @HoursDiff, ScheduledDateTime)
					WHERE IdDripEmail IN (
							SELECT IdDripEmail
							FROM #History_Queue_DripEmail
							WHERE ISNULL(ScheduledDateTime, '') <> ''
							)

					UPDATE Queue_DripEmail
					SET DateCreated = DATEADD(hh, - @HoursDiff, DateCreated)
					WHERE IdDripEmail IN (
							SELECT IdDripEmail
							FROM #History_Queue_DripEmail
							WHERE ISNULL(ScheduledDateTime, '') = ''
							)

					SET @MinId = @MinId + 1

					DROP TABLE #TEMP

					DROP TABLE #History_Queue_DripEmail
				END
			END
		END
	END

	IF (@CurrMonth = 11)
	BEGIN
		IF (CONVERT(VARCHAR(10), GETDATE(), 121) = CONVERT(VARCHAR(10), @DSTEnddate, 121))
		BEGIN
			UPDATE Configuration_Feature
			SET UTCOffSetMinutes = b.ST
			FROM Configuration_Feature a
			INNER JOIN Configuration_ClientUTCOffset b ON a.IdAccountGroup = b.Idaccountgroup
				AND a.IdAccount = b.idaccount

			DECLARE @MinId1 INT
				,@MaxId1 INT
				,@HoursDiff1 INT
				,@IdWebsite1 INT

			SET @MinId1 = 1
			SET @MaxId1 = (
					SELECT MAX(Id)
					FROM Configuration_ClientUTCOffset
					)

			WHILE (@MinId1 <= @MaxId1)
			BEGIN
				SET @IdWebsite1 = (
						SELECT IdWebsite
						FROM Configuration_ClientUTCOffset
						WHERE Id = @MinId
						)
				SET @HoursDiff1 = (
						SELECT HoursDifference
						FROM Configuration_ClientUTCOffset
						WHERE Id = @MinId
						)

				SELECT *
				INTO #TEMP1
				FROM (
					SELECT a.*
					FROM Appuser a
					INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
						AND a.IdAccount = b.IdAccount
					WHERE b.IdWebsite = @IdWebsite
					) dd

				IF EXISTS (
						SELECT 1
						FROM #TEMP1
						)
				BEGIN
					SELECT IdDripEmail
						,IdContacts
						,IdStatusGroups
						,IdcontactGroups
						,IdTagGroups
						,AuthenticationToken
						,IdCampaign
						,ProcessStatus
						,IdLeadtypeGroups
						,Iddripmarketingworkflowtask
						,DAtecreated
						,Idappuser
						,ScheduledDateTime
					INTO #History_Queue_DripEmail1
					FROM Queue_DripEmail WITH (NOLOCK)
					WHERE ProcessStatus = 10
						AND CONVERT(VARCHAR(23), ScheduledDateTime, 121) BETWEEN CONVERT(VARCHAR(10), @DSTEnddate, 121) + ' 02:00:00.000'
							AND CONVERT(VARCHAR(10), @NextYear, 121) + ' 02:00:00.000'
						AND AuthenticationToken IN (
							SELECT AuthenticationToken
							FROM #TEMP1 WITH (NOLOCK)
							WHERE Active = 'Y'
							)

					INSERT INTO History_Queue_DripEmail (
						IdDripEmail
						,IdContacts
						,IdStatusGroups
						,IdcontactGroups
						,IdTagGroups
						,AuthenticationToken
						,IdCampaign
						,ProcessStatus
						,IdLeadtypeGroups
						,Iddripmarketingworkflowtask
						,Datecreated
						,IdAppuser
						,ScheduledDateTime
						,ProcessDate
						)
					SELECT IdDripEmail
						,IdContacts
						,IdStatusGroups
						,IdcontactGroups
						,IdTagGroups
						,AuthenticationToken
						,IdCampaign
						,ProcessStatus
						,IdLeadtypeGroups
						,Iddripmarketingworkflowtask
						,Datecreated
						,IdAppuser
						,ScheduledDateTime
						,GETDATE()
					FROM #History_Queue_DripEmail1

					UPDATE Queue_DripEmail
					SET ScheduledDateTime = DATEADD(hh, @HoursDiff, ScheduledDateTime)
					WHERE IdDripEmail IN (
							SELECT IdDripEmail
							FROM #History_Queue_DripEmail1
							WHERE ISNULL(ScheduledDateTime, '') <> ''
							)

					UPDATE Queue_DripEmail
					SET DateCreated = DATEADD(hh, - @HoursDiff, DateCreated)
					WHERE IdDripEmail IN (
							SELECT IdDripEmail
							FROM #History_Queue_DripEmail1
							WHERE ISNULL(ScheduledDateTime, '') = ''
							)

					SET @MinId = @MinId + 1

					DROP TABLE #TEMP1

					DROP TABLE #History_Queue_DripEmail1
				END
			END
		END
	END

	----------------- Get New client ------------------------
	SELECT DISTINCT a.IdAccountGroup
		,a.IdAccount
		,a.UTCOffSetMinutes
		,C.IdWebsite
	INTO #NewClientOffsetConfig
	FROM Configuration_Feature a
	LEFT JOIN Configuration_ClientUTCOffset b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	LEFT JOIN Cache_ParentAccounts c ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	WHERE ISNULL(a.UTCOffSetMinutes, '') <> ''
		AND (
			a.IdAccountGroup NOT IN (
				525
				,546
				,558
				)
			OR (
				a.IdAccountGroup = 10
				AND a.IdAccount NOT IN (
					494
					,887
					,2619
					,3138
					,3806
					,3989
					,4246
					,5240
					)
				)
			)
		AND b.IdAccount IS NULL

	IF EXISTS (
			SELECT 1
			FROM #NewClientOffsetConfig
			)
	BEGIN
		DECLARE @NewClientOffsetConfig TABLE (
			IdAccountGroup INT
			,IdAccount INT
			,UTCOffSetMinutes INT
			,IdWebsite INT
			)
		DECLARE @FromAddress VARCHAR(4000) = 'gts.xcelerate@gmail.com'
			,@ToAddress VARCHAR(4000) = 'ragul@gabriels.net,ramkumar@gabriels.net,praveen@gabriels.net,vinoth@gabriels.net,mariselvam@gabriels.net'
			,@Subject VARCHAR(200) = '"Add UTCOffset for NewClient"'
			,@Body VARCHAR(MAX) = ''

		SET @BODY = '<html><head></head><style  type="text/css">.thborder {      background:#C0C0C0;     font:bold 12px Arial;   color:black;      padding:0px 5px;      
				height:22px;      text-align:center;      border-bottom: 1px solid #000;      border-left
				: 1px solid #000;}.border{      border-top: 1px solid #000; border-right: 1px solid #000;}.borderleft{      border-bottom: 1px solid #000;      
				border-left: 1px solid #000;font:12px Arial; height:23px; padding:0px 5px}</style><body>Hi ' + 'Team' + ',<br /><br />
				Please add the UTCOffset of the below client in Configuration_ClientUTCOffset table.'
		SET @BODY = @BODY + '<table border="0" cellspacing="0" cellpadding="0"  style="font-size:14pt"><tr><td></td></tr></table>
				<br>' + '<table border="0"   cellspacing="0" cellpadding="0" class="border">' + '<tr><th class="thborder">IdAccountGroup</th><th class="thborder">IdAccount</th><th class="thborder">UTCOffSetMinutes</th><th class="thborder">IdWebsite</th>'

		INSERT INTO @NewClientOffsetConfig
		SELECT IdAccountGroup
			,IdAccount
			,UTCOffSetMinutes
			,IdWebsite
		FROM #NewClientOffsetConfig

		SELECT @Body = @Body + '<tr ' + 'bgcolor=white' + '><td class="borderleft">' + CAST(IdAccountGroup AS VARCHAR) + '</td><td class="borderleft">' + CAST(IdAccount AS VARCHAR) + '</td><td class="borderleft">' + CAST(UTCOffSetMinutes AS VARCHAR) + '</td><td class="borderleft">' + CAST(IdWebsite AS VARCHAR) + '</td></tr>'
		FROM @NewClientOffsetConfig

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
END
GO

GRANT EXEC
	ON [dbo].[usp_RefreshClientUTCOffset]
	TO [crm]