SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetAppUsers') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetAgentByIdAppUser
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetAppUsers]
AS
BEGIN
	SELECT FirstName, LastName, a.Email, DateCreated, b.LastLoginDate, 
	ISNULL(c.WebsiteUrl,dbo.udf_CRM_GetEnvironmentVariable('DefaultCRMUrl')) AS WebsiteUrl, 
	ISNULL((SELECT DISTINCT auc.[Name]+', ' FROM AppUser_Contexts auc WHERE auc.IdAppUser = a.IdAppUser FOR XML PATH('')),'') as Context,
	AuthenticationToken, IdNotificationPreference,
	ISNULL(ContactEmail,'') as ContactEmail, 
	ISNULL(ContactMobile,'') as ContactMobile, 
	ISNULL(ContactWebsite ,'') as ContactWebsite, 
	ISNULL(RealtorProfileUrl,'') as RealtorProfileUrl
	FROM dbo.AppUser a
	LEFT JOIN (SELECT Email, MAX(LoginDate) AS LastLoginDate 
				FROM dbo.Log_LoginRequest 
				GROUP BY Email) b 
		ON a.Email = b.Email
	LEFT JOIN dbo.Configuration_AccountGroupCRMUrlAssociation c 
		ON a.IdAccountGroup = c.IdAccountGroup 
			AND (dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount) = c.IdAccount OR c.IdAccount = 0)
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetAppUsers
	TO [crm]