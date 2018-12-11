UPDATE AppUser_Contexts
SET Dashboard = 'agent'
WHERE IdAppUser IN (
		SELECT au.IdAppUser
		FROM AppUser au
		INNER JOIN AppUser_Contexts auc ON au.IdAppUser = auc.IdAppUser
		WHERE auc.IdAccountGroup = 526 AND au.RecordType = 2				
		)