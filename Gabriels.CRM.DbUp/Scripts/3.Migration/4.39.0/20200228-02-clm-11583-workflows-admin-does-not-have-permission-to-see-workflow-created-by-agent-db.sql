UPDATE A
SET AccountHierarchy = b.AccountHierarchy
FROM DripMarketingWorkflow a
INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
	AND dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, A.IdAccount) = B.IdACCOUNT
	WHERE ISNULL(a.AccountHierarchy,'') = ''