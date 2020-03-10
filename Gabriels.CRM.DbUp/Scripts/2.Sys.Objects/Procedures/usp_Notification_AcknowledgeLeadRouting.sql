
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Notification_AcknowledgeLeadRouting') IS NOT NULL
    DROP PROCEDURE usp_Notification_AcknowledgeLeadRouting
GO
create Procedure [dbo].[usp_Notification_AcknowledgeLeadRouting]
@VerificationCode VARCHAR(4000)

AS
BEGIN

	--VerificationCode = [LeadRouting Verification Code] + ~ + [IdAgent] (i.e. E14D62A6-45FA-4DE5-A927-D943B580C71D~435-me279485
	
	----------------------------------------------------------------------------------------
	-- Temp Variables & Tables
	----------------------------------------------------------------------------------------

	DECLARE @IdLead INT,
			@IdContact INT,
			@IdAccountGroup INT,
			@IdAccount INT,
			@IdAgent VARCHAR(50),
			@Host VARCHAR(200),
			@RoutingCode VARCHAR(4000),
			@RoutingMode INT,
			@LatestNotifiedAgent VARCHAR(50)


	----------------------------------------------------------------------------------------
	-- Split VerificationCode In Components
	----------------------------------------------------------------------------------------

	--Code
	SELECT @RoutingCode = Value
	FROM dbo.Split(@VerificationCode,'~')
	WHERE Id = 1


	--IdAgent
	SELECT @IdAgent = Value
	FROM dbo.Split(@VerificationCode,'~')
	WHERE Id = 2


	----------------------------------------------------------------------------------------
	-- Validate Lead Details By Routing Code
	----------------------------------------------------------------------------------------

	SELECT
		@IdLead					= a.IdLead,
		@RoutingMode			= d.RoutingMode,
		@LatestNotifiedAgent	= a.LatestNotifiedAgent,
		@IdContact				= c.IdContact,
		@IdAccountGroup			= c.IdAccountGroup,
		@IdAccount				= c.IdAccount
	FROM dbo.Process_LeadRouting a
		INNER JOIN dbo.Lead b
			ON a.IdLead = b.IdLead
		INNER JOIN dbo.Contact c
			ON b.IdContact = c.IdContact
		INNER JOIN dbo.Configuration_LeadRouting d
			ON c.IdAccountGroup = d.IdAccountGroup AND (c.IdAccount = d.IdAccount OR d.IdAccount=0)
	WHERE a.VerificationCode = @RoutingCode


	----------------------------------------------------------------------------------------
	-- Validate Agent
	----------------------------------------------------------------------------------------
	
	--Invalid Routing Mode
	IF NOT EXISTS (SELECT *
				   FROM dbo.LeadRoutingType
				   WHERE RoutingMode = ISNULL(@RoutingMode,-1))
		BEGIN
			SET @IdAgent = NULL
			SET @IdLead = NULL
		END
	
	
	--Round Robin or Round Robin Floor Duty (Agent should be last notified agent)
	IF @RoutingMode IN (0,2) AND @IdAgent <> @LatestNotifiedAgent
		BEGIN
			SET @IdAgent = NULL
			SET @IdLead = NULL
		END


	--Pool Round Robin (Agent should be part of last notified team)
	IF @RoutingMode = 1 AND NOT EXISTS (SELECT *
										FROM dbo.Team a
											INNER JOIN dbo.TeamAgentAssociation b
												ON a.IdTeam = b.IdTeam
										WHERE a.IdTeam = @LatestNotifiedAgent AND b.IdAgent = @IdAgent)
		BEGIN
			SET @IdAgent = NULL
			SET @IdLead = NULL
		END


	----------------------------------------------------------------------------------------
	-- Acknowledge Lead Routing
	----------------------------------------------------------------------------------------
	
	IF (@IdLead IS NOT NULL) AND (@IdAgent IS NOT NULL)
		BEGIN
		
			----------------------------------------
			-- Reassign Lead
			----------------------------------------

			EXEC dbo.usp_CRM_ReassignLead
				@IdLead	= @IdLead,
				@IdAgent = @IdAgent,
				@Comments = 'Automated Lead Routing',
				@IdNotificationType = 22 --Lead Routing Confirmation


			----------------------------------------
			-- Archive Lead Routing
			----------------------------------------
			
			INSERT INTO dbo.Archive_LeadRouting
			(
				IdLead, LastActivated, VerificationCode, NotifiedAgentList, LatestNotifiedAgent
			)
			SELECT
				IdLead, GETDATE(), VerificationCode, NotifiedAgentList, LatestNotifiedAgent
			FROM Process_LeadRouting    
			WHERE IdLead = @IdLead


			DELETE FROM dbo.Process_LeadRouting WHERE IdLead =@IdLead


			----------------------------------------
			-- Update Activity
			----------------------------------------

			EXEC usp_CRM_AppendLeadActivity
				@IdLead = @IdLead,
				@IdLeadContact = @IdContact,
				@ActivityType = 1115,
				@IdAgent = '',
				@IdRecord = '',
				@Comments = 'Automated Lead Routing Completed.',
				@IdContact = @IdContact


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


		IF ISNULL(@IdLead,0)=0
		BEGIN

		SELECT @IdAgent = Value
			FROM dbo.Split(@VerificationCode,'~')
		WHERE Id = 2

		SELECT @IdLead=a.Idlead,
				@IdContact=b.IdContact 
			FROM Archive_LeadRouting a
				INNER JOIN Lead b
					ON a.IdLead=b.Idlead
				INNER JOIN Contact c
					ON b.IdContact=c.IdContact
		WHERE a.VerificationCode = @RoutingCode
			AND c.IdAgent=@IdAgent

		END
	

	----------------------------------------------------------------------------------------
	-- Get Host
	----------------------------------------------------------------------------------------
	
	SELECT @Host = WebsiteUrl
	FROM dbo.Configuration_AccountGroupCRMUrlAssociation a
		INNER JOIN dbo.Contact ct
			ON a.IdAccountGroup = ct.IdAccountGroup AND (a.IdAccount = ct.IdAccount OR a.IdAccount=0)
		INNER JOIN dbo.Lead b
			ON ct.IdContact = b.IdContact	
	WHERE IdLead = @IdLead


	IF @Host IS NULL
		BEGIN
			SELECT @Host = WebsiteUrl
			FROM dbo.Configuration_AccountGroupCRMUrlAssociation a
				INNER JOIN dbo.Contact ct
					ON a.IdAccountGroup = ct.IdAccountGroup
				INNER JOIN dbo.Lead b
					ON ct.IdContact = b.IdContact	
			WHERE IdLead = @IdLead
		END
	
	
	----------------------------------------------------------------------------------------
	-- Return Results
	----------------------------------------------------------------------------------------
	
	SELECT
		IdLead	= ISNULL(@IdLead, 0),
		IdContact = ISNULL(@IdContact, 0),
		Host	= ISNULL(@Host, 'crm.gabriels.net')	
	
END


GO

GRANT EXEC ON [dbo].usp_Notification_AcknowledgeLeadRouting TO [crm]
