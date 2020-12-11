SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetListingSearchTemplates] @IdAlertType INT = NULL
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT 
		@IdWebsite = a.IdWebsite
	FROM [ext].[vw_Cache_ParentAccounts] a
	INNER JOIN [ext].[vw_AppUser_Contexts] b 
		ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = B.IdAccount
	WHERE b.IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_ListingSearchTemplates
			WHERE IdWebsite = @IdWebsite
				AND IdAlertType = ISNULL(@IdAlertType, IdAlertType)
			)
		SELECT IdTemplate
			,TemplateName
			,IdAlertType
		FROM Configuration_ListingSearchTemplates
		WHERE IdWebsite = @IdWebsite
			AND IdAlertType = ISNULL(@IdAlertType, IdAlertType)
	ELSE
		SELECT IdTemplate
			,TemplateName
			,IdAlertType
		FROM Configuration_ListingSearchTemplates
		WHERE IdWebsite = 0
			AND IdAlertType = ISNULL(@IdAlertType, IdAlertType)
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_GetListingSearchTemplates
	TO [crm]