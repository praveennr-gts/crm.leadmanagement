-- =====================================================================
-- 20 - SetSlideSettings: a new ACTIVE slide joins at the end
--
-- Both branches inserted [OrderNo] = ISNULL(@OrderNo, '') and the UI sends 0,
-- so the sorting procedure at the end of the call - which ranks by OrderNo -
-- put every newly created active slide in FRONT of the whole carousel. A
-- tester hit this on 19 Sep creating a neighborhood slide with
-- {"Active":"Y","OrderNo":0}.
--
-- Under the OrderNo model an active slide joins at the end and an inactive one
-- has no position, so the insert now takes MAX(OrderNo) + 1 over the carousel's
-- ACTIVE slides when the caller asks for an active slide without a position.
-- An inactive insert keeps 0, and a caller that does send a position still gets
-- what it asked for.
--
-- The DB team's procedure (staging, 21 Sep) otherwise verbatim: two
-- expressions, one per branch, nothing else.
--
-- Known and NOT changed here: the UPDATE branches keep
-- [OrderNo] = ISNULL(@OrderNo, OrderNo), so a caller that sends 0 for an
-- EXISTING active slide still zeroes its position, and the sorting procedure
-- then ranks it first. Same symptom, different path. Left alone deliberately -
-- say the word and it becomes a CASE that treats 0 as "leave the position
-- alone", which is what 0 means under the model.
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
			,[OrderNo] = ISNULL(@OrderNo, OrderNo)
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
			,[OrderNo] = ISNULL(@OrderNo, OrderNo)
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
--   1. note the carousel's active slide count N
--   2. EXEC usp_CRM_AgentWebsiteMediaCarousel_SetSlideSettings
--        @IdAppUser = <id>, @IdSlide = 0, @Title = 'position test',
--        @Active = 'Y', @Type = 'custom', @OrderNo = 0
--   3. the new slide's OrderNo is N + 1, and no other slide moved
