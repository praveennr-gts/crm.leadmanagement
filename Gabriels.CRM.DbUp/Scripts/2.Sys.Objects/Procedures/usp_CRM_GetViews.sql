GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetViews') IS NOT NULL
    DROP PROCEDURE usp_CRM_GetViews
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetViews]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT v.IdView
		,v.Name
		,p.IdPermission Permissions_IdPermission
		,p.[Key] Permissions_Key
		,p.PermissionName Permissions_PermissionName
		,p.Category Permissions_Category
	FROM Views v
	INNER JOIN ViewsPermissions vp ON v.IdView = vp.IdView
	INNER JOIN Permissions p ON vp.IdPermission = p.IdPermission
END

GO

GRANT EXEC ON [dbo].[usp_CRM_GetViews] TO [crm]