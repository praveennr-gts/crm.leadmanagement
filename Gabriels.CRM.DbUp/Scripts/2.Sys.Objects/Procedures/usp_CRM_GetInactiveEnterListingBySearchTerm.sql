SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetInactiveEnterListingBySearchTerm] @SearchTerm NVARCHAR(300) = NULL
AS
BEGIN
	SELECT *
	FROM EnterListings_ManuallyEntered WITH (NOLOCK)
	WHERE ISNULL(@SearchTerm, '') <> ''
		AND (
			ISNULL([Address], '') LIKE '%' + @SearchTerm + '%'
			OR ISNULL([AddrDisplay], '') LIKE '%' + @SearchTerm + '%'
			OR ISNULL([IdListing], '') LIKE '%' + @SearchTerm + '%'
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetInactiveEnterListingBySearchTerm
	TO [crm]
