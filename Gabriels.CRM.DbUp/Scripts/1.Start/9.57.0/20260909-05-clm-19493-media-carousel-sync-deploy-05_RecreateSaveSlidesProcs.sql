-- =====================================================================
-- 05 - Recreate both SaveSlides procedures, carrying SlideOrigin
--
-- Run immediately after 04: between the two scripts these procedures do not
-- exist and carousel saves from the site fail.
--
-- Bodies are the current ones, unchanged apart from SlideOrigin in the UPDATE
-- SET list and the INSERT column/SELECT lists. Inserts default a missing origin
-- to 'AgentSelected', which covers UI saves - the sync always sets it explicitly.
--
-- ! ONE SYNTAX CHANGE beyond the new column, in both procedures:
--
--       UPDATE [AgentWebsiteMediaCarousel_Slides]   ->   UPDATE a
--
--   The FROM clause already aliases that same table as "a", and the new SlideOrigin
--   line is the first thing in either procedure to reference the alias in the SET
--   list - ISNULL(b.SlideOrigin, a.SlideOrigin), so an incoming NULL keeps whatever
--   origin the slide already had rather than blanking it. Targeting the alias is the
--   unambiguous form of the same statement. Behaviour is identical.
--
--   The alternative was ISNULL(b.SlideOrigin, 'AgentSelected'), which would relabel a
--   BrokerFallback slide as agent-chosen every time a caller saved without setting the
--   column - and mutual exclusivity would then never clean it up.
--
-- ⚠️ Behaviour left as-is, deliberately, but worth knowing: the IF EXISTS test
--    means a batch is treated as ALL updates or ALL inserts. A batch mixing new
--    and existing slides silently drops the new ones. Callers must send one kind
--    at a time. Worth fixing separately - it is not this change's job.
-- =====================================================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SaveSlides] @IdAppUser INT
	,@Slides SlideTVP READONLY
AS
BEGIN

DECLARE @WebsiteURL VARCHAR(500)

Select @WebsiteURL='https://'+a.WebsiteURL
FROM Cache_ParentAccounts a
INNER JOIN AppUser_Contexts b
ON a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount
WHERE b.IdAppUser=@IdAppUser

	IF EXISTS (
			SELECT TOP 1 1
			FROM @Slides
			WHERE ISNULL(IdSlide, '') <> ''
			)
	BEGIN
		UPDATE a
		SET [IdListing] = b.[IdListing]
			,[Title] = b.[Title]
			,[clickThroughLink] = b.[clickThroughLink]
			,[ImageURL] = b.[ImageURL]
			,[videoUrl] = b.[videoUrl]
			,[Active] = b.[Active]
			,[Type] = b.[Type]
			,[OrderNo] = b.[OrderNo]
			,[Location] = b.[Location]
			,[SlideOrigin] = ISNULL(b.[SlideOrigin], a.[SlideOrigin])
		FROM [AgentWebsiteMediaCarousel_Slides] a WITH (NOLOCK)
		INNER JOIN @Slides b ON a.IdSlide = b.IdSlide
		WHERE IdAppuser = @IdAppUser
			AND ISNULL(b.IdSlide, '') <> ''

			INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)
	SELECT @IdAppUser,GETDATE(),0
	END
	ELSE
	BEGIN
		INSERT INTO [AgentWebsiteMediaCarousel_Slides] (
			[IdListing]
			,[Title]
			,[Type]
			,[ImageURL]
			,[clickThroughLink]
			,[videoUrl]
			,[IdAppuser]
			,[Active]
			,[OrderNo]
			,[Location]
			,[SlideOrigin]
			)
		SELECT ISNULL([IdListing], '')
			,ISNULL([Title], '')
			,ISNULL([Type], '')
			,ISNULL([ImageURL], '')
			,CASE WHEN [Type]='listing' AND ISNULL([clickThroughLink],'')='' THEN @WebsiteURL+'/id/'+[IdListing]
			ELSE ISNULL([clickThroughLink],'') END
			---,ISNULL([clickThroughLink],'')
			,ISNULL([videoUrl], '')
			,ISNULL(@IdAppUser, '')
			,ISNULL([Active], '')
			,ISNULL([OrderNo], '')
			,ISNULL([Location], '')
			,ISNULL([SlideOrigin], 'AgentSelected')
		FROM @Slides
		WHERE ISNULL(IdSlide, '') = ''

		INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)
	SELECT @IdAppUser,GETDATE(),0
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_SaveSlides
	TO [crm]
