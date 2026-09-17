-- =====================================================================
-- 15 - OrderNo model in the sorting procedures
--
-- Only ACTIVE slides carry an OrderNo: contiguous 1..N per carousel. Inactive
-- slides carry 0. Both sorting procedures renumbered EVERY row, so each delete
-- handed inactive rows a position again and the carousel drifted from the rule
-- the application now enforces.
--
-- Same shape as before: active rows ranked by their current OrderNo (ties by
-- IdSlide), inactive rows set to 0, nothing else touched.
--
-- usp_CRM_Sorting_SlidesOrderNo_ByIdWebsite (the default-agent template) is the
-- DB team's; it needs the same two changes.
--
-- No downtime. Safe to re-run.
-- =====================================================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_Sorting_SlidesOrderNo]
	@IdAppUser INT
AS
BEGIN
	SET NOCOUNT ON

	-- Active rows: 1..N in their current order.
	;WITH Ranked AS
	(
		SELECT IdSlide,
			OrderNo,
			ROW_NUMBER() OVER (ORDER BY OrderNo, IdSlide) AS NewOrderNo
		FROM AgentWebsiteMediaCarousel_Slides
		WHERE IdAppuser = @IdAppUser
			AND Active = 'Y'
	)
	UPDATE Ranked
	SET OrderNo = NewOrderNo
	WHERE OrderNo <> NewOrderNo

	-- Inactive rows: no position.
	UPDATE AgentWebsiteMediaCarousel_Slides
	SET OrderNo = 0
	WHERE IdAppuser = @IdAppUser
		AND ISNULL(Active, 'N') <> 'Y'
		AND ISNULL(OrderNo, -1) <> 0
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_Sorting_SlidesOrderNo
	TO [crm]
GO


CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteSorting_SlidesOrderNo]
	@IdWebsite INT
AS
BEGIN
	SET NOCOUNT ON

	;WITH Ranked AS
	(
		SELECT IdSlide,
			OrderNo,
			ROW_NUMBER() OVER (ORDER BY OrderNo, IdSlide) AS NewOrderNo
		FROM BrokerWebsiteMediaCarousel_Slides
		WHERE IdWebsite = @IdWebsite
			AND Active = 'Y'
	)
	UPDATE Ranked
	SET OrderNo = NewOrderNo
	WHERE OrderNo <> NewOrderNo

	UPDATE BrokerWebsiteMediaCarousel_Slides
	SET OrderNo = 0
	WHERE IdWebsite = @IdWebsite
		AND ISNULL(Active, 'N') <> 'Y'
		AND ISNULL(OrderNo, -1) <> 0
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteSorting_SlidesOrderNo
	TO [crm]
GO
