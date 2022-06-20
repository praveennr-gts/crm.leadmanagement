SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_Utility_GetAppUsers]
AS
BEGIN
	SELECT FirstName, LastName, a.Email, DateCreated, b.LastLoginDate, 
	ISNULL(c.WebsiteUrl,dbo.udf_CRM_GetEnvironmentVariable('DefaultCRMUrl')) AS WebsiteUrl, 
	ISNULL((SELECT DISTINCT auc.[Name]+', ' FROM AppUser_Contexts auc WHERE auc.IdAppUser = a.IdAppUser FOR XML PATH('')),'') as Context,
	AuthenticationToken, IdNotificationPreference,
	ISNULL(a.ContactEmail,'') as 'PrimaryEmail',
	ISNULL(a.ContactWebsite,'') as 'WebsiteName',
	ISNULL(a.PrimaryPhone,'') as 'PrimaryPhone', 
	ISNULL(RealtorProfileUrl,'') as RealtorProfileUrl
	FROM dbo.vw_AppUser_AppUserContexts a
	LEFT JOIN Cache_ParentAccounts cp
	ON a.IdAccountGroup = cp.IdAccountGroup AND a.IdAccount = cp.IdAccount
	LEFT JOIN (SELECT Email, IdWebsite, MAX(LoginDate) AS LastLoginDate 
				FROM dbo.Log_LoginRequest 
				GROUP BY Email,IdWebsite) b 
		ON a.Email = b.Email AND cp.IdWebsite = b.IdWebsite
	LEFT JOIN dbo.Configuration_AccountGroupCRMUrlAssociation c 
		ON a.IdAccountGroup = c.IdAccountGroup 
			AND (dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount) = c.IdAccount OR c.IdAccount = 0)
	WHERE a.DefaultContext = 1
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetAppUsers
	TO [crm]
