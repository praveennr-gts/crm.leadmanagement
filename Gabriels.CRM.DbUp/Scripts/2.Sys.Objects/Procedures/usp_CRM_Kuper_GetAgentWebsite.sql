SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_Kuper_GetAgentWebsite]
@AuthenticationToken VARCHAR(500)=NULL

AS
BEGIN

DECLARE @IdAccount INT
DECLARE @IdAccountGroup INT
DECLARE @IdAgent VARCHAR(50)

SELECT a.AgentWebsiteUrl AS WebsiteURL
FROM dbo.Configuration_AgentWebsites a
INNER JOIN vw_AppUser_AppUserContexts b ON b.IdAccountGroup = a.IdAccountGroup AND b.IdAccount = a.IdAccount AND a.IdAgent = b.IdAgent AND b.RecordType = 2
WHERE b.AuthenticationToken = @AuthenticationToken

END
GO
GRANT EXEC
	ON [dbo].[usp_CRM_Kuper_GetAgentWebsite]
	TO [crm]