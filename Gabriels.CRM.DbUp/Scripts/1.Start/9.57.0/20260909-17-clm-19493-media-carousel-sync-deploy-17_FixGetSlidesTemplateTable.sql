-- =====================================================================
-- 17 - usp_CRM_AgentWebsiteMediaCarousel_GetSlides: default-agent branch
--      reads the right table
--
-- The routed procedure (DB team, 16 Sep) reads the default-agent template
-- from AgentWebsiteMediaCarousel_Slides_ByIdWebsite when no @Type is given,
-- but from AgentWebsiteMediaCarousel_Slides_ByIdWebsite_NewAgentWebsite -
-- the dev-only name, which does not exist on staging - when @Type is given.
-- getAgentWebsiteSlides for a broker therefore failed on its first call.
--
-- This script is the DB team's procedure verbatim with ONE change: the
-- typed default-agent branch reads _ByIdWebsite like the untyped one.
-- Diff it against theirs; nothing else moves.
--
-- No downtime. Safe to re-run.
-- =====================================================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_GetSlides] @IdAppUser INT
	,@Type NVARCHAR(500) = NULL
AS
BEGIN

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
		FROM [AgentWebsiteMediaCarousel_Slides_ByIdWebsite]   -- was: _ByIdWebsite_NewAgentWebsite
		WHERE IdWebsite = @IdWebsite
			AND [Type] = ISNULL(@Type,[Type])
			Order by [OrderNo]
	END
END

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_GetSlides
	TO [crm]
GO


-- Verify: no procedure references the dev-only name any more (expect 0 rows).
-- The header comment above is outside the procedure body, so it does not count.
SELECT OBJECT_SCHEMA_NAME(m.object_id) + '.' + o.name AS ProcedureName
FROM sys.sql_modules m
INNER JOIN sys.objects o ON o.object_id = m.object_id
WHERE m.definition LIKE '%_ByIdWebsite_NewAgentWebsite%';
GO
