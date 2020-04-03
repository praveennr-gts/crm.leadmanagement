SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetListingSearchTemplates') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetListingSearchTemplates
GO

CREATE PROCEDURE usp_CRM_GetListingSearchTemplates @AlertType INT = NULL
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = a.IdWebsite
	FROM CRM_DEV.dbo.Cache_ParentAccounts a
	INNER JOIN CRM_DEV.dbo.AppUserContext b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = B.IdAccount
	WHERE b.IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_ListingSearchTemplates
			WHERE IdWebsite = @IdWebsite
				AND AlertType = ISNULL(@AlertType, AlertType)
			)
		SELECT IdTemplate
			,TemplateName
			,AlertType
		FROM Configuration_ListingSearchTemplates
		WHERE IdWebsite = @IdWebsite
			AND AlertType = ISNULL(@AlertType, AlertType)
	ELSE
		SELECT IdTemplate
			,TemplateName
			,AlertType
		FROM Configuration_ListingSearchTemplates
		WHERE IdWebsite = 0
			AND AlertType = ISNULL(@AlertType, AlertType)
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetListingSearchTemplates
	TO [crm]