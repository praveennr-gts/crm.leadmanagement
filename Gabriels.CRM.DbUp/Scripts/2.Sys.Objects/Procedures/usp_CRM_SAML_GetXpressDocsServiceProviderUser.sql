SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sysobjects WHERE id = object_id(N'[dbo].[usp_CRM_SAML_GetXpressDocsServiceProviderUser]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1 )
BEGIN
    DROP PROCEDURE [dbo].[usp_CRM_SAML_GetXpressDocsServiceProviderUser]
END
GO 

CREATE PROCEDURE [dbo].[usp_CRM_SAML_GetXpressDocsServiceProviderUser]
	@idServiceProvider INT,
	@idAppUserContext INT
AS
BEGIN

	-- check if there is an XD user for the profile and service provider supplied
	IF EXISTS (SELECT 1 FROM SSO_XpressDocs xd
			INNER JOIN AppUser_Contexts apc ON apc.IdAccountGroup = xd.IdAccountGroup AND apc.IdAccount = xd.IdAccount AND apc.IdAgent = xd.IdAgent
			INNER JOIN Configuration_SAML_XpressDocsServiceProviders xdp ON xdp.CompanyId = xd.CompanyId
		WHERE apc.IdAppUserContext = @idAppUserContext
			AND xdp.IdServiceProvider = @idServiceProvider)
	BEGIN

		SELECT 1 AS UserExists, apc.IdAppUser, xd.AgentLinkID AS UserId, xd.EmailAddress AS Email, xd.OfficeLinkID AS OfficeId, '' AS Role, xd.OfficeName, xd.OfficeAddress1, xd.OfficeAddress2, xd.OfficeCity, xd.OfficeState, xd.OfficeZip, xd.OfficePhone
			FROM SSO_XpressDocs xd
				INNER JOIN AppUser_Contexts apc ON apc.IdAccountGroup = xd.IdAccountGroup AND apc.IdAccount = xd.IdAccount AND apc.IdAgent = xd.IdAgent
				INNER JOIN Configuration_SAML_XpressDocsServiceProviders xdp ON xdp.CompanyId = xd.CompanyId
			WHERE apc.IdAppUserContext = @idAppUserContext
				AND xdp.IdServiceProvider = @idServiceProvider
				AND xd.Active = 'Y'
	
	END
	-- else get the office details to create a new user
	ELSE
	BEGIN

		-- get primary account
		DECLARE @PrimaryAccount INT
		SELECT @PrimaryAccount = [dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup, IdAccount)
			FROM AppUser_Contexts
			WHERE IdAppUserContext = @idAppUserContext
		
		SELECT 0 AS UserExists, apc.IdAppUser, apc.IdAppUser AS UserId, NULL AS Email, xdo.OfficeLinkID AS OfficeId, NULL AS Role, xdo.OfficeName, xdo.OfficeAddress1, xdo.OfficeAddress2, xdo.OfficeCity, xdo.OfficeState, xdo.OfficeZip, xdo.OfficePhone
			FROM SSO_XpressDocs_Office xdo
				INNER JOIN AppUser_Contexts apc ON apc.IdAccountGroup = xdo.IdAccountGroup AND (apc.IdAccount = xdo.IdAccount OR xdo.IdAccount = 0)
				INNER JOIN Configuration_SAML_XpressDocsServiceProviders xdp ON xdp.CompanyId = xdo.CompanyId
			WHERE apc.IdAppUserContext = @idAppUserContext
				AND xdp.IdServiceProvider = @idServiceProvider
	
	END

END


GO



