-- =====================================================================
-- 16 - Bring existing data under the OrderNo model
--
-- Two rules the application now enforces, applied to what is already there:
--   1. The database holds ACTIVE listing slides only. Inactive listing rows were
--      the old agent model (every feed listing seeded as an inactive row); the
--      feed supplies those candidates now, so the rows are redundant.
--   2. Only active slides carry an OrderNo (contiguous 1..N per carousel);
--      inactive slides carry 0.
--
-- Runs in two parts. PART A only counts. Read the numbers, then run PART B.
-- PART B is one transaction per table and is safe to re-run (a second run
-- changes nothing).
--
-- Applies to both slide tables and to the default-agent template table.
-- =====================================================================

SET NOCOUNT ON;
GO

-- =====================================================================
-- PART A - counts. Nothing is changed.
-- =====================================================================

PRINT '=== A1. Inactive listing rows (to be deleted) ===';
SELECT 'AgentWebsiteMediaCarousel_Slides' AS TableName,
	COUNT(*) AS InactiveListingRows,
	COUNT(DISTINCT IdAppuser) AS Carousels
FROM dbo.AgentWebsiteMediaCarousel_Slides
WHERE [Type] = 'listing' AND ISNULL(Active, 'N') <> 'Y'
UNION ALL
SELECT 'BrokerWebsiteMediaCarousel_Slides',
	COUNT(*), COUNT(DISTINCT IdWebsite)
FROM dbo.BrokerWebsiteMediaCarousel_Slides
WHERE [Type] = 'listing' AND ISNULL(Active, 'N') <> 'Y'
UNION ALL
SELECT 'AgentWebsiteMediaCarousel_Slides_ByIdWebsite',
	COUNT(*), COUNT(DISTINCT IdWebsite)
FROM dbo.AgentWebsiteMediaCarousel_Slides_ByIdWebsite
WHERE [Type] = 'listing' AND ISNULL(Active, 'N') <> 'Y';

PRINT '';
PRINT '=== A2. Inactive non-listing rows with a position (OrderNo -> 0) ===';
SELECT 'AgentWebsiteMediaCarousel_Slides' AS TableName, COUNT(*) AS Rows
FROM dbo.AgentWebsiteMediaCarousel_Slides
WHERE [Type] <> 'listing' AND ISNULL(Active, 'N') <> 'Y' AND ISNULL(OrderNo, -1) <> 0
UNION ALL
SELECT 'BrokerWebsiteMediaCarousel_Slides', COUNT(*)
FROM dbo.BrokerWebsiteMediaCarousel_Slides
WHERE [Type] <> 'listing' AND ISNULL(Active, 'N') <> 'Y' AND ISNULL(OrderNo, -1) <> 0
UNION ALL
SELECT 'AgentWebsiteMediaCarousel_Slides_ByIdWebsite', COUNT(*)
FROM dbo.AgentWebsiteMediaCarousel_Slides_ByIdWebsite
WHERE [Type] <> 'listing' AND ISNULL(Active, 'N') <> 'Y' AND ISNULL(OrderNo, -1) <> 0;

PRINT '';
PRINT '=== A3. Carousels whose active rows are not a contiguous 1..N (to be renumbered) ===';
;WITH Agent AS
(
	SELECT IdAppuser,
		COUNT(*) AS ActiveRows,
		MAX(OrderNo) AS MaxOrderNo,
		MIN(OrderNo) AS MinOrderNo,
		COUNT(DISTINCT OrderNo) AS DistinctOrderNo
	FROM dbo.AgentWebsiteMediaCarousel_Slides
	WHERE Active = 'Y'
	GROUP BY IdAppuser
)
SELECT 'AgentWebsiteMediaCarousel_Slides' AS TableName, COUNT(*) AS CarouselsToRenumber
FROM Agent
WHERE MinOrderNo <> 1 OR MaxOrderNo <> ActiveRows OR DistinctOrderNo <> ActiveRows;

;WITH Broker AS
(
	SELECT IdWebsite,
		COUNT(*) AS ActiveRows,
		MAX(OrderNo) AS MaxOrderNo,
		MIN(OrderNo) AS MinOrderNo,
		COUNT(DISTINCT OrderNo) AS DistinctOrderNo
	FROM dbo.BrokerWebsiteMediaCarousel_Slides
	WHERE Active = 'Y'
	GROUP BY IdWebsite
)
SELECT 'BrokerWebsiteMediaCarousel_Slides' AS TableName, COUNT(*) AS CarouselsToRenumber
FROM Broker
WHERE MinOrderNo <> 1 OR MaxOrderNo <> ActiveRows OR DistinctOrderNo <> ActiveRows;
GO


