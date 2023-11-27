SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetInactiveEnterListingBySearchTerm] @IdAppuserContext INT
	,@SearchTerm NVARCHAR(300) = NULL
AS
BEGIN
	SELECT IdListing,[Address],[AddrDisplay] AS AddressDisplay,IdMLS
	FROM EnterListings_ManuallyEntered WITH (NOLOCK)
	WHERE IdAppuserContext = @IdAppuserContext
		AND ISNULL(@SearchTerm, '') <> ''
		AND (
			ISNULL([Address], '') LIKE '%' + @SearchTerm + '%'
			OR ISNULL([AddrDisplay], '') LIKE '%' + @SearchTerm + '%'
			OR ISNULL([IdListing], '') LIKE '%' + @SearchTerm + '%'
			OR ISNULL(IdMLS, '') LIKE '%' + @SearchTerm + '%'
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetInactiveEnterListingBySearchTerm
	TO [crm]