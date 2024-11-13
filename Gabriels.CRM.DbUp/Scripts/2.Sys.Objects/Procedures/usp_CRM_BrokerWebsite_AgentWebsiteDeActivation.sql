SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_BrokerWebsite_AgentWebsiteDeActivation] @IdWebsite INT
	,@IdAgent VARCHAR(300)
AS
BEGIN
	UPDATE BrokerWebsite_AgentWebsiteCreatedLog
	SET [Status] = 0
		,DateDeactivated = GETDATE()
	WHERE IdWebsite = @IdWebsite
		AND IdAgent = @IdAgent
		AND [Status] = 1
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_AgentWebsiteDeActivation
	TO [crm]