SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--EXEC [usp_CRM_GetTemplateShareOption] @IdAppUserContext = 10020, @IdTemplate = 608

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetTemplateShareOption] @IdAppUserContext INT
	,@IdTemplate INT
AS
BEGIN
	DECLARE @IsShared BIT

	SELECT @IsShared = IsShared
	FROM Templates
	WHERE IdTemplate = @IdTemplate

	IF @IsShared = 1
		SELECT 0 AS ShareType
	ELSE IF @IsShared = 0
		AND EXISTS (
			SELECT TOP 1 1
			FROM Template_Users WITH (NOLOCK)
			WHERE IdTemplate = @IdTemplate
			)
		SELECT 2 AS ShareType
	ELSE
		SELECT 1 AS ShareType

	SELECT a.IdAppUser
		,FirstName + ' ' + LastName AS NAME
		,b.IdAgent As 'IdAgent'
	FROM Template_Users a WITH (NOLOCK)
	LEFT JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAppuser = b.IdAppUser
	WHERE a.IdTemplate = @IdTemplate
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetTemplateShareOption
	TO [crm]