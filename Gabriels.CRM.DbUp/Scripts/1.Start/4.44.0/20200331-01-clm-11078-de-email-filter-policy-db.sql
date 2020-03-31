IF OBJECT_ID('Configuration_EmailSubjectInvalidTerms ') IS NULL
BEGIN
	CREATE TABLE dbo.Configuration_EmailSubjectInvalidTerms  (
		IdAccountGroup INT 
		,IdAccount INT
		,IdAccountHierarchy NVARCHAR(200)
		,Term NVARCHAR(200)
		)
		
END