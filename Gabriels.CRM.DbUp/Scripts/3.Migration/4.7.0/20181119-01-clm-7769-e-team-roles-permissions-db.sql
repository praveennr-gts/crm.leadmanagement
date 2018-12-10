
IF NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = 'City Realty Consultant')
BEGIN
	INSERT INTO Roles(RoleName,IdWebsite)
	SELECT 'City Realty Consultant',526
END

GO

IF NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = 'City Realty Manager')
BEGIN
	INSERT INTO Roles(RoleName,IdWebsite)
	SELECT 'City Realty Manager',526
END

GO

DECLARE @IdRole INT;

SET @IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'City Realty Consultant')

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-calendar')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-calendar') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-event')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-event') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-lead')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-lead') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-lead')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-lead') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'reassign-lead')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'reassign-lead') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'route-lead')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'route-lead') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-all-leads')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-all-leads') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-mls-listing')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-mls-listing') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-expired-listing')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-expired-listing') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-workflows')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-workflows') AS IdPermission

END


IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-template')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-template') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-templates')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-templates') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-xcelerate-library-template')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-xcelerate-library-template') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'send-email')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'send-email') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-contact')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-contact') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-contact')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-contact') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-tags')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-tags') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'convert-to-lead')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'convert-to-lead') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-deal')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-deal') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-reports')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-reports') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-company-template')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-company-template') AS IdPermission

END


IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-listing-marketing')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-listing-marketing') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-branding')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-branding') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-teams')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-teams') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-sold-listings')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-sold-listings') AS IdPermission

END


IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-links')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-links') AS IdPermission

END

-----------------------------------------------------------------------------------------------------------------------



SET @IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'City Realty Manager')

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-calendar')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-calendar') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-event')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-event') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-lead')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-lead') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-lead')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-lead') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'reassign-lead')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'reassign-lead') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'route-lead')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'route-lead') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-all-leads')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-all-leads') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-mls-listing')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-mls-listing') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-expired-listing')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-expired-listing') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-workflows')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-workflows') AS IdPermission

END


IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-template')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-template') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-templates')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-templates') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-xcelerate-library-template')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-xcelerate-library-template') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'send-email')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'send-email') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-contact')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-contact') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-contact')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-contact') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-tags')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'add-edit-tags') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'convert-to-lead')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'convert-to-lead') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-deal')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-deal') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-reports')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-reports') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-company-template')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-company-template') AS IdPermission

END


IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-listing-marketing')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-listing-marketing') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-branding')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-branding') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-teams')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-teams') AS IdPermission

END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-sold-listings')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-sold-listings') AS IdPermission

END


IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission IN 
				(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-links')and IdRole = @IdRole)
BEGIN 
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,(SELECT IdPermission FROM Permissions WHERE [Key] = 'view-links') AS IdPermission

END
