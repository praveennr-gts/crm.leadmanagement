IF OBJECT_ID(N'dbo.SSL_Certificate_Request', N'U') IS NULL
BEGIN
	CREATE TABLE SSL_Certificate_Request (
		Id INT IDENTITY(1, 1) PRIMARY KEY
		,IdPropertyWebsite INT
		,IdListing VARCHAR(50)
		,DomainName VARCHAR(500) NOT NULL
		,ProcessStatus INT NOT NULL DEFAULT(0)
		,IsCompleted BIT NOT NULL DEFAULT(0)
		,StepNo INT NOT NULL DEFAULT(0)
		,DateCreated DATETIME
		,DateCompleted DATETIME
		)
END
GO