GO


CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides] @IdAppUser INT
	,@Slides SlideTVP READONLY
AS
BEGIN


DECLARE @IdWebsite INT

 Select @IdWebsite = IdWebsite 
 FROM Cache_ParentAccounts a
 Inner Join vw_AppUser_AppUserContexts b
 ON a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount
 WHERE b.IdAppUser=@IdAppUser

DECLARE @WebsiteURL VARCHAR(500)

Select @WebsiteURL='https://'+a.WebsiteURL
FROM Cache_ParentAccounts a
INNER JOIN AppUser_Contexts b
ON a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount
WHERE b.IdAppUser=@IdAppUser

	IF EXISTS (
			SELECT TOP 1 1
			FROM @Slides
			WHERE ISNULL(IdSlide, '') <> ''
			)
	BEGIN
		UPDATE a
		SET [IdListing] = b.[IdListing]
			,[Title] = b.[Title]
			,[clickThroughLink] = b.[clickThroughLink]
			,[ImageURL] = b.[ImageURL]
			,[videoUrl] = b.[videoUrl]
			,[Active] = b.[Active]
			,[Type] = b.[Type]
			,[OrderNo] = b.[OrderNo]
			,[Location] = b.[Location]
			,[SlideOrigin] = ISNULL(b.[SlideOrigin], a.[SlideOrigin])
		FROM [BrokerWebsiteMediaCarousel_Slides] a WITH (NOLOCK)
		INNER JOIN @Slides b ON a.IdSlide = b.IdSlide
		WHERE IdWebsite = @IdWebsite
			AND ISNULL(b.IdSlide, '') <> ''

	INSERT INTO Log_BrokerWebsiteChanges(IdWebsite,ChangeDate,IsChangesPublished)
	SELECT @IdWebsite,GETDATE(),0
	END
	ELSE
	BEGIN
		INSERT INTO [BrokerWebsiteMediaCarousel_Slides] (
			[IdListing]
			,[Title]
			,[Type]
			,[ImageURL]
			,[clickThroughLink]
			,[videoUrl]
			,[IdWebsite]
			,[Active]
			,[OrderNo]
			,[Location]
			,[SlideOrigin]
			)
		SELECT ISNULL([IdListing], '')
			,ISNULL([Title], '')
			,ISNULL([Type], '')
			,ISNULL([ImageURL], '')
			,CASE WHEN [Type]='listing' AND ISNULL([clickThroughLink],'')='' THEN @WebsiteURL+'/id/'+[IdListing]
			ELSE ISNULL([clickThroughLink],'') END
			---,ISNULL([clickThroughLink],'')
			,ISNULL([videoUrl], '')
			,ISNULL(@IdWebsite, '')
			,ISNULL([Active], '')
			,ISNULL([OrderNo], '')
			,ISNULL([Location], '')
			,ISNULL([SlideOrigin], 'AgentSelected')
		FROM @Slides
		WHERE ISNULL(IdSlide, '') = ''
	INSERT INTO Log_BrokerWebsiteChanges(IdWebsite,ChangeDate,IsChangesPublished)
	SELECT @IdWebsite,GETDATE(),0
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides
	TO [crm]
GO

-- Verify both exist again
SELECT name, create_date, modify_date
FROM sys.procedures
WHERE name IN ('usp_CRM_AgentWebsiteMediaCarousel_SaveSlides',
	'usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides');
GO
