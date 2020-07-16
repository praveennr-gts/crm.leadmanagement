SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateContactSharedIdAppUser') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateContactSharedIdAppUser
GO

CREATE PROCEDURE usp_CRM_UpdateContactSharedIdAppUser @IdAppUser INT
	,@IdContact INT
	,@SharedIdAppUsers IntTVP READONLY
AS
BEGIN
	DECLARE @IdAgent VARCHAR(50) = NULL
		,@ContactIdAppUser INT

	SELECT @IdAgent = CASE WHEN RecordType > 2 THEN NULL ELSE IdRecord END
	FROM dbo.AppUser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

	SELECT @ContactIdAppUser = b.IdAppUser
	FROM Contact a
	INNER JOIN AppUser b ON a.IdAgent = b.IdRecord
		AND a.IdAccountGroup = b.IdAccountGroup
	WHERE a.IdContact = @IdContact

	IF EXISTS (
			SELECT 1
			FROM dbo.Contact
			WHERE IdContact = @IdContact
				AND IdAgent = ISNULL(@IdAgent, IdAgent)
			)
	BEGIN
		IF NOT EXISTS (
				SELECT 1
				FROM Contact_Users
				WHERE IdContact = @IdContact
				)
		BEGIN
			INSERT INTO Contact_Users (
				IdContact
				,SharedIdAppUser
				)
			SELECT @IdContact
				,Value
			FROM @SharedIdAppUsers
			WHERE Value IS NOT NULL
				AND Value <> @ContactIdAppUser
		END
		ELSE
		BEGIN
			DELETE
			FROM Contact_Users
			WHERE IdContact = @IdContact

			INSERT INTO Contact_Users (
				IdContact
				,SharedIdAppUser
				)
			SELECT @IdContact
				,Value
			FROM @SharedIdAppUsers
			WHERE Value IS NOT NULL
				AND Value <> @ContactIdAppUser
		END

		SELECT 1 AS Result
	END
	ELSE
		SELECT 0 AS Result
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateContactSharedIdAppUser
	TO [crm]