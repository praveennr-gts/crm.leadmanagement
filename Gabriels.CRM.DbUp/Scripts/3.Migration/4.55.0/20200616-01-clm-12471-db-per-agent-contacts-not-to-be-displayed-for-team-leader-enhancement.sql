IF NOT EXISTS (
		SELECT 1
		FROM Configuration_Feature
		WHERE IdAccountGroup = 526
			AND Configuration LIKE '%enableTeamLeadToViewYourContacts%'
		)
BEGIN
	UPDATE Configuration_Feature
	SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableTeamLeadToViewYourContacts', 'false')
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
			AND Features LIKE '%enableTeamLeadToViewYourContacts%'
		)
BEGIN
	INSERT INTO AppUser_Features (
		IdAppUser
		,Features
		)
	SELECT @IdAppuser
		,'{"enableTeamLeadToViewYourContacts":false}'
END
GO
EXEC sp_rename 'usp_CRM_GetTeamMembersByTeamLeadIdAppUser', 'usp_CRM_GetTeamMembersThatAllowContactsByTeamLead'
GO