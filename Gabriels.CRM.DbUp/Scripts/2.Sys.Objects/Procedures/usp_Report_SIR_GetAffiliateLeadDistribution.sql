SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_SIR_GetAffiliateLeadDistribution]
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdAppUserContext INT,
	@StartDate DATETIME,
	@EndDate DATETIME
AS
BEGIN

	/*
		Purpose: Get the number of web leads (excluding manually entered) generated per website within a date range.
				 Return the number and percentage of Leads generated in:
					1) the SIR Corp site
					2) the local Affiliate site
					3) other Affiliate sites
	*/

	------------------------------------------------------------------------------------
	-- Temporary Tables
	------------------------------------------------------------------------------------
	
	CREATE TABLE #Leads
	(
		IdLead INT,
		IdAccountGroup INT,
		IdAccount INT,
		IdWebsiteSource INT,
		IdWebsiteDest INT		
	)

	
	CREATE TABLE #LeadSummary
	(
		IdWebsite INT,
		WebsiteName VARCHAR(300),
		NumCorpLeads INT,
		PerCorpLeads INT,
		NumSelfAffLeads INT,
		PerSelfAffLeads INT,
		NumOtherAffLeads INT,
		PerOtherAffLeads INT,
		NumTotalLeads INT,
		OrderNo INT
	)


	--------------------------------------------------------
	-- Clean Dates
	--------------------------------------------------------

	IF @EndDate <= @StartDate
		BEGIN
			SET @EndDate = DATEADD(D, 1, @StartDate)
		END
	

	------------------------------------------------------------------------------------
	-- Get Leads
	------------------------------------------------------------------------------------

	INSERT INTO #Leads
	(
		IdLead, IdAccountGroup, IdAccount, IdWebsiteSource, IdWebsiteDest
	)
	SELECT
		IdLead				= a.IdLead,
		IdAccountGroup		= b.IdAccountGroup,
		IdAccount			= b.IdAccount,
		IdWebsiteSource		= a.IdWebsite,
		IdWebsiteDest		= c.IdWebsite
	FROM dbo.Lead a WITH (NOLOCK)
		INNER JOIN dbo.Contact b WITH (NOLOCK)
			ON a.IdContact = b.IdContact
		INNER JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK)
			ON b.IdAccountGroup = c.IdAccountGroup AND b.IdAccount = c.IdAccount
	WHERE a.IdLeadType = 10
		AND b.IdAccountGroup = 10
		AND b.Active = 1
		AND b.DateCreated >= @StartDate
		AND b.DateCreated < @EndDate
		AND c.IdWebsite NOT IN (10,180)
		AND a.IdWebsite > 0


	------------------------------------------------------------------------------------
	-- Get Lead Summary By Website
	------------------------------------------------------------------------------------
	
	INSERT INTO #LeadSummary
	(
		IdWebsite, WebsiteName, NumCorpLeads, PerCorpLeads, NumSelfAffLeads, PerSelfAffLeads,
		NumOtherAffLeads, PerOtherAffLeads, NumTotalLeads, OrderNo
	)
	SELECT
		IdWebsite			= a.IdWebsiteDest,
		WebsiteName			= b.WebsiteName,
		NumCorpLeads		= SUM(CASE WHEN a.IdWebsiteSource = 180 THEN 1 ELSE 0 END),
		PerCorpLeads		= 0,
		NumSelfAffLeads		= SUM(CASE WHEN a.IdWebsiteSource <> 180 AND a.IdWebsiteSource = a.IdWebsiteDest THEN 1 ELSE 0 END),
		PerSelfAffLeads		= 0,
		NumOtherAffLeads	= SUM(CASE WHEN a.IdWebsiteSource <> 180 AND a.IdWebsiteSource <> a.IdWebsiteDest THEN 1 ELSE 0 END),
		PerOtherAffLeads	= 0,
		NumTotalLeads		= COUNT(*),
		OrderNo				= ROW_NUMBER() OVER (PARTITION BY 1 ORDER BY b.WebsiteName)
	FROM #Leads a
		INNER JOIN dbo.vw_Admin_Website b WITH (NOLOCK)
			ON a.IdWebsiteDest = b.IdWebsite
	GROUP BY a.IdWebsiteDest, b.WebsiteName
	

	------------------------------------------------------------------------------------
	-- Get Total
	------------------------------------------------------------------------------------
	
	INSERT INTO #LeadSummary
	(
		IdWebsite, WebsiteName, NumCorpLeads, PerCorpLeads, NumSelfAffLeads, PerSelfAffLeads,
		NumOtherAffLeads, PerOtherAffLeads, NumTotalLeads, OrderNo
	)
	SELECT
		IdWebsite			= 0,
		WebsiteName			= 'TOTAL',
		NumCorpLeads		= SUM(CASE WHEN IdWebsiteSource = 180 THEN 1 ELSE 0 END),
		PerCorpLeads		= 0,
		NumSelfAffLeads		= SUM(CASE WHEN IdWebsiteSource <> 180 AND IdWebsiteSource = IdWebsiteDest THEN 1 ELSE 0 END),
		PerSelfAffLeads		= 0,
		NumOtherAffLeads	= SUM(CASE WHEN IdWebsiteSource <> 180 AND IdWebsiteSource <> IdWebsiteDest THEN 1 ELSE 0 END),
		PerOtherAffLeads	= 0,
		NumTotalLeads		= COUNT(*),
		OrderNo				= 1000000
	FROM #Leads


	------------------------------------------------------------------------------------
	-- Calculate Lead Percentages
	------------------------------------------------------------------------------------
	
	UPDATE #LeadSummary
	SET PerCorpLeads		= ROUND(((NumCorpLeads * 100.0) / NumTotalLeads),0),
		PerSelfAffLeads		= ROUND(((NumSelfAffLeads * 100.0) / NumTotalLeads),0),
		PerOtherAffLeads	= ROUND(((NumOtherAffLeads * 100.0) / NumTotalLeads),0)
	WHERE NumTotalLeads > 0
	

	------------------------------------------------------------------------------------
	-- Return Lead Summary
	------------------------------------------------------------------------------------

	SELECT
		[Website Name]			= WebsiteName,
		[# SIR Corp]			= REPLACE(CONVERT(VARCHAR,CONVERT(MONEY,NumCorpLeads),1),'.00',''),
		[% SIR Corp]			= CONVERT(VARCHAR,PerCorpLeads) + '%',
		[# Affiliate (Self)]	= REPLACE(CONVERT(VARCHAR,CONVERT(MONEY,NumSelfAffLeads),1),'.00',''),
		[% Affiliate (Self)]	= CONVERT(VARCHAR,PerSelfAffLeads) + '%',
		[# Affiliate (Other)]	= REPLACE(CONVERT(VARCHAR,CONVERT(MONEY,NumOtherAffLeads),1),'.00',''),
		[% Affiliate (Other)]	= CONVERT(VARCHAR,PerOtherAffLeads) + '%',
		[Total]					= REPLACE(CONVERT(VARCHAR,CONVERT(MONEY,NumTotalLeads),1),'.00','')
	FROM #LeadSummary
	ORDER BY OrderNo
	

END

GO

GRANT EXEC
	ON [dbo].usp_Report_SIR_GetAffiliateLeadDistribution
	TO [crm]