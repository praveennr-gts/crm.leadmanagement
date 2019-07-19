SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCampaignEmailById') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCampaignEmailById
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCampaignEmailById] 
	@IdCampaignEmail INT
AS
BEGIN

	SELECT
		IdCampaignEmail			= a.IdCampaignEmail,
		IdCampaign				= a.IdCampaign,
		IdContact				= a.IdContact,
		DateCreated				= a.DateCreated,
		ValidationGuid			= a.ValidationGuid,
		ValidationStatus		= a.ValidationStatus,
		DateValidated			= a.DateValidated,
		IdDripEmail				= a.IdDripEmail,
		ContactName				= ISNULL(b.FirstName,'')+' '+ISNULL(b.LastName,''),
		ActivityComments		= c.ActivityComments,
		[Subject]				= c.[Subject],
		Body					= c.Body,
		FromAddress				= c.FromAddress,
		CCAddress				= c.CCAddress,
		BCCAddress				= c.BCCAddress,
		ReplyToAddress			= c.ReplyToAddress,
		AuthenticationToken		= c.AuthenticationToken,
		IncludeChildrenContactsOnly = c.IncludeChildrenContactsOnly
	FROM dbo.CampaignEmail a
		INNER JOIN dbo.Contact b
			ON a.IdContact = b.IdContact
		LEFT JOIN dbo.Queue_DripEmail c
			ON a.IdDripEmail = c.IdDripEmail
	WHERE a.IdCampaignEmail = @IdCampaignEmail
	
	
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCampaignEmailById
	TO [crm]
	

