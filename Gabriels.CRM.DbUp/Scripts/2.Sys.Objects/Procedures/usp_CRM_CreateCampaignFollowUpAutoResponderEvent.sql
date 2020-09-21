SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateCampaignFollowUpAutoResponderEvent') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateCampaignFollowUpAutoResponderEvent
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateCampaignFollowUpAutoResponderEvent] -- 563,562,'test','test',1630835,3319800,1,'test',10,'564-54736'
AS
BEGIN
	DECLARE @PrimaryAccount INT
		,@IdAccountGroup INT
		,@Name NVARCHAR(100)
		,@IdLead INT
		,@IdContact INT
		,@IdAgent VARCHAR(30) = NULL
		,@IdEmailTemplate INT
		,@EventName VARCHAR(500)
		,@IdEventType INT = 110
		,@Subject VARCHAR(500)
		,@Body VARCHAR(MAX)
		,@DefaultCC VARCHAR(200)
		,@DefaultBCC VARCHAR(200)
		,@ActivityComments VARCHAR(4000)
		,@IdCampaign INT
		,@AuthenticationToken VARCHAR(500)
		,@LeadSource VARCHAR(200)
		,@AccountHierarchy NVARCHAR(200)
		,@FromAddress VARCHAR(100) = 'Elliman Studio <crm@gabriels.net>'
		,@Min INT
		,@Max INT
	DECLARE @IdLog TABLE (IdLog INT)

	INSERT INTO @IdLog (IdLog)
	SELECT IdLog
	FROM Log_AutoResponder
	WHERE DATEDIFF(hour, DateSent, Getdate()) > 24
		AND ISNULL(FollowUpSentDate, '') = ''

	SELECT *
	FROM @IdLog

	SELECT @Min = Min(IdLog)
		,@Max = Max(IdLog)
	FROM @IdLog

	WHILE @Min <= @Max
	BEGIN
		SELECT @IdContact = IdContact
		FROM Log_AutoResponder
		WHERE IdLog = @Min

		SELECT @PrimaryAccount = IdAccount
			,@IdAccountGroup = IdAccountGroup
			,@Name = FirstName + ' ' + LastName
			,@IdAgent = IdAgent
			,@AccountHierarchy = a.AccountHierarchy
			,@IdLead = IdLead
		FROM Contact a
		INNER JOIN Lead b ON a.IdContact = b.IdContact
		WHERE a.IdContact = @IdContact

		--------------------------------------------
		-- Get Email Template
		--------------------------------------------
		SELECT @IdEmailTemplate = a.IdEmailTemplate
			,@EventName = b.NAME
		FROM dbo.EventTemplateAssociation a WITH (NOLOCK)
		INNER JOIN dbo.EventType b WITH (NOLOCK) ON a.IdEventType = b.IdEventType
		INNER JOIN dbo.EmailTemplate c WITH (NOLOCK) ON a.IdEmailTemplate = c.IdEmailTemplate
		WHERE a.IdEventType = @IdEventType -- New Web Lead
			AND (
				a.IdAccount = @PrimaryAccount
				OR a.IdAccount = 0
				)
			AND a.IdAccountGroup = @IdAccountGroup

		IF @IdEmailTemplate IS NOT NULL
		BEGIN
			--------------------------------------------
			-- Email Template Details
			--------------------------------------------
			SELECT @Subject = [Subject]
				,@Body = Body
				,@DefaultCC = DefaultCC
				,@DefaultBCC = DefaultBCC
			FROM dbo.EmailTemplate WITH (NOLOCK)
			WHERE IdEmailTemplate = @IdEmailTemplate

			--------------------------------------------
			-- Create Campaign
			--------------------------------------------
			INSERT INTO Campaign (
				NAME
				,IdLead
				,Active
				,DateCreated
				,CreatedBy
				,IdCampaignType
				,AccountHierarchy
				)
			VALUES (
				ISNULL('[' + @Name + '] ', '') + @EventName
				,--Name
				@IdLead
				,--IdLead
				'Y'
				,--Active
				GETDATE()
				,--DateCreated
				'CRM Auto Create'
				,--CreatedBy
				100 --IdCampaignType: New Lead Email Validation Type
				,@AccountHierarchy
				)

			SET @IdCampaign = SCOPE_IDENTITY()

			SELECT @AuthenticationToken = AuthenticationToken
			FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAgent = @IdAgent

			IF ISNULL(@AuthenticationToken, '') = ''
				SELECT @AuthenticationToken = AuthenticationToken
				FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
				WHERE (
						(
							IdAccount = @PrimaryAccount
							AND IdAccountGroup = @IdAccountGroup
							AND RecordType = 3
							)
						OR (
							IdAccount = 0
							AND IdAccountGroup = @IdAccountGroup
							AND RecordType = 4
							)
						)

			IF @IdAccountGroup = 526
				AND ISNULL(@AuthenticationToken, '') = ''
				SET @AuthenticationToken = '8C72E6D0-ED20-4701-A6C5-BC9A3D56DDDB'
			SET @ActivityComments = 'Autoresponder - ' + @EventName

			EXEC dbo.usp_Utility_PushDripCampaignQueue @IdContacts = @IdContact
				,-- varchar(max)
				@IdStatusGroups = ''
				,-- varchar(max)
				@IdTagGroups = ''
				,-- varchar(max)
				@IdLeadTypeGroups = ''
				,-- varchar(max)
				@IncludeChildrenContactsOnly = 'N'
				,-- char(1)
				@AuthenticationToken = @AuthenticationToken
				,-- varchar(500)
				@IdCampaign = @IdCampaign
				,--Identity of Campaign , -- int
				@ActivityComments = @ActivityComments
				,-- varchar(max)
				@Subject = @Subject
				,-- varchar(200)
				@Body = @Body
				,-- varchar(max)
				@CCAddress = @DefaultCC
				,-- varchar(4000)
				@BCCAddress = ''
				,@FromAddress = @FromAddress
		END

		UPDATE Log_AutoResponder
		SET FollowUpSentDate = getdate()
		WHERE idlog = @Min

		SELECT @Min = Min(IdLog)
		FROM @IdLog
		WHERE IdLog > @Min

		SET @IdContact = 0
		SET @IdEmailTemplate = ''
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_CreateCampaignFollowUpAutoResponderEvent]
	TO [crm]