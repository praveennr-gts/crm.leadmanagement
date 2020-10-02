SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetEmailTemplateShare') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetEmailTemplateShare
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetEmailTemplateShare] @IdAppUserContext INT
	,@IdTemplate INT
AS
BEGIN

	DECLARE	@IdAccountGroup INT

	SELECT	@IdAccountGroup = IdAccountGroup
	FROM	AppUser_Contexts
	WHERE	IdAppUserContext = @IdAppUserContext

	SELECT	A.Id
			,A.IdRegion
			,B.RegionName
			,A.IdAccount
			,'Office - ' + C.AccountAddress1 + ', ' + C.AccountAddressCity AS [AccountName]
			,A.IdRole
			,D.RoleName
	FROM	EmailTemplateShare A WITH (NOLOCK)
			LEFT JOIN Regions B WITH (NOLOCK) ON A.IdRegion = B.IdRegion
			LEFT JOIN Cache_Accounts_LocationInfo C WITH (NOLOCK) ON A.IdAccount = C.IdAccount
				AND C.IdAccountGroup = @IdAccountGroup
			LEFT JOIN Roles D WITH (NOLOCK) ON A.IdRole = D.IdRole
	WHERE	IdAppUserContext = @IdAppUserContext
			AND IdTemplate = @IdTemplate

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetEmailTemplateShare
	TO [crm]