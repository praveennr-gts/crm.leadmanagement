SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_LogECSMessage] @IdAppUserContext INT
	,@ContactEmail VARCHAR(200)
	,@Message VARCHAR(MAX)
	,@EmailSent BIT = 1
	,@ExchangeAutoSyncEnabled BIT
AS
BEGIN
	DECLARE @AgentEmail VARCHAR(200)
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)
		,@AccountHierarchy NVARCHAR(400)
		,@IdWebsite INT
		,@NewContact BIT = 0
		,@FirstName VARCHAR(50)
		,@LastName VARCHAR(50)
		,@NameWithEmail NVARCHAR(100)
		,@IsIdContactExistInCrm BIT = 0
		,@ContactNameByEmail NVARCHAR(50)

	SELECT @AgentEmail = Email
		,@IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = IdAgent
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	--------------------------------------------------------------------      
	-- TEMP LOG      
	---------------------------------------------------------------------      
	INSERT INTO dbo.Log_ECSEmail (
		AgentEmail
		,ContactEmail
		,Message
		,IdAccountGroup
		,IdAccount
		)
	VALUES (
		@AgentEmail
		,-- AgentEmail - varchar(200)      
		@ContactEmail
		,-- ContactEmail - varchar(200)      
		@Message
		,-- Message - varchar(max)      
		@IdAccountGroup
		,-- IdAccountGroup - int      
		@IdAccount -- IdAccount - int      
		)

	--------------------------------------------------------------------      
	-- TEMP VARIABLES      
	---------------------------------------------------------------------      
	DECLARE @IdContact INT
		,@IdLead INT
		,@IdLeadActivity INT
		,@MinId INT
		,@MaxId INT
		,@ContactEmailTemp VARCHAR(200)
		,@Body VARCHAR(MAX) = ''

	CREATE TABLE #IdLeadActivities (IdLeadActivity INT)

	-------------------------------------------------------------------------------      
	-- GET PRIMARY ACCOUNT      
	--------------------------------------------------------------------------------      
	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	CREATE TABLE #ContactEmails (
		OrderNo INT
		,ContactEmail VARCHAR(500)
		)

	INSERT INTO #ContactEmails
	SELECT a.Id
		,a.Value
	FROM dbo.Split(@ContactEmail, ',') a
	WHERE ISNULL(a.Value, '') <> ''
	ORDER BY a.Id

	SELECT @MinId = MIN(OrderNo)
		,@MaxId = MAX(OrderNo)
	FROM #ContactEmails

	WHILE @MinId <= @MaxId
	BEGIN
		SELECT @ContactEmailTemp = ContactEmail
		FROM #ContactEmails
		WHERE OrderNo = @MinId

		----------------------------------------------------------------------------------      
		-- GET IDCONTACT      
		-----------------------------------------------------------------------------------      
		SELECT @IdContact = a.IdContact
		FROM Contact A WITH (NOLOCK)
		INNER JOIN ContactEmails ce WITH (NOLOCK) ON a.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		WHERE A.Active = 1
			AND A.IdAccount = @IdAccount
			AND A.IdAccountGroup = @IdAccountGroup
			AND A.IdAgent = @IdAgent
			AND ce.Email = @ContactEmailTemp

		----------------------------------------------------------------------------------      
		-- GET First Name and LastName if contact Not Exist IN CRM   
		----------------------------------------------------------------------------------- 
		IF ISNULL(@IdContact, '') <> ''
			SET @IsIdContactExistInCrm = 1

		IF ISNULL(@IdContact, '') = ''
			AND @ExchangeAutoSyncEnabled = 1
			AND @IsIdContactExistInCrm = 0
		BEGIN
			SET @ContactNameByEmail = [dbo].[InitCap](CASE 
						WHEN @ContactEmailTemp LIKE '%@%'
							THEN LEFT(@ContactEmailTemp, CHARINDEX('@', @ContactEmailTemp) - 1)
						ELSE @ContactEmailTemp
						END)
			SET @FirstName = left(@ContactNameByEmail, len(@ContactNameByEmail) - CHARINDEX(' ', REVERSE(@ContactNameByEmail)))
			SET @LastName = substring(@ContactNameByEmail, len(@ContactNameByEmail) - CHARINDEX(' ', REVERSE(@ContactNameByEmail)) + 2, len(@ContactNameByEmail))
		END
		ELSE
		BEGIN
			SET @FirstName = ''
			SET @LastName = ''
		END

		SET @NameWithEmail = ISNULL(@FirstName, '') + ' ' + ISNULL(@LastName, '') + ' <' + @ContactEmailTemp + '>'
		SET @Body = 'FROM: ' + @AgentEmail + '<br/>' + 'TO: ' + @NameWithEmail + '<br/><br/>' + @Message

		IF (
				ISNULL(@IdContact, '') = ''
				AND @ExchangeAutoSyncEnabled = 1
				)
		BEGIN
			SET @NewContact = 1

			INSERT INTO Contact (
				IdAccountGroup
				,IdAccount
				,IdAgent
				,AccountHierarchy
				,IdContactStatus
				,DateCreated
				,Active
				,FirstName
				,LastName
				)
			SELECT @IdAccountGroup
				,@IdAccount
				,@IdAgent
				,@AccountHierarchy
				,10
				,GETDATE()
				,1
				,@FirstName
				,@LastName

			SELECT @IdContact = SCOPE_IDENTITY()

			INSERT INTO ContactEmails (
				IdContact
				,Email
				,[Primary]
				)
			SELECT @IdContact
				,@ContactEmailTemp
				,1

			INSERT INTO dbo.Lead (
				IdWebsite
				,IdContact
				,DateAssigned
				)
			VALUES (
				@IdWebsite
				,@IdContact
				,GETDATE()
				)
		END

		SELECT @IdLead = IdLead
		FROM LEAD WITH (NOLOCK)
		WHERE IdContact = @IdContact

		IF (@NewContact = 1)
		BEGIN
			EXEC @IdLeadActivity = usp_CRM_AppendLeadActivity @IdLead = @IdLead
				,@IdLeadContact = @IdContact
				,@ActivityType = 1
				,@IdAgent = @IdAgent
				,@IdRecord = ''
				,@Comments = 'Lead Assigned'

			INSERT INTO #IdLeadActivities (IdLeadActivity)
			VALUES (@IdLeadActivity)

			INSERT INTO ContactChangeLogs (
				IdContact
				,Action
				,IsProcessed
				,Source
				,DateCreated
				)
			SELECT @IdContact
				,'insert'
				,0
				,'EWS Contact'
				,getdate()
		END

		IF @EmailSent = 1
		BEGIN
			-----------------------------------------------------------------------------------------------      
			-- Append Email Activity and get IdLeadActivity      
			------------------------------------------------------------------------------------------------      
			EXEC @IdLeadActivity = usp_CRM_AppendLeadActivity @IdLead = @IdLead
				,@IdLeadContact = @IdContact
				,@ActivityType = 10
				,@IdAgent = @IdAgent
				,@IdRecord = ''
				,@Comments = @Body
				,@IdContact = @IdContact

			INSERT INTO #IdLeadActivities (IdLeadActivity)
			VALUES (@IdLeadActivity)
		END
		ELSE
		BEGIN
			EXEC @IdLeadActivity = usp_CRM_AppendLeadActivity @IdLead = @IdLead
				,@IdLeadContact = @IdContact
				,@ActivityType = 136
				,@IdAgent = @IdAgent
				,@IdRecord = ''
				,@Comments = @Body
				,@IdContact = @IdContact

			INSERT INTO #IdLeadActivities (IdLeadActivity)
			VALUES (@IdLeadActivity)
		END

		SELECT @IdContact = NULL
			,@NewContact = 0

		SET @MinId = @MinId + 1
	END

	---------------------------------------------------------------------------------------------      
	--GET DETAILS      
	------------------------------------------------------------------------------------------------      
	SELECT IdLeadActivity
	FROM #IdLeadActivities
END
GO

GRANT EXEC
	ON [dbo].[usp_Utility_LogECSMessage]
	TO [CRM]