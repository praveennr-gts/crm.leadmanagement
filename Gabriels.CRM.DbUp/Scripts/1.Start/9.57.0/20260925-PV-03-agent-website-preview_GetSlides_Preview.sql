-- =====================================================================
-- PV-03 - usp_CRM_AgentWebsiteMediaCarousel_GetSlides_Preview
--
-- BROKERAGE CHECK. The procedure used to switch to any agent whose IdAgent it was given: a
-- logged-in broker could send another brokerage's IdAgent and read that agent's data. The
-- agent is now honoured only when it resolves to the caller's own IdWebsite; otherwise the
-- caller's id is kept and the brokerage's default agent is returned - the same answer an
-- unknown IdAgent always got.
--
-- ACTIVE SLIDES ONLY. A preview shows what the website shows, so all four SELECTs now return
-- only Active = 'Y' rows, still ORDER BY OrderNo (1..N under the OrderNo model). Inactive rows
-- carry OrderNo 0 and used to sort first; the application no longer has to filter them out.
--
-- Everything else verbatim.
-- =====================================================================

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER   PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_GetSlides_Preview] @IdAppUser INT
	,@Type NVARCHAR(500) = NULL,@IdAgent VARCHAR(200) = NULL
AS
BEGIN

-- PV: an IdAgent is honoured only for an agent of the caller's own brokerage. Anything else -
--     none, unknown, or another brokerage's agent - leaves @IdAppUser as the caller's, so the
--     rest of the procedure returns the brokerage's default agent, exactly as it did for an
--     unknown IdAgent before.
	IF ISNULL(@IdAgent, '') <> ''
	BEGIN
		DECLARE @IdWebsiteOfCaller INT, @IdAppUserOfAgent INT

		SELECT @IdWebsiteOfCaller = a.IdWebsite
		FROM Cache_ParentAccounts a
		INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
			AND a.IdAccount = b.IdAccount
		WHERE b.IdAppUser = @IdAppUser

		SELECT @IdAppUserOfAgent = IdAppUser FROM AppUser_Contexts WHERE IdAgent = @IdAgent

		IF EXISTS (
				SELECT TOP 1 1
				FROM Cache_ParentAccounts a
				INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
					AND a.IdAccount = b.IdAccount
				WHERE b.IdAppUser = @IdAppUserOfAgent
					AND a.IdWebsite = @IdWebsiteOfCaller
				)
			SET @IdAppUser = @IdAppUserOfAgent
	END

DECLARE @IdWebsite INT,@RecordType INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	SELECT @RecordType=RecordType FROM AppUser_Contexts WHERE IdAppUser=@IdAppUser

		IF @RecordType=2
	BEGIN

	IF ISNULL(@Type, '') = ''
	BEGIN
		SELECT [IdSlide]
			,[IdListing]
			,[Title]
			,[Type]
			,[ImageURL]
			,[ClickThroughLink]
			,[videoUrl]
			,[IdAppuser]
			,[Active]
			,[OrderNo]
			,[Location]
			,[SlideOrigin]
		FROM [AgentWebsiteMediaCarousel_Slides]
		WHERE IdAppuser = @IdAppUser
			AND [Active] = 'Y'
		Order by [OrderNo]
	END
	ELSE
	BEGIN
		SELECT [IdSlide]
			,[IdListing]
			,[Title]
			,[Type]
			,[ImageURL]
			,[ClickThroughLink]
			,[videoUrl]
			,[IdAppuser]
			,[Active]
			,[OrderNo]
			,[Location]
			,[SlideOrigin]
		FROM [AgentWebsiteMediaCarousel_Slides]
		WHERE IdAppuser = @IdAppUser
			AND [Active] = 'Y'
			AND [Type] = ISNULL(@Type,[Type])
			Order by [OrderNo]
	END
END

ELSE
BEGIN

IF ISNULL(@Type, '') = ''
	BEGIN
		SELECT [IdSlide]
			,[IdListing]
			,[Title]
			,[Type]
			,[ImageURL]
			,[ClickThroughLink]
			,[videoUrl]
			,[IdWebsite] AS IdAppUser
			,[Active]
			,[OrderNo]
			,[Location]
			,[SlideOrigin]
		FROM [AgentWebsiteMediaCarousel_Slides_ByIdWebsite]
		WHERE IdWebsite = @IdWebsite
			AND [Active] = 'Y'
		Order by [OrderNo]
	END
	ELSE
	BEGIN
		SELECT [IdSlide]
			,[IdListing]
			,[Title]
			,[Type]
			,[ImageURL]
			,[ClickThroughLink]
			,[videoUrl]
			,[IdWebsite] AS IdAppUser
			,[Active]
			,[OrderNo]
			,[Location]
			,[SlideOrigin]
		FROM [AgentWebsiteMediaCarousel_Slides_ByIdWebsite]   -- was: AgentWebsiteMediaCarousel_Slides_ByIdWebsite_ByIdWebsite_NewAgentWebsite
		WHERE IdWebsite = @IdWebsite
			AND [Active] = 'Y'
			AND [Type] = ISNULL(@Type,[Type])
			Order by [OrderNo]
	END
END

END

GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_GetSlides_Preview
	TO [crm]
GO


-- Verify:
--   Pick a broker/admin (@IdAppUser) and two agents: one of the same brokerage, one of another.
--   1. @IdAgent = the same-brokerage agent   -> that agent's slides
--   2. @IdAgent = the other brokerage's agent -> the caller's default agent's slides (was: the other agent's)
--   3. @IdAgent = NULL, '' or an unknown id  -> the caller's default agent's slides (unchanged)
--   4. any of the above -> no row with Active = 'N', OrderNo ascending from 1

-- No downtime. Safe to re-run. Only the Agent Website Preview calls this procedure.
