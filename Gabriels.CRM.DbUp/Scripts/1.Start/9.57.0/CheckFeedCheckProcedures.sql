-- Verifies the feed-check procedures exist in BOTH studios before the code that calls them deploys.
-- The agent-studio set was unused until 17 Sep; a missing procedure fails at first use, not at build.
-- Expect 12 rows, all Exists = 1.

;WITH Expected AS
(
	SELECT Studio, Name
	FROM (VALUES ('Agent'), ('Broker')) AS s(Studio)
	CROSS JOIN (VALUES
		('GetAutoActivateNewListingSlides'),
		('SetAutoActivateNewListingSlides'),
		('GetHasNewListingsBeenAdded'),
		('SetHasNewListingsBeenAdded'),
		('GetFeedListingIds'),
		('SetFeedListingIds')) AS p(Name)
)
SELECT e.Studio,
	'usp_CRM_' + e.Studio + 'WebsiteMediaCarousel_' + e.Name AS ProcedureName,
	CASE WHEN o.object_id IS NULL THEN 0 ELSE 1 END AS [Exists]
FROM Expected e
LEFT JOIN sys.objects o
	ON o.type = 'P'
	AND o.name = 'usp_CRM_' + e.Studio + 'WebsiteMediaCarousel_' + e.Name
ORDER BY e.Studio, e.Name;

-- And that the two throttle procedures the old code referenced really are absent (expect 0 rows):
SELECT name FROM sys.objects WHERE type = 'P' AND name LIKE '%LastFeedListing%CheckUtc%';
