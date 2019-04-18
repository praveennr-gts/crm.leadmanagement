SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_LogECSMessage') IS NOT NULL
	DROP PROCEDURE usp_Utility_LogECSMessage
GO

CREATE PROCEDURE [dbo].[usp_Utility_LogECSMessage] @IdAppUser INT
	,@ContactEmail VARCHAR(200)
	,@Message VARCHAR(MAX)
	,@IdAccountGroup INT = NULL
	,@IdAccount INT = NULL
AS
BEGIN
	DECLARE @AgentEmail VARCHAR(200)
	SET @AgentEmail = (SELECT TOP 1 Email FROM AppUser WHERE IdAppUser = @IdAppUser)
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
	DECLARE @IdAgent VARCHAR(100)
		,@IdWebsite INT
		,@IdContact INT
		,@IdLead INT
		,@IdLeadActivity INT
		,@MinId INT
		,@MaxId INT
		,@ContactEmailTemp VARCHAR(200)
		,@Body VARCHAR(MAX) = ''

	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = IdRecord
	FROM AppUser Au WITH (NOLOCK)
	INNER JOIN AppUser_ExchangeSync Aue WITH (NOLOCK) ON Au.IdAppUser = Aue.IdAppUser
	WHERE Au.IdAppUser =  @IdAppUser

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

		SET @Body = 'FROM: ' + @AgentEmail + '<br/>' + 'TO: ' + @ContactEmailTemp + '<br/><br/>' + @Message

		----------------------------------------------------------------------------------
		-- GET IDCONTACT
		-----------------------------------------------------------------------------------
		SELECT @IdContact = ISNULL(a.IdContact, '')
		FROM Contact A WITH (NOLOCK)
		LEFT JOIN ContactEmails ce WITH (NOLOCK) ON a.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		WHERE A.IdAccount = @IdAccount
			AND A.IdAccountGroup = @IdAccountGroup
			AND A.IdAgent = @IdAgent
			AND ce.Email = @ContactEmailTemp

		SELECT @IdLead = IdLead
		FROM LEAD WITH (NOLOCK)
		WHERE IdContact = @IdContact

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

		SET @MinId = @MinId + 1
	END

	-------------------------------------------------------------------------------------------------
	-- GET DETAILS
	--------------------------------------------------------------------------------------------------
	SELECT IdLeadActivity
	FROM #IdLeadActivities
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_LogECSMessage
	TO [crm]