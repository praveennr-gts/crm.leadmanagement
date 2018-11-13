SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateContactGroup') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateContactGroup
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateContactGroup] @IdAppUser INT
	,@Name VARCHAR(100)
	,@Description VARCHAR(MAX)
	,@IsShared BIT = NULL
	,@IsRestricted BIT = NULL
AS
BEGIN
	DECLARE @IdAgent VARCHAR(50) = NULL
		,@IdAccount INT
		,@IdAccountGroup INT
		,@ManageRestrictedcontactGroup BIT

	SET @ManageRestrictedcontactGroup = dbo.udf_IsUserAuthorized(@IdAppUser, 'manage-restricted-contact-group')

	SELECT @IdAgent = IdRecord
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAccountGroup = IdAccountGroup
	FROM dbo.AppUser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

	INSERT INTO dbo.ContactGroup (
		IdAccount
		,IdAccountGroup
		,NAME
		,Description
		,DateCreated
		,IsShared
		,IsRestricted
		)
	VALUES (
		@IdAccount
		,-- IdAccount - int
		@IdAccountGroup
		,-- IdAccountGroup - int
		@Name
		,-- Name - varchar(100)
		@Description
		,-- Description - varchar(max)
		GETDATE()
		,CASE 
			WHEN @IsShared = 1
				THEN 'Y'
			ELSE 'N'
			END
		,CASE 
			WHEN @ManageRestrictedcontactGroup = 1
				THEN ISNULL(@IsRestricted, 0)
			ELSE 0
			END
		)

	SELECT SCOPE_IDENTITY() AS IdContactGroup
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CreateContactGroup
	TO [crm]