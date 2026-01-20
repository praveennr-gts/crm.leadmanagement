SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsite_GetAgentDetailsByTemporaryToken] @Token VARCHAR(500)
AS
BEGIN
	DECLARE @IdAppuser INT = NULL

	SELECT @IdAppuser = IdAppuser
	FROM BrokerWebsite_AgentTemporaryLoginToken
	WHERE Token = @Token
		AND HasLoggedIn = 0

	IF @IdAppUser IS NOT NULL
	BEGIN
		EXEC usp_CRM_GetAppUserDetails @IdAppUser

		UPDATE BrokerWebsite_AgentTemporaryLoginToken
		SET HasLoggedIn = 1
		WHERE Token = @Token
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_GetAgentDetailsByTemporaryToken
	TO [crm]