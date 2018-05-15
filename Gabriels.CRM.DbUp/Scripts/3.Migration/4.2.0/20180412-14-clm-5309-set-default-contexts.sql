UPDATE AppUser_Contexts
SET IsDefault = 1
WHERE IdAppUserContext IN (SELECT MIN(IdAppUserContext) FROM AppUser_Contexts
						GROUP BY IdAppUser)
