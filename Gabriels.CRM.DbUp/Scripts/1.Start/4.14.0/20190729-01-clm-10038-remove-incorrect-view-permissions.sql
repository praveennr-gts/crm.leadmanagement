DELETE FROM ViewsPermissions 
WHERE IdView IN (SELECT IdView FROM Views WHERE Name IN ('ThemeManager', 'TemplateManager')) 
AND IdPermission = (SELECT IdPermission
FROM Permissions
WHERE [key] = 'view-template')