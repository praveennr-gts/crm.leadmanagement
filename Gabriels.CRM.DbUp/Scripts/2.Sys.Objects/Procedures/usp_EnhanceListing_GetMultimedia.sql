IF OBJECT_ID('usp_EnhanceListing_GetMultimedia') IS NOT NULL
	DROP PROCEDURE usp_EnhanceListing_GetMultimedia
GO

CREATE PROCEDURE [dbo].[usp_EnhanceListing_GetMultimedia]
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
		,Idlisting
		,[Path]
		,OrderNo
		,Caption
		,[Type]
	FROM [$ListingsDatabase$].[dbo].[Enhanced_ListingsMultimedia]  WITH (NOLOCK)
	WHERE Replace(Idlisting,'-offline','') = Replace(@IdListing,'-offline','')
		AND IdAccountGroup = @IdAccountGroup
    
	RETURN @@ROWCOUNT
  
	SET NOCOUNT OFF;
END
GO

GRANT EXEC
	ON [dbo].usp_EnhanceListing_GetMultimedia
	TO [crm]