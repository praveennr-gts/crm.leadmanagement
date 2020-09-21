SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetFollowUpJobs_MatchingAgent') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetFollowUpJobs_MatchingAgent
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetFollowUpJobs_MatchingAgent]
	@IdWebsite INT
	,@Agents NVarcharTVP READONLY 
AS
BEGIN
	
	Select Distinct a.IdAgent,a.AccountHierarchy,a.IdAppUser,a.IdAppUserContext
	FROM dbo.vw_AppUser_AppUserContexts a
	Inner Join Cache_Agent b
	ON a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount AND a.DefaultContext = 1
	Inner Join Cache_ParentAccounts c
	ON b.IdAccountGroup=c.IdAccountGroup AND c.IdAccount=b.IdAccount
	where b.IdAgent in(select value from @Agents)
	AND (c.IdWebsite=@IdWebsite OR c.ClientIdWebSite=@IdWebsite)
	AND (a.FollowUpCalendar=1 OR a.FollowUpEmail=1 OR a.FollowUpSMS=1)
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetFollowUpJobs_MatchingAgent
	TO [crm]


