-- =====================================================================
-- 14 - Bulk slide delete
--
-- One call to remove many slides from a carousel. Modelled on the existing
-- DeleteSlide procedures, which are kept: same owner check, same OrderNo
-- renumbering, same change-log row for the publisher - but each done ONCE per
-- call instead of once per slide.
--
-- Why: the nightly sync removes delisted slides in bulk, and the picker's
-- "deactivate all" clears a carousel in one click. Both looped the single-slide
-- procedure, which on tables without indexes means one full scan, one full
-- renumbering pass and one log row per slide.
--
-- Returns the number of slides actually deleted. The single-slide procedures do
-- not - without SET NOCOUNT the caller receives the SUM of every statement's
-- rows (delete + renumbering + log insert), which is why "> 0" on them is
-- always true. This one is honest about it.
--
-- No downtime. Safe to re-run.
-- =====================================================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT 1 FROM sys.types WHERE name = 'SlideIdTVP' AND is_table_type = 1)
BEGIN
	CREATE TYPE dbo.SlideIdTVP AS TABLE
	(
		IdSlide INT NOT NULL
	);
END
GO


-- ---------------------------------------------------------------------
-- Agent
-- ---------------------------------------------------------------------

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_DeleteSlides]
	@IdAppUser INT
	,@IdSlides dbo.SlideIdTVP READONLY
AS
BEGIN
	SET NOCOUNT ON

	DECLARE @Deleted INT = 0

	-- Owner check on every row: an id that belongs to someone else's carousel is
	-- simply not matched, same as the single-slide procedure.
	DELETE s
	FROM AgentWebsiteMediaCarousel_Slides s
	INNER JOIN @IdSlides i ON i.IdSlide = s.IdSlide
	WHERE s.IdAppuser = @IdAppUser

	SET @Deleted = @@ROWCOUNT

	IF @Deleted > 0
	BEGIN
		EXEC [usp_CRM_Sorting_SlidesOrderNo] @IdAppUser = @IdAppUser

		INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)
		SELECT @IdAppUser,GETDATE(),0
	END

	SELECT @Deleted AS Deleted
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_DeleteSlides
	TO [crm]
GO


-- ---------------------------------------------------------------------
-- Broker
-- ---------------------------------------------------------------------

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_DeleteSlides]
	@IdAppUser INT
	,@IdSlides dbo.SlideIdTVP READONLY
AS
BEGIN
	SET NOCOUNT ON

	DECLARE @IdWebsite INT
	DECLARE @Deleted INT = 0

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	IF @IdWebsite IS NULL
	BEGIN
		-- Cannot resolve the brokerage: nothing is deleted rather than something wrong.
		SELECT 0 AS Deleted
		RETURN
	END

	DELETE s
	FROM BrokerWebsiteMediaCarousel_Slides s
	INNER JOIN @IdSlides i ON i.IdSlide = s.IdSlide
	WHERE s.IdWebsite = @IdWebsite

	SET @Deleted = @@ROWCOUNT

	IF @Deleted > 0
	BEGIN
		EXEC [usp_CRM_BrokerWebsiteSorting_SlidesOrderNo] @IdWebsite = @IdWebsite

		INSERT INTO Log_BrokerWebsiteChanges (
			IdWebsite
			,ChangeDate
			,IsChangesPublished
			)
		SELECT @IdWebsite
			,GETDATE()
			,0
	END

	SELECT @Deleted AS Deleted
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteMediaCarousel_DeleteSlides
	TO [crm]
GO


-- Verify
SELECT name, type_desc
FROM sys.objects
WHERE name IN ('usp_CRM_AgentWebsiteMediaCarousel_DeleteSlides', 'usp_CRM_BrokerWebsiteMediaCarousel_DeleteSlides')
UNION ALL
SELECT name, 'TABLE_TYPE'
FROM sys.types
WHERE name = 'SlideIdTVP' AND is_table_type = 1;
GO
