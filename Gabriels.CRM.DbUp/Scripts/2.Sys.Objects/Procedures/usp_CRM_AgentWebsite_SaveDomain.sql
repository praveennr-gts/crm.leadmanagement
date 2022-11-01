SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsite_SaveDomain] @IdAppUser INT
	,@DomainName VARCHAR(500) = NULL
AS
BEGIN
	UPDATE dbo.AppUser
	SET DomainName = @DomainName
	WHERE IdAppUser = @IdAppUser
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_AgentWebsite_SaveDomain]
	TO [crm]