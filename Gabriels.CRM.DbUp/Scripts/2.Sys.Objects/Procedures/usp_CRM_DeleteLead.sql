
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_DeleteLead') IS NOT NULL
    DROP PROCEDURE usp_CRM_DeleteLead
GO

Create PROCEDURE [dbo].[usp_CRM_DeleteLead]
	@IdAppUser INT,
	@IdLead INT,
	@RemoveContact CHAR(1) = 'Y',
	@MarkSpam VARCHAR(1) = 'N',
	@IdContact INT=NULL
AS
BEGIN

	--------------------------------------
	-- Temporary Variables
	--------------------------------------
	
	DECLARE 
			@IdAccountGroup INT,
			@IdAccount INT,
			@IdAgent VARCHAR(50),
			@IdCampaign INT,
			@Email VARCHAR(100)


	--------------------------------------
	-- Get Details
	--------------------------------------

	--SELECT @IdContact = IdContact
	--FROM dbo.Lead
	--WHERE IdLead = @IdLead
	
	
	SELECT
		@IdAccountGroup	= IdAccountGroup,
		@IdAccount		= IdAccount,
		@IdAgent		= IdAgent,
		@Email			= Email
	FROM dbo.Contact
	WHERE IdContact = @IdContact
	
	
	--------------------------------------
	-- Deactivate Lead & Contact
	--------------------------------------
	
	UPDATE dbo.Lead
	SET IdLeadStatus = -10
	WHERE IdLead = @IdLead

	
	IF @RemoveContact = 'Y' AND @IdContact > 0
		BEGIN
			UPDATE dbo.Contact
			SET Active = 0
			WHERE IdContact = @IdContact

			EXEC [usp_CRM_DeleteContact] @IdAppUser = @IdAppUser, @IdContact = @IdContact
		END

	IF @MarkSpam = 'Y' AND NOT EXISTS (SELECT 1 FROM dbo.SpamEmails WHERE IdAccountGroup=@IdAccountGroup AND IdAccount=@IdAccount AND Email=@Email)
		INSERT INTO dbo.SpamEmails
		        ( IdAccountGroup ,
		          IdAccount ,
		          Email ,
		          DateTime ,
		          IdSpamRule ,
		          Comments
		        )
		SELECT IdAccountGroup,
			IdAccount,
			Email,
			GETDATE(),
			0,
			'Manual Mark as Spam' 
		FROM dbo.Contact
		WHERE IdContact = @IdContact		
	
	
	--------------------------------------
	-- Deactivate Campaigns & Events
	--------------------------------------
	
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
GO

GRANT EXEC ON [dbo].usp_CRM_DeleteLead TO [crm]