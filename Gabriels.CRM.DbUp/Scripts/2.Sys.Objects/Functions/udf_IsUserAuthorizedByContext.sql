SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('udf_IsUserAuthorizedByContext') IS NOT NULL
    DROP FUNCTION udf_IsUserAuthorizedByContext
GO
-- =============================================
-- Author:		Robert Gheorghitoiu
-- Create date: 03.29.2018
-- Description:	The function is used for checking user permission
-- =============================================
--SELECT dbo.udf_IsUserAuthorizedByContext(1, 'view-calendar')
CREATE FUNCTION udf_IsUserAuthorizedByContext 
(
	@idAppUserContext int,
	@permission nvarchar(50)
)
RETURNS BIT
AS
BEGIN
	IF(EXISTS(SELECT 1 FROM AppUser_Contexts c INNER JOIN AppUser_Context_Roles cr ON c.IdAppUserContext = cr.IdAppUserContext
				INNER JOIN Roles r ON cr.IdRole = r.IdRole
				INNER JOIN RolePermissions rp ON r.IdRole = rp.IdRole
				INNER JOIN Permissions p ON rp.IdPermission = p.IdPermission
				WHERE c.IdAppUserContext = @IdAppUserContext AND p.[Key] = @permission))
	BEGIN
		RETURN 1;
	END
	
	RETURN 0;
END
GO

