SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_QueuePendingEmailsProcessing') IS NOT NULL
BEGIN
DROP PROCEDURE usp_QueuePendingEmailsProcessing
END
GO

CREATE PROCEDURE [dbo].[usp_QueuePendingEmailsProcessing]
AS
BEGIN

	SELECT * INTO #TEMP FROM Queue_DripEmail WHERE 1 =2

	INSERT INTO #TEMP
	SELECT *
	FROM Queue_DripEmail WITH (NOLOCK)
	WHERE ProcessStatus = 2 
	AND ((DateCreated BETWEEN DATEADD(HOUR, - 2, GETDATE()) AND DATEADD(HOUR, - 1, GETDATE()) AND ScheduledDateTime IS NULL)
	OR (ScheduledDateTime BETWEEN DATEADD(HOUR, - 2, GETDATE()) AND DATEADD(HOUR, - 1, GETDATE())))

	ALTER TABLE #TEMP ADD Id INT Identity(1,1)

	---------------

	DECLARE @Min INT, @Max INT, @IdAccountGroup INT, @IdAccount INT, @IdAppuser INT, @IdDripEmail INT

	SET @Min = 1

	SET @Max = (SELECT MAX(Id) FROM #TEMP)

	WHILE (@Min < = @Max)
	BEGIN

		SET @IdDripEmail = (SELECT IddripEmail FROM #TEMP WHERE Id = @Min)

		SELECT  @IdAccountGroup = IdAccountGroup,
				@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount),
				@IdAppuser = IdAppuser
		FROM dbo.vw_AppUser_AppUserContexts 
		WHERE AuthenticationToken  IN(SELECT AuthenticationToken FROM #TEMP WHERE Id = @Min) AND DefaultContext = 1

		IF OBJECT_ID('tempdb..#SentContactsCount') IS NOT NULL
		DROP TABLE #SentContactsCount

		IF OBJECT_ID('tempdb..#TotalContactsCount') IS NOT NULL
		DROP TABLE #TotalContactsCount

		IF OBJECT_ID('tempdb..#PendingContactsCount') IS NOT NULL
		DROP TABLE #PendingContactsCount

		SELECT Idcontact INTO #SentContactsCount
		FROM CampaignEmail With(nolock)
		WHERE IdDripEmail = @IdDripEmail

		CREATE TABLE #TotalContactsCount(Id INT Identity(1,1), Idcontact INT)

		INSERT INTO #TotalContactsCount(Idcontact)
		EXEC usp_CRM_GetContactsByIdDripEmail @IdDripEmail


		SELECT a.Idcontact INTO #PendingContactsCount 
		FROM #TotalContactsCount a
		LEFT JOIN #SentContactsCount b
		on a.Idcontact = b.Idcontact
		WHERE b.Idcontact is NULL

		ALTER TABLE #PendingContactsCount ADD ID INT Identity(1,1)

		------------------------------------

		DECLARE @MinID INT, @MaxId INT, @Tagname VARCHAR(100), @TagCount INT =1, @IdTag INT, @MaxCount INT = 500, @NewDripEmail INT

		SET @MinID = 1

		SET @MaxId = (SELECT MAX(ID) FROM #PendingContactsCount)

			WHILE(@MinID <= @MaxId)
			BEGIN

				SET @Tagname = 'gabpvr'+CAST(@TagCount AS VARCHAR)


				--INSERT INTO Configuration_Tags(Name,IsPredefined,IdAccountgroup,IdAccount,Active,IdAppUser,Iscompany,IsRestricted,[Key],IscompanySendonly)
				SELECT @Tagname,0,@IdAccountgroup,@IdAccount,NULL,@IdAppuser,0,0,@Tagname,0

				SET @IdTag = SCOPE_IDENTITY()

				INSERT INTO Contacttag
				SELECT Idcontact,NULL,1,@IdTag
				FROM #PendingContactsCount WHERE Id Between  @MinID AND @MaxCount

				Insert into Queue_DripEmail([IdContacts]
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
				  ,[IdAppUser])

				  SELECT '','','',@IdTag,[AuthenticationToken],[IdCampaign],[ActivityComments],[Subject],[Body],[CCAddress],[BCCAddress],[ReplyToAddress],[IdRecords],0,
							[IncludeChildrenContactsOnly],NULL,'',[FromAddress],[IdDripMarketingWorkflowTask],GETDATE(),[IdEmailTemplate],[IdAppUser]
					FROM Queue_DripEmail WHERE IdDripEmail = @IdDripEmail


					SET @NewDripEmail = SCOPE_IDENTITY()


					--drop table PendingDripEmail

		--CREATE TABLE PendingDripEmail(Id INT Identity(1,1), OldDripEmailId INT, NewDripEmailId INT, IdCampaign INT, TagName VARCHAR(500), DateCreated DATETIME, StatusProcess INT)

					Insert INTO PendingDripEmail(OldDripEmailId,NewDripEmailId,IdCampaign,TagName,DateCreated,StatusProcess)
					SELECT IdDripEmail,@NewDripEmail, IdCampaign,@Tagname, GETDATE(),2  FROM Queue_DripEmail 
					WHERE IdDripEmail = @IdDripEmail

					SET @MinID = @MinID+500

					SET @MaxCount = @MaxCount+500

					SET @TagCount = @TagCount+1

			END

		SET @Min = @Min + 1

	END

END
GO

GRANT EXEC
ON [usp_QueuePendingEmailsProcessing]
TO [crm]