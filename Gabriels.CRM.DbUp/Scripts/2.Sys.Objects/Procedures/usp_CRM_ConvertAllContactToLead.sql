CREATE PROCEDURE usp_CRM_ConvertAllContactToLead @IdWebsite INT
AS
BEGIN
	DECLARE @Configuration VARCHAR(MAX)

	SELECT @Configuration = Configuration
	FROM Configuration_Feature a
	INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdWebsite = @IdWebsite

	IF [dbo].[udf_CRM_GetConfigurationInfoKeyValue](@Configuration, 'enableConvertAllContactToLead') = 'true'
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