-- =====================================================================
-- PART B - the changes. Run only after reading PART A.
-- Uncomment the block below to enable.
-- =====================================================================
/*

-- ---------- Agent website carousels ----------
BEGIN TRANSACTION;

DELETE FROM dbo.AgentWebsiteMediaCarousel_Slides
WHERE [Type] = 'listing' AND ISNULL(Active, 'N') <> 'Y';
PRINT 'Agent: inactive listing rows deleted: ' + CAST(@@ROWCOUNT AS VARCHAR(12));

UPDATE dbo.AgentWebsiteMediaCarousel_Slides
SET OrderNo = 0
WHERE ISNULL(Active, 'N') <> 'Y' AND ISNULL(OrderNo, -1) <> 0;
PRINT 'Agent: inactive rows zeroed: ' + CAST(@@ROWCOUNT AS VARCHAR(12));

;WITH Ranked AS
(
	SELECT OrderNo,
		ROW_NUMBER() OVER (PARTITION BY IdAppuser ORDER BY OrderNo, IdSlide) AS NewOrderNo
	FROM dbo.AgentWebsiteMediaCarousel_Slides
	WHERE Active = 'Y'
)
UPDATE Ranked SET OrderNo = NewOrderNo WHERE ISNULL(OrderNo, -1) <> NewOrderNo;
PRINT 'Agent: active rows renumbered: ' + CAST(@@ROWCOUNT AS VARCHAR(12));

COMMIT TRANSACTION;


-- ---------- Broker website carousels ----------
BEGIN TRANSACTION;

DELETE FROM dbo.BrokerWebsiteMediaCarousel_Slides
WHERE [Type] = 'listing' AND ISNULL(Active, 'N') <> 'Y';
PRINT 'Broker: inactive listing rows deleted: ' + CAST(@@ROWCOUNT AS VARCHAR(12));

UPDATE dbo.BrokerWebsiteMediaCarousel_Slides
SET OrderNo = 0
WHERE ISNULL(Active, 'N') <> 'Y' AND ISNULL(OrderNo, -1) <> 0;
PRINT 'Broker: inactive rows zeroed: ' + CAST(@@ROWCOUNT AS VARCHAR(12));

;WITH Ranked AS
(
	SELECT OrderNo,
		ROW_NUMBER() OVER (PARTITION BY IdWebsite ORDER BY OrderNo, IdSlide) AS NewOrderNo
	FROM dbo.BrokerWebsiteMediaCarousel_Slides
	WHERE Active = 'Y'
)
UPDATE Ranked SET OrderNo = NewOrderNo WHERE ISNULL(OrderNo, -1) <> NewOrderNo;
PRINT 'Broker: active rows renumbered: ' + CAST(@@ROWCOUNT AS VARCHAR(12));

COMMIT TRANSACTION;


-- ---------- Default-agent templates ----------
BEGIN TRANSACTION;

DELETE FROM dbo.AgentWebsiteMediaCarousel_Slides_ByIdWebsite
WHERE [Type] = 'listing' AND ISNULL(Active, 'N') <> 'Y';
PRINT 'Template: inactive listing rows deleted: ' + CAST(@@ROWCOUNT AS VARCHAR(12));

UPDATE dbo.AgentWebsiteMediaCarousel_Slides_ByIdWebsite
SET OrderNo = 0
WHERE ISNULL(Active, 'N') <> 'Y' AND ISNULL(OrderNo, -1) <> 0;
PRINT 'Template: inactive rows zeroed: ' + CAST(@@ROWCOUNT AS VARCHAR(12));

;WITH Ranked AS
(
	SELECT OrderNo,
		ROW_NUMBER() OVER (PARTITION BY IdWebsite ORDER BY OrderNo, IdSlide) AS NewOrderNo
	FROM dbo.AgentWebsiteMediaCarousel_Slides_ByIdWebsite
	WHERE Active = 'Y'
)
UPDATE Ranked SET OrderNo = NewOrderNo WHERE ISNULL(OrderNo, -1) <> NewOrderNo;
PRINT 'Template: active rows renumbered: ' + CAST(@@ROWCOUNT AS VARCHAR(12));

COMMIT TRANSACTION;

*/
GO

-- Re-run PART A afterwards: every count should be 0.
