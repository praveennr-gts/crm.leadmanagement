SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetTemplateShareOption') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetTemplateShareOption
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetTemplateShareOption] @IdAppUserContext INT
	,@IdEmailTemplate INT
AS
BEGIN
	DECLARE @IsShared BIT

	SELECT @IsShared = IsShared
	FROM EmailTemplate
	WHERE IdEmailTemplate = @IdEmailTemplate

	IF @IsShared = 1
		SELECT 0 AS ShareType
	ELSE IF @IsShared = 0
		AND EXISTS (
			SELECT TOP 1 1
			FROM EmailTemplate_Users WITH (NOLOCK)
			WHERE IdEmailTemplate = @IdEmailTemplate
			)
		SELECT 2 AS ShareType
	ELSE
		SELECT 1 AS ShareType

	SELECT a.IdAppUser
		,FirstName + ' ' + LastName AS NAME
		,b.IdAgent As 'IdAgent'
	FROM EmailTemplate_Users a WITH (NOLOCK)
	LEFT JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser AND b.IdAppUserContext = @IdAppUserContext
	WHERE a.IdEmailTemplate = @IdEmailTemplate
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetTemplateShareOption
	TO [crm]