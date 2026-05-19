	
	SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GetActiveAgentsAndBrokers]
AS
BEGIN

SELECT	a.IdAppUser,
		a.IdWebsite,
		b.RecordType,
		d.AutoActivate as AutoActivateEnabled,
		c.FeedListingIds,
		c.MediaCarouselListingsAdded,
		c.MediaCarouselListingsRemoved,
		STUFF((
			SELECT ',' + AC.AccountHierarchy
			FROM AppUser_Contexts AC WITH (NOLOCK)
			WHERE AC.IdAppUser=a.IdWebsite
			FOR XML PATH('')
			), 1, 1, '') AS ContextAccountsAccountHierarchiesCSV,
		b.IdAccountGroup,
		CASE WHEN b.RecordType=2 THEN b.IdAgent ELSE NULL END AS IdAgent,
		b.IdAppUserContext,
		CASE WHEN b.RecordType=2 THEN 1 ELSE 0 END AS IsAgent,
		ISNULL(cws.ListingsQueryAccountFilterType, 1) AS ListingsQueryAccountFilterType,
		ISNULL(cws.PrivateListingsQueryAccountFilterType, 1) AS PrivateListingsQueryAccountFilterType,
		cp.ClientIdWebsite,
		cp.AccountHierarchy AS CorpWebsiteAccountHierarchy,
		cp.WebsiteURL,
		cp.AccountHierarchy AS WebsiteAccountHierarchy
	FROM [BrokerWebsite_Active] a
	INNER JOIN AppUser_Contexts b
	ON a.IdAppUser=b.IdAppUser
	INNER JOIN BrokerWebsiteMediaCarousel_Settings c
	ON a.IdWebsite=c.IdWebsite
	INNER JOIN BrokerWebsiteMediaCarousel_DisplayOption d
	ON a.IdWebsite=d.IdWebsite
	INNER JOIN dbo.Configuration_Website_Settings cws
	ON cws.IdWebsite = a.IdWebsite
	INNER JOIN Cache_ParentAccounts cp
	ON b.IdAccountGroup=cp.IdAccountGroup AND b.IdAccount=cp.IdAccount

	UNION

	SELECT	a.IdAppUser,
		a.IdWebsite,
		b.RecordType,
		d.AutoActivate as AutoActivateEnabled,
		c.FeedListingIds,
		c.MediaCarouselListingsAdded,
		c.MediaCarouselListingsRemoved,
		STUFF((
			SELECT ',' + AC.AccountHierarchy
			FROM AppUser_Contexts AC WITH (NOLOCK)
			WHERE AC.IdAppUser=a.IdWebsite
			FOR XML PATH('')
			), 1, 1, '') AS ContextAccountsAccountHierarchiesCSV,
		b.IdAccountGroup,
		CASE WHEN b.RecordType=2 THEN b.IdAgent ELSE NULL END AS IdAgent,
		b.IdAppUserContext,
		CASE WHEN b.RecordType=2 THEN 1 ELSE 0 END AS IsAgent,
		ISNULL(cws.ListingsQueryAccountFilterType, 1) AS ListingsQueryAccountFilterType,
		ISNULL(cws.PrivateListingsQueryAccountFilterType, 1) AS PrivateListingsQueryAccountFilterType,
		cp.ClientIdWebsite,
		cp.AccountHierarchy AS CorpWebsiteAccountHierarchy,
		cp.WebsiteURL,
		cp.AccountHierarchy AS WebsiteAccountHierarchy
	FROM [AgentWebsite_Active] a
	INNER JOIN AppUser_Contexts b
	ON a.IdAppUser=b.IdAppUser
	INNER JOIN AgentWebsiteMediaCarousel_Settings c
	ON a.IdAppUser=c.IdAppUser
	INNER JOIN AgentWebsiteMediaCarousel_DisplayOption d
	ON a.IdAppUser=d.IdAppUser
	INNER JOIN dbo.Configuration_Website_Settings cws
	ON cws.IdWebsite = a.IdWebsite
	INNER JOIN Cache_ParentAccounts cp
	ON b.IdAccountGroup=cp.IdAccountGroup AND b.IdAccount=cp.IdAccount


	END
GO

GRANT EXEC

	ON [dbo].usp_GetActiveAgentsAndBrokers
	TO [crm]

