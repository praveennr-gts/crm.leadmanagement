SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Project_Process_ReviewNotificationEmail] -- 148,3
	@IdTask INT
	,@IdAppUserContext INT
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRY
		BEGIN TRANSACTION

		SET XACT_ABORT ON

		DECLARE @IdAppUser INT

		SELECT @IdAppUser = IdAppUser
		FROM AppUser_Contexts
		WHERE IdAppUserContext = @IdAppUserContext

		IF NOT EXISTS (
				SELECT 1
				FROM Project_Tasks WITH (NOLOCK)
				WHERE IdTask = @IdTask
					AND (
						CreatedBy = @IdAppUser
						OR InitialAssignee = @IdAppUser
						OR dbo.udf_IsUserAuthorized(@IdAppUser, 'pmp-task-admin') = 1
						)
				)
			OR NOT EXISTS (
				SELECT 1
				FROM Project_ProcessReviewSubmission WITH (NOLOCK)
				WHERE IdTask = @IdTask
				)
			--RAISERROR ('You don''t have access to this task or add review now', 16, 1);
		BEGIN
			DECLARE @IdEmailTemplate INT
				,@IdAssignee INT
				,@Creator INT
				,@Logo VARCHAR(500)
				,@IdAccountGroup INT
				,@IdAccount INT
				,@CRM_URL VARCHAR(200)
				,@Body VARCHAR(MAX)
				,@Subject VARCHAR(500)
				,@TaskType VARCHAR(200)
				,@AssigneeName VARCHAR(100)
				,@DarkLogo VARCHAR(500)
				,@TempNewId VARCHAR(4000)
				,@MinId INT
				,@MaxId INT
				,@EmailServiceUrl VARCHAR(500)
				,@IdWebsite INT

			SELECT @IdAssignee = InitialAssignee
				,@Creator = CreatedBy
				,@TaskType = PTb.Name
			FROM dbo.Project_Tasks PTa WITH (NOLOCK)
			INNER JOIN Project_TaskTypes PTb WITH (NOLOCK) ON PTa.IdTaskType = PTb.IdProjectTaskType
			WHERE IdTask = @IdTask

			CREATE TABLE #Users (
				IdNo INT IDENTITY(1, 1)
				,IdAppUser INT
				,UserType VARCHAR(50)
				)

			INSERT INTO #Users
			SELECT @IdAssignee
				,'Assignee'
			
			UNION ALL
			
			SELECT @Creator
				,'Creator'

			SELECT @MinId = MIN(IdNo)
				,@MaxId = MAX(IdNo)
			FROM #Users

			SELECT @IdAccountGroup = IdAccountGroup
				,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
			FROM dbo.AppUser_Contexts WITH (NOLOCK)
			WHERE IdAppUser = @Creator
			
			SELECT @IdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount


			SELECT @Logo = TemplateHeaderLogo
			FROM Configuration_Feature a
			LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @IdWebsite
			WHERE a.IdAccountGroup = @IdAccountGroup
				AND (
					a.IdAccount = @IdAccount
					OR (
						a.IdAccount = 0
						AND b.IdWebsite IS NULL
						)
					)

			SET @DarkLogo = REPLACE(@Logo, '/bright/', '/dark/')

			SELECT @CRM_URL = 'http://' + WebSiteURL + '/ProjectDetail/' + CONVERT(VARCHAR, @IdTask)
			FROM dbo.Configuration_AccountGroupCRMUrlAssociation
			WHERE IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @IdAccount
					OR IdAccount = 0
					)

			SELECT @Body = body
				,@Subject = [Subject]
			FROM EmailTemplate WITH (NOLOCK)
			WHERE IdEmailTemplate = 13076

			SELECT *
			INTO #QueueEmail
			FROM Queue_Email
			WHERE 1 = 2

			SET @EmailServiceUrl = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')

			WHILE @MinId <= @MaxId
			BEGIN
				SET @TempNewId = NEWID()

				INSERT INTO Project_ProcessReviewSubmission (
					IdTask
					,ReviewEmailSentTime
					,VerificationCode
					,IdAppUser
					,TaskUserType
					)
				SELECT @IdTask
					,getdate()
					,@TempNewId
					,IdAppUser
					,UserType
				FROM #Users
				WHERE IdNo = @MinId

				SET @TempNewId = @EmailServiceUrl + '/reviewTask?verificationcode=' + @TempNewId

				INSERT INTO #QueueEmail (
					FromAddress
					,ToAddress
					,[Subject]
					,Body
					,DateCreated
					,IdSMTPConfig
					,CCAddress
					,BCCAddress
					)
				SELECT FromAddress = '"Xcelerate CRM <gts.xcelerate@gmail.com>"'
					,ToAddress = ap.email
					,[Subject] = ISNULL(@Subject, '')
					,Body = REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(@Body, '{{TemplateHeaderLogo}}', ISNULL(@Logo, '')), '{recipient_name}', ISNULL(ap.FirstName, '')), '{task type}', ISNULL(@TaskType, '')), '{link}', ISNULL(@TempNewId, '')), '{URL}', ISNULL(@CRM_URL, '')), '{{TemplateHeaderLogoDark}}', ISNULL(@DarkLogo, ''))
					,DateCreated = GETDATE()
					,IdSMTPConfig = 100
					,CCAddress = ''
					,BCCAddress = ''
				FROM dbo.[vw_AppUser_AppUserContexts] ap
				INNER JOIN #Users bp ON ap.IdAppUser = bp.IdAppUser
				WHERE bp.idappuser IN (
						SELECT IdAppUser
						FROM #Users
						WHERE IdNo = @MinId
						)

				SET @MinId = @MinId + 1
			END

			INSERT INTO dbo.Queue_Email (
				FromAddress
				,ToAddress
				,[Subject]
				,Body
				,DateCreated
				,IdSMTPConfig
				,CCAddress
				,BCCAddress
				)
			SELECT FromAddress
				,ToAddress
				,[Subject]
				,Body
				,DateCreated
				,IdSMTPConfig
				,CCAddress
				,BCCAddress
			FROM #QueueEmail
		END

		COMMIT TRANSACTION
	END TRY

	BEGIN CATCH
		ROLLBACK TRANSACTION

		DECLARE @ErrorMessage NVARCHAR(MAX);

		SELECT @ErrorMessage = ERROR_MESSAGE();

		RAISERROR (
				@ErrorMessage
				,16
				,1
				);
	END CATCH
END
GO
GRANT EXEC
	ON [dbo].usp_Project_Process_ReviewNotificationEmail
	TO [crm]
	