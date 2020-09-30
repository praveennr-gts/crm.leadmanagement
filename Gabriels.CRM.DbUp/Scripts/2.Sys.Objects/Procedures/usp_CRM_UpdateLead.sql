
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateLead') IS NOT NULL
    DROP PROCEDURE usp_CRM_UpdateLead
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateLead]
	@IdLead INT,
	@Comments NVARCHAR(MAX),
	@IdLeadStatus INT,
	@IdLeadType INT,
	@IdAppUserContext INT = NULL,
	@LeadFlag VARCHAR(MAX) = NULL,
	@IdContact INT
AS
BEGIN

	--------------------------------------------
	-- Temp Variables
	--------------------------------------------
	
	DECLARE @IdAccount INT,
			@IdAccountGroup INT,
			@IdAgent VARCHAR(50),
			@RecordType INT,
			@CompanyLeadFlag VARCHAR(100)
	

	---------------------------------------------------
	-- User Level Validations
	---------------------------------------------------

	
	SELECT
		@IdAccount			= IdAccount,
		@IdAccountGroup		= IdAccountGroup,
		@IdAgent			= CASE WHEN RecordType = 2 THEN IdAgent ELSE NULL END,
		@RecordType			= RecordType
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext


	SET	@IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount) 


	SET @LeadFlag = CASE WHEN ISNULL(@RecordType,2) > 2 THEN @LeadFlag ELSE NULL END		--Only Broker-level users can set LeadFlag
	
	
	--------------------------------------------
	-- Update Lead & Contact
	--------------------------------------------

	DECLARE @CurrentStatus AS INT


	SELECT @CurrentStatus = IdLeadStatus,
	@CompanyLeadFlag = ISNULL(LeadFlag,'')
	FROM dbo.Lead
	WHERE IdLead = @IdLead


	UPDATE dbo.Lead
	SET IdLeadStatus = @IdLeadStatus,
		IdLeadType = @IdLeadType,
		LeadFlag = ISNULL(@LeadFlag,LeadFlag)
	WHERE IdLead = @IdLead





	--------------------------------------------
	-- Update Lead Activity
	--------------------------------------------

	---DECLARE @IdContact INT
    

	SELECT @IdContact = IdContact
	FROM dbo.Lead
	WHERE IdLead = @IdLead


	EXEC usp_CRM_AppendLeadActivity
		@IdLead = @IdLead,
		@IdLeadContact = @IdContact,
		@ActivityType = 1010,
		@IdAgent = @IdAgent,
		@IdRecord = '',
		@Comments = @Comments,
		@IdContact = @IdContact



	IF @CurrentStatus <> @IdLeadStatus
		BEGIN

			DECLARE @LeadStatusName NVARCHAR(100),
					@IdCampaign INT


			SELECT @LeadStatusName = Name
			FROM dbo.LeadStatus
			WHERE IdLeadStatus = @IdLeadStatus	 
			

			EXEC usp_CRM_AppendLeadActivity
				@IdLead = @IdLead,
				@IdLeadContact = @IdContact,
				@ActivityType = 40,
				@IdAgent = @IdAgent,
				@IdRecord = '',
				@Comments = @LeadStatusName,
				@IdContact = @IdContact

			IF @IdAccountGroup=514 AND @IdLeadStatus=90----Lead Status Dead logic for BHHSNJ
			BEGIN
				SELECT IdCampaign
					INTO #ActiveCampaigns
				FROM dbo.Campaign
				WHERE IdLead = @IdLead
					AND Active = 'Y'

				SELECT @IdCampaign = MIN(IdCampaign)
									FROM #ActiveCampaigns

				WHILE @IdCampaign IS NOT NULL
				BEGIN

				EXEC usp_CRM_UpdateCampaign
				@IdCampaign = @IdCampaign,
				@Active = 'N'

				SELECT @IdCampaign = MIN(IdCampaign)
									FROM #ActiveCampaigns
									WHERE IdCampaign > @IdCampaign
				END
				END 

		END

			----Kuper Automated Lead Assignment KUPER-409
		IF @IdAccountGroup=10 AND @IdAccount=874
		IF ISNULL(@IdAgent,'')<>'' AND @IdLeadStatus=50 AND @CompanyLeadFlag='Company Lead'
		BEGIN

		EXEC usp_CRM_ReassignLead
						@IdLead = @IdLead,
						@IdAgent = '',
						@Comments = 'Automated Lead Reassignment - Marked as Cold by Agent'

		END

	--------------------------------------------
	---- Update Signature
	----------------------------------------------
	
	--SELECT
	--	@IdAccountGroup	= a.IdAccountGroup,
	--	@IdAccount		= a.IdAccount,
	--	@IdAgent		= a.IdAgent
	--FROM dbo.Contact a
	--	INNER JOIN dbo.Lead b
	--		ON a.IdContact = b.IdContact
	--WHERE b.IdLead = @IdLead	
	

	--IF (@IdAccountGroup IS NOT NULL
	--		AND @IdAccount IS NOT NULL)
	--	BEGIN
	--		--Update two related signatures (Lead + Agent, Lead + No Agent, Contact + Agent, Contact + No Agent)
	--		DECLARE @IdAccountGroupList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccountGroup)
	--													+ REPLICATE('^' + CONVERT(VARCHAR,@IdAccountGroup),3),
	--				@IdAccountList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccount)
	--												+ REPLICATE('^' + CONVERT(VARCHAR,@IdAccount),3),
	--				@IdAgentList VARCHAR(MAX) = ISNULL(@IdAgent,'') + '^^' + ISNULL(@IdAgent,'') + '^',
	--				@IdCacheTypeList VARCHAR(MAX) = '100^100^200^200',
	--				@SignatureList VARCHAR(MAX) = CONVERT(VARCHAR(100),NEWID())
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

GRANT EXEC ON [dbo].usp_CRM_UpdateLead TO [crm]