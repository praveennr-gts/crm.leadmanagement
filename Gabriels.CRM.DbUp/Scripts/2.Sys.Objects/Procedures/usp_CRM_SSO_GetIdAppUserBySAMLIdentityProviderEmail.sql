SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


IF OBJECT_ID('usp_CRM_SSO_GetIdAppUserBySAMLIdentityProviderEmail') IS NOT NULL
BEGIN
    DROP PROCEDURE [dbo].[usp_CRM_SSO_GetIdAppUserBySAMLIdentityProviderEmail]
END
GO 


CREATE PROCEDURE [dbo].[usp_CRM_SSO_GetIdAppUserBySAMLIdentityProviderEmail]
	@Email VARCHAR(500),
	@IdWebsite INT
AS
BEGIN

	SELECT a.IdAppUser
	FROM dbo.vw_AppUser_AppUserContexts a
		INNER JOIN dbo.Cache_ParentAccounts c
			ON a.IdAccountGroup = c.IdAccountGroup AND a.IdAccount = c.IdAccount
	WHERE a.Email = @Email 
		AND c.IdWebsite = @IdWebsite
		AND a.Active = 'Y' AND a.DefaultContext = 1

END

GO

GRANT EXEC ON [dbo].[usp_CRM_SSO_GetIdAppUserBySAMLIdentityProviderEmail] TO [crm]