SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetRecommendedListingComments') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetRecommendedListingComments
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetRecommendedListingComments]
	@IdRecommendedListing INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON

	--08/31/15: Adjust dates with UTC offset for display
	

	--------------------------------------------------------------
	-- Get Comments
	--------------------------------------------------------------
	
	SELECT DISTINCT
		IdLead					= a.IdLead,
		IdRecommendedListing	= a.IdRecommendedListing,
		IdComment				= b.IdComment,
		IdAgent					= b.IdAgent,
		Name					= CASE WHEN b.IdAgent = 'LEAD' THEN d.FirstName+' '+d.LastName
									   ELSE LTRIM(RTRIM(ISNULL(e.AgentNameFirst,'') + ' ' + ISNULL(e.AgentNameLast,'')))
									   END,
		Comment					= b.Comment,
		DateCreated				=  b.DateCreated
	FROM dbo.RecommendedListings a
		INNER JOIN dbo.RecommendedListingsComments b
			ON a.IdRecommendedListing = b.IdRecommendedListing
		INNER JOIN dbo.Lead c
			ON a.IdLead = c.IdLead
		INNER JOIN dbo.Contact d
			ON c.IdContact = d.IdContact
		LEFT JOIN dbo.Cache_Agent e
			ON d.IdAccountGroup = e.IdAccountGroup
				AND b.IdAgent = e.IdAgent
	WHERE a.IdRecommendedListing = @IdRecommendedListing
	ORDER BY b.IdComment


	SET NOCOUNT OFF

END


	GO

GRANT EXEC
	ON [dbo].usp_CRM_GetRecommendedListingComments
	TO [crm]

