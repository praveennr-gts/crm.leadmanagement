SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetActiveClients') IS NOT NULL
	DROP PROCEDURE usp_Report_GetActiveClients
GO

CREATE PROCEDURE [dbo].[usp_Report_GetActiveClients]
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdUser INT
AS
BEGIN

	--------------------------------------------------------------------------------------
	-- Get Full List of Active Customers
	--------------------------------------------------------------------------------------

	SELECT
		IdContact				= b.IdContact,
		Name					= b.FirstName+' '+b.LastName,
		IdWebsite				= NULLIF(d.IdWebsite,0),
		WebsiteURL				= e.WebsiteURL,
		DateCreated				= CONVERT(VARCHAR(10),c.DateCreated,101),
		CSM						= LTRIM(RTRIM(ISNULL(g.AgentNameFirst,'') + ISNULL(' ' + g.AgentNameLast, '')))
	INTO #ActiveCustomers
	FROM dbo.Lead a WITH (NOLOCK)
		INNER JOIN dbo.Contact b WITH (NOLOCK)
			ON a.IdContact = b.IdContact
		LEFT JOIN dbo.GTS_CustomerLaunch c WITH (NOLOCK)
			ON a.IdLead = c.IdLead
				AND c.IdLaunchStatus = 1000					--Launched
		LEFT JOIN GTS_CustomerInfo d WITH (NOLOCK)
			ON a.IdLead = d.IdLead
		LEFT JOIN dbo.vw_CMS_WebsiteURLsPerId e WITH (NOLOCK)
			ON ISNULL(NULLIF(d.IdWebsite,0),-1) = e.IdWebsite
				AND e.IsDefault = 1
		LEFT JOIN dbo.GTS_CustomerInfo f WITH (NOLOCK)
			ON a.IdLead = f.IdLead
		LEFT JOIN dbo.Cache_Agent g WITH (NOLOCK)
			ON f.IdAgent_CSM = g.IdAgent
				AND b.IdAccountGroup = g.IdAccountGroup
				AND b.IdAccount = g.IdAccount
	WHERE b.IdContactStatus = 1000								--Active Customer


	--------------------------------------------------------------------------------------
	-- Get Full Child Contact List, Ordered by IdContact
	--------------------------------------------------------------------------------------

	SELECT
		IdParentContact	= a.IdParentContact,
		IdContact		= a.IdContact,
		Name			= a.FirstName+' '+a.LastName,
		Email			= a.Email,
		Phone			= a.Phone,
		OrderNo			= ROW_NUMBER() OVER (PARTITION BY a.IdParentContact ORDER BY a.IdContact)
	INTO #ChildContacts
	FROM dbo.Contact a WITH (NOLOCK)
	WHERE EXISTS (SELECT 1 FROM #ActiveCustomers WHERE IdContact = a.IdParentContact)


	--------------------------------------------------------------------------------------
	-- Parse Website URL From Contact Extra Info
	--------------------------------------------------------------------------------------

	SELECT
		IdContact		= a.IdContact,
		TokenName		= CASE WHEN b.Value LIKE '%"URL"%' THEN 'URL' ELSE 'WEBADDRESS' END,
		TokenValue		= REPLACE(REPLACE(c.Value,'"othervalue":',''),'"','')
	INTO #ParsedURLs
	FROM dbo.Contact a WITH (NOLOCK)
		CROSS APPLY dbo.Split(REPLACE(REPLACE(a.ExtraInfo,'[{',''),'}]',''),'},{') b
		CROSS APPLY dbo.Split(b.Value,',') c
	WHERE EXISTS (SELECT 1 FROM #ActiveCustomers WHERE IdContact = a.IdContact)
		AND (b.Value LIKE '%"URL"%'
				OR b.Value LIKE '%"WEBADDRESS"%')		--ExtraInfo field contacts a URL token
		AND c.Value LIKE '%"othervalue"%'
		AND c.Value <> '"othervalue":""'				--URL not empty string
	ORDER BY a.IdContact, b.ID


	--------------------------------------------------------------------------------------
	-- Create Final Report
	--------------------------------------------------------------------------------------

	SELECT
		[Client Name]			= a.Name,
		[Site ID]				= a.IdWebsite,
		[Site URL]				= COALESCE(a.WebsiteURL,c.TokenValue,d.TokenValue),
		[Launch Date]			= a.DateCreated,
		[Primary POC Name]		= b.Name,
		[Primary POC Email]		= b.Email,
		[Primary POC Phone]		= b.Phone,
		[CSM]					= CSM
	INTO #Report
	FROM #ActiveCustomers a
		LEFT JOIN #ChildContacts b
			ON a.IdContact = b.IdParentContact
				AND b.OrderNO = 1
		LEFT JOIN #ParsedURLs c
			ON a.IdContact = c.IdContact
				AND c.TokenName = 'URL'
		LEFT JOIN #ParsedURLs d
			ON a.IdContact = d.IdContact
				AND d.TokenName = 'WEBADDRESS'


	--------------------------------------------------------------------------------------
	-- Return Final Report
	--------------------------------------------------------------------------------------

	SELECT
		[Client Name],					--Client Name
		[Site ID],						--IdWebsite
		[Site URL],						--Website URL
		[Launch Date],					--Website Launch Date
		[Primary POC Name],				--First Child Contact Name
		[Primary POC Email],			--First Child Contact Email
		[Primary POC Phone],			--First Child Contact Phone
		[CSM]							--IdAgent CSM
	FROM #Report
	ORDER BY [Client Name]


END 
GO

GRANT EXEC 
	ON [dbo].[usp_Report_GetActiveClients]
	TO [crm]