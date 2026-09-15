-- =====================================================================
-- 04 - Recreate SlideTVP with SlideOrigin
--
-- ⚠️ A table type cannot be altered, so it has to be dropped and recreated, and
--    every procedure with a parameter of that type has to be dropped first.
--
-- Dependent procedures (confirmed against sys.sql_modules):
--     dbo.usp_CRM_AgentWebsiteMediaCarousel_SaveSlides
--     dbo.usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides
--
-- NOT dependent, despite matching a text search for 'SlideTVP':
--     dbo.usp_CRM_AgentWebsiteMediaCarousel_SaveSlides_NewAgentWebsite
--         - takes SlideTVP_AgentWebsite, a separate type. Leave it alone.
--
-- Between this script and 05 both SaveSlides procedures do not exist, so any
-- carousel save from the site will fail. Run 04 and 05 back to back, ideally in
-- a deployment window.
--
-- Re-run this before 05 to confirm nothing new started using the type:
--     SELECT OBJECT_SCHEMA_NAME(object_id) + '.' + OBJECT_NAME(object_id)
--     FROM sys.sql_modules
--     WHERE definition LIKE '%SlideTVP%' AND definition NOT LIKE '%SlideTVP_AgentWebsite%';
-- =====================================================================

IF OBJECT_ID('dbo.usp_CRM_AgentWebsiteMediaCarousel_SaveSlides', 'P') IS NOT NULL
	DROP PROCEDURE dbo.usp_CRM_AgentWebsiteMediaCarousel_SaveSlides;
GO

IF OBJECT_ID('dbo.usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides', 'P') IS NOT NULL
	DROP PROCEDURE dbo.usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides;
GO

IF EXISTS (SELECT 1 FROM sys.types WHERE name = 'SlideTVP' AND is_table_type = 1)
	DROP TYPE dbo.SlideTVP;
GO

-- Identical to the previous definition plus SlideOrigin, which must stay LAST:
-- TVPColumnDefinition.Slide sends columns positionally, and it appends SlideOrigin
-- at the end of the list.
CREATE TYPE [dbo].[SlideTVP] AS TABLE
(
	[IdSlide]          [int]           NULL,
	[IdListing]        [nvarchar](500) NULL,
	[Title]            [nvarchar](500) NULL,
	[ClickThroughLink] [nvarchar](500) NULL,
	[ImageURL]         [nvarchar](500) NULL,
	[VideoUrl]         [nvarchar](500) NULL,
	[Active]           [char](1)       NULL,
	[Type]             [nvarchar](50)  NULL,
	[OrderNo]          [int]           NULL,
	[Location]         [nvarchar](500) NULL,
	[SlideOrigin]      [varchar](40)   NULL
);
GO

-- Verify: 11 columns, SlideOrigin last.
SELECT c.column_id, c.name, TYPE_NAME(c.user_type_id) AS DataType, c.max_length, c.is_nullable
FROM sys.table_types tt
INNER JOIN sys.columns c ON c.object_id = tt.type_table_object_id
WHERE tt.name = 'SlideTVP'
ORDER BY c.column_id;
GO
