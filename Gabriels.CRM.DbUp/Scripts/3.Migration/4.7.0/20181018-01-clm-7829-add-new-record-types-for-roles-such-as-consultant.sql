UPDATE AppUser
SET RecordType = 5
WHERE IdAppUser IN (
		SELECT c.idappuser
		FROM Roles a
		INNER JOIN AppUser_Context_Roles b ON a.idrole = b.idrole
		INNER JOIN AppUser_Contexts c ON b.IdAppUserContext = c.IdAppUserContext
		WHERE Rolename IN (
				'City Realty Consultant'
				,'City Realty Manager'
				,'E-team member'
				)
		)