SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_BrokerWebsite_AgentWebsiteDefaultPayloadToAffinity]
AS
BEGIN
	SELECT DefaultPayLoad
	FROM BrokerWebsite_AgentWebsiteDefaultDefaultPayLoad
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_AgentWebsiteDefaultPayloadToAffinity
	TO [crm]