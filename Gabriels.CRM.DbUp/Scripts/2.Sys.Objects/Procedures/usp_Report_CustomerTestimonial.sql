SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_Report_CustomerTestimonial] @IdAccountGroup INT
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
	--IF @StartDate = @EndDate
	--	BEGIN
	SET @EndDate = DATEADD(D, 1, @EndDate)

	--END
	-- TO BE ADDED - PERMISSION RESTRICTION
	SELECT ISNULL(c.FirstName, '') + ' ' + ISNULL(c.LastName, '')
		,a.Comments
		,a.DateCreated
	FROM dbo.LeadActivity a
	INNER JOIN dbo.Lead b ON a.IdLead = b.IdLead
	INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
	INNER JOIN dbo.ActivityType d ON a.ActivityType = d.ActivityType
	LEFT JOIN @IdAgent T ON a.IdAgent = T.Value
	WHERE a.DateCreated >= @StartDate
		AND a.DateCreated < @EndDate
		AND c.IdAccountGroup = @IdAccountGroup
		AND c.IdAccount = @IdAccount
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)
		AND a.ActivityType = 2090
END
GO

GRANT EXEC
	ON [usp_Report_CustomerTestimonial]
	TO CRM