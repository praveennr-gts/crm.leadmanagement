SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--[usp_EnhanceListing_GetMultimedia] '493/493/1/495','495-160804170209110228888'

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
		,el.UploaderAppUserId
		,a.FirstName+' '+a.LastName AS UploaderAppUserName
		,Title
		,UploadedDate
	FROM CRM_Listings_Dev.[dbo].[Enhanced_ListingsMultimedia] el WITH (NOLOCK)
	LEFT JOIN [dbo].AppUser a WITH (NOLOCK)
	ON el.UploaderAppUserId = a.IdAppUser
	WHERE Idlisting = @IdListing
		AND IdAccountGroup = @IdAccountGroup

	RETURN @@ROWCOUNT

	SET NOCOUNT OFF;
END

GO

GRANT EXEC
	ON [dbo].usp_EnhanceListing_GetMultimedia
	TO [crm]