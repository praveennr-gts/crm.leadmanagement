SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetTemplateShareOption] @IdAppUserContext INT
	,@IdEmailTemplate INT
AS
BEGIN
	DECLARE @IsShared BIT
		,@IsUserAll BIT

	SELECT @IsShared = IsShared
		,@IsUserAll = IsUserAll
	FROM EmailTemplate
	WHERE IdEmailTemplate = @IdEmailTemplate

	IF @IsShared = 1
	BEGIN
		SELECT 0 AS ShareType
	END
	ELSE IF @IsShared = 0
		AND EXISTS (
			SELECT TOP 1 1
			FROM EmailTemplate_Users WITH (NOLOCK)
			WHERE IdEmailTemplate = @IdEmailTemplate
			)
	BEGIN
		SELECT 2 AS ShareType
	END
	ELSE
	BEGIN
		SELECT 1 AS ShareType
	END

	IF @IsUserAll = 1
	BEGIN
		SELECT a.IdAppUser
			,FirstName + ' ' + LastName AS NAME
			,b.IdAgent AS 'IdAgent'
		FROM EmailTemplate_Users a WITH (NOLOCK)
		LEFT JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
		WHERE 1 = 0
		
		SELECT 1 AS IsUserAll
		
	END
	ELSE
	BEGIN
		SELECT a.IdAppUser
			,FirstName + ' ' + LastName AS NAME
			,b.IdAgent AS 'IdAgent'
		FROM EmailTemplate_Users a WITH (NOLOCK)
		LEFT JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
		WHERE a.IdEmailTemplate = @IdEmailTemplate
		
		SELECT 0 AS IsUserAll
	END
		
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetTemplateShareOption
	TO [crm]