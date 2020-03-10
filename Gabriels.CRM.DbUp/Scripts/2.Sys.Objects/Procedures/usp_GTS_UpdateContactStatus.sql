SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GTS_UpdateContactStatus') IS NOT NULL
	DROP PROCEDURE usp_GTS_UpdateContactStatus
GO

CREATE PROCEDURE [dbo].[usp_GTS_UpdateContactStatus]
	@IdContact INT,
	@AuthenticationToken VARCHAR(500),
	@IdContactStatus INT,
	@Reason VARCHAR(50) = NULL,
	@Competitor VARCHAR(MAX) = NULL,
	@Comments NVARCHAR(MAX) = ''
AS
BEGIN

	--Purpose: Used to update Lead Status specifically on the GTS version of CRM. Other versions uses usp_CRM_UpdateLead.
	
	--Rules: Lead Status 60 (Closed) => Convert to Customer
	--		 Lead Status 100 (Lost) => Convert to Lost Lead
	--		 Other Lead Statuses => Update Lead as normal


	------------------------------------------------------------------------------------------------------------------
	-- Temp Variables
	------------------------------------------------------------------------------------------------------------------
	
	DECLARE @IdAccount INT,
			@IdAccountGroup INT,
			@IdAgent VARCHAR(50),
			@IdLead INT,
			@IdAgent_Old VARCHAR(50),
			@ContactStatusName VARCHAR(50),
			@CustomerName VARCHAR(100)


	------------------------------------------------------------------------------------------------------------------
	-- User Level Validations
	------------------------------------------------------------------------------------------------------------------
	
	SELECT
		@IdAccount			= IdAccount,
		@IdAccountGroup		= IdAccountGroup,
		@IdAgent			= CASE WHEN RecordType = 2 THEN IdRecord ELSE NULL END
	FROM dbo.AppUser
	WHERE AuthenticationToken = @AuthenticationToken


	SET	@IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount) 


	SELECT @IdLead = IdLead FROM [Lead] WITH(NOLOCK) WHERE IdContact = @IdContact


	------------------------------------------------------------------------------------------------------------------
	-- Get Contact Info
	------------------------------------------------------------------------------------------------------------------

	SELECT		
		@IdAgent_Old	= ISNULL(IdAgent,''),		--Current Agent (used when converting to customer)
		@CustomerName	= ISNULL(Firstname,'')+' '+ISNULL(LastName,'')
	FROM dbo.Contact WITH(NOLOCK)
	WHERE IdContact = @IdContact
	

	------------------------------------------------------------------------------------------------------------------
	-- Update Contact Status
	------------------------------------------------------------------------------------------------------------------

	UPDATE dbo.Contact
	SET IdContactStatus = @IdContactStatus
	WHERE IdContact = @IdContact


	------------------------------------------------------------------------------------------------------------------
	-- Convert to Customer
	------------------------------------------------------------------------------------------------------------------

	--Lead Status Submitted as "Closed"
	IF @IdContactStatus = 60
		BEGIN
			
			--Append Activity "Status Changed" and note that it's Closed status first
			EXEC dbo.usp_CRM_AppendLeadActivity 
				@IdLead = @IdLead,
				@ActivityType = 40,
				@IdAgent = @IdAgent,
				@IdRecord = @Reason,
				@Comments = 'Closed'


			--Create New Customer
			EXEC dbo.usp_GTS_UpdateCustomerInfo
				@IdLead = @IdLead,
				@IdAgent_Sales = @IdAgent_Old


			--Update Lead to "Customer - Implementation" status
			UPDATE dbo.Contact
			SET IdContactStatus = 1200
			WHERE IdContact = @IdContact


			--Reassign Agent to "Thomas Morgan"
			EXEC usp_CRM_ReassignLead
				@IdLead = @IdLead,
				@IdAgent = '435-me279505',
				@Comments = NULL


			--Send Email to "Thomas Morgan", BCCing Brian
			INSERT INTO dbo.Queue_Email
			(
				FromAddress, ReplyToAddress, ToAddress, CCAddress, BCCAddress, [Subject], Body, Headers, Attachments, DateCreated,
				IdSMTPConfig, IdCampaignEmail
			)
			SELECT
				FromAddress			= 'Lead Routing Notification <crm@gabriels.net>',
				ReplyToAddress		= '',
				ToAddress			= 'tmorgan@gabriels.net',
				CCAddress			= 'agarcia@GABRIELS.NET',
				BCCAddress			= 'praveen@gabriels.net,ragul@gabriels.net,ramkumar@gabriels.net,vinoth@gabriels.net',
				[Subject]			= 'New Customer Available',
				Body				= 'A new customer "' + @CustomerName + '" is available and ready for CSM assignment.',
				Headers				= '',
				Attachments			= '',
				DateCreated			= GETDATE(),
				IdSMTPConfig		= 0,
				IdCampaignEmail		= NULL
			
		END


	------------------------------------------------------------------------------------------------------------------
	-- Convert to Lost Lead
	------------------------------------------------------------------------------------------------------------------

	--Lead Status Submitted as "Lost"
	ELSE IF @IdContactStatus = 100
		BEGIN			
			SET @Comments = ISNULL(@Comments,'') + '<br/><strong>Reason:</strong>' + @Reason + '<br/><strong>Competitor:</strong>' + @Competitor
		END
	

	------------------------------------------------------------------------------------------------------------------
	-- Log "Status Changed" Activity
	------------------------------------------------------------------------------------------------------------------

	SELECT TOP 1 @ContactStatusName = Name
	FROM dbo.Configuration_ContactStatus WITH(NOLOCK)
	WHERE IdContactStatus = @IdContactStatus
	

	--Log status change activity if not "Closed". The "Closed" activity is logged during Convert to Customer (check sections above)
	IF @IdContactStatus <> 60
		BEGIN
			EXEC dbo.usp_CRM_AppendLeadActivity 
				@IdLead = @IdLead,
				@ActivityType = 40,
				@IdAgent = @IdAgent,
				@IdRecord = @Reason,
				@Comments = @ContactStatusName
		END
		
	
	IF ISNULL(@Comments,'') <> ''
		BEGIN
			EXEC dbo.usp_CRM_AppendLeadActivity 
				@IdLead = @IdLead,
				@ActivityType = 30,
				@IdAgent = @IdAgent,
				@IdRecord = '',
				@Comments = @Comments
		END

	
	--------------------------------------------
	-- Update Signature
	--------------------------------------------

	IF (@IdAccountGroup IS NOT NULL
			AND @IdAccount IS NOT NULL)
		BEGIN
			--Update six related signatures (Lead + Old Agent, Lead + New Agent, Lead + No Agent,
			--								 Contact + Old Agent, Contact + New Agent, Contact + No Agent)
			DECLARE @IdAccountGroupList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccountGroup)
														+ REPLICATE('^' + CONVERT(VARCHAR,@IdAccountGroup),5),
					@IdAccountList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccount)
														+ REPLICATE('^' + CONVERT(VARCHAR,@IdAccount),5),
					@IdAgentList VARCHAR(MAX) = ISNULL(@IdAgent,'') + '^' + ISNULL(@IdAgent_Old,'') + '^^'
												+ ISNULL(@IdAgent,'') + '^' + ISNULL(@IdAgent_Old,'') + '^',
					@IdCacheTypeList VARCHAR(MAX) = '100^100^100^200^200^200',
					@SignatureList VARCHAR(MAX) = CONVERT(VARCHAR(100),NEWID())
													+ REPLICATE('^' + CONVERT(VARCHAR(100),NEWID()),5)
			
			EXEC usp_Utility_UpdateCacheSignatureList
					@IdAccountGroupList = @IdAccountGroupList,
					@IdAccountList = @IdAccountList,
					@IdAgentList = @IdAgentList,
					@IdCacheTypeList = @IdCacheTypeList,
					@SignatureList = @SignatureList
		END

END

GO

GRANT EXEC
	ON [dbo].usp_GTS_UpdateContactStatus
	TO [crm]