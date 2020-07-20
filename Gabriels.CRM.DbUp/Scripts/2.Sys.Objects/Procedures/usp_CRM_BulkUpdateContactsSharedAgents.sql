SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_BulkUpdateContactsSharedAgents') IS NOT NULL
	DROP PROCEDURE usp_CRM_BulkUpdateContactsSharedAgents
GO

CREATE PROCEDURE usp_CRM_BulkUpdateContactsSharedAgents @IdAppUserContext INT
	,@IdContacts IntTVP READONLY
	,@SharedIdAppUsers IntTVP READONLY
AS
BEGIN
	IF (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'enable-shared-contact') = 1)
	BEGIN
		DELETE
		FROM Contact_Users
		WHERE IdContact IN (
				SELECT Value
				FROM @IdContacts
				)

		INSERT INTO Contact_Users (
			IdContact
			,SharedIdAppUser
			)
		SELECT a.Value
			,b.Value
		FROM @IdContacts a
		INNER JOIN @SharedIdAppUsers b ON 1 = 1
		WHERE a.Value IS NOT NULL
			AND b.Value IS NOT NULL
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_BulkUpdateContactsSharedAgents
	TO [crm]