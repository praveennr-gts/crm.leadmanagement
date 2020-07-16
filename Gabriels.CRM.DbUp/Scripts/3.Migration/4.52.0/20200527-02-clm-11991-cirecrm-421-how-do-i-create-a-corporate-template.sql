Update a
SET a.AccountHierarchy=b.AccountHierarchy
FROM TemplateTheme a
INNER JOIN Cache_ParentAccounts b
ON a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount
