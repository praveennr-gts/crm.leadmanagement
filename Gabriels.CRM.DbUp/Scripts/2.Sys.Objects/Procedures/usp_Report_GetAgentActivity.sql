SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetAgentActivity') IS NOT NULL
	DROP PROCEDURE usp_Report_GetAgentActivity
GO

CREATE PROCEDURE [dbo].[usp_Report_GetAgentActivity] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent NVARCHARTVP READONLY
AS
BEGIN
	DECLARE @AgentFlag BIT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1

	IF @StartDate = @EndDate
	BEGIN
		SET @EndDate = DATEADD(D, 1, @EndDate)
	END

	-- TO BE ADDED - PERMISSION RESTRICTION
	SELECT a.DateCreated
		,c.FirstName + ' ' + c.LastName AS Name
		,d.Description AS Activity
		,a.Comments
	FROM dbo.LeadActivity a
	INNER JOIN dbo.Lead b ON a.IdLead = b.IdLead
	INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
	INNER JOIN dbo.ActivityType d ON a.ActivityType = d.ActivityType
	LEFT JOIN @IdAgent T ON T.Value = a.IdAgent
	WHERE CONVERT(VARCHAR(10), a.DateCreated, 121) >= CONVERT(VARCHAR(10), @StartDate, 121)
		AND CONVERT(VARCHAR(10), a.DateCreated, 121) < CONVERT(VARCHAR(10), @EndDate, 121)
		AND c.IdAccountGroup = @IdAccountGroup
		AND (
			c.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR @IdAccount = 1
			)
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)
		AND a.ActivityType NOT IN (
			1
			,40
			,1000
			,1010
			,1020
			)
END
GO
GRANT EXEC
	ON [dbo].usp_Report_GetAgentActivity
	TO [crm]
