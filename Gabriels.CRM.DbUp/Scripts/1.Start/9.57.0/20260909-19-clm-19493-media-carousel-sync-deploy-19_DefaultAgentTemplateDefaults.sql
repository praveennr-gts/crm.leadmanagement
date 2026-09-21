-- =====================================================================
-- 19 - Default-agent template: the three defaults its branches get wrong
--
-- Three procedures routed by the DB team write or read a default-agent
-- template row with a default the application cannot work with. Each change
-- below is one expression; everything else is their text as deployed on
-- staging (GetDisplayOption / SetDisplayOption 21 Sep, SaveSlides 16 Sep).
--
--   19a SaveSlides        template INSERT defaulted SlideOrigin to ''
--                         -> 'BrokerSelected'. The agent branch defaults to
--                         'AgentSelected'; the template branch was missed, and
--                         an empty string is not a SlideOrigin any consumer
--                         can reason about - least of all the copy-to-new-agent
--                         step, which needs 'InheritedFromDefaultAgent' to come
--                         from a real value.
--
--   19b SetDisplayOption  template INSERT defaulted ListingSource to
--                         'AgentListings' -> 'BrokerListings'. A template is
--                         brokerage-sourced by definition, and
--                         SetAutoActivateNewListingSlides already inserts the
--                         same row with 'BrokerListings' - the two disagreed
--                         about one row depending on which ran first.
--
--   19c GetDisplayOption  a template with no row returned nothing, so the
--                         application fell back to 'AgentListings': the
--                         broker's first activation from the Broker Listings
--                         picker was refused, and picked slides were stamped
--                         'AgentSelected' (seen on staging 19 Sep). Now returns
--                         a default row. Also coalesces a NULL stored
--                         ListingSource to 'BrokerListings', for rows created
--                         before the column had a default.
--
-- The default row uses literals rather than seeding from the
-- AgentWebsiteMediaCarousel_DisplayOption row with IdAppUser = 0, so it cannot
-- return nothing if that row is ever absent. The values match the defaults the
-- application itself falls back to.
--
-- No downtime. Safe to re-run. Nothing outside these three expressions changes.
-- =====================================================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- ---------------------------------------------------------------------
-- 19a. SaveSlides - template SlideOrigin default
-- ---------------------------------------------------------------------

CREATE OR ALTER   PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SaveSlides] @IdAppUser INT
	,@Slides SlideTVP READONLY
AS
BEGIN

DECLARE @WebsiteURL VARCHAR(500),@IdWebsite INT,@RecordType INT

	SELECT @IdWebsite = IdWebsite,@WebsiteURL='https://'+a.WebsiteURL
	FROM Cache_ParentAccounts a
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	SELECT @RecordType=RecordType FROM AppUser_Contexts WHERE IdAppUser=@IdAppUser

	IF @RecordType=2
	BEGIN

	IF EXISTS (
			SELECT TOP 1 1
			FROM @Slides
			WHERE ISNULL(IdSlide, '') <> ''
			)
	BEGIN
		UPDATE [AgentWebsiteMediaCarousel_Slides]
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
	ELSE
	BEGIN

	IF EXISTS (
			SELECT TOP 1 1
			FROM @Slides
			WHERE ISNULL(IdSlide, '') <> ''
			)
	BEGIN
		UPDATE [AgentWebsiteMediaCarousel_Slides_ByIdWebsite]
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
		FROM [AgentWebsiteMediaCarousel_Slides_ByIdWebsite] a WITH (NOLOCK)
		INNER JOIN @Slides b ON a.IdSlide = b.IdSlide
		WHERE IdWebsite = @IdWebsite
			AND ISNULL(b.IdSlide, '') <> ''
	END
	ELSE
	BEGIN
		INSERT INTO [AgentWebsiteMediaCarousel_Slides_ByIdWebsite] (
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
			,ISNULL([SlideOrigin], 'BrokerSelected')   -- 19a: was ''
		FROM @Slides
		WHERE ISNULL(IdSlide, '') = ''

	END
	END
	
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_SaveSlides
	TO [crm]
GO


-- ---------------------------------------------------------------------
-- 19b. SetDisplayOption - template ListingSource default
-- ---------------------------------------------------------------------

CREATE OR ALTER   PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetDisplayOption] @IdAppUser INT
	,@ActiveMedia NVARCHAR(50) = NULL
	,@Listing NVARCHAR(50) = NULL
	,@Neighborhood NVARCHAR(50) = NULL
	,@Custom NVARCHAR(50) = NULL
	,@AutoActivate BIT = 1
	,@AutoUpdateListings BIT = 1
	,@UseMediaInRandomOrder BIT = 0
	,@ListingSource VARCHAR(20) = NULL
AS
BEGIN

DECLARE @IdWebsite INT,@RecordType INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	SELECT @RecordType=RecordType FROM AppUser_Contexts WHERE IdAppUser=@IdAppUser

