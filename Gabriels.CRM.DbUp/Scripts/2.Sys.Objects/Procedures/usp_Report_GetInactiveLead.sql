SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetInactiveLead') IS NOT NULL
	DROP PROCEDURE usp_Report_GetInactiveLead
GO

CREATE PROCEDURE [dbo].[usp_Report_GetInactiveLead]
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdUser INT,
	@StartDate DATETIME,
	@EndDate DATETIME,
	@IdAgent VARCHAR(50) = NULL
	
AS
BEGIN

		DECLARE @IdWebsite INT
		
		--------------------------------------------------------------------------------------
		-- Get Primary Account & Website
		--------------------------------------------------------------------------------------
	
		SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount)
	
	
		SELECT @IdWebsite = IdWebsite
			FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup 
			AND IdAccount = @IdAccount	
	
	
		IF @StartDate = @EndDate
			BEGIN
				SET @EndDate = DATEADD(D, 1, @StartDate)
			END
		
	
		SELECT	
				'<a target="_blank" href="/LeadDetail/'+CONVERT(VARCHAR(20),ISNULL(b.Idlead,''))+'">'+ISNULL(a.Firstname+' '+a.LastName,'')+'</a>' as [Lead Name], 
				c.Name as [Lead Status],
				ISNULL(d.AgentNameFirst+' '+d.AgentNameLast,'') as [Lead Agent],
				b.DateLastActive as [Last Activity Date],
				f.Description as [Last Activity],
				e.Comments as [Last Activity Comments]

		FROM dbo.Contact a WITH (NOLOCK)
				INNER JOIN dbo.Lead b WITH (NOLOCK)
					ON a.IdContact=b.IdContact
				INNER JOIN dbo.LeadStatus c WITH (NOLOCK)
					ON b.IdLeadStatus=c.IdLeadStatus
				LEFT JOIN dbo.Cache_Agent d WITH (NOLOCK)
					ON a.IdAgent=d.IdAgent AND d.IdWebsite=@IdWebsite
				INNER JOIN dbo.LeadActivity e WITH (NOLOCK)
					ON b.IdLead=e.IdLead
				INNER JOIN dbo.ActivityType f WITH (NOLOCK)
					ON e.ActivityType=f.ActivityType
		WHERE (a.IdAccount = @IdAccount OR (@IdAccount=0 AND b.LeadFlag = 'Company Lead'))
			AND a.IdAccountGroup = @IdAccountGroup
			AND a.DateCreated>= @StartDate
			AND a.DateCreated< @EndDate
			AND a.Active = 1
			AND a.IdAgent=ISNULL(@IdAgent, a.IdAgent)
			AND NOT EXISTS (SELECT *
						  FROM dbo.LeadActivity WITH (NOLOCK)
						  WHERE IdLead = e.IdLead AND IdLeadActivity > e.IdLeadActivity)
		ORDER BY b.DateLastActive


END

GO

GRANT EXEC
	ON [dbo].usp_Report_GetInactiveLead
	TO [crm]

