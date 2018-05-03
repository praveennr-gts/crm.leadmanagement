SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sysobjects WHERE id = object_id(N'[dbo].[usp_CRM_SSO_GetIdAppUserBySAMLIdentityProviderEmail]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1 )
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
	FROM dbo.AppUser a
		INNER JOIN dbo.Cache_ParentAccounts c
			ON a.IdAccountGroup = c.IdAccountGroup AND a.IdAccount = c.IdAccount
	WHERE a.Email = @Email 
		AND c.IdWebsite = @IdWebsite
		AND a.Active = 'Y'

END

GO

GRANT EXEC ON [dbo].[usp_CRM_SSO_GetIdAppUserBySAMLIdentityProviderEmail] TO [crm]