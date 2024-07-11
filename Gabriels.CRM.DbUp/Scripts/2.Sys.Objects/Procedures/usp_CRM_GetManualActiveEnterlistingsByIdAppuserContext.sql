SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetManualActiveEnterlistingsByIdAppuserContext] @IdAppuserContext INT
	,@SearchTerm NVARCHAR(300) = NULL
AS
BEGIN
	SELECT IdListing
		,[Address] + ', ' + [AddrCity] + ', ' + [AddrState] + ', ' + [Addrcountry] + ', ' + [AddrZip] AS [Address]
		,[AddrDisplay]
	FROM EnterListings_ManuallyEntered WITH (NOLOCK)
	WHERE IdAppuserContext = @IdAppuserContext
		AND IsDeleted = 0
		AND IdListingStatus IN (1,3,4)
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR ISNULL([Address], '') LIKE '%' + @SearchTerm + '%'
			OR ISNULL([AddrCity], '') LIKE '%' + @SearchTerm + '%'
			OR ISNULL([AddrState], '') LIKE '%' + @SearchTerm + '%'
			OR ISNULL([Addrcountry], '') LIKE '%' + @SearchTerm + '%'
			OR ISNULL([AddrZip], '') LIKE '%' + @SearchTerm + '%'
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetManualActiveEnterlistingsByIdAppuserContext
	TO [crm]