IF @RecordType = 2
BEGIN

	IF EXISTS (
			SELECT TOP 1 1
			FROM AgentWebsiteMediaCarousel_DisplayOption
			WHERE IdAppuser = @IdAppUser
			)
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_DisplayOption
		SET ActiveMedia = ISNULL(@ActiveMedia, '')
			,Listing = ISNULL(@Listing, '')
			,Neighborhood = ISNULL(@Neighborhood, '')
			,[Custom] = ISNULL(@Custom, '')
			,AutoActivate = @AutoActivate
			,AutoUpdateListings = @AutoUpdateListings
			,UseMediaInRandomOrder = @UseMediaInRandomOrder
			,ListingSource = ISNULL(@ListingSource, ListingSource)
		WHERE IdAppuser = @IdAppUser

		INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)
	SELECT @IdAppUser,GETDATE(),0
	END
	ELSE
	BEGIN
		INSERT INTO AgentWebsiteMediaCarousel_DisplayOption (
			IdAppuser
			,ActiveMedia
			,Listing
			,Neighborhood
			,[Custom]
			,AutoActivate
			,AutoUpdateListings
			,UseMediaInRandomOrder
			,ListingSource
			)
		SELECT @IdAppUser
			,ISNULL(@ActiveMedia, '')
			,ISNULL(@Listing, '')
			,ISNULL(@Neighborhood, '')
			,ISNULL(@Custom, '')
			,@AutoActivate
			,@AutoUpdateListings
			,@UseMediaInRandomOrder
			,ISNULL(@ListingSource, 'AgentListings')

			INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)
	SELECT @IdAppUser,GETDATE(),0
	END
END

ELSE
BEGIN
IF EXISTS (
			SELECT TOP 1 1
			FROM AgentWebsiteMediaCarousel_DisplayOption_ByIdWebsite
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_DisplayOption_ByIdWebsite
		SET ActiveMedia = ISNULL(@ActiveMedia, '')
			,Listing = ISNULL(@Listing, '')
			,Neighborhood = ISNULL(@Neighborhood, '')
			,[Custom] = ISNULL(@Custom, '')
			,AutoActivate = @AutoActivate
			,AutoUpdateListings = @AutoUpdateListings
			,UseMediaInRandomOrder = @UseMediaInRandomOrder
			,ListingSource = ISNULL(@ListingSource, ListingSource)
		WHERE IdWebsite = @IdWebsite

	END
	ELSE
	BEGIN
		INSERT INTO AgentWebsiteMediaCarousel_DisplayOption_ByIdWebsite (
			IdWebsite
			,ActiveMedia
			,Listing
			,Neighborhood
			,[Custom]
			,AutoActivate
			,AutoUpdateListings
			,UseMediaInRandomOrder
			,ListingSource
			)
		SELECT @IdWebsite
			,ISNULL(@ActiveMedia, '')
			,ISNULL(@Listing, '')
			,ISNULL(@Neighborhood, '')
			,ISNULL(@Custom, '')
			,@AutoActivate
			,@AutoUpdateListings
			,@UseMediaInRandomOrder
			,ISNULL(@ListingSource, 'BrokerListings')   -- 19b: was 'AgentListings'


	END
END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_SetDisplayOption
	TO [crm]
GO


-- ---------------------------------------------------------------------
-- 19c. GetDisplayOption - a template with no row still answers
-- ---------------------------------------------------------------------

CREATE OR ALTER   PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_GetDisplayOption] @IdAppUser INT
AS
BEGIN

DECLARE @IdWebsite INT,@RecordType INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	SELECT @RecordType=RecordType FROM AppUser_Contexts WHERE IdAppUser=@IdAppUser

	IF @RecordType = 2
	SELECT ActiveMedia
		,Listing
		,Neighborhood
		,[Custom]
		,AutoActivate
		,AutoUpdateListings
		,UseMediaInRandomOrder
		,ListingSource
	FROM [AgentWebsiteMediaCarousel_DisplayOption]
	WHERE IdAppuser = @IdAppUser
	ELSE
	BEGIN
		IF EXISTS (
				SELECT TOP 1 1
				FROM [AgentWebsiteMediaCarousel_DisplayOption_ByIdWebsite]
				WHERE IdWebsite = @IdWebsite
				)
		BEGIN
			SELECT ActiveMedia
				,Listing
				,Neighborhood
				,[Custom]
				,AutoActivate
				,AutoUpdateListings
				,UseMediaInRandomOrder
				-- 19c: a row written before the column had a default
				,ISNULL(ListingSource, 'BrokerListings') AS ListingSource
			FROM [AgentWebsiteMediaCarousel_DisplayOption_ByIdWebsite]
			WHERE IdWebsite = @IdWebsite
		END
		ELSE
		BEGIN
			-- 19c: a template nobody has saved yet. Brokerage-sourced by definition;
			-- without this the application falls back to 'AgentListings' and refuses
			-- the broker's first activation from the Broker Listings picker.
			SELECT '' AS ActiveMedia
				,'' AS Listing
				,'' AS Neighborhood
				,'' AS [Custom]
				,CAST(1 AS BIT) AS AutoActivate
				,CAST(1 AS BIT) AS AutoUpdateListings
				,CAST(0 AS BIT) AS UseMediaInRandomOrder
				,'BrokerListings' AS ListingSource
		END
	END

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_GetDisplayOption
	TO [crm]
GO


-- Verify (run as a broker/admin IdAppUser whose template has no row yet):
--   EXEC usp_CRM_AgentWebsiteMediaCarousel_GetDisplayOption @IdAppUser = <broker id>
-- expect one row, ListingSource = 'BrokerListings'
