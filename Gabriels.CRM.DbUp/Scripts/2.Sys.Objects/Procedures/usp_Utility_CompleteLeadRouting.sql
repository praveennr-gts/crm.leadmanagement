SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_CompleteLeadRouting]
	@IdLead INT,
	@Comments VARCHAR(MAX) = NULL
AS
BEGIN

	----------------------------------------------------------------------------------------
	-- Temporary Variables
	----------------------------------------------------------------------------------------
	
	DECLARE @IdContact INT,
			@IdAccountGroup INT,
			@IdAccount INT,
			@IdAdminUser VARCHAR(50),
			@IdAgent VARCHAR(50)    
	----------------------------------------------------------------------------------------
	-- Get/Clean Variables
	----------------------------------------------------------------------------------------
                        
	SELECT @IdAgent = b.IdAgent,
	@IdContact = a.IdContact
	FROM dbo.Lead a WITH(NOLOCK)
		INNER JOIN dbo.Contact b WITH(NOLOCK)
			ON a.IdContact = b.IdContact
	WHERE a.IdLead = @IdLead

	--Get Admin/Broker IdRecord
	SELECT
		@IdAccountGroup		= c.IdAccountGroup,
		@IdAccount			= c.IdAccount,
		@IdAdminUser		= c.IdAgent
	FROM dbo.Lead a WITH(NOLOCK)
		INNER JOIN dbo.Contact b WITH(NOLOCK)
			ON a.IdContact = b.IdContact
		INNER JOIN dbo.vw_AppUser_AppUserContexts c WITH(NOLOCK)
			ON b.IdAccountGroup = c.IdAccountGroup AND b.IdAccount = c.IdAccount
	WHERE c.RecordType = 3
		AND IdLead = @IdLead


	IF @IdAccountGroup=747
	BEGIN

	SELECT @IdAgent=AssignAgent FROM ChristianShane_LeadRouting_Log
	WHERE IdLead=@IdLead

	IF ISNULL(@IdAgent,'')=''
	SET @IdAgent='me324798'

	END

	IF @IdAccountGroup=879
	BEGIN
		IF ISNULL(@IdAgent,'')=''
		SET @IdAgent='df25071019148798801137'
	END

		IF @IdAccountGroup = 585
		BEGIN
			DECLARE @IdContactType INT

			SET @IdContactType = (
					SELECT IdContactType
					FROM Contact_ContactTypes
					WHERE [Name] = 'Unassigned Lead'
					)

			INSERT INTO ContactTypes (
				IdContact
				,IdContactType
				)
			SELECT @IdContact
				,@IdContactType

			IF ISNULL(@IdAgent, '') = ''
				SET @IdAgent = 'me327243'
		END


	--Clean Comments
	SET @Comments = COALESCE(NULLIF(@Comments,''), 'Automated Lead Routing Completed. Please Assign Manually.');
	
	----------------------------------------------------------------------------------------
	-- Cancel Lead Routing
	----------------------------------------------------------------------------------------

	--Lead Routing is occurring for this Lead
	IF EXISTS (SELECT * FROM dbo.Process_LeadRouting WITH(NOLOCK) WHERE IdLead = @IdLead)
		BEGIN

			--Archive
			INSERT INTO dbo.Archive_LeadRouting
			(
				IdLead, LastActivated, VerificationCode, NotifiedAgentList, LatestNotifiedAgent
			)
			SELECT
				IdLead, GETDATE(), VerificationCode, NotifiedAgentList, LatestNotifiedAgent
			FROM Process_LeadRouting  WITH(NOLOCK)   
			WHERE IdLead = @IdLead

		
			--Remove From Lead Routing
			DELETE FROM dbo.Process_LeadRouting  WHERE IdLead = @IdLead

			DECLARE @IdWebsite INT
				,@IdNotificationType INT

			SELECT @IdWebsite = IdWebsite
			FROM Cache_ParentAccounts WITH (NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount

			SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE [Description] = 'Missed Lead Routing'

			IF EXISTS (
					SELECT TOP 1 1
					FROM Configuration_LeadNotification
					WHERE IdWebsite = @IdWebsite
						AND IdNotificationType = @IdNotificationType
						AND [Subject] = 'Missed Lead Routing' AND ISNULL(@IdAgent ,'')=''
					)
			BEGIN
				EXEC dbo.usp_CRM_ReassignLead 
				@IdLead = @IdLead, -- int
			    @IdAgent = @IdAgent, -- nvarchar(50)
			    @Comments = @Comments, -- nvarchar(max)
			    @ActivityType = 1110, -- int
			    @IdNotificationType = @IdNotificationType -- int
			END
			
			ELSE

			BEGIN

			EXEC dbo.usp_CRM_ReassignLead 
				@IdLead = @IdLead, -- int
			    @IdAgent = @IdAgent, -- nvarchar(50)
			    @Comments = @Comments, -- nvarchar(max)
			    @ActivityType = 1110, -- int
			    @IdNotificationType = 22 -- int
			END			
		END

END
GO

GRANT EXEC
	ON [dbo].usp_Utility_CompleteLeadRouting
	TO [crm]