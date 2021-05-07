SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_EnhanceListing_GetMultimedia] @AccountHierarchy VARCHAR(200)
	,@IdListing VARCHAR(110)
AS
BEGIN
	DECLARE @IdAccountGroup INT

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
	FROM [$ListingsDatabase$].[dbo].[Enhanced_ListingsMultimedia] WITH (NOLOCK)
	WHERE Idlisting = @IdListing
		AND IdAccountGroup = @IdAccountGroup

	RETURN @@ROWCOUNT

	SET NOCOUNT OFF;
END
GO

GRANT EXEC
	ON [dbo].usp_EnhanceListing_GetMultimedia
	TO [crm]