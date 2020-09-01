SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GTS_Generate_QuarterlyCustomerServiceReportEmail') IS NOT NULL
	DROP PROCEDURE usp_CRM_GTS_Generate_QuarterlyCustomerServiceReportEmail
GO

CREATE PROCEDURE [dbo].[usp_CRM_GTS_Generate_QuarterlyCustomerServiceReportEmail] @IdWebsite INT
	,@Subject VARCHAR(200)
	,@Body VARCHAR(MAX)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @ClientName VARCHAR(200)
		,@IdLead INT
		,@IdAgent VARCHAR(30)
		,@IdAppUser INT
		,@IdCampaign INT
		,@IdContact INT
		,@AuthenticationToken VARCHAR(500)
		,@AgentEmail VARCHAR(50)
		,@IdAccountGroup INT
		,@IdAccount INT

	SELECT @IdLead = IdLead
	FROM GTS_CustomerInfo
	WHERE IdWebsite = @IdWebsite

	SELECT @ClientName = ISNULL(a.FirstName, '') + ' ' + ISNULL(a.LastName, '')
		,@IdAgent = a.IdAgent
		,@IdContact = a.IdContact
		,@IdAccountGroup = a.IdAccountGroup
		,@IdAccount = a.IdAccount
	FROM Contact a
	INNER JOIN Lead b ON a.IdContact = b.IdContact
	WHERE b.IdLead = @IdLead

	SELECT @IdAppUser = IdAppUser
		,@AuthenticationToken = AuthenticationToken
		,@AgentEmail = Email
	FROM AppUser
	WHERE IdRecord = @IdAgent

	INSERT INTO Campaign (
		IdCampaignType
		,NAME
		,Idlead
		,Active
		,DateCreated
		,CreatedBy
		,IdAppUser
		,IdAccountGroup
		,IdAccount
		)
	SELECT 1000
		,@ClientName + ' ' + 'Quarterly customer service report'
		,@IdLead
		,'Y'
		,getdate()
		,@IdAgent
		,@IdAppUser
		,@IdAccountGroup
		,@IdAccount

	SET @IdCampaign = SCOPE_IDENTITY()

	INSERT INTO dbo.Campaign_MassEmail (
		IdCampaign
		,PreviewEmailSubject
		,PreviewEmailHTML
		,PublicAccessToken
		)
	VALUES (
		@IdCampaign
		,-- IdCampaign - int
		@Subject
		,@Body
		,-- PreviewEmailHTML - text
		NEWID()
		)

	IF @IdContact IS NOT NULL
	BEGIN
		INSERT INTO dbo.Queue_DripEmail (
			IdContacts
			,IncludeChildrenContactsOnly
			,AuthenticationToken
			,IdCampaign
			,ActivityComments
			,[Subject]
			,Body
			,FromAddress
			,CCAddress
			,ProcessStatus
			,DateCreated
			,IdAppUser
			,ReplyToAddress
			,IdRecords
			,IdContactTypeGroups
			)
		SELECT Convert(VARCHAR, @IdContact)
			,-- IdContacts - varchar(max)
			'Y'
			,@AuthenticationToken
			,-- varchar(500)
			@IdCampaign
			,-- int
			'Quarterly customer service report email'
			,-- varchar(max)
			@Subject
			,-- varchar(200)
			@Body
			,-- varchar(max)
			'Tom Morgan <tmorgan@gabriels.net>'
			,@AgentEmail
			,-- varchar(4000)
			(
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			,GETDATE()
			,@IdAppUser
			,''
			,@IdAgent
			,''

		DECLARE @IdDripEmail INT = SCOPE_IDENTITY();

		EXEC usp_CRM_Redis_AddDripEmail @IdDripEmail
	END

	IF @IdContact IS NOT NULL
		SELECT 1 AS Result
	ELSE
		SELECT 0 AS Result
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GTS_Generate_QuarterlyCustomerServiceReportEmail
	TO [crm]