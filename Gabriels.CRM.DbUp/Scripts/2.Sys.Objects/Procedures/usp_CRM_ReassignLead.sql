SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_ReassignLead] @IdLead INT
	,@IdAgent NVARCHAR(50)
	,@Comments NVARCHAR(MAX) = NULL
	,@ActivityType INT = 1
	,--Default to Lead Assigned
	@IdNotificationType INT = 21
	,@ShouldNotifyAgentByEmail BIT = 1
	,@IdAppUserContext INT = NULL
	,@IdContact INT = NULL
	,@IdAppUserCityRealtyMember INT = NULL
	,@IdAppUserClearingCenterMember INT = NULL
AS
BEGIN
	IF (ISNULL(@IdAppUserCityRealtyMember, 0) <> 0)
		IF EXISTS (
				SELECT TOP 1 1
				FROM dbo.ContactSecondaryOwners
				WHERE IdContact = @IdContact
					AND IdAppUser = @IdAppUserCityRealtyMember
				)
			RETURN

	IF (ISNULL(@IdAppUserClearingCenterMember, 0) <> 0)
		IF EXISTS (
				SELECT TOP 1 1
				FROM dbo.ContactSecondaryOwners
				WHERE IdContact = @IdContact
					AND IdAppUser = @IdAppUserClearingCenterMember
				)
			RETURN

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
		,@AccountHierarchy NVARCHAR(200)
		,@AgentAccountHierarchy NVARCHAR(200)
		,@RoleName VARCHAR(100)
		,@AssignmentType VARCHAR(100)
		,@AssigneeRoleName VARCHAR(100)
		,@ClientIdWebsite INT
		,@IdTag INT
		,@IdContactStatus INT
		,@IdAppUser INT
		,@IsManager BIT = 0

	SELECT @IdAppUser = IdAppUser
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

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
		,@IdWebsite = IdWebSite
		,@ClientIdWebsite = ClientIdWebSite
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT @IdAdminUser = IdAgent
	FROM dbo.[vw_AppUser_AppUserContexts] WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @PrimaryAccount
		AND RecordType = 3

	-----------------------------------------------------------------
	-- Get SMS Notification Phone Number
	-----------------------------------------------------------------
	DECLARE @PrimaryPhone VARCHAR(500)

	IF @IdAgent = ''
		SELECT @PrimaryPhone = ISNULL(PrimaryPhone, '')
		FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAgent = @IdAdminUser
			AND IdNotificationPreference & 2 = 2
	ELSE
		SELECT @PrimaryPhone = CASE 
				WHEN IdNotificationPreference & 2 = 2
					AND ISNULL(PrimaryPhone, '') <> ''
					THEN PrimaryPhone
				WHEN IdNotificationPreference & 2 = 2
					AND ISNULL(ca.AgentPhoneMobile, '') <> ''
					THEN ca.AgentPhoneMobile
				WHEN IdNotificationPreference & 2 = 2
					AND ISNULL(ca.AgentPhonePrimary, '') <> ''
					THEN ca.AgentPhonePrimary
				ELSE ''
				END
		FROM dbo.vw_AppUser_AppUserContexts vaa WITH (NOLOCK)
		INNER JOIN Cache_Agent ca WITH (NOLOCK) ON vaa.IdAccountGroup = ca.IdAccountGroup
			AND vaa.IdAgent = ca.IdAgent
		WHERE vaa.IdAccountGroup = @IdAccountGroup
			AND vaa.IdAgent = @IdAgent
			AND DefaultContext = 1

	IF (ISNULL(@IdAppUserCityRealtyMember, 0) <> 0)
	BEGIN
		SET @IdAgent = ''

		SELECT @IdAgent = A.IdAgent
		FROM dbo.vw_AppUser_AppUserContexts A
		INNER JOIN dbo.Cache_Agent B ON A.IdAgent = B.IdAgent
		WHERE A.IdAppUser = @IdAppUserCityRealtyMember
			AND A.DefaultContext = 1

		IF @IdAgent = ''
			SET @IsManager = 1

		SELECT @PrimaryPhone = CASE 
				WHEN IdNotificationPreference & 2 = 2
					THEN ISNULL(PrimaryPhone, '')
				ELSE ''
				END
		FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAppUser = @IdAppUserCityRealtyMember
			AND DefaultContext = 1
	END

	IF (ISNULL(@IdAppUserClearingCenterMember, 0) <> 0)
	BEGIN
		SET @IdAgent = ''

		SELECT @IdAgent = A.IdAgent
		FROM dbo.vw_AppUser_AppUserContexts A
		INNER JOIN dbo.Cache_Agent B ON A.IdAgent = B.IdAgent
		WHERE A.IdAppUser = @IdAppUserClearingCenterMember
			AND A.DefaultContext = 1

		IF @IdAgent = ''
			SET @IsManager = 1

		SELECT @PrimaryPhone = CASE 
				WHEN IdNotificationPreference & 2 = 2
					THEN ISNULL(PrimaryPhone, '')
				ELSE ''
				END
		FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAppUser = @IdAppUserClearingCenterMember
			AND DefaultContext = 1
	END

	IF @IdAccountGroup = 526
	BEGIN
		SELECT @RoleName = RoleName
		FROM Roles a
		INNER JOIN AppUser_Context_Roles b ON a.IdRole = b.IdRole
		INNER JOIN AppUser_Contexts c ON b.IdAppUserContext = c.IdAppUserContext
		WHERE c.IdAgent = @IdAgent
			AND c.IdAccountGroup = @IdAccountGroup
			AND c.IsDefault = 1

		SELECT @AssigneeRoleName = RoleName
		FROM Roles a
		INNER JOIN AppUser_Context_Roles b ON a.IdRole = b.IdRole
		INNER JOIN AppUser_Contexts c ON b.IdAppUserContext = c.IdAppUserContext
		WHERE c.IdAppUserContext = @IdAppUserContext
			AND c.IdAccountGroup = @IdAccountGroup

		IF @RoleName = 'City Realty Consultant'
			AND @AssigneeRoleName = 'City Realty Manager'
			SET @AssignmentType = 'city-realty'

		IF @RoleName = 'Clearing Center Consultant'
			AND @AssigneeRoleName = 'Clearing Center Manager'
			SET @AssignmentType = 'clearing-center'

		IF (
				ISNULL(@IdAppUserCityRealtyMember, 0) <> 0
				OR ISNULL(@IdAppUserClearingCenterMember, 0) <> 0
				)
			SET @AssignmentType = 'city-realty-team'
	END

	-----------------------------------------------------------------
	-- Reassign Leads
	-----------------------------------------------------------------
	SET @IdAgent = ISNULL(@IdAgent, '')

	SELECT @IdAccountAgent = IdAccount
		,@AgentAccountHierarchy = AccountHierarchy
	FROM dbo.Cache_Agent WITH (NOLOCK)
	WHERE IdAgent = @IdAgent
		AND (
			(
				IdWebsite = @IdWebsite
				OR IdWebsite = @ClientIdWebsite
				)
			OR IdAccountGroup = @IdAccountGroup
			)

	IF (
			@IdAccountGroup = 526
			AND ISNULL(@AssignmentType, '') <> ''
			)
		OR (
			@AssigneeRoleName IN (
				'City Realty Manager'
				,'Clearing Center Manager'
				,'Clearing Center Consultant'
				,'City Realty Consultant'
				)
			AND @RoleName LIKE '%Agent%'
			)
	BEGIN
		IF ISNULL(@AssignmentType, '') = ''
			SET @AssignmentType = 'Agent'

		INSERT INTO Log_LeadRoutingLeads (
			IdLead
			,DateRouted
			,RoutingType
			,IdAppUser
			)
		SELECT @IdLead
			,Getdate()
			,@AssignmentType
			,@IdAppUser

		IF @IsManager = 1
		BEGIN
			IF (ISNULL(@IdAppUserCityRealtyMember, 0) <> 0)
			BEGIN
				EXEC [usp_Utility_StartLeadRouting] @IdLead = @IdLead
					,@Title = @IdAppUserCityRealtyMember
			END
			ELSE IF (ISNULL(@IdAppUserClearingCenterMember, 0) <> 0)
			BEGIN
				EXEC [usp_Utility_StartLeadRouting] @IdLead = @IdLead
					,@Title = @IdAppUserClearingCenterMember
			END
		END
		ELSE
			EXEC [usp_Utility_StartLeadRouting] @IdLead = @IdLead
				,@Title = @IdAgent

		IF @AssignmentType = 'Agent'
		BEGIN
			SELECT @ActivityType = ActivityType
			FROM ActivityType
			WHERE Description = 'Assigned to Broker'

			INSERT INTO LeadActivity (
				IdLead
				,ActivityType
				,IdAgent
				,DateCreated
				,IdContact
				,IdAppUser
				)
			SELECT @IdLead
				,@ActivityType
				,@IdAgent
				,GetDate()
				,@IdContact
				,@IdAppUser

			SELECT @IdTag = IdTag
			FROM Configuration_Tags
			WHERE name = 'Assigned'
				AND IsCompany = 1
				AND IdAccountGroup = @IdAccountGroup

			INSERT INTO ContactTag (
				IdContact
				,Active
				,IdTag
				)
			SELECT @IdContact
				,1
				,@IdTag

			SELECT @IdContactStatus = IdContactStatus
			FROM Configuration_ContactStatus
			WHERE Name = 'Hot'

			UPDATE Contact
			SET IdContactStatus = @IdContactStatus
			WHERE IdContact = @IdContact
		END
	END
	ELSE
	BEGIN
		IF NOT EXISTS (
				SELECT 1
				FROM Configuration_WebsitePrimaryAccount
				WHERE IdWebsite = @IdWebsite
					OR IdWebsite = @ClientIdWebsite
				)
			UPDATE a
			SET IdAgent = @IdAgent
				,IdAccount = ISNULL(@IdAccountAgent, @IdAccount)
				,AccountHierarchy = ISNULL(@AgentAccountHierarchy, @AccountHierarchy)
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
			FROM dbo.Contact a WITH (ROWLOCK)
				,dbo.Lead b WITH (NOLOCK)
			WHERE (
					a.IdContact = b.IdContact
					OR a.IdParentContact = b.IdContact
					)
				AND b.IdLead = @IdLead
	END

	UPDATE dbo.GTS_CustomerInfo
	SET IdAgent_CSM = @IdAgent
	WHERE IdLead = @IdLead

	IF ISNULL(@AssignmentType, '') = ''
		EXEC usp_CRM_AppendLeadActivity @IdLead = @IdLead
			,@IdLeadContact = @IdContact
			,@ActivityType = @ActivityType
			,@IdAgent = @IdAgent
			,@IdRecord = ''
			,@Comments = @Comments
			,@IdContact = @IdContact
			,@IdAppUser = @IdAppUser

	IF ISNULL(@IdAgentOld, '') <> ISNULL(@IdAgent, '')
		OR @ShouldNotifyAgentByEmail = 1
	BEGIN
		-----------------------------------------------------------------
		-- Set Notifications
		-----------------------------------------------------------------
		SELECT @IdNotificationPreference = ISNULL(IdNotificationPreference, 0)
		FROM dbo.Configuration_Feature a WITH (NOLOCK)
		INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		INNER JOIN dbo.Lead c WITH (NOLOCK) ON b.IdContact = c.IdContact
		LEFT JOIN Configuration_WebsitePrimaryAccount d ON d.IdWebsite = @ClientIdWebsite
	WHERE (
			a.IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](b.IdAccountGroup, b.IdAccount)
			OR (
				a.IdAccount = 0
				AND d.IdWebsite IS NULL
				)
			)
		AND c.IdLead = @IdLead

		IF @IdNotificationPreference & 1 > 0
			AND @ShouldNotifyAgentByEmail = 1
		BEGIN
			IF NOT EXISTS (
					SELECT TOP 1 1
					FROM [Configuration_UnsubscribedNotifications]
					WHERE (IdAppuser = @IdAppUser OR IdAgent = @IdAgent)
						AND IdNotificationType = @IdNotificationType
					)
			BEGIN
				--Send Email Notification
				INSERT INTO dbo.Queue_EmailNotification (
					IdNotificationType
					,IdLead
					,IdShowingEvent
					,IdListingAgent
					,Comments
					,ProcessStatus
					,IdAppuser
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
					,@IdAppUser

				DECLARE @IdNotificationEmail INT = SCOPE_IDENTITY();

				EXEC usp_CRM_Redis_AddNotification @IdNotificationEmail

				-- Send SMS Notification
				IF @PrimaryPhone <> ''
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
						@PrimaryPhone
						,-- ToPhoneNumbers - varchar(max)
						'[New Lead] ' + ISNULL(b.Firstname, '') + ' ' + ISNULL(b.LastName, '') + ' / ' + ISNULL(c.Email, '') + ' / ' + ISNULL(d.Phone, '')
						,-- Body - varchar(max)
						@ActionUrl
						,-- Attachments - varchar(max)
						0 -- ProcessStatus - int
					FROM dbo.Lead a WITH (NOLOCK)
					INNER JOIN dbo.Contact b WITH (NOLOCK) ON b.IdContact = a.IdContact
					LEFT JOIN ContactEmails c ON b.IdContact = c.IdContact
						AND c.[PRIMARY] = 1
					LEFT JOIN ContactPhones d ON b.IdContact = d.IdContact
						AND d.[PRIMARY] = 1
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
	END

	-----------------------------------------------------------------
	-- Cancel Lead Routing For Manual Reassigns
	-----------------------------------------------------------------
	--Only Cancel when it's a valid Lead assignment that's not a Lead Confirmation event
	IF @IdNotificationType <> 22
		AND @ActivityType = 1
		AND ISNULL(@IdAgent, '') <> ''
		AND ISNULL(@AssignmentType, '') = ''
	BEGIN
		EXEC usp_Utility_CancelLeadRouting @IdLead = @IdLead
			,@Comments = 'Automated Lead Routing Canceled. Agent was assigned manually.'
	END
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_ReassignLead
	TO [crm]
