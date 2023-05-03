SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Configuration_GetEL_ListingType] 
AS
BEGIN 
	SELECT Code, CASE WHEN (Title Like '%Available%') THEN 'Sales'
				WHEN (Title Like '%Sold%') THEN 'Sold'
				WHEN (Title Like '%Rented%') THEN 'Rental' END AS Title
	FROM CRM_AffinityData.dbo.Switchboard WITH (NOLOCK)
	WHERE IdType IN (
		SELECT Code
		FROM CRM_AffinityData.dbo.Switchboard
		WHERE title = 'CodeMarketStatus'
		) AND TITLE IN('Available', 'Sold', 'Rented')
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetEL_ListingType
	TO [crm]