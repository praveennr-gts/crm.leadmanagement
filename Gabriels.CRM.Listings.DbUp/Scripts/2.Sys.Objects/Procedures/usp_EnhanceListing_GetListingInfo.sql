SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_EnhanceListing_GetListingInfo') IS NOT NULL
	DROP PROCEDURE usp_EnhanceListing_GetListingInfo
GO

CREATE PROCEDURE [dbo].[usp_EnhanceListing_GetListingInfo]
	@IdWebsite INT,
	@IdListing NVARCHAR(100)

AS
BEGIN

	DECLARE @IdAccountgroup INT 
	
	SELECT @Idaccountgroup=Idaccountgroup
	FROM [dbo].[vw_Accountwebsitelink]
	WHERE Idwebsite=@IdWebsite
  
	SELECT IdAccountGroup,IdAccount,IdListing,SearchLastUpdate,CommentsLong,CommentsShort,
	OpenHouse,OpenHouse1Date,OpenHouse1Time,OpenHouse2Date,OpenHouse2Time,
	OpenHouse3Date,OpenHouse4Date,OpenHouse3Time,OpenHouse4Time
	FROM [dbo].[Enhanced_Listings] WITH (NOLOCK)
	WHERE Idlisting=@IdListing AND IdAccountgroup=@IdAccountGroup
	ORDER BY SearchLastUpdate DESC
    
	RETURN @@ROWCOUNT
  
	SET NOCOUNT OFF;

END
GO

GRANT EXEC
	ON [dbo].usp_EnhanceListing_GetListingInfo
	TO [crm]