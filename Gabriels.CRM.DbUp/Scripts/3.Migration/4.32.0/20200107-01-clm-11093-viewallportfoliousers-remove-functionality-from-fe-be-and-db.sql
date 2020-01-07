IF OBJECT_ID('usp_GetMyPortfolioUsers') IS NOT NULL
	DROP PROCEDURE usp_GetMyPortfolioUsers
GO

DELETE FROM [dbo].[RolePermissions]
      WHERE IdPermission in (SELECT [IdPermission]
								FROM [CRM_Dev].[dbo].[Permissions]
							WHERE [Key] like '%view-myportfolio-users%')
GO

DELETE FROM [dbo].[Permissions]
      WHERE [Key] like '%view-myportfolio-users%'
GO