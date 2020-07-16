IF OBJECT_ID('usp_EnhanceListing_GetListingInfo') IS NOT NULL
	DROP PROCEDURE usp_EnhanceListing_GetListingInfo
GO

CREATE PROCEDURE [dbo].[usp_EnhanceListing_GetListingInfo] 
	@AccountHierarchy VARCHAR(200),
	@IdListing varchar(110)
AS
BEGIN

	DECLARE @IdAccountGroup int

	SELECT @IdAccountGroup = IdAccountGroup
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE AccountHierarchy = @AccountHierarchy

	SELECT IdAccountGroup
		,IdAccount
		,IdListing
		,SearchLastUpdate
		,CommentsLong
		,CommentsShort
		,OpenHouse
		,OpenHouse1Date
		,OpenHouse1Time
		,OpenHouse2Date
		,OpenHouse2Time
		,OpenHouse3Date
		,OpenHouse4Date
		,OpenHouse3Time
		,OpenHouse4Time
	FROM [$ListingsDatabase$].dbo.Enhanced_Listings WITH (NOLOCK)
	WHERE Idlisting = @IdListing 
		AND IdAccountGroup = @IdAccountGroup
	ORDER BY SearchLastUpdate DESC
    
	RETURN @@ROWCOUNT
  
	SET NOCOUNT OFF;

END
GO

GRANT EXEC
	ON [dbo].usp_EnhanceListing_GetListingInfo
	TO [crm]