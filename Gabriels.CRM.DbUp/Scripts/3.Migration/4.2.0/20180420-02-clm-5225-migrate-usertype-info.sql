UPDATE X
SET 
	UserType = (CASE WHEN (SELECT TOP 1 RecordType 
						  FROM AppUser U 
						  WHERE X.IdAccountGroup = U.IdAccountGroup AND 
								((X.IdAccount = U.IdAccount AND X.IdAgent = U.IdRecord AND U.RecordType = 2) OR X.EmailAddress = U.Email)
								AND X.AgentLinkID = CASE WHEN LEFT(X.AgentLinkID, 3) = 'XC-' THEN 'XC-' + CONVERT(VARCHAR, U.IdAppUser) ELSE X.AgentLinkID END
						  ) = 2 THEN 'Agent'
					WHEN (SELECT TOP 1 RecordType 
						  FROM AppUser U 
						  WHERE X.IdAccountGroup = U.IdAccountGroup AND 
								((X.IdAccount = U.IdAccount AND X.IdAgent = U.IdRecord AND U.RecordType = 2) OR X.EmailAddress = U.Email)
								AND X.AgentLinkID = CASE WHEN LEFT(X.AgentLinkID, 3) = 'XC-' THEN 'XC-' + CONVERT(VARCHAR, U.IdAppUser) ELSE X.AgentLinkID END
						  ) = 3 THEN 'Office'
					WHEN (SELECT TOP 1 RecordType 
						  FROM AppUser U 
						  WHERE X.IdAccountGroup = U.IdAccountGroup AND 
								((X.IdAccount = U.IdAccount AND X.IdAgent = U.IdRecord AND U.RecordType = 2) OR X.EmailAddress = U.Email)
								AND X.AgentLinkID = CASE WHEN LEFT(X.AgentLinkID, 3) = 'XC-' THEN 'XC-' + CONVERT(VARCHAR, U.IdAppUser) ELSE X.AgentLinkID END
						  ) = 4 THEN 'Company'
					ELSE 'Agent' END)
FROM SSO_XpressDocs X
