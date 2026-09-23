-- =====================================================================
-- 21 - SetSlideSettings: editing a slide no longer moves it
--
-- Script 20 fixed the INSERT branches. This is the UPDATE branches, which still
-- read [OrderNo] = ISNULL(@OrderNo, OrderNo): a caller that sends OrderNo 0
-- while editing an EXISTING ACTIVE slide zeroed its position, and the sorting
-- procedure at the end of the call then ranked it first and pushed the rest of
-- the carousel down. The UI sends 0 in several payloads, so this was one edit
-- away from the same symptom script 20 removed from creation.
--
-- The rule both branches now follow - the same one the model states everywhere
-- else, that positions belong to activation and reorder, not to settings:
--
--   @OrderNo > 0                     the caller means it; honour it
--   @OrderNo 0/NULL, slide active    leave the slide where it is
--   @OrderNo 0/NULL, slide inactive
--     and being switched on here     join at the end, MAX(OrderNo) + 1
--   otherwise                        leave OrderNo alone
--
-- The third case is not the reported symptom but the same rule applied to the
-- same statement: without it, switching a slide on through settings rather than
-- through the activate action would leave it at 0 and the sorting procedure
-- would put it first. Deactivating through settings needs no case of its own -
-- the sorting procedure sets an inactive row's OrderNo to 0 (scripts 15 and 18).
--
-- Contains script 20's change as well, so running this alone is enough on an
-- environment that has neither; running 20 then 21 is equally fine. Everything
-- else is the DB team's text as deployed on staging on 21 Sep.
--
-- No downtime. Safe to re-run.
-- =====================================================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER   PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetSlideSettings] @IdAppUser INT
	,@IdSlide INT = NULL
	,@IdListing NVARCHAR(500) = NULL
	,@Title NVARCHAR(500) = NULL
	,@Active NVARCHAR(500) = NULL
	,@ClickThroughLink NVARCHAR(500) = NULL
	,@ImageURL NVARCHAR(500) = NULL
	,@VideoUrl NVARCHAR(500) = NULL
	,@Type NVARCHAR(500) = NULL
	,@OrderNo INT = NULL
	,@Location NVARCHAR(500) = NULL
AS
BEGIN

