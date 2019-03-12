SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetContactSecondaryOwners') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetContactSecondaryOwners
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetContactSecondaryOwners] @IdWebsite INT
AS
BEGIN
	SELECT CS.IdWebsite
		,CS.AssignmentType
		,P.IdPermission Permissions_IdPermission
		,P.[Key] Permissions_Key
		,P.PermissionName Permissions_PermissionName
	FROM dbo.Configuration_ContactSecondaryOwners CS WITH (NOLOCK)
	INNER JOIN RolePermissions RP WITH (NOLOCK) ON CS.IdRole = RP.IdRole
	INNER JOIN [Permissions] P WITH (NOLOCK) ON P.IdPermission = RP.IdPermission
	WHERE CS.IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetContactSecondaryOwners
	TO [crm]