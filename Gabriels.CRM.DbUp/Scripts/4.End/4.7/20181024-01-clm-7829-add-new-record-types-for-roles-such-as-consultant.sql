UPDATE AppUser
SET RecordType = 5
WHERE IdAppUser IN (
		SELECT c.idappuser
		FROM Roles a
		INNER JOIN AppUser_Context_Roles b ON a.idrole = b.idrole
		INNER JOIN AppUser_Contexts c ON b.IdAppUserContext = c.IdAppUserContext
		WHERE Rolename ='City Realty Consultant'
				
		)

UPDATE AppUser
SET RecordType = 6
WHERE IdAppUser IN (
		SELECT c.idappuser
		FROM Roles a
		INNER JOIN AppUser_Context_Roles b ON a.idrole = b.idrole
		INNER JOIN AppUser_Contexts c ON b.IdAppUserContext = c.IdAppUserContext
		WHERE Rolename ='City Realty Manager'
				
		)

UPDATE AppUser
SET RecordType = 7
WHERE IdAppUser IN (
		SELECT c.idappuser
		FROM Roles a
		INNER JOIN AppUser_Context_Roles b ON a.idrole = b.idrole
		INNER JOIN AppUser_Contexts c ON b.IdAppUserContext = c.IdAppUserContext
		WHERE Rolename ='E-team member'
				
		)