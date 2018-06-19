SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetLeadActivities') IS NOT NULL
    DROP PROCEDURE usp_CRM_GetLeadActivities
GO
create PROCEDURE [dbo].[usp_CRM_GetLeadActivities] 
	@IdLead INT
AS
BEGIN

	--08/21/15: Adjust DateCreated with UTC offset for display


	SELECT
		IdLeadActivity		= a.IdLeadActivity,
		IdLead				= a.IdLead,
		ActivityType		= a.ActivityType,
		IdAgent				= a.IdAgent,
		IdRecord			= a.IdRecord,
		DateCreated			= a.DateCreated,
		Comments			= a.Comments,
		IdContact			= a.IdContact,
		IdCampaignEmail		= a.IdCampaignEmail, 
		ValidationStatus	= CASE b.ValidationStatus
									WHEN 1 THEN 'OPENED'
									WHEN 10 THEN 'CLICKED'
									ELSE ''
								END,
		IdDripEmail			= ISNULL(b.IdDripEmail, 0),
		ActivityDoneBy		= CASE WHEN ap.IdAppUser IS NULL AND ISNULL(a.IdAgent,'')=''  THEN 'Admin'
									WHEN ap.IdAppUser IS NULL AND ISNULL(a.IdAgent,'')<>'' THEN 'Agent'  
									ELSE ap.FirstName+' '+ap.LastName END 
	FROM dbo.LeadActivity a
		LEFT JOIN dbo.CampaignEmail b
			ON a.IdCampaignEmail = b.IdCampaignEmail
		INNER JOIN dbo.Lead c
			ON a.IdLead = c.IdLead
		INNER JOIN dbo.Contact d
			ON c.IdContact = d.IdContact
		LEFT JOIN dbo.AppUser ap
			ON ap.IdAppUser= a.IdAppUser
	WHERE a.IdLead = @IdLead AND a.ActivityType<>30
	ORDER BY a.DateCreated DESC
	

END

GO


GRANT EXEC ON [dbo].usp_CRM_GetLeadActivities TO [crm]
