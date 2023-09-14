SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetFileShareOption] @IdAppUserContext INT
	,@IdFile INT
AS
BEGIN
	DECLARE @IsShared BIT

	SELECT @IsShared = IsShared
	FROM File_Public
	WHERE IdFile = @IdFile

	IF @IsShared = 1
		SELECT 0 AS ShareType
	ELSE IF @IsShared = 0
		AND EXISTS (
			SELECT TOP 1 1
			FROM File_Public_Users WITH (NOLOCK)
			WHERE IdFile = @IdFile
			)
		SELECT 2 AS ShareType
	ELSE
		SELECT 1 AS ShareType

	SELECT a.IdAppUser
		,FirstName + ' ' + LastName AS NAME
		,b.IdAgent AS 'IdAgent'
	FROM File_Public_Users a WITH (NOLOCK)
	LEFT JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
		AND b.DefaultContext = 1
	WHERE a.IdFile = @IdFile
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetFileShareOption
	TO [crm]