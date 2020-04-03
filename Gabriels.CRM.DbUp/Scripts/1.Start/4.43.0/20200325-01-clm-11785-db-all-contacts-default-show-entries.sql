IF OBJECT_ID('Role_Features') IS NULL
BEGIN
	CREATE TABLE Role_Features (
		IdRole INT
		,Features VARCHAR(MAX)
		)

	ALTER TABLE Role_Features ADD CONSTRAINT FK_Role_Features_IdRole FOREIGN KEY (IdRole) REFERENCES Roles (IdRole)

	EXEC (
			'INSERT INTO Role_Features (
	IdRole
	,Features
	)
SELECT R.IdRole
	,''{"configDefaultContactManagerRecordCount":100}''
FROM Roles R  LEFT JOIN Role_Features AF ON AF.IdRole =R.IdRole
WHERE R.IdWebsite = 526 
AND R.RoleName IN (''City Realty Consultant''
		,''City Realty Manager''
		,''Clearing Center Consultant''
		,''Clearing Center Manager'')
	AND AF.IdRole IS NULL'
			)
END
GO
