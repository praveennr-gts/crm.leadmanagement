SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_BrokerWebsite_AgentWebsiteActivation] @IdWebsite INT
	,@IdAgent VARCHAR(300)
AS
BEGIN
	INSERT INTO BrokerWebsite_AgentWebsiteCreatedLog (
		IdWebsite
		,IdAgent
		)
	SELECT @IdWebsite
		,@IdAgent
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_AgentWebsiteActivation
	TO [crm]