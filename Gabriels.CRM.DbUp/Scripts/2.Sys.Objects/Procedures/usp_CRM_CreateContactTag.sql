SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateContactTag') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateContactTag
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateContactTag] @Name VARCHAR(100)
	,@IsPredefined BIT
	,@IdAppUser INT
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdTag INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
	FROM AppUser
	WHERE IdAppUser = @IdAppUser

	INSERT INTO Configuration_Tags (
		NAME
		,IsPredefined
		,IdAccountGroup
		,IdAccount
		,IdAppUser
		)
	SELECT @Name
		,@IsPredefined
		,@IdAccountGroup
		,@IdAccount
		,@IdAppUser

	SET @IdTag = SCOPE_IDENTITY()

	SELECT @IdTag AS IdTag
		,@Name AS NAME
		,@IsPredefined AS IsPredefined
		,0 AS NumberOfContacts
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CreateContactTag
	TO [crm]