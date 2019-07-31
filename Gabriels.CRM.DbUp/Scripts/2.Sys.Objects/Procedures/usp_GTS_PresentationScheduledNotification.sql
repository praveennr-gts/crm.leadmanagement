SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GTS_PresentationScheduledNotification') IS NOT NULL
	DROP PROCEDURE usp_GTS_PresentationScheduledNotification
GO

CREATE PROCEDURE [dbo].[usp_GTS_PresentationScheduledNotification]
	@IdLead INT

AS
BEGIN
				
	DECLARE @Previous_IdAgent VARCHAR(100), 
			@Previous_AgentName VARCHAR(100), 
			@Comments1 VARCHAR(MAX),
			@CurrentStatus INT,
			@LeadName VARCHAR(500)
							
	------------------------------------------------------
	--- Get the Agent Details
	-------------------------------------------------------		
			
		SELECT @Previous_IdAgent = ISNULL(IdAgent,'')
		FROM dbo.Lead a
			INNER JOIN dbo.Contact b
				ON a.IdContact = b.IdContact
		WHERE a.IdLead = @IdLead
											
		SELECT @Previous_AgentName = AgentNameFirst+ ' ' +AgentNameLast
		FROM Cache_Agent
		WHERE IdAgent = @Previous_IdAgent				
							
		SELECT @LeadName = ISNULL(Firstname,'')+' '+ISNULL(LastName,'')
		FROM dbo.Lead a
			INNER JOIN dbo.Contact b
				ON a.IdContact = b.IdContact
		WHERE a.IdLead = @IdLead
						
		SET @Comments1 = @Previous_AgentName + ' ' + 'has scheduled a presentation with '+ @LeadName +'. The lead has been assigned to Mitch for presentation delivery.'
		
		----------------------------------					
		--Reassign Agent to "Mitch"
		-----------------------------------
			EXEC usp_CRM_ReassignLead
			@IdLead = @IdLead,
			@IdAgent = '435-me279502',
			@Comments = @Comments1
		
		-----------------------------------------------------------------------------
		----Sending Email
		-----------------------------------------------------------------------------
		INSERT INTO dbo.Queue_Email
		(
			FromAddress, ReplyToAddress, ToAddress, CCAddress, BCCAddress, [Subject], Body, Headers, Attachments, DateCreated,
			IdSMTPConfig, IdCampaignEmail
		)
		SELECT
				FromAddress		= 'Custom Notification <crm@gabriels.net>',
				ReplyToAddress	= '',
				ToAddress		= 'tmorgan@gabriels.net,mtowbin@gabriels.net',
				CCAddress		= '',
				BCCAddress		= 'praveen@gabriels.net,ragul@gabriels.net,saranraj@gabriels.net,vinoth@gabriels.net',
				[Subject]		= 'Presentation Scheduled',
				Body			= @Previous_AgentName + ' ' + 'has scheduled a presentation with '+ @LeadName +'. The lead has been assigned to Mitch for presentation delivery.',
				Headers			= '',
				Attachments		= '',
				DateCreated		= GETDATE(),
				IdSMTPConfig		= 0,
				IdCampaignEmail		= NULL	
END	

GO

GRANT EXEC
	ON [dbo].usp_GTS_PresentationScheduledNotification
	TO [crm]