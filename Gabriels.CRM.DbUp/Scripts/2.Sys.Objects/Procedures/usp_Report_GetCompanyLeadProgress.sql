SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetCompanyLeadProgress') IS NOT NULL
	DROP PROCEDURE usp_Report_GetCompanyLeadProgress
GO

CREATE PROCEDURE [dbo].[usp_Report_GetCompanyLeadProgress]
	@IdAccountgroup INT,
	@IdAccount INT,
	@IdUser INT,
	@StartDate Datetime,
	@EndDate Datetime
AS
BEGIN
	
	DECLARE @IdWebsite INT,@IdWebsite_Status INT = 0
	
	SELECT @IdWebsite = IdWebsite 
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountgroup
	AND IdAccount = @IdAccount 

	IF EXISTS(SELECT TOP 1 1 FROM dbo.Configuration_ContactStatus WHERE IdWebsite = @IdWebsite)
	SET @IdWebsite_Status = @IdWebsite
	
	-------CLEAN DATES-----------
	IF @StartDate = @EndDate
			BEGIN
				SET @EndDate = DATEADD(D, 1, @StartDate)
			END
	
	-------------------------------------------------------------------------------------		
	CREATE TABLE #TEMP ([Lead Name] VARCHAR(300), [Lead Status] VARCHAR(300), [Lead Agent] VARCHAR(300), [Last Activity Date] Datetime, [Last Activity] VARCHAR(300), [Last Activity Comments] VARCHAR(MAX))
					
			
	INSERT INTO #TEMP	

	SELECT  DISTINCT
					'<a target="_blank" href="/LeadDetail/'+CONVERT(VARCHAR(20),ISNULL(b.Idlead,''))+'">'+ISNULL(c.FirstName+' '+c.LastName,'')+'</a>', 
					d.Name,
					ISNULL(f.AgentNameFirst+' '+f.AgentNameLast,''),
					a.DateCreated,
					e.Description,
					a.Comments
					FROM LeadActivity	a WITH (NOLOCK)
						INNER JOIN Lead b WITH (NOLOCK)	
							ON a.IdLead = b.IdLead
						INNER JOIN Contact c WITH (NOLOCK)
							ON b.IdContact = c.IdContact
						INNER JOIN Configuration_ContactStatus d WITH (NOLOCK)
							ON c.IdContactStatus = d.IdContactStatus AND d.IdWebsite = @IdWebsite_Status
						INNER JOIN ActivityType e WITH (NOLOCK)
							ON a.ActivityType = e.ActivityType
						LEFT JOIN Cache_Agent f WITH (NOLOCK)
							ON c.IdAgent = f.IdAgent AND f.IdWebsite = @IdWebsite
						WHERE c.IdAccountGroup = @IdAccountgroup
						AND C.IdAccount = @IdAccount
						AND b.LeadFlag = 'Company Lead'	
						AND a.DateCreated >= @StartDate
						AND a.DateCreated < @EndDate
						AND c.Active = 1
		ORDER BY a.DateCreated DESC
		
		----------GET AN Lead Progress Report-----------------------
		
		SELECT [Lead Name],
				[Lead Status],	
				[Lead Agent],
				[Last Activity Date],
				[Last Activity],
				[Last Activity Comments]
		FROM #TEMP		

END		
		
GO

GRANT EXEC
	ON [dbo].usp_Report_GetCompanyLeadProgress
	TO [crm]
