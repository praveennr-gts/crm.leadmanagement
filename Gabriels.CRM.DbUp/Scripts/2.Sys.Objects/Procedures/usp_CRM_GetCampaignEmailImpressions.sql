SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCampaignEmailImpressions') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCampaignEmailImpressions
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCampaignEmailImpressions] 
	@IdCampaign INT
AS
BEGIN
	
	--08/25/15: Adjust dates with UTC offset for display
	
	
	-------------------------------------------------------------
	-- Temporary Variables
	-------------------------------------------------------------

	DECLARE @IdAccountGroup INT,
			@IdAccount INT


	-------------------------------------------------------------
	-- Account Details
	-------------------------------------------------------------
	
	SELECT
		@IdAccountGroup	= c.IdAccountGroup,
		@IdAccount		= c.IdAccount
	FROM dbo.Campaign a
		INNER JOIN dbo.Lead b
			ON a.IdLead = b.IdLead
		INNER JOIN dbo.Contact c
			ON b.IdContact = c.IdContact
	WHERE a.IdCampaign = @IdCampaign
	

	-------------------------------------------------------------
	-- Campaign Impressions Information
	-------------------------------------------------------------
	
	SELECT
		IdCampaignEmailImpression,
		a.IdCampaignEmail,
		a.IdCampaign,
		b.IdContact,
		ISNULL(c.Firstname,'')+' '+ISNULL(c.LastName,'') as Name,
		ce.Email,
		cp.Phone,
		ISNULL(ClickThroughURL, '') AS ClickThroughURL,
		a.ValidationStatus,
		DateLogged					= DateLogged
	FROM CampaignEmailImpressions a
	INNER JOIN dbo.CampaignEmail b ON a.IdCampaignEmail = b.IdCampaignEmail
	INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
	LEFT JOIN ContactEmails ce
			ON c.IdContact=ce.IdContact and ce.[Primary] =1
	LEFT JOIN ContactPhones cp
			ON c.IdContact=cp.IdContact and cp.[Primary]=1
	WHERE a.IdCampaign = @IdCampaign
	ORDER BY IdCampaignEmailImpression

END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCampaignEmailImpressions
	TO [crm]