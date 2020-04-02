SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetContactsByIdCampaign') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetContactsByIdCampaign
GO

CREATE  PROCEDURE usp_Utility_GetContactsByIdCampaign @IdCampaign INT
AS
BEGIN
	SELECT b.IdContact
	FROM Campaign_Leads a
	INNER JOIN [172.20.21.21].CRM.dbo.Lead b ON a.IdLead = b.IdLead
	WHERE IdCampaign = @IdCampaign
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetContactsByIdCampaign
	TO [crm]