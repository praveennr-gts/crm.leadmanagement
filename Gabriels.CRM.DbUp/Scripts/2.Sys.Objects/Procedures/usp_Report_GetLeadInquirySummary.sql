SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetLeadInquirySummary') IS NOT NULL
	DROP PROCEDURE usp_Report_GetLeadInquirySummary
GO

CREATE PROCEDURE [dbo].[usp_Report_GetLeadInquirySummary]-- 10,724,'','2017-07-01','2017-07-30'
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdUser INT,
	@StartDate DATETIME,
	@EndDate DATETIME

AS
BEGIN

		IF @StartDate = @EndDate
			BEGIN
				SET @EndDate = DATEADD(D, 1, @StartDate)
			END

		DECLARE @IdWebsite INT,@IdWebsite_Status INT = 0

		--------------------------------------------------------------------------------------
		-- Get Primary Account & Website
		--------------------------------------------------------------------------------------
	
		SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount)
	
	
		SELECT @IdWebsite = IdWebsite
			FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup 
			AND IdAccount = @IdAccount	

		IF EXISTS(SELECT TOP 1 1 FROM dbo.Configuration_ContactStatus WHERE Idwebsite = @IdWebsite)
		SET @IdWebsite_Status = @IdWebsite

		------------------------------------------------------------------------------------------------------
		--- Final Results
		------------------------------------------------------------------------------------------------------
		
		;WITH CTE AS (
		SELECT a.Firstname+' '+a.LastName as Name, a.Active, a.IdAgent, b.IdLead, a.IdContactStatus, b.IdLeadType
		FROM dbo.Contact a WITH (NOLOCK)
		INNER JOIN dbo.Lead b WITH (NOLOCK)
					ON a.IdContact=b.IdContact
		WHERE (a.IdAccount = @IdAccount OR (@IdAccount=0 AND b.LeadFlag = 'Company Lead') OR (@IdAccount=0 AND  @IdAccountGroup=567))
			AND a.IdAccountGroup = @IdAccountGroup		
			)		
			
			SELECT	DISTINCT 
				'<a target="_blank" href="/LeadDetail/'+CONVERT(VARCHAR(20),ISNULL(a.Idlead,''))+'">'+ISNULL(a.Name,'')+'</a>' as [Lead Name], 
				CASE WHEN a.Active=0 THEN 'DELETED' ELSE c.Name END as [Lead Status],
				ISNULL(d.AgentNameFirst+' '+d.AgentNameLast,'') as [Lead Agent],
				e.Name as [Source],
				g.Title as [Listing],
				CONVERT(Varchar,F.DateCreated) AS [Inquiry Date],
				G.Channel AS [Inquiry Type]
			FROM CTE a	
			INNER JOIN dbo.Configuration_ContactStatus c WITH (NOLOCK)
					ON a.IdContactStatus=c.IdContactStatus AND c.IdWebsite = @IdWebsite_Status
			INNER JOIN dbo.LeadType e WITH (NOLOCK)
					ON a.IdLeadType=e.IdLeadType
			INNER JOIN dbo.LeadRecordAssociation f WITH (NOLOCK)
					ON a.IdLead=f.IdLead
			INNER JOIN dbo.RecordLookup g WITH (NOLOCK)
					ON f.IdRecord=g.IdRecord	
			LEFT JOIN dbo.Cache_Agent d WITH (NOLOCK)
					ON a.IdAgent=d.IdAgent AND d.IdWebsite=@IdWebsite			
			WHERE f.DateCreated BETWEEN @StartDate AND @EndDate
			--Order by '<a target="_blank" href="/LeadDetail/'+CONVERT(VARCHAR(20),ISNULL(a.Idlead,''))+'">'+ISNULL(a.Name,'')+'</a>' 
		
		--SELECT	DISTINCT 
		--		'<a target="_blank" href="/LeadDetail/'+CONVERT(VARCHAR(20),ISNULL(b.Idlead,''))+'">'+ISNULL(a.Name,'')+'</a>' as [Lead Name], 
		--		CASE WHEN a.Active='N' THEN 'DELETED' ELSE c.Name END as [Lead Status],
		--		ISNULL(d.AgentNameFirst+' '+d.AgentNameLast,'') as [Lead Agent],
		--		e.Name as [Source],
		--		g.Title as [Listing]

		--FROM dbo.Contact a WITH (NOLOCK)
		--		INNER JOIN dbo.Lead b WITH (NOLOCK)
		--			ON a.IdContact=b.IdContact
		--		LEFT JOIN dbo.ContactStatus c WITH (NOLOCK)
		--			ON b.IdContactStatus=c.IdContactStatus
		--		LEFT JOIN dbo.Cache_Agent d WITH (NOLOCK)
		--			ON a.IdAgent=d.IdAgent AND d.IdWebsite=@IdWebsite
		--		INNER JOIN dbo.LeadType e WITH (NOLOCK)
		--			ON b.IdLeadType=e.IdLeadType
		--		INNER JOIN dbo.LeadRecordAssociation f WITH (NOLOCK)
		--			ON b.IdLead=f.IdLead
		--		INNER JOIN dbo.RecordLookup g WITH (NOLOCK)
		--			ON f.IdRecord=g.IdRecord

		--WHERE (a.IdAccount = @IdAccount OR (@IdAccount=0 AND b.LeadFlag = 'Company Lead'))
		--	AND a.IdAccountGroup = @IdAccountGroup
		--	AND f.DateCreated>=@StartDate
		--	AND f.DateCreated<@EndDate
			
			
			--SELECT * FROM #TEMP



END


GO

GRANT EXEC
	ON [dbo].usp_Report_GetLeadInquirySummary
	TO [crm]

