SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_ProcessLeadRouting] @IdLead INT
AS
BEGIN
	----------------------------------------------------------------------------------------
	-- Temp Variables & Tables
	----------------------------------------------------------------------------------------
	DECLARE @NewIdAgent VARCHAR(50)
		,@IdAccount INT
		,@IdAccountGroup INT
		,@TemplateHeaderLogo VARCHAR(500)
		,@ProcessingAgentList VARCHAR(4000)
		,@NotifiedAgentList VARCHAR(4000)
		,@VerificationCode VARCHAR(4000)
		,@Message VARCHAR(MAX)
		,@IdEmailTemplate INT
		,@FromAddress VARCHAR(4000)
		,@CCAddress VARCHAR(4000)
		,@BCCAddress VARCHAR(4000)
		,@Subject VARCHAR(200)
		,@RoutingMode INT
		,@IdContact INT
		,@IdNotificationPreference INT
		,@ActivityComments VARCHAR(MAX)
		,@NotifiedAgentName VARCHAR(500)
		,@FreezeRouting INT = 0
		,--Default 0 (Not Frozen)
		@ListingAddress NVARCHAR(4000)
		,@ListingNote NVARCHAR(4000)
		,@IdWebsite INT
		,@LeadType VARCHAR(100)
		,@ContactName VARCHAR(200)
		,@EmailServiceUrl VARCHAR(500)
		,@IdNotificationType INT = NULL
		,@RecordType INT
		,@IdLeadType INT
		,@NoOfRoutes INT = 0
		,@ClientIdWebsite INT

	CREATE TABLE #AgentEmailList (
		IdAgent VARCHAR(50)
		,AgentEmail VARCHAR(150)
		,PrimaryPhone VARCHAR(50)
		,AgentPhoto VARCHAR(300)
		,AgentTitle VARCHAR(100)
		,AgentPhonePrimary VARCHAR(100)
		,AgentPhoneOffice VARCHAR(100)
		,AgentUrl VARCHAR(500)
		)


	----------------------------------------------------------------------------------------
	-- Get Lead Routing Details
	----------------------------------------------------------------------------------------
	SELECT @IdAccount = b.IdAccount
		,@IdAccountGroup = b.IdAccountGroup
		,@IdContact = b.IdContact
		,@ListingNote = REPLACE(c.[Message], '\n', '<br/>')
		,@ListingAddress = ISNULL(d.Title, '')
		,@LeadType = CWL.NAME
		,@ContactName = ISNULL(b.Firstname, '') + ' ' + ISNULL(b.LastName, '')
		,@RecordType = c.RecordType
		,@IdLeadType = a.IdLeadType
	FROM dbo.Lead a WITH (NOLOCK)
	INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
	LEFT JOIN LeadRecordAssociation c WITH (NOLOCK) ON a.IdLead = c.IdLead
	LEFT JOIN RecordLookup d WITH (NOLOCK) ON c.IdRecord = d.IdRecord
	INNER JOIN Configuration_LeadTypes lt ON a.IdLeadType = lt.IdLeadType
	INNER JOIN Configuration_Website_LeadTypes CWL ON CWL.IdLeadType  = lt.IdLeadType AND CWL.IdWebsite = 0
	WHERE a.IdLead = @IdLead
		AND ISNULL(c.IdRecord, '') <> 'BHHS-l-NOMLSID'

	SELECT @FreezeRouting = CASE 
				WHEN CAST(GETDATE() AS TIME) < StartTime
					OR CAST(GETDATE() AS TIME) > EndTime
					THEN 1
				ELSE 0
				END
		FROM Configuration_FreezeLeadRouting
		WHERE DATEPART(dw, GETDATE()) = DayWeek
			AND IdAccountGroup = @IdAccountGroup
			AND (
				IdAccount = @IdAccount
				OR IdAccount = 0
				)

	IF @IdAccountGroup = 526 --and 1=0
	BEGIN

		IF (@FreezeRouting = 0)
		BEGIN
			EXEC usp_Utility_ProcessLeadRouting_DE @IdLead = @IdLead
		END
	END
	ELSE
	BEGIN
		SELECT @ProcessingAgentList = ProcessingAgentList
			,@RoutingMode = RoutingMode
		FROM dbo.Configuration_LeadRouting WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND (
				IdAccount = @IdAccount
				OR IdAccount = 0
				)
			AND Active = 'Y'

		IF (
				@IdAccount IN (
					1837
					,874
					,861
					,905
					,83105
					,749
					)
				AND @IdAccountGroup = 10
				)
			OR @IdAccountGroup IN (
				279
				,585
				,747
				,879
				)
			SELECT @ProcessingAgentList = IdAgentTeamList,
			@NoOfRoutes=NoOfRoutes
			FROM dbo.Process_LeadRouting WITH (NOLOCK)
			WHERE IdLead = @IdLead

		SELECT @NotifiedAgentList = NotifiedAgentList
		FROM dbo.Process_LeadRouting WITH (NOLOCK)
		WHERE IdLead = @IdLead
		
		SELECT @IdWebsite = IdWebsite
		,@ClientIdWebsite= ClientIdWebsite
		FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount

		SELECT @IdNotificationPreference = ISNULL(a.IdNotificationPreference, 0)
			,@TemplateHeaderLogo = TemplateHeaderLogo
		FROM dbo.Configuration_Feature a WITH (NOLOCK)
		INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		LEFT JOIN Configuration_WebsitePrimaryAccount d ON d.IdWebsite = @ClientIdWebsite
		INNER JOIN dbo.Lead c WITH (NOLOCK) ON b.IdContact = c.IdContact
		WHERE c.IdLead = @IdLead
			AND (
			b.IdAccount = a.IdAccount
			OR (
				a.IdAccount = 0
				AND d.IdWebsite IS NULL
				)
			)

		

		----------------------------------------------------------------------------------------
		-- Round Robin Floor Duty - Check For Freeze Routing Setting
		----------------------------------------------------------------------------------------
		IF @RoutingMode = 2
		BEGIN
			SELECT @FreezeRouting = ISNULL(FreezeRouting, 0)
			FROM dbo.Configuration_LeadRouting_FloorDuty WITH (NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND GETDATE() >= StartDate
				AND GETDATE() < EndDate
		END

		--Kuper Freezing period 11PM to 9AM	
		IF @IdAccountGroup = 10
			AND @IdAccount = 874
			AND (
				convert(VARCHAR(10), GETDATE(), 108) >= '23:00:00'
				OR convert(VARCHAR(10), GETDATE(), 108) <= '09:00:00'
				)
			SET @FreezeRouting = 1

		--PeaceSIR Freezing Period 9PM to 8AM
		IF @IdAccountGroup = 10
			AND @IdAccount IN (
				82809
				,749
				)
			AND (
				convert(VARCHAR(10), GETDATE(), 108) >= '21:00:00'
				OR convert(VARCHAR(10), GETDATE(), 108) <= '08:00:00'
				)
			SET @FreezeRouting = 1

		--Todays Realty Guam Freezing period 8PM to 7AM	(Guam Time)
		IF @IdAccountGroup = 558
			AND @IdAccount = 560
			AND (
				CONVERT(VARCHAR, dbo.udf_CRM_GetUTCAdjustedDateTime(@IdAccountGroup, @IdAccount, getdate(), NULL), 108) >= '20:00:00'
				OR CONVERT(VARCHAR, dbo.udf_CRM_GetUTCAdjustedDateTime(@IdAccountGroup, @IdAccount, getdate(), NULL), 108) <= '07:00:00'
				)
			SET @FreezeRouting = 1

		--JOYCE Freezing Period 9PM to 9AM
		IF @IdAccountGroup = 584
			AND @IdAccount = 586
			AND (
				convert(VARCHAR(10), GETDATE(), 108) >= '21:00:00'
				OR convert(VARCHAR(10), GETDATE(), 108) <= '09:00:00'
				)
			SET @FreezeRouting = 1

		--TTR SIR Freezing Period 7PM to 7AM
		IF @IdAccountGroup = 279
			AND (
				convert(VARCHAR(10), GETDATE(), 108) >= '19:00:00'
				OR convert(VARCHAR(10), GETDATE(), 108) <= '07:00:00'
				)
			SET @FreezeRouting = 1

		--MCR Bahamas Period 10PM to 7AM
		IF @IdAccountGroup = 585
			AND (
				convert(VARCHAR(10), GETDATE(), 108) >= '22:00:00'
				OR convert(VARCHAR(10), GETDATE(), 108) <= '07:00:00'
				)
			SET @FreezeRouting = 1	

		----------------------------------------------------------------------------------------
		-- Lead Routing
		----------------------------------------------------------------------------------------
		IF ISNULL(@ProcessingAgentList, '') <> '' --Routing Agent List Exists
			IF (@FreezeRouting = 0) -- Not Frozen
				OR (
					@FreezeRouting = 1
					AND ISNULL(@NotifiedAgentList, '') = ''
					AND @IdWebsite NOT IN (
						452
						,558
						,553
						,616
						)
					) -- Inform First Agent During Frozen Period / Excluding Kuper SIR, PeaceSIR, Guam Reality.
			BEGIN
				-------------------------------------------------
				-- Get New Routing Agent/Team
				-------------------------------------------------
				SELECT @NewIdAgent = dbo.udf_CRM_GetNextRoutingAgent(@IdAccountGroup, @IdAccount, @ProcessingAgentList, @NotifiedAgentList, @RoutingMode,@NoOfRoutes)

				-------------------------------------------------
				-- Advance to Next Agent/Team
				-------------------------------------------------
				SET @VerificationCode = NEWID()

				DECLARE @LatestNotifiedAgent VARCHAR(30)

				IF @IdAccountGroup = 562
					SELECT @LatestNotifiedAgent = LatestNotifiedAgent
					FROM Process_LeadRouting
					WHERE IdLead = @IdLead

				--Update Lead's Routing Info
				UPDATE dbo.Process_LeadRouting
				WITH (ROWLOCK)

				SET VerificationCode = @VerificationCode
					,LastActivated = GETDATE()
					,NotifiedAgentList = CASE 
						WHEN ISNULL(@NewIdAgent, '') <> ''
							THEN ISNULL(@NotifiedAgentList + ',', '') + @NewIdAgent
						ELSE @NotifiedAgentList
						END
					,LatestNotifiedAgent = CASE 
						WHEN ISNULL(@NewIdAgent, '') <> ''
							THEN @NewIdAgent
						ELSE LatestNotifiedAgent
						END
					,Interval = CASE 
						WHEN @IdAccountGroup = 10
							AND @IdAccount = 749
							AND NoOfRoutes >= 1
							THEN 15
						ELSE Interval
						END
					,NoOfRoutes = ISNULL(NoOfRoutes, 0) + 1
				WHERE IdLead = @IdLead

				--Update Config's Processing List
				EXEC usp_CRM_UpdateLeadRoutingProcessingList @IdAccountGroup = @IdAccountGroup
					,@IdAccount = @IdAccount
					,@IdRoutingEntity = @NewIdAgent

				-------------------------------------------------
				-- If No Routing Agents/Teams... Routing Ended
				-------------------------------------------------
				IF @NewIdAgent IS NULL
				BEGIN
					EXEC usp_Utility_CompleteLeadRouting @IdLead = @IdLead
						,@Comments = 'Automated Lead Routing Completed. Please Assign Manually.'
				END
						-------------------------------------------------
						-- Else Routing Continued
						-------------------------------------------------
				ELSE
				BEGIN
					-------------------------------------------------
					-- Define Email Template & Variables
					-------------------------------------------------
					--Get Client Specific Template
					IF @IdEmailTemplate IS NULL
					BEGIN
						SELECT @IdEmailTemplate = IdEmailTemplate
						FROM dbo.EmailTemplate WITH (NOLOCK)
						WHERE IdEmailTemplateType = 40
							AND Active = 'Y'
							AND IdAccountGroup = @IdAccountGroup
							AND IdAccount = @IdAccount
					END

					--Get Default Template If Client Specific Template Doesn't Exist
					IF @IdEmailTemplate IS NULL
					BEGIN
						SELECT @IdEmailTemplate = IdEmailTemplate
						FROM dbo.EmailTemplate WITH (NOLOCK)
						WHERE IdEmailTemplateType = 40
							AND Active = 'Y'
							AND IdAccountGroup = 0
							AND IdAccount = 0
					END

					--Apply Defaults: No Template Exists
					IF @IdEmailTemplate IS NULL
					BEGIN
						SET @FromAddress = 'Xcelerate CRM <crm@gabriels.net>'
						SET @CCAddress = ''
						SET @BCCAddress = 'ragul@gabriels.net,praveen@gabriels.net,saranraj@gabriels.net,karthikbalaji@gabriels.net'
						SET @Subject = 'Lead Routing Notification'
						SET @Message = 'Please click the link below to confirm lead assignment. <a href="{{EmailServiceUrl}}/acknowledgeleadrouting?verificationcode={{LeadRoutingCode}}">Confirm Lead</a>'
					END
							--Apply Template: Template Exists
					ELSE
					BEGIN
						SELECT @FromAddress = ISNULL(DefaultFrom, '')
							,@CCAddress = ISNULL(DefaultCC, '')
							,@BCCAddress = ISNULL(DefaultBCC, '')
							,@Subject = ISNULL([Subject], '')
							,@Message = ISNULL(Body, '')
						FROM dbo.EmailTemplate WITH (NOLOCK)
						WHERE IdEmailTemplate = @IdEmailTemplate
					END

					SELECT @IdNotificationType = IdNotificationType
					FROM NotificationType
					WHERE [Description] = 'Lead Routing Confirmation'

					IF EXISTS (
							SELECT TOP 1 1
							FROM Configuration_LeadNotification WITH (NOLOCK)
							WHERE IdWebsite = @IdWebsite
							)
					BEGIN
						SELECT @Subject = ISNULL(NULLIF([Subject], ''), @Subject)
						FROM Configuration_LeadNotification WITH (NOLOCK)
						WHERE IdWebsite = @IdWebsite
							AND IdNotificationType = @IdNotificationType
							AND (
								(IdLeadType = @IdLeadType)
								OR (
									ISNULL(IdLeadType, '') <> @IdLeadType
									AND RecordType = @RecordType
									)
								)
					END

					-------------------------------------------------
					-- Get Agent Email List
					-------------------------------------------------
					--Note: No need to match IdAccount due to SingleAccount configuration
					IF @RoutingMode = 1
						-- Pool Round Robin
					BEGIN
						INSERT INTO #AgentEmailList (
							IdAgent
							,AgentEmail
							)
						SELECT DISTINCT IdAgent = b.IdAgent
							,AgentEmail = c.AgentEmail
						FROM dbo.Team a WITH (NOLOCK)
						INNER JOIN dbo.TeamAgentAssociation b WITH (NOLOCK) ON a.IdTeam = b.IdTeam
						INNER JOIN dbo.Cache_Agent c WITH (NOLOCK) ON b.IdAgent = c.IdAgent
						WHERE a.IdTeam = @NewIdAgent
							AND c.IdAccountGroup = @IdAccountGroup

						SELECT @NotifiedAgentName = NAME
						FROM dbo.Team WITH (NOLOCK)
						WHERE IdTeam = @NewIdAgent
							AND IdAccountGroup = @IdAccountGroup
					END
					ELSE
						--Round Robin or Round Robin Floor Duty
					BEGIN
						INSERT INTO #AgentEmailList (
							IdAgent
							,AgentEmail
							,PrimaryPhone
							,AgentPhonePrimary
							,AgentPhoneOffice
							,AgentTitle
							,AgentUrl
							,AgentPhoto
							)
						SELECT DISTINCT IdAgent = a.IdAgent
							,AgentEmail = a.AgentEmail
							,PrimaryPhone = CASE 
								WHEN b.IdNotificationPreference & 2 = 2
									THEN (
											CASE 
												WHEN ISNULL(b.PrimaryPhone, '') <> ''
													THEN b.PrimaryPhone
												ELSE a.AgentPhoneMobile
												END
											)
								ELSE ''
								END
							,a.AgentPhonePrimary
							,a.AgentPhoneOffice
							,a.AgentTitle
							,a.AgentUrl
							,a.AgentPhoto
						FROM dbo.Cache_Agent a WITH (NOLOCK)
						INNER JOIN vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.idagent = b.IdAgent
						WHERE a.IdAgent = @NewIdAgent
							AND a.IdAccountGroup = b.IdAccountGroup
							AND a.IdAccount = b.IdAccount
							AND a.IdAccountGroup = @IdAccountGroup

						SELECT @NotifiedAgentName = LTRIM(RTRIM(ISNULL(AgentNameFirst, '') + ' ' + ISNULL(AgentNameLast, '')))
						FROM dbo.Cache_Agent WITH (NOLOCK)
						WHERE IdAgent = @NewIdAgent
							AND IdAccountGroup = @IdAccountGroup
					END

					-------------------------------------------------
					-- Create Verification Emails
					-------------------------------------------------
					DECLARE @IdSmtpConfig INT = NULL

					SELECT @IdSmtpConfig = IdSmtpConfig
					FROM Configuration_CustomSMTP
					WHERE IdAccountGroup = @IdAccountGroup
						AND (
							IdAccount = @IdAccount
							OR IdAccount = 0
							)

					INSERT INTO dbo.Queue_Email (
						FromAddress
						,ReplyToAddress
						,ToAddress
						,CCAddress
						,BCCAddress
						,[Subject]
						,Body
						,Headers
						,Attachments
						,DateCreated
						,IdSMTPConfig
						,IsPriority
						)
					SELECT FromAddress = @FromAddress
						,ReplyToAddress = ''
						,ToAddress = AgentEmail
						,CCAddress = CASE 
							WHEN @IdAccountGroup = 483
								THEN 'Info@WaterPointe.com,bdean@WaterPointe.com'
							WHEN @IdAccountGroup = 558
								THEN 'anthony.godwin@guamhome.com,santy.lazarte@guamhome.com,karthik@gabriels.net'
							ELSE @CCAddress
							END
						,BCCAddress = @BCCAddress
						,[Subject] = @Subject
						,Body = REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(@Message, '{{LeadRoutingCode}}', @VerificationCode + '~' + IdAgent), '{{EmailServiceUrl}}', dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')), '{{AgentName}}', @NotifiedAgentName), '{{TemplateHeaderLogo}}', @TemplateHeaderLogo), '{{ListingAddress}}', ISNULL(@ListingAddress, '')), '{{LeadType}}', ISNULL(@LeadType, '')), '{{ContactName}}', ISNULL(@ContactName, '')), '{{Title}}', ISNULL(@ListingAddress, '')), '{{{Message}}}', ISNULL(@ListingNote, '')), '{{AgentPhoto}}', ISNULL(AgentPhoto, '')), '{{AgentTitle}}', ISNULL(AgentTitle, '')), '{{AgentPhonePrimary}}', ISNULL(AgentPhonePrimary, '')), '{{AgentPhoneOffice}}', ISNULL(AgentPhoneOffice, '')), '{{AgentEmail}}', ISNULL(AgentEmail, '')), '{{AgentUrl}}', ISNULL(AgentUrl, ''))
						,Headers = ''
						,Attachments = ''
						,DateCreated = GETDATE()
						,IdSMTPConfig = CASE 
							WHEN @IdAccountGroup = 279
								THEN 132
							WHEN @IdAccountGroup = 483
								THEN 102
							WHEN @IdAccountGroup = 558
								THEN 138
							WHEN @IdAccountGroup = 562
								THEN 135
							ELSE 3
							END
						,IsPriority = 1
					FROM #AgentEmailList
					WHERE ISNULL(AgentEmail, '') <> ''

					-------------------------------------------------
					-- Send Mobile Notifications
					-------------------------------------------------
					INSERT INTO dbo.Queue_MobileNotification (
						IdLead
						,IdUser
						,IdMobileNotificationType
						,ProcessStatus
						,DateCreated
						)
					SELECT IdLead = @IdLead
						,IdUser = IdAgent
						,IdMobileNotificationType = 2
						,--Lead routed to agent
						ProcessStatus = 0
						,DateCreated = GETDATE()
					FROM #AgentEmailList
					WHERE EXISTS (
							SELECT *
							FROM dbo.Mobile_PushNotificationRegistration WITH (NOLOCK)
							WHERE IdAccountGroup = @IdAccountGroup
								AND IdAccount = @IdAccount
								AND IdUser = IdAgent
							)
						AND ISNULL(AgentEmail, '') <> ''

					-----------------------------------------------------
					-- Send SMS Notification
					-----------------------------------------------------
					SET @EmailServiceUrl = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')

					INSERT INTO dbo.Queue_SMSNotification (
						IdNotificationType
						,IdAccountGroup
						,IdAccount
						,ToPhoneNumbers
						,Body
						,Attachments
						,ProcessStatus
						)
					SELECT 22
						,@IdAccountGroup
						,@IdAccount
						,PrimaryPhone
						,CASE 
							WHEN (@IdWebsite = 280)
								THEN @ContactName + ' has requested information on a property at ' + @ListingAddress + '. To claim this lead,' + ' Click the below link.'
							ELSE '[Lead Routing] A lead has inquired about ' + @ListingAddress + '. To claim, reply YES or'
							END
						,@EmailServiceUrl + '/acknowledgeleadrouting?verificationcode=' + @VerificationCode + '~' + IdAgent
						,0
					FROM #AgentEmailList
					WHERE ISNULL(PrimaryPhone, '') <> ''

					IF @IdAccountGroup = 562
						AND ISNULL(@LatestNotifiedAgent, '') <> ''
						AND @LatestNotifiedAgent <> @NewIdAgent
					BEGIN
						SELECT @FromAddress = ISNULL(DefaultFrom, '')
							,@CCAddress = ISNULL(DefaultCC, '')
							,@BCCAddress = ISNULL(DefaultBCC, '')
							,@Subject = ISNULL([Subject], '')
							,@Message = ISNULL(Body, '')
						FROM dbo.EmailTemplate WITH (NOLOCK)
						WHERE IdEmailTemplate = 28270

						INSERT INTO dbo.Queue_Email (
							FromAddress
							,ReplyToAddress
							,ToAddress
							,CCAddress
							,BCCAddress
							,[Subject]
							,Body
							,Headers
							,Attachments
							,DateCreated
							,IdSMTPConfig
							,IsPriority
							)
						SELECT FromAddress = @FromAddress
							,ReplyToAddress = ''
							,ToAddress = AgentEmail
							,CCAddress = CASE 
								WHEN @IdAccountGroup = 483
									THEN 'Info@WaterPointe.com,bdean@WaterPointe.com'
								WHEN @IdAccountGroup = 558
									THEN 'anthony.godwin@guamhome.com,santy.lazarte@guamhome.com,karthik@gabriels.net'
								ELSE @CCAddress
								END
							,BCCAddress = @BCCAddress
							,[Subject] = @Subject
							,Body = REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(@Message, '{{LeadRoutingCode}}', @VerificationCode + '~' + a.IdAgent), '{{EmailServiceUrl}}', dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')), '{{AgentName}}', AgentNameFirst), '{{TemplateHeaderLogo}}', @TemplateHeaderLogo), '{{ListingAddress}}', ISNULL(@ListingAddress, '')), '{{LeadType}}', ISNULL(@LeadType, '')), '{{ContactName}}', ISNULL(@ContactName, '')), '{{Title}}', ISNULL(@ListingAddress, '')), '{{{Message}}}', ISNULL(@ListingNote, '')), '{{AgentPhoto}}', ISNULL(AgentPhoto, '')), '{{AgentTitle}}', ISNULL(a.AgentTitle, '')), '{{AgentPhonePrimary}}', ISNULL(AgentPhonePrimary, '')), '{{AgentPhoneOffice}}', ISNULL(AgentPhoneOffice, '')), '{{AgentEmail}}', ISNULL(AgentEmail, '')), '{{AgentUrl}}', ISNULL(AgentUrl, ''))
							,Headers = ''
							,Attachments = ''
							,DateCreated = GETDATE()
							,IdSMTPConfig = CASE 
								WHEN @IdAccountGroup = 279
									THEN 132
								WHEN @IdAccountGroup = 483
									THEN 102
								WHEN @IdAccountGroup = 558
									THEN 138
								WHEN @IdAccountGroup = 562
									THEN 135
								ELSE 3
								END
							,IsPriority = 1
						FROM Cache_Agent a WITH (NOLOCK)
						INNER JOIN vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAgent = b.IdAgent
						WHERE a.IdWebsite = 562
							AND a.IdAgent = @LatestNotifiedAgent
					END

					-------------------------------------------------
					-- Update Activity
					-------------------------------------------------
					SET @ActivityComments = 'Automated Lead Routing. Routing Email Sent' + CASE 
							WHEN ISNULL(@NotifiedAgentName, '') <> ''
								AND @RoutingMode IN (
									0
									,2
									)
								THEN ' to Agent "' + @NotifiedAgentName + '"'
							WHEN ISNULL(@NotifiedAgentName, '') <> ''
								AND @RoutingMode = 1
								THEN ' to Team "' + @NotifiedAgentName + '"'
							ELSE ''
							END + '.'

					EXEC usp_CRM_AppendLeadActivity @IdLead = @IdLead
						,@IdLeadContact = @IdContact
						,@ActivityType = 1120
						,@IdAgent = ''
						,@IdRecord = ''
						,@Comments = @ActivityComments
						,@IdContact = @IdContact

							
				END
			END
					--	IF @IdAccountGroup=514-----Separate Lead Routing is handled for the Client BHHSNJ
					--	BEGIN
					--		DECLARE @Weekday INT,-----To get the weekday to perform routing based on the client working hours
					--				@MinId INT,----For looping to send mail to the agent
					--				@MaxId INT,----For looping to send mail to the agent
					--				@CurrentRoutingIdAgent VARCHAR(50),----For looping to send mail to the agent
					--				@CurrentRoutingAgentEmail VARCHAR(150),----For looping to send mail to the agent
					--				@OldIdAgent VARCHAR(20)---To stop sending lead routing mail to the previous assigned agent
					--		SELECT @Weekday=DATEPART(dw,GETDATE())---To get the weekday
					--		---To get the Freeze Routing hours.M-F=9AM to 9PM, Sat,Sun=9AM to 6PM
					--		SET @FreezeRouting=CASE WHEN @Weekday in(1,7) AND convert(varchar(10), GETDATE(), 108)>='09:00:00' AND convert(varchar(10), GETDATE(), 108)<='18:00:00' THEN 0
					--								WHEN @Weekday not in(1,7) AND convert(varchar(10), GETDATE(), 108)>='09:00:00' AND convert(varchar(10), GETDATE(), 108)<='21:00:00' THEN 0	
					--							ELSE 1
					--							END
					--		---A lead is available in routing queue for the client by the entry in Process_LeadRouting table with NotifiedAgentList column value IS NULL 
					--		IF @FreezeRouting=0 AND EXISTS(SELECT 1 FROM dbo.Process_LeadRouting WHERE IdLead = @IdLead AND NotifiedAgentList IS NULL)
					--		BEGIN
					--		---Getting the zipcode in @NotifiedAgentList for routing
					--		SELECT @NotifiedAgentList=IdAgentTeamList FROM dbo.Process_LeadRouting WHERE IdLead = @IdLead
					--		--Archive the initial routing entry for the lead in Process_LeadRouting table, this entry is added in the table for routing logic and to identify a lead in routing queue
					--		INSERT INTO dbo.Archive_LeadRouting
					--		(
					--		IdLead, LastActivated, VerificationCode, NotifiedAgentList, LatestNotifiedAgent
					--		)
					--		SELECT
					--			IdLead, GETDATE(), VerificationCode, @NotifiedAgentList, @NotifiedAgentList
					--		FROM dbo.Process_LeadRouting    
					--		WHERE IdLead = @IdLead
					--		--Remove the intial routing entry made for the lead in Process_LeadRouting table which is no longer required
					--		DELETE FROM dbo.Process_LeadRouting WHERE IdLead = @IdLead
					--		---To get the last assigned agent for the lead to stop sending the routing confirmation mail to the previous assigned agent in case of routing a lead again to the routing queue				
					--		SELECT @OldIdAgent=IdAgent 
					--			FROM dbo.LeadActivity 
					--		WHERE IdLeadActivity  in(SELECT MAX(IdLeadActivity) 
					--									FROM dbo.LeadActivity
					--									WHERE ActivityType=1 AND isnull(IdAgent,'')<>''and IdLead=@Idlead)
					--		---Temp table to hold the agents matching the lead zipcode
					--		CREATE TABLE #TeamAgentsRoutingEntities
					--		(	OrderNo INT IDENTITY(1,1),
					--			IdAgentRouting VARCHAR(50),
					--			AgentEmail VARCHAR(150),
					--			ContactMobile VARCHAR(50)
					--		)
					--		---Inserting the active agent matching the lead zipcode and ignoring the last assigned agent
					--		INSERT INTO #TeamAgentsRoutingEntities
					--			SELECT DISTINCT c.IdAgent,
					--							c.AgentEmail, 
					--							CASE WHEN b.IdNotificationPreference & 2 =2 
					--								THEN(CASE WHEN  ISNULL(b.ContactMobile, '') <> '' 
					--									 THEN b.ContactMobile 
					--									 ELSE c.AgentPhoneMobile END)
					--							ELSE '' END
					--			FROM dbo.BHHSNJ_Agent_Routing a
					--				INNER JOIN dbo.APPUSER b
					--					ON a.IdAgent=b.IdRecord
					--				INNER JOIN Cache_Agent c
					--					ON a.IdAgent=c.IdAgent
					--			WHERE b.IdaccountGroup=514 --AND b.IdAccount=@IdAccount 
					--				AND b.Active='Y'---Inserting the Agent Id for matching
					--				AND a.Zipcode=@NotifiedAgentList
					--				AND a.IdAgent<>ISNULL(@OldIdAgent,'')--------Ignoring the current agent
					--		---Getting the Min and Max agent from the table to send the routing mail				
					--		SELECT @MinId=MIN(OrderNo),@MaxId=MAX(OrderNo) 
					--			FROM #TeamAgentsRoutingEntities
					--		----Loop to send the routing mail to all zipcodematched agents
					--			WHILE @MinId<=@MaxId
					--			BEGIN
					--			SELECT @CurrentRoutingIdAgent=IdAgentRouting,@CurrentRoutingAgentEmail=AgentEmail 
					--				FROM #TeamAgentsRoutingEntities where OrderNo=@MinId
					--			SELECT @NotifiedAgentName = LTRIM(RTRIM(ISNULL(AgentNameFirst,'') + ' ' + ISNULL(AgentNameLast,'')))
					--				FROM dbo.Cache_Agent 
					--			WHERE IdAgent = @CurrentRoutingIdAgent
					--			AND IdAccountGroup = @IdAccountGroup	
					--			SET @VerificationCode = NEWID()
					--			INSERT INTO dbo.Process_LeadRouting
					--			(
					--				IdLead, Interval, LastActivated, VerificationCode,NotifiedAgentList,LatestNotifiedAgent,IdAgentTeamList  
					--			)
					--			VALUES
					--			(
					--				@IdLead,		-- IdLead - int
					--				20,
					--				getdate(),		-- LastActivated - datetime
					--				@VerificationCode,
					--				@CurrentRoutingIdAgent,
					--				@CurrentRoutingIdAgent,
					--				''
					--			)
					--			--Get Client Specific Template
					--				IF @IdEmailTemplate IS NULL
					--					BEGIN
					--						SELECT @IdEmailTemplate	= IdEmailTemplate
					--						FROM dbo.EmailTemplate
					--						WHERE IdEmailTemplateType = 40 AND Active = 'Y'
					--							AND IdAccountGroup = @IdAccountGroup AND (IdAccount = @IdAccount OR IdAccount=0)
					--					END
					--			--Get Default Template If Client Specific Template Doesn't Exist
					--				IF @IdEmailTemplate IS NULL
					--					BEGIN
					--						SELECT @IdEmailTemplate	= IdEmailTemplate
					--						FROM dbo.EmailTemplate
					--						WHERE IdEmailTemplateType = 40 AND Active = 'Y'
					--							AND IdAccountGroup = 0 AND IdAccount = 0
					--						SET @FromAddress	= 'Xcelerate CRM <crm@gabriels.net>'
					--						SET @CCAddress		= ''
					--						SET @BCCAddress		= 'cyzhang@gabriels.net,sundaram@gabriels.net,praveen@gabriels.net'
					--						SET @Subject		= 'Lead Routing Notification'
					--						SET @Message		= 'Please click the link below to confirm lead assignment. <a href="{{EmailServiceUrl}}/acknowledgeleadrouting?verificationcode={{LeadRoutingCode}}">Confirm Lead</a>'
					--					END
					--				--Apply Template: Template Exists
					--				ELSE
					--					BEGIN
					--						SELECT
					--							@FromAddress		= ISNULL(DefaultFrom,''),
					--							@CCAddress			= ISNULL(DefaultCC,''),
					--							@BCCAddress			= ISNULL(DefaultBCC,''),
					--							@Subject			= ISNULL([Subject],''),
					--							@Message			= ISNULL(Body,'')
					--						FROM dbo.EmailTemplate
					--						WHERE IdEmailTemplate = @IdEmailTemplate
					--					END
					--				-------------------------------------------------
					--				-- Create Verification Emails
					--				-------------------------------------------------
					--				INSERT INTO dbo.Queue_Email
					--				( 
					--					FromAddress, ReplyToAddress, ToAddress, CCAddress, BCCAddress, [Subject], Body, Headers, Attachments, DateCreated
					--				)
					--				SELECT
					--					FromAddress			= @FromAddress,
					--					ReplyToAddress		= '',
					--					ToAddress			= AgentEmail,
					--					CCAddress			= @CCAddress,
					--					BCCAddress			= @BCCAddress,
					--					[Subject]			= @Subject,							
					--					Body				= REPLACE(
					--										  REPLACE(
					--										  REPLACE(
					--										  REPLACE(
					--										  REPLACE(@Message, '{{LeadRoutingCode}}', @VerificationCode + '~' + IdAgentRouting),
					--													'{{EmailServiceUrl}}', dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')),
					--													'{{AgentName}}', @NotifiedAgentName),
					--													'{{TemplateHeaderLogo}}', @TemplateHeaderLogo),
					--													'{{ListingAddress}}', @ListingAddress),
					--					Headers				= '',
					--					Attachments			= '',
					--					DateCreated			= GETDATE()
					--				FROM #TeamAgentsRoutingEntities
					--				WHERE ISNULL(AgentEmail,'') <> ''
					--				AND OrderNo=@MinId
					--				-------------------------------------------------
					--				-- Send Mobile Notifications
					--				-------------------------------------------------
					--				INSERT INTO dbo.Queue_MobileNotification
					--				(
					--				IdLead, IdUser, IdMobileNotificationType, ProcessStatus, DateCreated
					--				)
					--				SELECT
					--				IdLead						= @IdLead,
					--				IdUser						= IdAgentRouting,
					--				IdMobileNotificationType	= 2,						--Lead routed to agent
					--				ProcessStatus				= 0,
					--				DateCreated					= GETDATE()		
					--				FROM #TeamAgentsRoutingEntities
					--				WHERE EXISTS (SELECT *
					--				FROM dbo.Mobile_PushNotificationRegistration
					--				WHERE IdAccountGroup = @IdAccountGroup
					--				AND IdAccount = @IdAccount
					--				AND IdUser = IdAgentRouting)
					--				AND ISNULL(AgentEmail,'') <> ''
					--				AND OrderNo=@MinId
					--					-----------------------------------------------------
					--				-- Send SMS Notification
					--				-----------------------------------------------------
					--			INSERT INTO dbo.Queue_SMSNotification
					--			( 
					--			IdNotificationType ,
					--			IdAccountGroup ,
					--			IdAccount ,
					--			ToPhoneNumbers ,
					--			Body ,
					--			Attachments ,
					--			ProcessStatus
					--			)
					--			select 22,
					--			@IdAccountGroup,
					--			@IdAccount,
					--			ContactMobile,
					--			'[Lead Routing] A lead has inquired about ' + @ListingAddress + '. To claim, ',
					--			'http://stmservice.crm.gabriels.net/acknowledgeleadrouting?verificationcode='+@VerificationCode + '~' + IdAgentRouting,
					--			0
					--			FROM #TeamAgentsRoutingEntities
					--			WHERE ISNULL(ContactMobile,'')<>'' 
					--			AND OrderNo=@MinId     
					--				SET @MinId=@MinId+1
					--			END
					--			SET @ActivityComments = 'Automated Lead Routing. Routing Email Sent to the agents with the Zipcode- '+@NotifiedAgentList							
					--				EXEC usp_CRM_AppendLeadActivity
					--					@IdLead = @IdLead,
					--					@IdLeadContact = @IdContact,
					--					@ActivityType = 1120,
					--					@IdAgent = '',
					--					@IdRecord = '',
					--					@Comments = @ActivityComments,
					--					@IdContact = @IdContact
					--		END
					--		ELSE 
					--			------Completing the routing for the lead, based on the entry in Process_LeadRouting table with NotifiedAgentList column NULL		
					--			IF @FreezeRouting=0 AND NOT EXISTS(SELECT 1 FROM Process_LeadRouting WHERE IdLead = @IdLead AND NotifiedAgentList IS NULL)
					--			BEGIN
					--			EXEC usp_Utility_CompleteLeadRouting
					--			@IdLead = @IdLead,
					--			@Comments = 'Automated Lead Routing Completed. Please Assign Manually.'
					--			END
					--END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessLeadRouting
	TO [crm]