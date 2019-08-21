SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetAgentActivity') IS NOT NULL
	DROP PROCEDURE usp_Report_GetAgentActivity
GO

CREATE PROCEDURE [dbo].[usp_Report_GetAgentActivity]
 	@IdAccountGroup INT,
 	@IdAccount INT,
 	@IdUser INT,
 	@StartDate DATETIME,
 	@EndDate DATETIME,
 	@IdAgent VARCHAR(50) = NULL
 	AS
 	BEGIN
 	
 	--IF @StartDate = @EndDate
 	--	BEGIN
 	SET @EndDate = DATEADD(D, 1, @EndDate)
 	--END
 	
 	
 	-- TO BE ADDED - PERMISSION RESTRICTION
 	SELECT
 	a.DateCreated,
 	c.FirstName+' '+c.LastName as Name,
 	d.Description AS Activity,
 	a.Comments
 	FROM dbo.LeadActivity a
 	INNER JOIN dbo.Lead b
 	ON a.IdLead = b.IdLead
 	INNER JOIN dbo.Contact c
 	ON b.IdContact = c.IdContact
 	INNER JOIN dbo.ActivityType d
 	ON a.ActivityType = d.ActivityType
 	WHERE a.DateCreated >= @StartDate
 	AND a.DateCreated < @EndDate
 	AND c.IdAccountGroup = @IdAccountGroup AND c.IdAccount = @IdAccount
 	AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent) AND a.ActivityType NOT IN (1,40,1000, 1010, 1020)
 	
 	
 	END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetAgentActivity
	TO [crm]
