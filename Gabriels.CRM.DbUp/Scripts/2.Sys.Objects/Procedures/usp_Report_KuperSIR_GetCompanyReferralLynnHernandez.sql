SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_KuperSIR_GetCompanyReferralLynnHernandez] -- 874,10,'2016-08-13','2016-09-15'
	@IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
AS
BEGIN
	SET @EndDate = DATEADD(DD, 1, @EndDate)

	SELECT DISTINCT '<a target="_blank" href="/LeadDetail/' + CONVERT(VARCHAR(20), ISNULL(B.Idlead, '')) + '">' + ISNULL(A.FirstName, '') + ' ' + ISNULL(A.LastName, '') + '</a>' AS [Lead Name]
		,A.DateCreated AS [Date Created]
		,D.Name AS [Lead Status]
		,ISNULL(C.AgentNameFirst, '') + ' ' + ISNULL(C.AgentNameLast, '') AS [Agent Assigned]
		,B.DateLastActive AS [Date Last Active]
	--E.Comments 
	FROM dbo.Lead B WITH (NOLOCK)
	INNER JOIN LeadActivity E WITH (NOLOCK) ON B.IdLead = E.IdLead
	LEFT JOIN dbo.Contact A WITH (NOLOCK) ON A.Idcontact = B.Idcontact
	INNER JOIN Cache_Agent C WITH (NOLOCK) ON A.IdAgent = C.Idagent
	LEFT JOIN LeadStatus D WITH (NOLOCK) ON B.IdLeadStatus = D.IdLeadStatus
	WHERE (
			A.IdAccount = 874
			AND A.IdAccountGroup = 10
			)
		AND E.Comments LIKE '%Lynn%'
		AND A.DateCreated >= @StartDate
		AND A.DateCreated < @EndDate
	ORDER BY a.DateCreated
END
GO

GRANT EXEC
	ON [usp_Report_KuperSIR_GetCompanyReferralLynnHernandez]
	TO CRM