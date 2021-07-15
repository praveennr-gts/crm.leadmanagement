SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_ProcessLeadRouting_DE] ----3151692  
	@IdLead INT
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
		,@RoutingType VARCHAR(100)
		,@NoOfRoutes INT
		,@Interval INT
		,@ContactEmail VARCHAR(100)
		,@ContactPhone VARCHAR(100)
		,@IsManager BIT = 0
		,@ClientIdWebsite INT

	CREATE TABLE #AgentEmailList_DE (
		IdAgent VARCHAR(50)
		,AgentEmail VARCHAR(150)
		,ContactMobile VARCHAR(50)
		,AgentPhoto VARCHAR(300)
		,AgentTitle VARCHAR(100)
		,AgentPhonePrimary VARCHAR(100)
		,AgentPhoneOffice VARCHAR(100)
		,AgentUrl VARCHAR(500)
		,IdAppUser INT
		)

	----------------------------------------------------------------------------------------  
	-- Get Lead Routing Details  
	----------------------------------------------------------------------------------------  
	SELECT @IdAccount = b.IdAccount
		,@IdAccountGroup = b.IdAccountGroup
		,@IdContact = b.IdContact
		,@ListingNote = REPLACE(c.[Message], '\n', '<br/>')
		,@ListingAddress = ISNULL(d.Title, '')
		,@LeadType = lt.NAME
		,@ContactName = ISNULL(b.Firstname, '') + ' ' + ISNULL(b.LastName, '')
		,@ContactPhone = cp.Phone
		,@ContactEmail = cee.Email
	FROM dbo.Lead a WITH (NOLOCK)
	INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
	LEFT JOIN LeadRecordAssociation c WITH (NOLOCK) ON a.IdLead = c.IdLead
	LEFT JOIN RecordLookup d WITH (NOLOCK) ON c.IdRecord = d.IdRecord
	INNER JOIN LeadType lt ON a.IdLeadType = lt.IdLeadType
	LEFT JOIN ContactEmails cee WITH (NOLOCK) ON a.IdContact = cee.Idcontact
		AND cee.[Primary] = 1
	LEFT JOIN ContactPhones cp WITH (NOLOCK) ON a.IdContact = cp.IdContact
		AND cp.[Primary] = 1
	WHERE a.IdLead = @IdLead
		AND ISNULL(c.IdRecord, '') <> 'BHHS-l-NOMLSID'

	SET @ClientIdWebsite = (
		SELECT TOP 1 ClientIdWebsite
		FROM Cache_ParentAccounts
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
		)

	SELECT @ProcessingAgentList = IdAgentTeamList
		,@RoutingMode = RoutingMode
		,@RoutingType = RoutingType
		,@NoOfRoutes = NoOfRoutes
		,@NotifiedAgentList = NotifiedAgentList
		,@Interval = Interval
		,@NewIdAgent = IdAgentTeamList
	FROM dbo.Process_LeadRouting WITH (NOLOCK)
	WHERE IdLead = @IdLead

	SELECT @IdNotificationPreference = ISNULL(a.IdNotificationPreference, 0)
		,@TemplateHeaderLogo = TemplateHeaderLogo
	FROM dbo.Configuration_Feature a WITH (NOLOCK)
	INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND (
			a.IdAccount = b.IdAccount
			OR a.IdAccount = 0
			)
	INNER JOIN dbo.Lead c WITH (NOLOCK) ON b.IdContact = c.IdContact
	WHERE c.IdLead = @IdLead

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	--IF @NoOfRoutes = 1
	--	AND (@RoutingType = 'Manager')
	--	SELECT @ProcessingAgentList = STUFF((
	--				SELECT ',' + Convert(VARCHAR, a.IdAppUser)
	--				FROM AppUser a
	--				INNER JOIN AppUser_Contexts b ON a.IdAppUser = b.IdAppUser
	--				INNER JOIN AppUser_Context_Roles c ON b.IdAppUserContext = c.IdAppUserContext
	--				INNER JOIN Roles d ON c.IdRole = d.IdRole
	--				WHERE d.RoleName = 'City Realty Manager'
	--					AND a.Active = 'Y'
	--				FOR XML PATH('')
	--				), 1, 1, '')

	IF @NoOfRoutes = 1
		AND (@RoutingType = 'Rental')
		BEGIN
			IF EXISTS (
					SELECT TOP 1 1
					FROM Configuration_LeadRouting_Region
					WHERE RegionIdWebsite = @ClientIdWebsite
					)
			BEGIN
				SET @ProcessingAgentList = (
						SELECT IdAgents
						FROM Configuration_LeadRouting_Region
						WHERE RegionIdWebsite = @ClientIdWebsite
						)
			END
			ELSE
			BEGIN
				SELECT @ProcessingAgentList = '537-aux00000308,1-aux00012000'
			END
		END

	----------------------------------------------------------------------------------------  
	-- Lead Routing  
	----------------------------------------------------------------------------------------  
	IF ISNULL(@ProcessingAgentList, '') <> '' --Routing Agent List Exists  
		IF (@FreezeRouting = 0) -- Not Frozen  
		BEGIN
			SET @VerificationCode = NEWID()

			--Update Lead's Routing Info  
			UPDATE dbo.Process_LeadRouting
			WITH (ROWLOCK)

			SET VerificationCode = @VerificationCode
				,LastActivated = GETDATE()
				,NotifiedAgentList = CASE 
					WHEN ISNULL(@ProcessingAgentList, '') <> ''
						THEN ISNULL(@NotifiedAgentList + ',', '') + @ProcessingAgentList
					ELSE @NotifiedAgentList
					END
				,LatestNotifiedAgent = CASE 
					WHEN ISNULL(@ProcessingAgentList, '') <> ''
						THEN @ProcessingAgentList
					ELSE LatestNotifiedAgent
					END
				,Interval = @Interval
				,NoOfRoutes = ISNULL(NoOfRoutes, 0) + 1
			WHERE IdLead = @IdLead
			SET @NoOfRoutes = ISNULL(@NoOfRoutes, 0) + 1

			--IF @NoOfRoutes = 2
			--	AND @RoutingType = 'Manager'
			--	UPDATE Process_LeadRouting
			--	SET Interval = 4320
			--	WHERE IdLead = @IdLead

			IF @NoOfRoutes = 2
				AND @RoutingType = 'Rental'
				UPDATE Process_LeadRouting
				SET Interval = 1440
				WHERE IdLead = @IdLead

			IF (
					@NoOfRoutes = 2
					AND @RoutingType = 'Manager'
					)
				OR (
					@NoOfRoutes = 3
					AND @RoutingType = 'Rental'
					)
				OR (
					@NoOfRoutes = 2
					AND @RoutingType IN('city-realty','clearing-center','city-realty-team')
					)
			BEGIN
				EXEC usp_Utility_CompleteLeadRouting @IdLead = @IdLead
					,@Comments = 'Automated Lead Routing Completed. Please Assign Manually.'

				IF @RoutingType NOT IN (
						'Manager'
						,'Rental'
						)
					EXEC [usp_ProcessLeadRouting_Notification] @IdLead = @IdLead
						,@Type = 'Lead Not Accepted'
						,@IdAgent = @ProcessingAgentList
			END
					-------------------------------------------------  
					-- Else Routing Continued  
					-------------------------------------------------  
			ELSE
			BEGIN
				
				IF @RoutingType = 'city-realty-team'
				BEGIN

				IF EXISTS(SELECT TOP 1 1 FROM dbo.Cache_Agent WHERE IdAgent = @NewIdAgent AND IdAccountGroup = @IdAccountGroup)
				SET @IsManager = 0			

				ELSE			

				SET @IsManager = 1
				END

				SELECT @IdEmailTemplate = IdEmailTemplate
					,@FromAddress = ISNULL(DefaultFrom, '')
					,@CCAddress = ISNULL(DefaultCC, '')
					,@BCCAddress = ISNULL(DefaultBCC, '')
					,@Subject = ISNULL([Subject], '')
					,@Message = ISNULL(Body, '')
				FROM dbo.EmailTemplate WITH (NOLOCK)
				WHERE IdEmailTemplateType = 40
					AND Active = 'Y'
					AND IdAccountGroup = @IdAccountGroup
					AND (
						IdAccount = @IdAccount
						OR IdAccount = 0
						)
					AND (
						(
							Name = 'Manager Routing'
							AND (
								@RoutingType = 'Manager'
								OR @RoutingType = 'Rental'
								OR (@RoutingType = 'city-realty-team' AND @IsManager = 1)
								)
							)
						OR (
							Name = 'Consultant Routing'
							AND (@RoutingType NOT IN (
								'Manager'
								,'Rental'
								,'city-realty-team'
								) OR (@RoutingType = 'city-realty-team' AND @IsManager = 0))
							)
						)

				IF @RoutingType = 'Manager'
					OR (
						@RoutingType = 'Rental'
						AND @NoOfRoutes = 1
						)
					OR (@RoutingType = 'city-realty-team' AND @IsManager = 1)
					INSERT INTO #AgentEmailList_DE (
						IdAgent
						,AgentEmail
						,ContactMobile
						,AgentPhonePrimary
						,AgentPhoneOffice
						,AgentTitle
						,AgentUrl
						,AgentPhoto
						,IdAppUser
						)
					SELECT DISTINCT IdAgent = b.IdAgent
						,AgentEmail = a.Email
						,ContactMobile = ISNULL(a.ContactMobile, b.AgentPhoneMobile)
						,b.AgentPhonePrimary
						,b.AgentPhoneOffice
						,b.AgentTitle
						,b.AgentUrl
						,b.AgentPhoto
						,a.IdAppUser
					FROM dbo.vw_AppUser_AppUserContexts a WITH (NOLOCK)
					LEFT JOIN Cache_Agent b WITH (NOLOCK) ON a.IdAgent = b.IdAgent
						AND a.IdAccountGroup = b.IdAccountGroup
						AND a.IdAccount = b.IdAccount
						AND a.DefaultContext = 1
					WHERE a.IdAppUser IN (
							SELECT a.Value
							FROM dbo.Split(@ProcessingAgentList, ',') a
							WHERE ISNULL(a.Value, '') <> ''
							)
						AND a.IdAccountGroup = @IdAccountGroup

					--	UNION

					--	SELECT '',
					--	'leads@mail.rechat.com',
					--	'',
					--	'',
					--	'',
					--	'',
					--	'',
					--	'',
					--	0
					--	WHERE @RoutingType = 'Manager'
					--OR (
					--	@RoutingType = 'Rental'
					--	AND @NoOfRoutes = 1)

				IF @RoutingType NOT IN (
						'Manager'
						,'Rental'
						)
					OR (
						@RoutingType = 'Rental'
						AND @NoOfRoutes = 2
						)
					OR (@RoutingType = 'city-realty-team' AND @IsManager = 0)
					INSERT INTO #AgentEmailList_DE (
						IdAgent
						,AgentEmail
						,ContactMobile
						,AgentPhonePrimary
						,AgentPhoneOffice
						,AgentTitle
						,AgentUrl
						,AgentPhoto
						,IdAppUser
						)
					SELECT DISTINCT IdAgent = b.IdAgent
						,AgentEmail = a.Email
						,ContactMobile = ISNULL(a.ContactMobile, b.AgentPhoneMobile)
						,b.AgentPhonePrimary
						,b.AgentPhoneOffice
						,b.AgentTitle
						,b.AgentUrl
						,b.AgentPhoto
						,a.IdAppUser
					FROM dbo.vw_AppUser_AppUserContexts a WITH (NOLOCK)
					LEFT JOIN Cache_Agent b WITH (NOLOCK) ON a.IdAgent = b.IdAgent
						AND a.IdAccountGroup = b.IdAccountGroup
						AND a.IdAccount = b.IdAccount
						AND a.DefaultContext = 1
					WHERE a.IdAgent IN (
							SELECT a.Value
							FROM dbo.Split(@ProcessingAgentList, ',') a
							WHERE ISNULL(a.Value, '') <> ''
							)
						AND a.IdAccountGroup = @IdAccountGroup

				IF (
						@NoOfRoutes = 1
						AND @RoutingType = 'Manager'
						)
				SET @NotifiedAgentName = 'CC and CR Manager Routing'
					
				IF (
						@RoutingType = 'Rental'
						AND @NoOfRoutes = 1
						)
					SET @NotifiedAgentName = 'Clearing Center Manager'

				--IF @NoOfRoutes = 2
				--	AND @RoutingType = 'Manager'
				--	SET @NotifiedAgentName = 'City Realty Manager'

				IF @RoutingType = 'Rental'
					AND @NoOfRoutes = 2
					SET @NotifiedAgentName = 'Rental Routing'

				IF @RoutingType = 'city-realty-team'
					AND @IsManager = 1
				BEGIN

					SELECT @NotifiedAgentName = LTRIM(RTRIM(ISNULL(FirstName, '') + ' ' + ISNULL(LastName, '')))
				FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
				WHERE IdAppUser = @NewIdAgent
					AND IdAccountGroup = @IdAccountGroup
					AND DefaultContext = 1

				END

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

			IF @RoutingType = 'Manager'
				OR (
					@RoutingType = 'Rental'
					AND @NoOfRoutes = 1
					)
				OR (@RoutingType = 'city-realty-team'
					AND @IsManager = 1)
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
					,RoutingType
					,IdLead
					,NoOfRoutes
					)
				SELECT FromAddress = @FromAddress
					,ReplyToAddress = ''
					,ToAddress = AgentEmail
					,CCAddress = @CCAddress
					--,BCCAddress = 'praveen@gabriels.net,vinoth@gabriels.net,,praveennrjobs@gmail.com,senthil@gabriels.net,acehan@GABRIELS.NET,rpetrescu@GABRIELS.NET'  
					,BCCAddress = 'praveen@gabriels.net,praveennrjobs@gmail.com,senthil@gabriels.net,senthilmserd@gmail.com,mailforvinoth.s@gmail.com'
					,[Subject] = @Subject
					,Body = REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(ISNULL(@Message, ''), '{{LeadRoutingCode}}', @VerificationCode + '~' + convert(VARCHAR, IdAppUser)), '{{EmailServiceUrl}}', dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')), '{{AgentName}}', ISNULL(@NotifiedAgentName, '')), '{{TemplateHeaderLogo}}', ISNULL(@TemplateHeaderLogo, '')), '{{ListingAddress}}', ISNULL(@ListingAddress, '')), '{{LeadType}}', ISNULL(@LeadType, '')), '{{ContactName}}', ISNULL(@ContactName, '')), '{{Title}}', ISNULL(@ListingAddress, '')), '{{{Message}}}', ISNULL(@ListingNote, '')), '{{AgentPhoto}}', ISNULL(AgentPhoto, '')), '{{AgentTitle}}', ISNULL(AgentTitle, '')), '{{AgentPhonePrimary}}', ISNULL(AgentPhonePrimary, '')), '{{AgentPhoneOffice}}', ISNULL(AgentPhoneOffice, '')), '{{AgentEmail}}', ISNULL(AgentEmail, '')), '{{AgentUrl}}', ISNULL(AgentUrl, '')), '{{ContactEmail}}', ISNULL(@ContactEmail, '')), '{{ContactPhone}}', ISNULL(@ContactPhone, ''))
					,Headers = ''
					,Attachments = ''
					,DateCreated = GETDATE()
					,IdSMTPConfig = ISNULL(@IdSmtpConfig, 3)
					,IsPriority = 1
					,@RoutingType
					,@IdLead
					,@NoOfRoutes
				FROM #AgentEmailList_DE
				WHERE ISNULL(AgentEmail, '') <> ''

			IF @RoutingType <> 'Manager'
				OR (
					@RoutingType = 'Rental'
					AND @NoOfRoutes = 2
					)
				OR (@RoutingType = 'city-realty-team'
					AND @IsManager = 0)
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
					,RoutingType
					,IdLead
					,NoOfRoutes
					)
				SELECT FromAddress = @FromAddress
					,ReplyToAddress = ''
					,ToAddress = AgentEmail
					,CCAddress = @CCAddress
					--,BCCAddress = 'praveen@gabriels.net,vinoth@gabriels.net,praveennrjobs@gmail.com,senthil@gabriels.net,acehan@GABRIELS.NET,rpetrescu@GABRIELS.NET'  
					,BCCAddress = 'praveen@gabriels.net,praveennrjobs@gmail.com,senthil@gabriels.net,senthilmserd@gmail.com,mailforvinoth.s@gmail.com'
					,[Subject] = @Subject
					,Body = REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(ISNULL(@Message, ''), '{{LeadRoutingCode}}', @VerificationCode + '~' + IdAgent), '{{EmailServiceUrl}}', dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl')), '{{AgentName}}', ISNULL(@NotifiedAgentName, '')), '{{TemplateHeaderLogo}}', ISNULL(@TemplateHeaderLogo, '')), '{{ListingAddress}}', ISNULL(@ListingAddress, '')), '{{LeadType}}', ISNULL(@LeadType, '')), '{
{ContactName}}', ISNULL(@ContactName, '')), '{{Title}}', ISNULL(@ListingAddress, '')), '{{{Message}}}', ISNULL(@ListingNote, '')), '{{AgentPhoto}}', ISNULL(AgentPhoto, '')), '{{AgentTitle}}', ISNULL(AgentTitle, '')), '{{AgentPhonePrimary}}', ISNULL(AgentPhonePrimary, '')), '{{AgentPhoneOffice}}', ISNULL(AgentPhoneOffice, '')), '{{AgentEmail}}', ISNULL(AgentEmail, '')), '{{AgentUrl}}', ISNULL(AgentUrl, '')), '{{ContactEmail}}', ISNULL(@ContactEmail, '')), '{{ContactPhone}}', ISNULL(@ContactPhone, ''))
					,Headers = ''
					,Attachments = ''
					,DateCreated = GETDATE()
					,IdSMTPConfig = ISNULL(@IdSmtpConfig, 3)
					,IsPriority = 1
					,@RoutingType
					,@IdLead
					,@NoOfRoutes
				FROM #AgentEmailList_DE
				WHERE ISNULL(AgentEmail, '') <> ''

			-------------------------------------------------  
			-- Update Activity  
			-------------------------------------------------  
			SET @ActivityComments = 'Automated Lead Routing. Routing Email Sent ' + @NotifiedAgentName

			EXEC usp_CRM_AppendLeadActivity @IdLead = @IdLead
				,@IdLeadContact = @IdContact
				,@ActivityType = 1120
				,@IdAgent = ''
				,@IdRecord = ''
				,@Comments = @ActivityComments
				,@IdContact = @IdContact
		END
END
GO
GRANT EXEC
	ON [usp_Utility_ProcessLeadRouting_DE]
	TO CRM