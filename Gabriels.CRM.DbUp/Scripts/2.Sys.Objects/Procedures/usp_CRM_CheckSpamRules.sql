SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_CRM_CheckSpamRules] @IdAccountGroup INT
	,@IdAccount INT
	,@Email VARCHAR(150)
	,@IdAppuserContext INT = NULL
AS
BEGIN
	SET NOCOUNT ON

	--Purpose: Checks email against spam rules. If not spam, return 0. If spam, return 1 and add email to spam table (if not already there)      
	-------------------------------------------------------------------------------------------------------      
	-- Temporary Variables      
	-------------------------------------------------------------------------------------------------------      
	DECLARE @IdWebsite VARCHAR(500)
		,@WebsiteURL VARCHAR(500)
		,@IdSpamRule BIGINT
		,@FlagRuleMatch CHAR(1)
		,@FlagGlobalCheck CHAR(1)
		,@MaxComparisonSeconds BIGINT
		,@MessageCount INT
		,@MaxMessages INT
		,@RuleDescription VARCHAR(MAX)
		,@Interval BIGINT
		,@IdIntervalType BIGINT
		,@FlagRepeatedMessage CHAR(1)
		,@FromAddress VARCHAR(4000)
		,@ToAddress VARCHAR(4000)
		,@CCAddress VARCHAR(4000)
		,@Subject VARCHAR(200)
		,@Body VARCHAR(MAX)
		,@TempDate VARCHAR(50)
		,@TempDate1 VARCHAR(50)
		,@AccountHierarchy NVARCHAR(150)

	-------------------------------------------------------------------------------------------------------      
	-- Get AccountGroup and Primary IdAccount      
	-------------------------------------------------------------------------------------------------------      
	SELECT @IdAccount = IdAccountPrimary
		,@IdWebsite = IdWebsite
		,@WebsiteURL = WebsiteURL
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	-------------------------------------------------------------------------------------------------------      
	-- Check Client Spam Filter Type      
	-------------------------------------------------------------------------------------------------------      
	SELECT @FlagGlobalCheck = CASE IdSpamFilterType
			WHEN 2
				THEN 'Y' --Global Check      
			ELSE 'N'
			END --Local Check      
	FROM dbo.Configuration_Feature
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	-------------------------------------------------------------------------------------------------------      
	-- Get Spam Rules      
	-------------------------------------------------------------------------------------------------------      
	SELECT IdSpamRule = a.IdSpamRule
		,IdAccountGroup = a.IdAccountGroup
		,IdAccount = a.IdAccount
		,RuleName = a.RuleName
		,RuleDescription = a.RuleDescription
		,MaxMessages = a.MaxMessages
		,Interval = a.Interval
		,IdIntervalType = a.IdIntervalType
		,FlagRepeatedMessage = a.FlagRepeatedMessage
		,IntervalName = b.IntervalName
		,SecondsPerUnit = b.SecondsPerUnit
		,ComparisonSeconds = (a.Interval + 1) * b.SecondsPerUnit --Added +1 to offset Interval "0"      
	INTO #SpamRules
	FROM dbo.Configuration_SpamRules a
	INNER JOIN dbo.IntervalType b ON a.IdIntervalType = b.IdIntervalType
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount
		AND a.Active = 'Y'

	-------------------------------------------------------------------------------------------------------      
	-- No Email      
	-------------------------------------------------------------------------------------------------------      
	IF ISNULL(@Email, '') = ''
	BEGIN
		RETURN 0 --Email is not spammer      
	END

	-------------------------------------------------------------------------------------------------------      
	-- Check For Existing Blocked Email Within Client      
	-------------------------------------------------------------------------------------------------------      
	IF EXISTS (
			SELECT *
			FROM dbo.SpamEmails
			WHERE Email = @Email
				AND IsSpam = 1
				AND (
					IdAppuserContext = @IdAppuserContext
					OR AccountHierarchy LIKE @AccountHierarchy + '%'
					)
			)
	BEGIN
		SELECT 1 --Email is spammer
	END
	ELSE
	BEGIN
		SELECT 0
	END

	-------------------------------------------------------------------------------------------------------      
	-- Check For Existing Blocked Email Globally - Email Would Have Triggered Local Rule      
	-------------------------------------------------------------------------------------------------------      
	--NOTE: Per Brian, at this stage, if an email is blocked for ANY reason at all by ANY client, it will automatically be blocked      
	--  by a client that has global spam checking enabled. This step basically just checks whether an email would also have      
	--  triggered the rule locally for informational purposes or possible refinements of future business rules.      
	IF @FlagGlobalCheck = 'Y'
	BEGIN
		--Reset to 0 for processing      
		SET @IdSpamRule = 0

		--Get first spam rule      
		SELECT @IdSpamRule = MIN(IdSpamRule)
		FROM #SpamRules

		--Go through each spam rule      
		WHILE @IdSpamRule > 0
		BEGIN
			--Check 1: Current client's rule disregards message repetition, so setting in other client's rule doesn't matter      
			--   OR both current and other client regards message repition      
			--Check 2: Time interval of the other client's rule is equal or shorter than current client's rule      
			--Check 3: Message threshold of other client's rule is equal to or greater than current client's rule      
			--Default no match      
			SET @FlagRuleMatch = 'N'
				--Check if email was blocked as a result of any similar rules of other clients      
				;

			WITH #MatchedRules
			AS (
				SELECT MaxMessages = b.MaxMessages
					,FlagRepeatedMessage = b.FlagRepeatedMessage
					,ComparisonSeconds = (b.Interval + 1) * c.SecondsPerUnit
				FROM dbo.SpamEmails a
				INNER JOIN dbo.Configuration_SpamRules b ON a.IdAccountGroup = b.IdAccountGroup
					AND a.IdAccount = b.IdAccount
					AND a.IdSpamRule = b.IdSpamRule
				INNER JOIN dbo.IntervalType c ON b.IdIntervalType = c.IdIntervalType
				WHERE NOT (
						a.IdAccountGroup = @IdAccountGroup
						AND a.IdAccount = @IdAccount
						)
					AND a.Email = @Email
					AND b.Active = 'Y'
				)
			SELECT @FlagRuleMatch = 'Y'
				,@RuleDescription = a.RuleDescription
			FROM #SpamRules a
			INNER JOIN #MatchedRules b ON (
					a.FlagRepeatedMessage = 'N'
					OR a.FlagRepeatedMessage = b.FlagRepeatedMessage
					) --Check 1      
				AND a.ComparisonSeconds >= b.ComparisonSeconds --Check 2      
				AND a.MaxMessages <= b.MaxMessages --Check 3      
			WHERE a.IdSpamRule = @IdSpamRule

			--Match occurred      
			IF @FlagRuleMatch = 'Y'
			BEGIN
				--Add email as spammer      
				INSERT INTO dbo.SpamEmails (
					IdAccountGroup
					,IdAccount
					,Email
					,[DateTime]
					,IdSpamRule
					,Comments
					,AccountHierarchy
					,IdAppUserContext
					,IsSpam
					)
				SELECT IdAccountGroup = @IdAccountGroup
					,IdAccount = @IdAccount
					,Email = @Email
					,[DateTime] = GETDATE()
					,IdSpamRule = @IdSpamRule
					,Comments = 'Previously detected by other clients - ' + @RuleDescription
					,AccountHierarchy = @AccountHierarchy
					,IdAppUserContext = @IdAppuserContext
					,IsSpam = 1

				RETURN 1 --Email is spammer      
			END

			--Nothing matched, so get next spam rule      
			SELECT @IdSpamRule = MIN(IdSpamRule)
			FROM #SpamRules
			WHERE IdSpamRule > @IdSpamRule
		END
	END

	-------------------------------------------------------------------------------------------------------      
	-- Check For Existing Blocked Email Globally - Email Wouldn't Have Triggered Local Rule      
	-------------------------------------------------------------------------------------------------------      
	IF @FlagGlobalCheck = 'Y'
		AND EXISTS (
			SELECT *
			FROM dbo.SpamEmails
			WHERE Email = @Email
			)
	BEGIN
		RETURN 1 --Email is spammer      
	END

	-------------------------------------------------------------------------------------------------------      
	-- No Existing Blocks, Prepare Checks Against Live Data      
	-------------------------------------------------------------------------------------------------------      
	--What's the max interval length (plus a bit more) in seconds?      
	SELECT @MaxComparisonSeconds = MAX(ComparisonSeconds)
	FROM #SpamRules

	---------------------------------------------------------------------------------------------------------      
	---- Identify All Relevant Messages Within Comparison Range      
	---------------------------------------------------------------------------------------------------------      
	--CREATE TABLE #SentMessages([Message] VARCHAR(MAX), DateCreated DATETIME)    
	--INSERT INTO #SentMessages    
	--SELECT      
	-- [Message]  = c.[Message],      
	-- DateCreated  =  CONVERT(VARCHAR,c.DateCreated,121)      
	----INTO #SentMessages      
	--FROM dbo.Contact a      
	-- INNER JOIN dbo.Lead b      
	--  ON a.IdContact = b.IdContact      
	-- INNER JOIN dbo.LeadRecordAssociation c      
	--  ON b.IdLead = c.IdLead      
	--WHERE a.Email = @Email               --1) Email Matches      
	-- AND (@FlagGlobalCheck = 'Y'             --2) Need to check globally for a rule...      
	--   OR (a.IdAccountGroup = @IdAccountGroup      
	--    AND a.IdAccount = @IdAccount))         --  ...Or just messages for this specific client      
	-- AND ABS(CONVERT(BIGINT,DATEDIFF(SECOND,c.DateCreated,GETDATE()))) <= @MaxComparisonSeconds--3) Message sent within max interval of rules      
	-----------------------------------------------------------------------------------------    
	SELECT DateCreated = CONVERT(VARCHAR(50), c.DateCreated, 121)
	INTO #SentMessages1
	FROM dbo.Contact a
	INNER JOIN dbo.Lead b ON a.IdContact = b.IdContact
	INNER JOIN dbo.LeadRecordAssociation c ON b.IdLead = c.IdLead
	WHERE a.Email = @Email
		AND (
			a.IdAccountGroup = @IdAccountGroup
			AND a.IdAccount = @IdAccount
			)

	SELECT @TempDate = DateCreated
	FROM #SentMessages1

	SELECT @TempDate1 = ABS(CONVERT(BIGINT, DATEDIFF(SECOND, @TempDate, GETDATE())))

	-------------------------------------------------------------------------------------------------------      
	-- Identify All Relevant Messages Within Comparison Range      
	-------------------------------------------------------------------------------------------------------      
	SELECT [Message] = c.[Message]
		,DateCreated = CONVERT(VARCHAR(50), c.DateCreated, 121)
	INTO #SentMessages
	FROM dbo.Contact a
	INNER JOIN dbo.Lead b ON a.IdContact = b.IdContact
	INNER JOIN dbo.LeadRecordAssociation c ON b.IdLead = c.IdLead
	WHERE a.Email = @Email --1) Email Matches      
		AND (
			@FlagGlobalCheck = 'Y' --2) Need to check globally for a rule...      
			OR (
				a.IdAccountGroup = @IdAccountGroup
				AND a.IdAccount = @IdAccount
				)
			) --  ...Or just messages for this specific client      
		AND @TempDate1 <= @MaxComparisonSeconds --3) Message sent within max interval of rules      

	-------------------------------------------------------------------------------------------------------      
	-- Check Against Each Spam Rule      
	-------------------------------------------------------------------------------------------------------      
	--Reset to 0 for processing      
	SET @IdSpamRule = 0

	--Get first spam rule      
	SELECT @IdSpamRule = MIN(IdSpamRule)
	FROM #SpamRules

	--Go through each spam rule      
	WHILE @IdSpamRule > 0
	BEGIN
		--Default no match      
		SET @FlagRuleMatch = 'N'
		--Default no messages      
		SET @MessageCount = 0

		--Get spam rule details      
		SELECT @RuleDescription = RuleDescription
			,@MaxMessages = MaxMessages
			,@Interval = Interval
			,@IdIntervalType = IdIntervalType
			,@FlagRepeatedMessage = FlagRepeatedMessage
		FROM #SpamRules
		WHERE IdSpamRule = @IdSpamRule

		--Check number of messages sent within time interval (messages must be all the same)      
		IF @FlagRepeatedMessage = 'Y'
		BEGIN
				;

			WITH #DuplicatedMessages
			AS (
				SELECT [Message]
					,Num = COUNT(*)
				FROM #SentMessages
				WHERE ABS(CONVERT(BIGINT, @Interval)) >= (
						CASE @IdIntervalType
							WHEN 1
								THEN ABS(CONVERT(BIGINT, DATEDIFF(SECOND, DateCreated, GETDATE())))
							WHEN 2
								THEN ABS(CONVERT(BIGINT, DATEDIFF(MINUTE, DateCreated, GETDATE())))
							WHEN 3
								THEN ABS(CONVERT(BIGINT, DATEDIFF(HOUR, DateCreated, GETDATE())))
							WHEN 4
								THEN ABS(CONVERT(BIGINT, DATEDIFF(DAY, DateCreated, GETDATE())))
							WHEN 5
								THEN ABS(CONVERT(BIGINT, DATEDIFF(WEEK, DateCreated, GETDATE())))
							WHEN 6
								THEN ABS(CONVERT(BIGINT, DATEDIFF(MONTH, DateCreated, GETDATE())))
							WHEN 7
								THEN ABS(CONVERT(BIGINT, DATEDIFF(YEAR, DateCreated, GETDATE())))
							ELSE - 1
							END
						)
				GROUP BY [Message]
				)
			SELECT @MessageCount = MAX(Num)
			FROM #DuplicatedMessages
		END
				--Check number of messages sent within time interval (messages can be all different)      
		ELSE
		BEGIN
			SELECT @MessageCount = COUNT(*)
			FROM #SentMessages
			WHERE @Interval >= (
					CASE @IdIntervalType
						WHEN 1
							THEN ABS(CONVERT(BIGINT, DATEDIFF(SECOND, DateCreated, GETDATE())))
						WHEN 2
							THEN ABS(CONVERT(BIGINT, DATEDIFF(MINUTE, DateCreated, GETDATE())))
						WHEN 3
							THEN ABS(CONVERT(BIGINT, DATEDIFF(HOUR, DateCreated, GETDATE())))
						WHEN 4
							THEN ABS(CONVERT(BIGINT, DATEDIFF(DAY, DateCreated, GETDATE())))
						WHEN 5
							THEN ABS(CONVERT(BIGINT, DATEDIFF(WEEK, DateCreated, GETDATE())))
						WHEN 6
							THEN ABS(CONVERT(BIGINT, DATEDIFF(MONTH, DateCreated, GETDATE())))
						WHEN 7
							THEN ABS(CONVERT(BIGINT, DATEDIFF(YEAR, DateCreated, GETDATE())))
						ELSE - 1
						END
					)
		END

		--Did sender already reach max messages? If yes, this new one is over the threshold!      
		IF @MessageCount >= @MaxMessages
		BEGIN
			SET @FlagRuleMatch = 'Y'
		END

		--Match occurred      
		IF @FlagRuleMatch = 'Y'
		BEGIN
			--Add email as spammer      
			INSERT INTO dbo.SpamEmails (
				IdAccountGroup
				,IdAccount
				,Email
				,[DateTime]
				,IdSpamRule
				,Comments
				,AccountHierarchy
				,IdAppUserContext
				,IsSpam
				)
			SELECT IdAccountGroup = @IdAccountGroup
				,IdAccount = @IdAccount
				,Email = @Email
				,[DateTime] = GETDATE()
				,IdSpamRule = @IdSpamRule
				,Comments = @RuleDescription
				,AccountHierarchy = @AccountHierarchy
				,IdAppUserContext = @IdAppuserContext
				,IsSpam = 1

			--Create notification email to CRM team that new spammer is detected      
			SET @FromAddress = ISNULL(dbo.udf_CRM_GetEnvironmentVariable('InternalEmailAlertSender'), 'crm@gabriels.net')
			SET @ToAddress = ISNULL(dbo.udf_CRM_GetEnvironmentVariable('InternalEmailAlertRecipients'), 'praveen@gabriels.net')
			SET @CCAddress = ''
			SET @Subject = '[' + DB_NAME() + '] New Spam Email Detected!'
			SET @Body = 'A new spam email is added to the filters:<br/><br/>' + 'IdAccountGroup = ' + CONVERT(VARCHAR, @IdAccountGroup) + '<br/>' + 'IdAccount = ' + CONVERT(VARCHAR, @IdAccount) + '<br/>' + 'IdWebsite = ' + CONVERT(VARCHAR, @IdWebsite) + '<br/>' + 'Website URL = ' + CONVERT(VARCHAR, @WebsiteURL) + '<br/>' + 'Email = ' + @Email + '<br/>' + 'Rule Triggered = ' + @RuleDescription + '<br/>'

			--Add notification email to queue      
			INSERT INTO Queue_Email (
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
				)
			SELECT FromAddress = @FromAddress
				,ReplyToAddress = ''
				,ToAddress = @ToAddress
				,CCAddress = @CCAddress
				,BCCAddress = ''
				,[Subject] = @Subject
				,Body = @Body
				,Headers = ''
				,Attachments = ''
				,DateCreated = GETDATE()

			RETURN 1 --Email is spammer      
		END

		--Nothing matched, so get next spam rule      
		SELECT @IdSpamRule = MIN(IdSpamRule)
		FROM #SpamRules
		WHERE IdSpamRule > @IdSpamRule
	END

	SET NOCOUNT OFF

	RETURN 0 --Email is not spammer      
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_CheckSpamRules]
	TO [CRM]