SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactSharedIdAppUserByIdContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactSharedIdAppUserByIdContact
GO

CREATE PROCEDURE usp_CRM_GetContactSharedIdAppUserByIdContact @IdContact INT,
@IdAppUserContext INT

AS
BEGIN

	IF (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'enable-shared-contact') = 1)
	SELECT a.SharedIdAppUser as SharedIdAppUsers
	FROM Contact_Users a
	INNER JOIN AppUser b ON a.SharedIdAppUser = b.IdAppUser
	WHERE a.IdContact = @IdContact
		AND b.Active = 1
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactSharedIdAppUserByIdContact
	TO [crm]