SET NOCOUNT ON

	DECLARE @Deleted INT = 0, @IdWebsite INT,@RecordType INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	SELECT @RecordType=RecordType FROM AppUser_Contexts WHERE IdAppUser=@IdAppUser

	IF @RecordType=2
	BEGIN

	IF EXISTS (
			SELECT TOP 1 1
			FROM AgentWebsiteMediaCarousel_Slides
			WHERE IdAppuser = @IdAppUser
				AND IdSlide = @IdSlide AND @IdSlide > 0
			)
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_Slides
		SET [IdListing] = ISNULL(@IdListing, IdListing)
			,[Title] = ISNULL(@Title, Title)
			,[Active] = ISNULL(@Active, Active)
			,[ClickThroughLink] = CASE WHEN @Type='custom' AND @ClickThroughLink NOT LIKE 'http%' THEN 'http://'+@ClickThroughLink ELSE @ClickThroughLink END
			,[ImageURL] = ISNULL(@ImageURL, ImageURL)
			,[VideoUrl] = ISNULL(@VideoUrl, VideoUrl)
			,[Type] = ISNULL(@Type, [Type])
			-- 21: the caller does not own the position. A real position is honoured; 0 or nothing
			-- leaves the slide where it is, instead of zeroing it and sending it to the front.
			-- An inactive slide being switched on here joins at the end, like any activation.
			,[OrderNo] = CASE
				WHEN ISNULL(@OrderNo, 0) > 0 THEN @OrderNo
				WHEN ISNULL(@Active, '') = 'Y' AND ISNULL(OrderNo, 0) = 0
					THEN (
						SELECT ISNULL(MAX(OrderNo), 0) + 1
						FROM AgentWebsiteMediaCarousel_Slides
						WHERE IdAppuser = @IdAppUser
							AND Active = 'Y'
						)
				ELSE OrderNo END
			,[Location] = ISNULL(@Location, Location)
		WHERE IdAppuser = @IdAppUser
			AND IdSlide = @IdSlide

			INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)
	SELECT @IdAppUser,GETDATE(),0
	END
	ELSE
	BEGIN
		INSERT INTO AgentWebsiteMediaCarousel_Slides (
			[IdAppUser]
			,[IdListing]
			,[Title]
			,[Active]
			,[ClickThroughLink]
			,[ImageURL]
			,[VideoUrl]
			,[Type]
			,[OrderNo]
			,[Location]
			)
		SELECT @IdAppUser
			,ISNULL(@IdListing, '')
			,ISNULL(@Title, '')
			,ISNULL(@Active, '')
			,CASE WHEN @Type='custom' AND @ClickThroughLink NOT LIKE 'http%' AND ISNULL(@ClickThroughLink, '')<>'' THEN 'http://'+@ClickThroughLink ELSE @ClickThroughLink END
			,ISNULL(@ImageURL, '')
			,ISNULL(@VideoUrl, '')
			,ISNULL(@Type, '')
			-- 20: an ACTIVE slide joins at the end of the carousel. The caller sends 0 (or nothing),
			-- and the sorting procedure below ranks by OrderNo, so 0 used to put every new active
			-- slide in front of the whole carousel. An inactive slide keeps 0 - it has no position.
			,CASE WHEN ISNULL(@Active, '') = 'Y' AND ISNULL(@OrderNo, 0) = 0
				THEN (
					SELECT ISNULL(MAX(OrderNo), 0) + 1
					FROM AgentWebsiteMediaCarousel_Slides
					WHERE IdAppuser = @IdAppUser
						AND Active = 'Y'
					)
				ELSE ISNULL(@OrderNo, 0) END
			,ISNULL(@Location,'')

			SET @IdSlide = Scope_Identity() 

			INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)
	SELECT @IdAppUser,GETDATE(),0
	END

	EXEC [usp_CRM_Sorting_SlidesOrderNo] @IdAppUser = @IdAppUser

	SELECT @IdSlide AS IdSlide

	END
	ELSE
	BEGIN

	IF EXISTS (
			SELECT TOP 1 1
			FROM AgentWebsiteMediaCarousel_Slides_ByIdWebsite
			WHERE IdWebsite = @IdWebsite
				AND IdSlide = @IdSlide AND @IdSlide > 0
			)
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_Slides_ByIdWebsite
		SET [IdListing] = ISNULL(@IdListing, IdListing)
			,[Title] = ISNULL(@Title, Title)
			,[Active] = ISNULL(@Active, Active)
			,[ClickThroughLink] = CASE WHEN @Type='custom' AND @ClickThroughLink NOT LIKE 'http%' THEN 'http://'+@ClickThroughLink ELSE @ClickThroughLink END
			,[ImageURL] = ISNULL(@ImageURL, ImageURL)
			,[VideoUrl] = ISNULL(@VideoUrl, VideoUrl)
			,[Type] = ISNULL(@Type, [Type])
			-- 21: same rule on the default-agent template.
			,[OrderNo] = CASE
				WHEN ISNULL(@OrderNo, 0) > 0 THEN @OrderNo
				WHEN ISNULL(@Active, '') = 'Y' AND ISNULL(OrderNo, 0) = 0
					THEN (
						SELECT ISNULL(MAX(OrderNo), 0) + 1
						FROM AgentWebsiteMediaCarousel_Slides_ByIdWebsite
						WHERE IdWebsite = @IdWebsite
							AND Active = 'Y'
						)
				ELSE OrderNo END
			,[Location] = ISNULL(@Location, Location)
		WHERE IdWebsite = @IdWebsite
			AND IdSlide = @IdSlide

	END
	ELSE
	BEGIN
		INSERT INTO AgentWebsiteMediaCarousel_Slides_ByIdWebsite (
			[IdWebsite]
			,[IdListing]
			,[Title]
			,[Active]
			,[ClickThroughLink]
			,[ImageURL]
			,[VideoUrl]
			,[Type]
			,[OrderNo]
			,[Location]
			)
		SELECT @IdWebsite
			,ISNULL(@IdListing, '')
			,ISNULL(@Title, '')
			,ISNULL(@Active, '')
			,CASE WHEN @Type='custom' AND @ClickThroughLink NOT LIKE 'http%' AND ISNULL(@ClickThroughLink, '')<>'' THEN 'http://'+@ClickThroughLink ELSE @ClickThroughLink END
			,ISNULL(@ImageURL, '')
			,ISNULL(@VideoUrl, '')
			,ISNULL(@Type, '')
			-- 20: same rule on the default-agent template.
			,CASE WHEN ISNULL(@Active, '') = 'Y' AND ISNULL(@OrderNo, 0) = 0
				THEN (
					SELECT ISNULL(MAX(OrderNo), 0) + 1
					FROM AgentWebsiteMediaCarousel_Slides_ByIdWebsite
					WHERE IdWebsite = @IdWebsite
						AND Active = 'Y'
					)
				ELSE ISNULL(@OrderNo, 0) END
			,ISNULL(@Location,'')

			SET @IdSlide = Scope_Identity() 

	END

	EXEC [usp_CRM_Sorting_SlidesOrderNo_ByIdWebsite] @IdAppUser = @IdAppUser

	SELECT @IdSlide AS IdSlide

	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_SetSlideSettings
	TO [crm]
GO


-- Verify, as an agent and again as a broker/admin:
--   1. a carousel with three active slides, 1..3
--   2. edit the slide at position 2 (change its Title) sending OrderNo = 0
--      -> it stays at 2, nothing else moves
--   3. edit an inactive slide, sending Active = 'Y' and OrderNo = 0
--      -> it becomes position 4, nothing else moves
--   4. edit the slide at position 2 sending OrderNo = 3
--      -> honoured, then the sorting procedure renumbers 1..3
