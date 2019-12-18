SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetAgentContactListSummary') IS NOT NULL
	DROP PROCEDURE usp_Report_GetAgentContactListSummary
GO

CREATE PROCEDURE [dbo].[usp_Report_GetAgentContactListSummary]
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdUser INT
AS
BEGIN

	Declare @AccountHierarchy NVARCHAR(200)

	Select @AccountHierarchy = AccountHierarchy
	From AppUser WITH(NOLOCK)
	Where IdAppUser=@IdUser
	
	SELECT COALESCE(B.AgentNameFirst+' '+B.AgentNameLast,B.AgentNameFirst,B.AgentNameLast) as Agentname, COUNT(distinct A.IdContact) as [Number Of Contacts]  FROM Contact A WITH (NOLOCK) INNER JOIN Cache_Agent B WITH (NOLOCK)
	ON  A.IdAgent = B.IdAgent
	WHERE A.IdAccountGroup = @IdAccountGroup
	AND (A.IdAccount = @IdAccount OR @IdAccount = 0 OR A.AccountHierarchy LIKE @AccountHierarchy+'%')
	AND A.IdContactGroup NOT IN(SELECT IdContactGroup FROM ContactGroup WHERE IsShared = 'Y')
	AND A.Active = 1
	GROUP BY COALESCE(B.AgentNameFirst+' '+B.AgentNameLast,B.AgentNameFirst,B.AgentNameLast)
	ORDER BY COALESCE(B.AgentNameFirst+' '+B.AgentNameLast,B.AgentNameFirst,B.AgentNameLast)
	
END	

GO

GRANT EXEC
	ON [dbo].usp_Report_GetAgentContactListSummary
	TO [crm]

	
