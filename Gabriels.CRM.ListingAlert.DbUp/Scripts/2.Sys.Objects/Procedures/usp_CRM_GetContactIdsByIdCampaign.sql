SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactIdsByIdCampaign') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactIdsByIdCampaign
GO

CREATE PROCEDURE usp_CRM_GetContactIdsByIdCampaign
@IdCampaign INT,
@IdAppUserContext INT

As
Begin

Select a.IdLead,b.IdContact,c.FirstName+' '+c.LastName as ContactName
From Campaign_Leads a
INNER JOIN [172.20.21.21].CRM.dbo.Lead b
ON a.IdLead=b.IdLead
INNER JOIN [172.20.21.21].CRM.dbo.Contact c
ON b.IdContact=c.IdContact
Where IdCampaign=@IdCampaign

End


GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactIdsByIdCampaign
	TO [crm]