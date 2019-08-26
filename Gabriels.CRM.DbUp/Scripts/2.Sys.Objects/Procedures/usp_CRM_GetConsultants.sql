SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetConsultants') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetConsultants
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetConsultants] @IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountGroup INT

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAccountGroup = IdAccountGroup
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	IF (
			dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-consultant-behavior') != 1
			AND dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-city-realty-consultant-behavior') != 1
			AND dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-clearing-center-consultant-behavior') != 1
			)
	BEGIN
		SELECT @IdAppUserContext = NULL
	END

	SELECT A.IdAppUser
		,A.FirstName + ' ' + A.LastName AS 'Name'
	FROM AppUser A WITH (NOLOCK)
	INNER JOIN AppUser_Contexts AC WITH (NOLOCK) ON A.IdAppUser = AC.IdAppUser
	WHERE ISNULL(@IdAppUserContext, AC.IdAppUserContext) = AC.IdAppUserContext
		AND (
			dbo.udf_IsUserAuthorizedByContext(AC.IdAppUserContext, 'has-consultant-behavior') = 1
			OR dbo.udf_IsUserAuthorizedByContext(AC.IdAppUserContext, 'has-city-realty-consultant-behavior') = 1
			OR dbo.udf_IsUserAuthorizedByContext(AC.IdAppUserContext, 'has-clearing-center-consultant-behavior') = 1
			)
		AND dbo.udf_CRM_GetPrimaryAccount(AC.IdAccountGroup, AC.IdAccount) = @IdAccount
		AND AC.IdAccountGroup = @IdAccountGroup
		AND A.Active = 'Y'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetConsultants
	TO [crm]