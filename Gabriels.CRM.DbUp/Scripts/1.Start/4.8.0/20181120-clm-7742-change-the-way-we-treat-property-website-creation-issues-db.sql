IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'PropertyWebsiteRequest'
		)
CREATE TABLE PropertyWebsiteRequest (
	IdRequest INT IDENTITY(1, 1)
	,IdPropertyWebsite INT
	,IdListing VARCHAR(50)
	,DateCreated DATETIME DEFAULT(Getdate())
	,IdAppUser INT
	,ProcessStatus INT
	,CreateDomainName BIT
	,ResetDomainName BIT
	,Recreate BIT
	,DomainName VARCHAR(500)
	,IdTemplate INT
	,ResponseLog VARCHAR(MAX)
	,ListingAddress VARCHAR(500)
	)