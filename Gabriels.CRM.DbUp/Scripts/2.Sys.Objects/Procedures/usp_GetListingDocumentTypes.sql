SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GetListingDocumentTypes') IS NOT NULL
	DROP PROCEDURE usp_GetListingDocumentTypes
GO

CREATE PROCEDURE [dbo].[usp_GetListingDocumentTypes]
AS
BEGIN
	SELECT *
	FROM Listing_DocumentTypes
	ORDER BY DocumentType
END
GO

GRANT EXEC
	ON [dbo].usp_GetListingDocumentTypes
	TO [crm]