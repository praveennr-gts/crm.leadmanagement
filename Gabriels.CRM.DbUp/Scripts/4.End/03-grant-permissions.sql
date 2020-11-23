IF (DB_NAME()='CRM' OR DB_NAME()='CRM_GTS')
BEGIN
	EXEC usp_GrantPermissionsToApp 
END