SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ProcessCampaignEmailStatsAndActivity') IS NOT NULL
	DROP PROCEDURE usp_Utility_ProcessCampaignEmailStatsAndActivity
GO

CREATE  PROCEDURE usp_Utility_ProcessCampaignEmailStatsAndActivity @CampaignEmail CampaignEmailTVP READONLY
AS
BEGIN
	DECLARE @MinId INT
		,@MaxId INT
		,@IdLeadActivity INT
		,@IdCampaignEmail INT
		,@IdContact INT
		,@ActivityType INT
		,@IdAgentDrip VARCHAR(30)
		,@IdRecord VARCHAR(max)
		,@Comments VARCHAR(max)
		,@IdAccountGroup INT
		,@IdAccount INT
		,@ValidationGuid VARCHAR(500)
		,@ValidationStatus INT
		,@ContactName VARCHAR(200)
		,@ContactEmail VARCHAR(200)
		,@ContactPhone VARCHAR(30)
		,@IdAgent VARCHAR(30)
		,@IdMessage VARCHAR(200)
		,@IdWebsite INT
		,@IdCampaign INT
		,@IdDripEmail INT

	CREATE TABLE #CampaignEmail (
		IdNo INT IDENTITY(1, 1)
		,IdContact INT
		,ActivityType INT
		,IdAgentDrip VARCHAR(30)
		,IdRecord VARCHAR(max)
		,Comments VARCHAR(max)
		,IdAccountGroup INT
		,IdAccount INT
		,ValidationGuid VARCHAR(500)
		,ValidationStatus INT
		,ContactName VARCHAR(200)
		,ContactEmail VARCHAR(200)
		,ContactPhone VARCHAR(30)
		,IdAgent VARCHAR(30)
		,IdMessage VARCHAR(200)
		,IdWebsite INT
		,IdCampaign INT
		,IdDripEmail INT
		)

	INSERT INTO #CampaignEmail
	SELECT *
	FROM @CampaignEmail

	SELECT @MinId = Min(IdNo)
		,@MaxId = Max(IdNo)
	FROM #CampaignEmail

	WHILE @MinId <= @MaxId
	BEGIN
		SELECT @IdContact = IdContact
			,@ActivityType = ActivityType
			,@IdAgentDrip = IdAgentDrip
			,@IdRecord = IdRecord
			,@Comments = Comments
			,@IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
			,@ValidationGuid = ValidationGuid
			,@ValidationStatus = ValidationStatus
			,@ContactName = ContactName
			,@ContactEmail = ContactEmail
			,@ContactPhone = ContactPhone
			,@IdAgent = IdAgent
			,@IdMessage = IdMessage
			,@IdWebsite = IdWebsite
			,@IdCampaign = IdCampaign
			,@IdDripEmail = IdDripEmail
		FROM #CampaignEmail
		WHERE IdNo = @MinId

		EXEC @IdLeadActivity = [usp_CRM_AppendLeadActivity] @IdLeadContact = @IdContact
			,@ActivityType = @ActivityType
			,@IdAgent = @IdAgent
			,@IdRecord = ''
			,@Comments = @Comments
			,@IdContact = @IdContact
			,@IdAccountGroup = @IdAccountGroup
			,@IdAccount = @IdAccount
			,@IdWebsite = @IdWebsite

		INSERT INTO dbo.CampaignEmail (
			IdCampaign
			,IdContact
			,IdRecords
			,DateCreated
			,ValidationGuid
			,ValidationStatus
			,IdDripEmail
			,ContactName
			,ContactEmail
			,ContactPhone
			,ContactIdAgent
			,IdMessage
			)
		VALUES (
			@IdCampaign
			,@IdContact
			,@IdRecord
			,GETDATE()
			,@ValidationGuid
			,0
			,@IdDripEmail
			,@ContactName
			,@ContactEmail
			,@ContactPhone
			,@IdAgent
			,@IdMessage
			)

		SET @IdCampaignEmail = SCOPE_IDENTITY()

		UPDATE dbo.LeadActivity
		WITH (ROWLOCK)

		SET IdCampaignEmail = @IdCampaignEmail
		WHERE IdLeadActivity = @IdLeadActivity
		SET @MinId = @MinId + 1
		SET @IdLeadActivity = 0
		SET @IdCampaignEmail = 0
	END
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessCampaignEmailStatsAndActivity
	TO [crm]