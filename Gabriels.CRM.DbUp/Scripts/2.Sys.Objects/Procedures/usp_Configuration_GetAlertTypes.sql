SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_Configuration_GetAlertTypes] @IdWebsite INT = NULL
AS
BEGIN
	IF (
			@IdWebsite = 0
			OR ISNULL(@IdWebsite, '') = ''
			OR NOT EXISTS (
				SELECT 1
				FROM [CRM_ListingAlert].dbo.Configuration_Website_AlertTypes
				WHERE IdWebsite = @IdWebsite
				)
			)
	BEGIN
		SELECT a.IdAlertType
			,a.[Name]
		FROM [CRM_ListingAlert].dbo.Configuration_AlertTypes a
		INNER JOIN [CRM_ListingAlert].dbo.Configuration_Website_AlertTypes b ON a.IdAlertType = b.IdAlertType
		WHERE b.IdWebsite = 0
	END
	ELSE
	BEGIN
		SELECT a.IdAlertType
			,a.[Name]
		FROM [CRM_ListingAlert].dbo.Configuration_AlertTypes a
		INNER JOIN [CRM_ListingAlert].dbo.Configuration_Website_AlertTypes b ON a.IdAlertType = b.IdAlertType
		WHERE b.IdWebsite = @IdWebsite
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetAlertTypes
	TO [crm]