SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Notification_AcknowledgeLeadRouting] ---'A5F8C666-3AD6-48D3-8227-7D862B1FD036~537-aux00000838'
	@VerificationCode VARCHAR(4000)
AS
BEGIN
	--VerificationCode = [LeadRouting Verification Code] + ~ + [IdAgent] (i.e. E14D62A6-45FA-4DE5-A927-D943B580C71D~435-me279485
	----------------------------------------------------------------------------------------
	-- Temp Variables & Tables
	----------------------------------------------------------------------------------------
	DECLARE @IdLead INT
		,@IdContact INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@Host VARCHAR(200)
		,@RoutingCode VARCHAR(4000)
		,@RoutingMode INT
		,@LatestNotifiedAgent VARCHAR(50)
		,@IdAppUser INT
		,@RoutingType VARCHAR(100)
		,@RoleName VARCHAR(100)
		,@AssignmentType VARCHAR(100)
		,@UserIdAccount INT
		,@UserAccountHierarchy NVARCHAR(200)
		,@ActivityType INT
		,@NoOfRoutes INT
		,@IsManager BIT

	----------------------------------------------------------------------------------------
	-- Split VerificationCode In Components
	----------------------------------------------------------------------------------------
	--Code
	SELECT @RoutingCode = Value
	FROM dbo.Split(@VerificationCode, '~')
	WHERE Id = 1

	--IdAgent
	SELECT @IdAgent = Value
	FROM dbo.Split(@VerificationCode, '~')
	WHERE Id = 2

	SELECT @ActivityType = ActivityType
	FROM ActivityType WITH (NOLOCK)
	WHERE [Description] = 'Lead Routing Completed - Agent Acknowledged'

	----------------------------------------------------------------------------------------
	-- Validate Lead Details By Routing Code
	----------------------------------------------------------------------------------------
	SELECT @IdLead = a.IdLead
		,@RoutingMode = d.RoutingMode
		,@LatestNotifiedAgent = a.LatestNotifiedAgent
		,@IdContact = c.IdContact
		,@IdAccountGroup = c.IdAccountGroup
		,@IdAccount = c.IdAccount
		,@RoutingType = a.RoutingType
		,@NoOfRoutes = NoOfRoutes
	FROM dbo.Process_LeadRouting a
	INNER JOIN dbo.Lead b ON a.IdLead = b.IdLead
	INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
	INNER JOIN dbo.Configuration_LeadRouting d ON c.IdAccountGroup = d.IdAccountGroup
		AND (
			c.IdAccount = d.IdAccount
			OR d.IdAccount = 0
			)
	WHERE a.VerificationCode = @RoutingCode


	IF EXISTS(SELECT TOP 1 1 FROM dbo.Cache_Agent WHERE IdAgent = @IdAgent AND IdAccountGroup = @IdAccountGroup)
				SET @IsManager = 0			

				ELSE			

				SET @IsManager = 1

	IF @IdAccountGroup = 526
		AND @RoutingType IN (
			'Manager'
			,'city-realty'
			,'clearing-center'
			,'Rental'
			,'city-realty-team'
			)
	BEGIN
		IF @RoutingType = 'Manager'
			OR (
				@RoutingType = 'Rental'
				AND @NoOfRoutes = 1
				)
			OR (
				@RoutingType = 'city-realty-team'
				AND @IsManager = 1
				)
		BEGIN
			SELECT @IdAppUser = Value
			FROM dbo.Split(@VerificationCode, '~')
			WHERE Id = 2

			IF @RoutingType = 'Manager'
				OR (
					@RoutingType = 'Rental'
					AND @NoOfRoutes = 1
					)
				OR (
				@RoutingType = 'city-realty-team'
				AND @IsManager = 1
				)
				IF NOT EXISTS (
						SELECT a.Value
						FROM dbo.Split(@LatestNotifiedAgent, ',') a
						WHERE ISNULL(a.Value, '') = @IdAppUser
						)
				BEGIN
					SET @IdAgent = NULL
					SET @IdLead = NULL
				END
		END
		ELSE IF NOT EXISTS (
				SELECT a.Value
				FROM dbo.Split(@LatestNotifiedAgent, ',') a
				WHERE ISNULL(a.Value, '') = @IdAgent
				)
		BEGIN
			SET @IdAgent = NULL
			SET @IdLead = NULL
		END

		IF (@IdLead IS NOT NULL)
			AND (@IdAgent IS NOT NULL)
		BEGIN
			IF @RoutingType = 'Manager'
				OR (
					@RoutingType = 'Rental'
					AND @NoOfRoutes = 1
					)
				OR (
				@RoutingType = 'city-realty-team'
				AND @IsManager = 1
				)
			BEGIN
				SELECT @RoleName = RoleName
					,@UserIdAccount = c.IdAccount
					,@UserAccountHierarchy = c.AccountHierarchy
				FROM Roles a
				INNER JOIN AppUser_Context_Roles b ON a.IdRole = b.IdRole
				INNER JOIN AppUser_Contexts c ON b.IdAppUserContext = c.IdAppUserContext
				WHERE c.IdAppUser = @IdAppUser
					AND c.IsDefault = 1

				SET @IdAgent = NULL
			END
			ELSE
			BEGIN
				SELECT @RoleName = RoleName
					,@UserIdAccount = c.IdAccount
					,@UserAccountHierarchy = c.AccountHierarchy
					,@IdAppUser = c.IdAppUser
				FROM Roles a
				INNER JOIN AppUser_Context_Roles b ON a.IdRole = b.IdRole
				INNER JOIN AppUser_Contexts c ON b.IdAppUserContext = c.IdAppUserContext
				WHERE c.IdAgent = @IdAgent
					AND c.IdAccountGroup = @IdAccountGroup
					AND c.IsDefault = 1
			END

			IF @RoleName = 'City Realty Manager'
			BEGIN
				SET @AssignmentType = 'city-realty'

				SELECT @ActivityType = ActivityType
				FROM ActivityType WITH (NOLOCK)
				WHERE [Description] = 'Lead Routing Completed - CR Manager Acknowledged'
			END

			IF @RoleName = 'City Realty Consultant'
			BEGIN
				SET @AssignmentType = 'city-realty'

				SELECT @ActivityType = ActivityType
				FROM ActivityType WITH (NOLOCK)
				WHERE [Description] = 'Lead Routing Completed - CR Consultant Acknowledged'
			END

			IF @RoleName = 'Clearing Center Manager'
			BEGIN
				SET @AssignmentType = 'clearing-center'

				SELECT @ActivityType = ActivityType
				FROM ActivityType WITH (NOLOCK)
				WHERE [Description] = 'Lead Routing Completed - CC Manager Acknowledged'
			END

			IF @RoleName = 'Clearing Center Consultant'
			BEGIN
				SET @AssignmentType = 'clearing-center'

				SELECT @ActivityType = ActivityType
				FROM ActivityType WITH (NOLOCK)
				WHERE [Description] = 'Lead Routing Completed - CC Consultant Acknowledged'
			END

			IF ISNULL(@AssignmentType, '') <> ''
			BEGIN
				INSERT INTO ContactSecondaryOwners (
					IdContact
					,IdAppUser
					,IdAccountGroup
					,IdAccount
					,IdAgent
					,AssignmentType
					,AccountHierarchy
					,DateAssigned
					)
				SELECT @IdContact
					,@IdAppUser
					,@IdAccountGroup
					,@UserIdAccount
					,@IdAgent
					,@AssignmentType
					,@UserAccountHierarchy
					,GETDATE()
			END
			ELSE
			BEGIN
				EXEC dbo.usp_CRM_ReassignLead @IdLead = @IdLead
					,@IdAgent = @IdAgent
					,@Comments = 'Automated Lead Routing'
					,@IdNotificationType = 22 --Lead Routing Confirmation
			END

			UPDATE Contact
			SET IsAssignedThroughRouting = 1
			WHERE IdContact = @IdContact

			INSERT INTO ContactChangeLogs (
				IdContact
				,Action
				,IsProcessed
				,Source
				,DateCreated
				)
			SELECT @IdContact
				,'update'
				,0
				,'usp_Notification_AcknowledgeLeadRouting'
				,Getdate()

			----------------------------------------
			-- Archive Lead Routing
			----------------------------------------
			INSERT INTO dbo.Archive_LeadRouting (
				IdLead
				,LastActivated
				,VerificationCode
				,NotifiedAgentList
				,LatestNotifiedAgent
				,RoutingType
				,NoOfRoutes
				)
			SELECT IdLead
				,GETDATE()
				,VerificationCode
				,NotifiedAgentList
				,LatestNotifiedAgent
				,RoutingType
				,NoOfRoutes
			FROM Process_LeadRouting
			WHERE IdLead = @IdLead

			DELETE
			FROM dbo.Process_LeadRouting
			WHERE IdLead = @IdLead

			IF @RoutingType NOT IN (
					'Manager'
					,'Rental'
					,'city-realty-team'
					)
				OR (
					@RoutingType = 'Rental'
					AND @NoOfRoutes = 2
					)
				OR (
				@RoutingType = 'city-realty-team'
				AND @IsManager = 0
				)
				EXEC [usp_ProcessLeadRouting_Notification] @IdLead = @IdLead
					,@Type = 'Lead Acknowledged & Accepted'
					,@IdAgent = @IdAgent

			----------------------------------------
			-- Update Activity
			----------------------------------------
			EXEC usp_CRM_AppendLeadActivity @IdLead = @IdLead
				,@IdLeadContact = @IdContact
				,@ActivityType = @ActivityType
				,@IdAgent = @IdAgent
				,@IdRecord = ''
				,@Comments = 'Automated Lead Routing Completed.'
				,@IdContact = @IdContact
				,@IdAppUser = @IdAppUser
		END
	END
	ELSE
	BEGIN
		----------------------------------------------------------------------------------------
		-- Validate Agent
		----------------------------------------------------------------------------------------
		--Invalid Routing Mode
		IF NOT EXISTS (
				SELECT *
				FROM dbo.LeadRoutingType
				WHERE RoutingMode = ISNULL(@RoutingMode, - 1)
				)
		BEGIN
			SET @IdAgent = NULL
			SET @IdLead = NULL
		END

		--Round Robin or Round Robin Floor Duty (Agent should be last notified agent)
		IF @RoutingMode IN (
				0
				,2
				)
			AND @IdAgent <> @LatestNotifiedAgent
		BEGIN
			SET @IdAgent = NULL
			SET @IdLead = NULL
		END

		--Pool Round Robin (Agent should be part of last notified team)
		IF @RoutingMode = 1
			AND NOT EXISTS (
				SELECT *
				FROM dbo.Team a
				INNER JOIN dbo.TeamAgentAssociation b ON a.IdTeam = b.IdTeam
				WHERE a.IdTeam = @LatestNotifiedAgent
					AND b.IdAgent = @IdAgent
				)
		BEGIN
			SET @IdAgent = NULL
			SET @IdLead = NULL
		END

		----------------------------------------------------------------------------------------
		-- Acknowledge Lead Routing
		----------------------------------------------------------------------------------------
		IF (@IdLead IS NOT NULL)
			AND (@IdAgent IS NOT NULL)
		BEGIN
			----------------------------------------
			-- Reassign Lead
			----------------------------------------
			DECLARE @IdWebsite INT
				,@IdNotificationType INT

			SELECT @IdWebsite = IdWebsite
			FROM Cache_ParentAccounts WITH (NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount

			SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE [Description] = 'Lead Reassign'

			IF EXISTS (
					SELECT TOP 1 1
					FROM Configuration_LeadNotification
					WHERE IdWebsite = @IdWebsite
						AND IdNotificationType = @IdNotificationType
						AND [Subject] = 'Lead Reassign'
					)
			BEGIN
				EXEC dbo.usp_CRM_ReassignLead @IdLead = @IdLead
					,@IdAgent = @IdAgent
					,@Comments = 'Automated Lead Routing'
					,@IdNotificationType = @IdNotificationType
			END
			ELSE
			BEGIN
				EXEC dbo.usp_CRM_ReassignLead @IdLead = @IdLead
					,@IdAgent = @IdAgent
					,@Comments = 'Automated Lead Routing'
					,@IdNotificationType = 22 --Lead Routing Confirmation
			END

			----------------------------------------
			-- Archive Lead Routing
			----------------------------------------
			INSERT INTO dbo.Archive_LeadRouting (
				IdLead
				,LastActivated
				,VerificationCode
				,NotifiedAgentList
				,LatestNotifiedAgent
				)
			SELECT IdLead
				,GETDATE()
				,VerificationCode
				,NotifiedAgentList
				,LatestNotifiedAgent
			FROM Process_LeadRouting
			WHERE IdLead = @IdLead

			DELETE
			FROM dbo.Process_LeadRouting
			WHERE IdLead = @IdLead

			UPDATE Contact
			SET IsAssignedThroughRouting = 1
			WHERE IdContact = @IdContact

			IF ISNULL(@IdAppUser, '') = ''
			BEGIN
				SELECT @IdAppUser = IdAppUser
				FROM dbo.AppUser_Contexts
				WHERE IdAccountGroup = @IdAccountGroup
					AND IdAccount = @IdAccount
					AND IdAgent = @IdAgent
					AND IsDefault = 1
			END

			----------------------------------------
			-- Update Activity
			----------------------------------------
			EXEC usp_CRM_AppendLeadActivity @IdLead = @IdLead
				,@IdLeadContact = @IdContact
				,@ActivityType = @ActivityType
				,@IdAgent = @IdAgent
				,@IdRecord = ''
				,@Comments = 'Automated Lead Routing Completed.'
				,@IdContact = @IdContact
				,@IdAppUser = @IdAppUser
				----------------------------------------
				---- Update Signature			
				------------------------------------------
				--IF (@IdAccountGroup IS NOT NULL
				--		AND @IdAccount IS NOT NULL)
				--	BEGIN
				--		--Update two related signatures (Lead + Agent, Lead + No Agent)
				--		DECLARE @IdAccountGroupList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccountGroup) + '^' + CONVERT(VARCHAR,@IdAccountGroup),
				--				@IdAccountList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccount) + '^' + CONVERT(VARCHAR,@IdAccount),
				--				@IdAgentList VARCHAR(MAX) = ISNULL(@IdAgent,'') + '^',
				--				@IdCacheTypeList VARCHAR(MAX) = '100^100',
				--				@SignatureList VARCHAR(MAX) = CONVERT(VARCHAR(100),NEWID()) + '^' + CONVERT(VARCHAR(100),NEWID())
				--		EXEC usp_Utility_UpdateCacheSignatureList
				--				@IdAccountGroupList = @IdAccountGroupList,
				--				@IdAccountList = @IdAccountList,
				--				@IdAgentList = @IdAgentList,
				--				@IdCacheTypeList = @IdCacheTypeList,
				--				@SignatureList = @SignatureList
				--	END
		END
	END

	IF ISNULL(@IdLead, 0) = 0
	BEGIN
		SELECT @IdAgent = Value
		FROM dbo.Split(@VerificationCode, '~')
		WHERE Id = 2

		IF EXISTS (
				SELECT TOP 1 1
				FROM Archive_LeadRouting
				WHERE VerificationCode = @RoutingCode
					AND (
						RoutingType = 'Manager'
						OR (
							RoutingType = 'Rental'
							AND NoOfRoutes = 1
							)
						OR (
				RoutingType = 'city-realty-team'
				AND ISNUMERIC(LatestNotifiedAgent) = 1
				)
						)
				)
			SELECT @IdAppUser = Value
			FROM dbo.Split(@VerificationCode, '~')
			WHERE Id = 2

		SELECT @IdLead = a.Idlead
			,@IdContact = b.IdContact
		FROM Archive_LeadRouting a
		INNER JOIN Lead b ON a.IdLead = b.Idlead
		INNER JOIN Contact c ON b.IdContact = c.IdContact
		WHERE a.VerificationCode = @RoutingCode
			AND c.IdAgent = @IdAgent

		SELECT @IdLead = a.Idlead
			,@IdContact = b.IdContact
		FROM Archive_LeadRouting a
		INNER JOIN Lead b ON a.IdLead = b.Idlead
		INNER JOIN Contact c ON b.IdContact = c.IdContact
		INNER JOIN ContactSecondaryOwners d ON c.IdContact = d.IdContact
		WHERE a.VerificationCode = @RoutingCode
			AND (
				a.RoutingType = 'Manager'
				OR (
					a.RoutingType = 'Rental'
					AND a.NoOfRoutes = 1
					)
				OR (
				a.RoutingType = 'city-realty-team'
				AND ISNUMERIC(a.LatestNotifiedAgent) = 1
				)
				)
			AND d.IdAppUser = @IdAppUser

		SELECT @IdLead = a.Idlead
			,@IdContact = b.IdContact
		FROM Archive_LeadRouting a
		INNER JOIN Lead b ON a.IdLead = b.Idlead
		INNER JOIN Contact c ON b.IdContact = c.IdContact
		INNER JOIN ContactSecondaryOwners d ON c.IdContact = d.IdContact
		WHERE a.VerificationCode = @RoutingCode
			AND (
				a.RoutingType NOT IN ('Manager','Rental','city-realty-team')
				OR (
					a.RoutingType = 'Rental'
					AND a.NoOfRoutes = 2
					)
				OR (
				a.RoutingType = 'city-realty-team'
				AND ISNUMERIC(a.LatestNotifiedAgent) = 0
				)
				)
			AND ISNULL(a.RoutingType, '') <> ''
			AND d.IdAgent = @IdAgent
		ORDER BY DateArchived
	END

	----------------------------------------------------------------------------------------
	-- Get Host
	----------------------------------------------------------------------------------------
	SELECT @Host = WebsiteUrl
	FROM dbo.Configuration_AccountGroupCRMUrlAssociation a
	INNER JOIN dbo.Contact ct ON a.IdAccountGroup = ct.IdAccountGroup
		AND (
			a.IdAccount = ct.IdAccount
			OR a.IdAccount = 0
			)
	INNER JOIN dbo.Lead b ON ct.IdContact = b.IdContact
	WHERE IdLead = @IdLead

	IF @Host IS NULL
	BEGIN
		SELECT @Host = WebsiteUrl
		FROM dbo.Configuration_AccountGroupCRMUrlAssociation a
		INNER JOIN dbo.Contact ct ON a.IdAccountGroup = ct.IdAccountGroup
		INNER JOIN dbo.Lead b ON ct.IdContact = b.IdContact
		WHERE IdLead = @IdLead
	END

	----------------------------------------------------------------------------------------
	-- Return Results
	----------------------------------------------------------------------------------------
	SELECT IdLead = ISNULL(@IdLead, 0)
		,IdContact = ISNULL(@IdContact, 0)
		,Host = ISNULL(@Host, 'crm.gabriels.net')
END
GO
GRANT EXEC
	ON [usp_Notification_AcknowledgeLeadRouting]
	TO CRM
	