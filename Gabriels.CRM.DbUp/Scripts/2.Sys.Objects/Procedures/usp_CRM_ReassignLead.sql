SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_ReassignLead') IS NOT NULL
	DROP PROCEDURE usp_CRM_ReassignLead
GO

CREATE PROCEDURE [dbo].[usp_CRM_ReassignLead] @IdLead INT
	,@IdAgent NVARCHAR(50)
	,@Comments NVARCHAR(MAX) = NULL
	,@ActivityType INT = 1
	,--Default to Lead Assigned
	@IdNotificationType INT = 21
	,@ShouldNotifyAgentByEmail CHAR(1) = 'Y'
	,@IdAppUser INT = NULL
	,@IdContact INT = NULL
AS
BEGIN

IF @IdLead IS NULL
		SELECT @IdLead = IdLead
		FROM dbo.Lead WITH (NOLOCK)
		WHERE IdContact = @IdContact
	--11/11/15: CLM-1584 - When a Contact is updated, also updated the associated Customer's IdAgent_CSM
	-----------------------------------------------------------------
	-- Temp Variables
	-----------------------------------------------------------------
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@PrimaryAccount INT
		,@IdAgentOld VARCHAR(50)
		,@IdNotificationPreference INT
		,@IdAdminUser VARCHAR(50)
		,@IdAccountAgent INT = NULL
		,@IdWebsite INT
		,@IdAccountHierarchy NVARCHAR(200)
		,@AgentIdAccountHierarchy  NVARCHAR(200)

	---Town residential Sylvia Ang Reassignment notification
	IF @Idappuser = 4276
		SET @IdNotificationType = 26

	-----------------------------------------------------------------
	-- Get Old IdAgent
	-----------------------------------------------------------------
	SELECT @IdAccountGroup = b.IdAccountGroup
		,@IdAccount = b.IdAccount
		,@IdAgentOld = b.IdAgent
		,@IdContact = b.IdContact
	FROM dbo.Lead a WITH (NOLOCK)
	INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
	WHERE a.IdLead = @IdLead

	-----------------------------------------------------------------
	-- Get Admin IdRecord
	-----------------------------------------------------------------
	SELECT @PrimaryAccount = IdAccountPrimary
		,@IdWebsite = IdWebsite
		,@IdAccountHierarchy = AccountHierarchy
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT @IdAdminUser = IdRecord
	FROM dbo.AppUser WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @PrimaryAccount
		AND RecordType = 3

	-----------------------------------------------------------------
	-- Get SMS Notification Phone Number
	-----------------------------------------------------------------
	DECLARE @ContactMobile VARCHAR(500)

	IF @IdAgent = ''
		SELECT @ContactMobile = ISNULL(ContactMobile, '')
		FROM dbo.AppUser WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdRecord = @IdAdminUser
			AND IdNotificationPreference & 2 = 2
	ELSE
		SELECT @ContactMobile = CASE 
				WHEN IdNotificationPreference & 2 = 2
					THEN ISNULL(ContactMobile, '')
				ELSE ''
				END
		FROM dbo.AppUser WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdRecord = @IdAgent

	-----------------------------------------------------------------
	-- Reassign Leads
	-----------------------------------------------------------------
	SET @IdAgent = ISNULL(@IdAgent, '')

	SELECT @IdAccountAgent = IdAccount
		,@AgentIdAccountHierarchy = IdAccountHierarchy
	FROM dbo.Cache_Agent WITH (NOLOCK)
	WHERE IdAgent = @IdAgent
		AND IdWebsite = @IdWebsite

	IF @IdWebsite IN (
			567
			,581
			,279
			)
		UPDATE a
		SET IdAgent = @IdAgent
			,IdAccount = ISNULL(@IdAccountAgent, @IdAccount)
			,IdAccountHierarchy = ISNULL(@AgentIdAccountHierarchy, @IdAccountHierarchy)
		FROM dbo.Contact a WITH (ROWLOCK)
			,dbo.Lead b WITH (NOLOCK)
		WHERE (
				a.IdContact = b.IdContact
				OR a.IdParentContact = b.IdContact
				)
			AND b.IdLead = @IdLead
	ELSE
		UPDATE a
		SET IdAgent = @IdAgent
			,IdAccountHierarchy = ISNULL(@AgentIdAccountHierarchy, @IdAccountHierarchy)
		FROM dbo.Contact a WITH (ROWLOCK)
			,dbo.Lead b WITH (NOLOCK)
		WHERE (
				a.IdContact = b.IdContact
				OR a.IdParentContact = b.IdContact
				)
			AND b.IdLead = @IdLead

	UPDATE dbo.GTS_CustomerInfo
	SET IdAgent_CSM = @IdAgent
	WHERE IdLead = @IdLead

	EXEC usp_CRM_AppendLeadActivity @IdLead = @IdLead
		,@IdLeadContact = @IdContact
		,@ActivityType = @ActivityType
		,@IdAgent = @IdAgent
		,@IdRecord = ''
		,@Comments = @Comments
		,@IdContact = @IdContact
		,@IdAppUser = @IdAppUser

	IF ISNULL(@IdAgentOld, '') <> ISNULL(@IdAgent, '')
		OR @ShouldNotifyAgentByEmail = 'Y'
	BEGIN
		-----------------------------------------------------------------
		-- Set Notifications
		-----------------------------------------------------------------
		SELECT @IdNotificationPreference = ISNULL(IdNotificationPreference, 0)
		FROM dbo.Configuration_Feature a WITH (NOLOCK)
		INNER JOIN dbo.Contact b WITH (NOLOCK) ON (
				a.IdAccount = b.IdAccount
				OR a.IdAccount = 0
				)
			AND a.IdAccountGroup = b.IdAccountGroup
		INNER JOIN dbo.Lead c WITH (NOLOCK) ON b.IdContact = c.IdContact
		WHERE c.IdLead = @IdLead

		IF @IdNotificationPreference & 1 > 0
			AND @ShouldNotifyAgentByEmail = 'Y'
		BEGIN
			--Send Email Notification
			INSERT INTO dbo.Queue_EmailNotification (
				IdNotificationType
				,IdLead
				,IdShowingEvent
				,IdListingAgent
				,Comments
				,ProcessStatus
				)
			SELECT IdNotificationType = @IdNotificationType
				,IdLead = @IdLead
				,IdShowingEvent = NULL
				,IdListingAgent = NULL
				,Comments = @Comments
				,ProcessStatus = (
					SELECT IdEmailProcessStatus
					FROM Configuration_EmailProcessStatus
					WHERE [NAME] = 'ReadyToProcess'
					)

			DECLARE @IdNotificationEmail INT = SCOPE_IDENTITY();

			EXEC usp_CRM_Redis_AddNotification @IdNotificationEmail

			-- Send SMS Notification
			IF @ContactMobile <> ''
			BEGIN
				DECLARE @ActionUrl AS VARCHAR(2000)

				SELECT @ActionUrl = CASE 
						WHEN WebsiteUrl IS NULL
							THEN ''
						ELSE 'http://' + WebsiteUrl + '/LeadDetail/' + CONVERT(VARCHAR, @IdLead)
						END
				FROM dbo.Configuration_AccountGroupCRMUrlAssociation WITH (NOLOCK)
				WHERE IdAccountGroup = @IdAccountGroup
					AND IdAccount = @PrimaryAccount

				INSERT INTO dbo.Queue_SMSNotification (
					IdNotificationType
					,IdAccountGroup
					,IdAccount
					,ToPhoneNumbers
					,Body
					,Attachments
					,ProcessStatus
					)
				SELECT @IdNotificationType
					,-- IdNotificationType - int
					@IdAccountGroup
					,-- IdAccountGroup - int
					@IdAccount
					,-- IdAccount - int
					@ContactMobile
					,-- ToPhoneNumbers - varchar(max)
					'[New Lead] ' + ISNULL(b.Firstname,'')+' '+ISNULL(b.LastName,'') + ' / ' + b.Email + ' / ' + b.Phone
					,-- Body - varchar(max)
					@ActionUrl
					,-- Attachments - varchar(max)
					0 -- ProcessStatus - int
				FROM dbo.Lead a WITH (NOLOCK)
				INNER JOIN dbo.Contact b WITH (NOLOCK) ON b.IdContact = a.IdContact
				WHERE a.IdLead = @IdLead
			END

			--Send Mobile Notification to Agent
			INSERT INTO dbo.Queue_MobileNotification (
				IdLead
				,IdUser
				,IdMobileNotificationType
				,ProcessStatus
				,DateCreated
				)
			SELECT IdLead = @IdLead
				,IdUser = ISNULL(NULLIF(@IdAgent, ''), @IdAdminUser)
				,IdMobileNotificationType = CASE 
					WHEN ISNULL(@IdAgent, '') <> ''
						THEN 1 --Lead Assigned to Agent
					ELSE 3
					END
				,--Lead Need Manual Assignment
				ProcessStatus = 0
				,DateCreated = GETDATE()
			WHERE EXISTS (
					SELECT *
					FROM dbo.Mobile_PushNotificationRegistration WITH (NOLOCK)
					WHERE IdAccountGroup = @IdAccountGroup
						AND IdAccount = (
							CASE 
								WHEN ISNULL(@IdAgent, '') <> ''
									THEN @IdAccount
								ELSE @PrimaryAccount
								END
							)
						AND IdUser = ISNULL(NULLIF(@IdAgent, ''), @IdAdminUser)
					)
		END
	END

	-----------------------------------------------------------------
	-- Cancel Lead Routing For Manual Reassigns
	-----------------------------------------------------------------
	--Only Cancel when it's a valid Lead assignment that's not a Lead Confirmation event
	IF @IdNotificationType <> 22
		AND @ActivityType = 1
		AND ISNULL(@IdAgent, '') <> ''
	BEGIN
		EXEC usp_Utility_CancelLeadRouting @IdLead = @IdLead
			,@Comments = 'Automated Lead Routing Canceled. Agent was assigned manually.'
	END
			-----------------------------------------------------------------
			---- Update Signatures
			-------------------------------------------------------------------
			--IF (@IdAccountGroup IS NOT NULL
			--		AND @IdAccount IS NOT NULL)
			--	BEGIN
			--		--Update six related signatures (Lead + Old Agent, Lead + New Agent, Lead + No Agent
			--		--								 Contact + Old Agent, Contact + New Agent, Contact + No Agent)
			--		DECLARE @IdAccountGroupList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccountGroup)
			--													+ REPLICATE('^' + CONVERT(VARCHAR,@IdAccountGroup),5),
			--				@IdAccountList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccount)
			--												+ REPLICATE('^' + CONVERT(VARCHAR,@IdAccount),5),
			--				@IdAgentList VARCHAR(MAX) = ISNULL(@IdAgentOld,'')
			--												+ '^' + ISNULL(@IdAgent,'')
			--												+ '^'
			--												+ '^' + ISNULL(@IdAgentOld,'')
			--												+ '^' + ISNULL(@IdAgent,'')
			--												+ '^',
			--				@IdCacheTypeList VARCHAR(MAX) = '100^100^100^200^200^200',
			--				@SignatureList VARCHAR(MAX) = CONVERT(VARCHAR(100),NEWID())
			--												+ '^' + CONVERT(VARCHAR(100),NEWID())
			--												+ '^' + CONVERT(VARCHAR(100),NEWID())
			--												+ '^' + CONVERT(VARCHAR(100),NEWID())
			--												+ '^' + CONVERT(VARCHAR(100),NEWID())
			--												+ '^' + CONVERT(VARCHAR(100),NEWID())
			--		EXEC usp_Utility_UpdateCacheSignatureList
			--				@IdAccountGroupList = @IdAccountGroupList,
			--				@IdAccountList = @IdAccountList,
			--				@IdAgentList = @IdAgentList,
			--				@IdCacheTypeList = @IdCacheTypeList,
			--				@SignatureList = @SignatureList							
			--	END 
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_ReassignLead
	TO [crm]