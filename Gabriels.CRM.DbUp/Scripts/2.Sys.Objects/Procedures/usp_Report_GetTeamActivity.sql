SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetTeamActivity') IS NOT NULL
	DROP PROCEDURE usp_Report_GetTeamActivity
GO

CREATE PROCEDURE [dbo].[usp_Report_GetTeamActivity]
 	@IdAccountGroup INT,
 	@IdAccount INT,
 	@IdAppUserContext INT,
 	@StartDate DATETIME,
 	@EndDate DATETIME,
 	@IdTeam VARCHAR(200) = NULL
 	AS
 	BEGIN
 	
 	IF @StartDate = @EndDate
 	BEGIN
 	SET @EndDate = DATEADD(D, 1, @StartDate)
 	END
 	
 	
 	-- TO BE ADDED - PERMISSION RESTRICTION
 	SELECT
 	a.DateCreated,
 	c.Firstname+' '+c.LastName as Name,
 	d.Description AS Activity,
 	a.Comments
 	FROM dbo.LeadActivity a
 	INNER JOIN dbo.Lead b
 	ON a.IdLead = b.IdLead
 	INNER JOIN dbo.Contact c
 	ON b.IdContact = c.IdContact
 	INNER JOIN dbo.ActivityType d
 	ON a.ActivityType = d.ActivityType
 	LEFT JOIN TeamAgentAssociation e
 	ON a.IdAgent = e.IdAgent
 	WHERE a.DateCreated >= @StartDate
 	AND a.DateCreated < @EndDate
 	AND c.IdAccountGroup = @IdAccountGroup AND c.IdAccount = @IdAccount
 	AND e.IdTeam = ISNULL(@IdTeam, e.IdTeam) AND a.ActivityType NOT IN (1,40,1000, 1010, 1020)
 	
 	END

GO

GRANT EXEC
	ON [dbo].usp_Report_GetTeamActivity
	TO [crm]

