SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sysobjects WHERE id = object_id(N'[dbo].[usp_CRM_GetAppUserDetails]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1 )
BEGIN
    DROP PROCEDURE [dbo].[usp_CRM_GetAppUserDetails]
END
GO 

CREATE PROCEDURE [dbo].[usp_CRM_GetAppUserDetails]
	@IdAppUser INT
AS
BEGIN
	
	SET NOCOUNT ON

	;WITH UserIdentification (IdAppUser, IdAccountGroup, IdAccount, PrimaryAccount)
	AS  
	(  
		SELECT IdAppUser, IdAccountGroup, IdAccount, [dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup, IdAccount)
		FROM dbo.AppUser
		WHERE IdAppUser = @IdAppUser
	)
	SELECT
		IdAppUser					= a.IdAppUser,
		Email						= a.Email,
		FirstName					= a.FirstName,
		LastName					= a.LastName,
		IdAccountGroup				= UserIdentification.IdAccountGroup,
		IdAccount					= UserIdentification.PrimaryAccount,
		IdRecord					= a.IdRecord,
		RecordType					= a.RecordType,
		FacebookUrl					= a.FacebookUrl,
		TwitterUrl					= a.TwitterUrl,
		LinkedInUrl					= a.LinkedInUrl,
		GoogleSyncEnabled			= ISNULL(ag.GoogleSyncEnabled, 'N'),
		ExchangeSyncEnabled			= ISNULL(ae.ExchangeSyncEnabled, 'N'),
		FeatureConfiguration		= ISNULL(b.Configuration, ''),
		UserFeatures				= ISNULL(af.Features, ''),
		TemplateHeaderLogo			= ISNULL(b.TemplateHeaderLogo, ''),
		AuthenticationToken			= a.AuthenticationToken,
		IdWebsite					= c.IdWebsite,
		WebsiteURL					= c.WebsiteURL,
		LeadRoutingEnabled			= a.LeadRoutingEnabled,
		IdPermissionGroup			= a.IdPermissionGroup,
		RestrictedViews				= 
			CASE WHEN RecordType = 2 THEN 'usermanager' -- ENUM all restricted views for agents
			ELSE d.RestrictedViews END,
		UTCOffsetMinutes			= b.UTCOffsetMinutes,
		IdNotificationPreference	= a.IdNotificationPreference,
		InstagramUrl				= ISNULL(a.InstagramUrl, ''),
		ContactEmail				= ISNULL(a.ContactEmail, ''),
		ContactMobile				= ISNULL(a.ContactMobile, ''),
		ContactWebsite				= ISNULL(a.ContactWebsite, ''),
		RealtorProfileUrl			= ISNULL(a.RealtorProfileUrl, '')
	FROM 
		UserIdentification
		INNER JOIN dbo.AppUser a
			ON UserIdentification.IdAppUser = a.IdAppUser
		LEFT JOIN dbo.AppUser_GoogleSync ag 
			ON a.IdAppUser = ag.IdAppUser
		LEFT JOIN dbo.AppUser_ExchangeSync ae
			ON a.IdAppUser = ae.IdAppUser
		LEFT JOIN dbo.Configuration_Feature b
			ON a.IdAccountGroup = b.IdAccountGroup AND (b.IdAccount = UserIdentification.PrimaryAccount OR b.IdAccount = 0)
		LEFT JOIN dbo.AppUser_Features af
			ON a.IdAppUser = af.IdAppUser
		INNER JOIN dbo.Cache_ParentAccounts c
			ON a.IdAccountGroup = c.IdAccountGroup AND a.IdAccount = c.IdAccount
		INNER JOIN dbo.PermissionGroup d
			ON a.IdPermissionGroup = d.IdPermissionGroup

END

GO

GRANT EXEC ON [dbo].[usp_CRM_GetAppUserDetails] TO [crm]
