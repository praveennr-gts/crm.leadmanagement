SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_PendingEmailSentOut') IS NOT NULL
BEGIN
	DROP PROCEDURE usp_PendingEmailSentOut
END
GO

CREATE PROCEDURE [dbo].[usp_PendingEmailSentOut] @IdDripEmail INT
AS
BEGIN
	DECLARE @IdAppuser INT
		,@IdAccountGroup INT
		,@IdAccount INT

	CREATE TABLE #DripEmail (
		Id INT Identity(1, 1)
		,OldDripEmailId INT
		,NewDripEmailId INT
		,IdCampaign INT
		)

	SELECT @IdAppuser = IdAppuser
	FROM Queue_DripEmail
	WHERE IdDripEmail = @IdDripEmail

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
	FROM AppUser_Contexts
	WHERE Idappuser = @IdAppuser
		AND IsDefault = 1

	SELECT Idcontact
	INTO #SentContactsCount
	FROM CampaignEmail WITH (NOLOCK)
	WHERE IdDripEmail = @IdDripEmail

	CREATE TABLE #TotalContactsCount (
		Id INT Identity(1, 1)
		,Idcontact INT
		)

	INSERT INTO #TotalContactsCount (Idcontact)
	EXEC usp_CRM_GetContactsByIdDripEmail @IdDripEmail

	SELECT a.Idcontact
	INTO #PendingContactsCount
	FROM #TotalContactsCount a
	LEFT JOIN #SentContactsCount b ON a.Idcontact = b.Idcontact
	WHERE b.Idcontact IS NULL

	ALTER TABLE #PendingContactsCount ADD ID INT Identity (
		1
		,1
		)

	DECLARE @MinID INT
		,@MaxId INT
		,@Tagname VARCHAR(100)
		,@TagCount INT = 1
		,@IdTag INT
		,@MaxCount INT = 500
		,@NewDripEmail INT

	SET @MinID = 1
	SET @MaxId = (
			SELECT MAX(ID)
			FROM #PendingContactsCount
			)

	WHILE (@MinID <= @MaxId)
	BEGIN
		SET @Tagname = 'gabpvr' + CAST(@TagCount AS VARCHAR)

		--INSERT INTO Configuration_Tags(Name,IsPredefined,IdAccountgroup,IdAccount,Active,IdAppUser,Iscompany,IsRestricted,[Key],IscompanySendonly)
		SELECT @Tagname
			,0
			,@IdAccountgroup
			,@IdAccount
			,NULL
			,@IdAppuser
			,0
			,0
			,@Tagname
			,0

		SET @IdTag = SCOPE_IDENTITY()

		INSERT INTO Contacttag
		SELECT Idcontact
			,NULL
			,1
			,@IdTag
		FROM #PendingContactsCount
		WHERE Id BETWEEN @MinID
				AND @MaxCount

		INSERT INTO Queue_DripEmail (
			[IdContacts]
			,[IdStatusGroups]
			,[IdContactGroups]
			,[IdTagGroups]
			,[AuthenticationToken]
			,[IdCampaign]
			,[ActivityComments]
			,[Subject]
			,[Body]
			,[CCAddress]
			,[BCCAddress]
			,[ReplyToAddress]
			,[IdRecords]
			,[ProcessStatus]
			,[IncludeChildrenContactsOnly]
			,[ScheduledDateTime]
			,[IdLeadTypeGroups]
			,[FromAddress]
			,[IdDripMarketingWorkflowTask]
			,[DateCreated]
			,[IdEmailTemplate]
			,[IdAppUser]
			)
		SELECT ''
			,''
			,''
			,@IdTag
			,[AuthenticationToken]
			,[IdCampaign]
			,[ActivityComments]
			,[Subject]
			,[Body]
			,[CCAddress]
			,[BCCAddress]
			,[ReplyToAddress]
			,[IdRecords]
			,0
			,[IncludeChildrenContactsOnly]
			,NULL
			,''
			,[FromAddress]
			,[IdDripMarketingWorkflowTask]
			,GETDATE()
			,[IdEmailTemplate]
			,[IdAppUser]
		FROM Queue_DripEmail
		WHERE IdDripEmail = @IdDripEmail

		SET @NewDripEmail = SCOPE_IDENTITY()

		INSERT INTO #DripEmail (
			OldDripEmailId
			,NewDripEmailId
			,IdCampaign
			)
		SELECT IdDripEmail
			,@NewDripEmail
			,IdCampaign
		FROM Queue_DripEmail
		WHERE IdDripEmail = @IdDripEmail

		SET @MinID = @MinID + 500
		SET @MaxCount = @MaxCount + 500
		SET @TagCount = @TagCount + 1
	END

	UPDATE CampaignEmail
	SET IdDripEmail = b.OldDripEmailId
		,IdCampaign = b.IdCampaign
	FROM CampaignEmail a
	INNER JOIN #DripEmail b ON a.IdDripEmail = b.NewDripEmailId

	UPDATE Queue_DripEmail
	SET ProcessStatus = 1
	WHERE IdDripEmail = @IdDripEmail
END
GO

GRANT EXEC
	ON [dbo].[usp_PendingEmailSentOut]
	TO [crm]