SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ProcessCampaignEmailStatsAndActivity') IS NOT NULL
	DROP PROCEDURE usp_Utility_ProcessCampaignEmailStatsAndActivity
GO

CREATE PROCEDURE [dbo].[usp_Utility_ProcessCampaignEmailStatsAndActivity] @IdContact INT
	,@ActivityType INT
	,@IdAgent VARCHAR(30)
	,@IdRecord VARCHAR(MAX) = ''
	,@Comments VARCHAR(MAX)
	,@IdAccountGroup INT
	,@IdAccount INT
	,@IdWebsite INT
	,@IdCampaign INT
	,@DateCreated DATETIME
	,@ValidationGuid VARCHAR(500)
	,@ValidationStatus INT
	,@IdDripEmail INT
	,@ContactName VARCHAR(200) = NULL
	,@ContactEmail VARCHAR(200) = NULL
	,@ContactPhone VARCHAR(30) = NULL
	,@ContactIdAgent VARCHAR(30) = NULL
AS
BEGIN
	DECLARE @IdLeadActivity INT
		,@IdCampaignEmail INT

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
		,@ContactIdAgent
		)

	SET @IdCampaignEmail = SCOPE_IDENTITY()

	UPDATE dbo.LeadActivity
	WITH (ROWLOCK)

	SET IdCampaignEmail = @IdCampaignEmail
	WHERE IdLeadActivity = @IdLeadActivity
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessCampaignEmailStatsAndActivity
	TO [crm]