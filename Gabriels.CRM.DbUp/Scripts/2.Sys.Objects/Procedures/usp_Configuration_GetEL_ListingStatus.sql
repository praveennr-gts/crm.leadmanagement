SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Configuration_GetEL_ListingStatus] 
AS
BEGIN
	SELECT Code, Title
	FROM CRM_AffinityData.dbo.Switchboard WITH (NOLOCK)
	WHERE IdType IN (
		SELECT Code
		FROM CRM_AffinityData.dbo.Switchboard
		WHERE title = 'SearchListing Status'
		)
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetEL_ListingStatus
	TO [crm]