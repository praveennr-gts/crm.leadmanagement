SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_ConvertAllContactToLead] @IdWebsite INT
AS
BEGIN
	DECLARE @Configuration VARCHAR(MAX)

	SELECT @Configuration = Configuration
	FROM Configuration_Feature a
	INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	LEFT JOIN Configuration_WebsitePrimaryAccount c ON a.IdAccount = c.IdAccountPrimary
		AND c.IdWebsite = b.ClientIdWebsite
	WHERE b.IdWebsite = @IdWebsite
		AND (
			a.IdAccount = b.IdAccount
			OR (
				a.IdAccount = 0
				AND c.IdWebsite IS NULL
				)
			)

	IF [dbo].[udf_CRM_GetConfigurationInfoKeyValue](@Configuration, 'enableLeadFunctionality') = 'false'
	BEGIN
		DECLARE @IdContacts TABLE (IdContact INT)

		INSERT INTO @IdContacts
		SELECT a.IdContact
		FROM Contact a
		INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
			AND a.IdAccount = b.IdAccount
		LEFT JOIN Lead c ON a.IdContact = c.IdContact
		WHERE b.IdWebsite = @IdWebsite
			AND a.Active = 1
			AND c.IdLead IS NULL

		INSERT INTO Lead (
			IdWebsite
			,IdContact
			,Iduser
			,IdLeadType
			,DateLastActive
			,DateAssigned
			)
		SELECT @IdWebsite
			,IdContact
			,0
			,70
			,Getdate()
			,Getdate()
		FROM @IdContacts

		UPDATE a
		SET a.DateModified = Getdate()
		FROM Contact a
		INNER JOIN @IdContacts b ON a.IdContact = b.IdContact

		INSERT INTO ContactChangeLogs (
			IdContact
			,Action
			,IsProcessed
			,Source
			,DateCreated
			)
		SELECT IdContact
			,'Update'
			,0
			,'usp_CRM_ConvertAllContactToLead'
			,Getdate()
		FROM @IdContacts
	END
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_ConvertAllContactToLead
	TO [crm]