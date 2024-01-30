SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SupportService_GetRoundRobinUsers]
AS
BEGIN
	SELECT GTSAssignee
		,COUNT(*) AS TicketsCount
	INTO #TicketsCount
	FROM SupportService_Tickets
	GROUP BY GTSAssignee

	SELECT IdAppuser
		,UserName
		,IsAvailable
		,AwayFrom
		,AwayTo
		,B.TicketsCount
		,A.OrderNo
	FROM SupportService_RoundRobinUsers A
	LEFT JOIN #TicketsCount B ON A.IdAppuser = B.GTSAssignee
	ORDER BY OrderNo ASC
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_GetRoundRobinUsers
	TO [crm]