/*IF NOT EXISTS (
		SELECT 1
		FROM Configuration_Feature
		WHERE IdAccountGroup = 526
			AND Configuration LIKE '%disableTeamLeadToViewYourContacts%'
		)
BEGIN
	UPDATE Configuration_Feature
	SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'disableTeamLeadToViewYourContacts', 'false')
	WHERE IdAccountGroup = 526
END
GO
DECLARE @IdAppuser INT

SET @IdAppuser = (
		SELECT Idappuser
		FROM Appuser
		WHERE IdAccountGroup = 526
			AND FirstName LIKE '%Marjorie%'
			AND LastName LIKE '%Tornatore%'
			AND Active = 'Y'
		)

IF NOT EXISTS (
		SELECT 1
		FROM AppUser_Features
		WHERE IdAppUser = @IdAppuser			
		)
BEGIN
	INSERT INTO AppUser_Features (
		IdAppUser
		,Features
		)
	SELECT @IdAppuser
		,'{"disableTeamLeadToViewYourContacts":true}'
END
ELSE
BEGIN
	UPDATE AppUser_Features
	SET Features = dbo.fn_UpdateConfiguration(Features, 'disableTeamLeadToViewYourContacts', 'true')
	FROM  AppUser_Features
	WHERE IdAppuser = @IdAppuser
	AND Features NOT LIKE '%disableTeamLeadToViewYourContacts%'
END
GO
EXEC sp_rename 'usp_CRM_GetTeamMembersByTeamLeadIdAppUser', 'usp_CRM_GetTeamMembersThatAllowContactsByTeamLead'
GO*/