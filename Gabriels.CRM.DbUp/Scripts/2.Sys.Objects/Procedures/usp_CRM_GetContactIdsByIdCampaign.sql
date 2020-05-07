SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactIdsByIdCampaign') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactIdsByIdCampaign
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetContactIdsByIdCampaign] @IdCampaign INT
	,@IdAppUserContext INT
AS
BEGIN
	SELECT b.IdContact
	FROM [ext].[vw_Campaign_Leads] a
	INNER JOIN dbo.Lead b ON a.IdLead = b.IdLead
	INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
	WHERE IdCampaign = @IdCampaign
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactIdsByIdCampaign
	TO [crm]