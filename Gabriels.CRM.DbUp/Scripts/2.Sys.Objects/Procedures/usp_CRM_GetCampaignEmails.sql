SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCampaignEmails') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCampaignEmails
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCampaignEmails] 
	@IdCampaign INT,
	@IdContact INT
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
	FROM dbo.Contact c
	WHERE c.IdContact = @IdContact
	
	
	----------------------------------------------------------------------
	-- Get Campaign Emails & Listings
	----------------------------------------------------------------------

	SELECT
		IdCampaignEmail		= a.IdCampaignEmail,
		DateCreated			= a.DateCreated,
		ValidationGuid		= a.ValidationGuid,
		ValidationStatus	= a.ValidationStatus,
		DateValidated		= a.DateValidated,
		IdRecord			= b.Value
	INTO #CampaignEmailsAndListings
	FROM dbo.CampaignEmail a
		CROSS APPLY dbo.Split(IdRecords,',') b
	WHERE a.IdCampaign = @IdCampaign
	AND a.IdContact = @IdContact


	----------------------------------------------------------------------
	-- Return Email and Listing Info
	----------------------------------------------------------------------
	
	SELECT 
		IdCampaignEmail		= ca.IdCampaignEmail,
		IdRecord			= ca.IdRecord,
		DateCreated			= ca.DateCreated,
		ValidationGuid		= ca.ValidationGuid,
		ValidationStatus	= ca.ValidationStatus,
		DateValidated		= ca.DateValidated,
		PropertyThumbnail	= rt.PropertyThumbnail,
		Title				= rt.Title
	FROM #CampaignEmailsAndListings ca
		LEFT JOIN dbo.RecordLookup rt
			ON ca.IdRecord = rt.IdRecord

	ORDER BY DateCreated desc
	
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCampaignEmails
	TO [crm]