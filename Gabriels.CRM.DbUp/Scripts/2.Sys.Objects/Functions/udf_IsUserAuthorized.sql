
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('udf_IsUserAuthorized') IS NOT NULL
    DROP FUNCTION udf_IsUserAuthorized
GO
-- =============================================
-- Author:		Robert Gheorghitoiu
-- Create date: 03.29.2018
-- Description:	The function is used for checking user permission
-- =============================================
--SELECT dbo.udf_IsUserAuthorized('view-calendar')
CREATE FUNCTION udf_IsUserAuthorized 
(
	@idAppUser int,
	@permission nvarchar(50)
)
RETURNS BIT
AS
BEGIN
	IF(EXISTS(SELECT 1 FROM AppUser_Contexts c WITH (NOLOCK) 
	            INNER JOIN AppUser_Context_Roles cr  WITH (NOLOCK) ON c.IdAppUserContext = cr.IdAppUserContext
				INNER JOIN Roles r  WITH (NOLOCK) ON cr.IdRole = r.IdRole
				INNER JOIN RolePermissions rp WITH (NOLOCK) ON r.IdRole = rp.IdRole
				INNER JOIN Permissions p  WITH (NOLOCK) ON rp.IdPermission = p.IdPermission
				WHERE c.IdAppUser = @idAppUser AND 1 = CASE WHEN c.IsActive = 1 THEN 1 ELSE c.IsDefault END AND p.[Key] = @permission))
	BEGIN
		RETURN 1;
	END
	
	RETURN 0;
END
GO
