SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsite_GetDomain] @IdAppUser INT
AS
BEGIN
	SELECT DomainName
	FROM AppUser
	WHERE IdAppUser = @IdAppUser
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_AgentWebsite_GetDomain]
	TO [crm]