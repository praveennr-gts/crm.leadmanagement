IF OBJECT_ID('Configuration_LeadStatus') IS NULL
BEGIN
	CREATE TABLE dbo.Configuration_LeadStatus (
		IdWebsite INT NOT NULL
		,IdLeadStatus INT NOT NULL
		,[Name] NVARCHAR(200) NOT NULL
		,[Description] NVARCHAR(MAX)
		,IsCommon BIT DEFAULT 1
		,[Key] NVARCHAR(200) NOT NULL
		)

	ALTER TABLE dbo.Configuration_LeadStatus ADD CONSTRAINT PK_Configuration_LeadStatus PRIMARY KEY (
		IdWebsite
		,IdLeadStatus
		)
END

IF OBJECT_ID('Configuration_LeadStatus_AppUser') IS NULL
BEGIN
	CREATE TABLE dbo.Configuration_LeadStatus_AppUser (
		IdLeadStatus INT NOT NULL
		,IdAppUser INT NOT NULL
		)

	ALTER TABLE dbo.Configuration_LeadStatus_AppUser ADD CONSTRAINT FK_Configuration_LeadStatus_AppUser_IdAppUser FOREIGN KEY (IdAppUser) REFERENCES Appuser (IdAppUser)
END

INSERT INTO dbo.Configuration_LeadStatus (
	IdWebsite
	,IdLeadStatus
	,[Name]
	,[Description]
	,[Key]
	)
SELECT 204
	,L.IdLeadStatus
	,L.[Name]
	,L.[Description]
	,L.[Key]
FROM dbo.LeadStatus L
LEFT JOIN dbo.Configuration_LeadStatus CL ON CL.IdWebsite = 204
	AND CL.IdLeadStatus = L.IdLeadStatus
WHERE L.IdLeadStatus IN (
		600
		,610
		,620
		,630
		,640
		,650
		)
	AND CL.IdLeadStatus IS NULL
GO

INSERT INTO dbo.Configuration_LeadStatus (
	IdWebsite
	,IdLeadStatus
	,[Name]
	,[Description]
	,[Key]
	)
SELECT 434
	,L.IdLeadStatus
	,L.[Name]
	,L.[Description]
	,L.[Key]
FROM dbo.LeadStatus L
LEFT JOIN dbo.Configuration_LeadStatus CL ON CL.IdWebsite = 434
	AND CL.IdLeadStatus = L.IdLeadStatus
WHERE L.IdLeadStatus > 0
	AND CL.IdLeadStatus IS NULL
GO

INSERT INTO dbo.Configuration_LeadStatus (
	IdWebsite
	,IdLeadStatus
	,[Name]
	,[Description]
	,[Key]
	)
SELECT 561
	,L.IdLeadStatus
	,L.[Name]
	,L.[Description]
	,L.[Key]
FROM dbo.LeadStatus L
LEFT JOIN dbo.Configuration_LeadStatus CL ON CL.IdWebsite = 561
	AND CL.IdLeadStatus = L.IdLeadStatus
WHERE L.IdLeadStatus IN (
		10
		,21
		,30
		,40
		,50
		,60
		)
	AND CL.IdLeadStatus IS NULL
GO

INSERT INTO dbo.Configuration_LeadStatus (
	IdWebsite
	,IdLeadStatus
	,[Name]
	,[Description]
	,[Key]
	)
SELECT 479
	,L.IdLeadStatus
	,L.[Name]
	,L.[Description]
	,L.[Key]
FROM dbo.LeadStatus L
LEFT JOIN dbo.Configuration_LeadStatus CL ON CL.IdWebsite = 479
	AND CL.IdLeadStatus = L.IdLeadStatus
WHERE L.IdLeadStatus IN (
		10
		,20
		,30
		,40
		,50
		,60
		,200
		)
	AND CL.IdLeadStatus IS NULL
GO

INSERT INTO dbo.Configuration_LeadStatus (
	IdWebsite
	,IdLeadStatus
	,[Name]
	,[Description]
	,[Key]
	)
SELECT 449
	,L.IdLeadStatus
	,L.[Name]
	,L.[Description]
	,L.[Key]
FROM dbo.LeadStatus L
LEFT JOIN dbo.Configuration_LeadStatus CL ON CL.IdWebsite = 449
	AND CL.IdLeadStatus = L.IdLeadStatus
WHERE L.IdLeadStatus IN (
		10
		,20
		,30
		,40
		,50
		,60
		,90
		)
	AND CL.IdLeadStatus IS NULL
GO

INSERT INTO dbo.Configuration_LeadStatus (
	IdWebsite
	,IdLeadStatus
	,[Name]
	,[Description]
	,[Key]
	)
SELECT 470
	,L.IdLeadStatus
	,L.[Name]
	,L.[Description]
	,L.[Key]
FROM dbo.LeadStatus L
LEFT JOIN dbo.Configuration_LeadStatus CL ON CL.IdWebsite = 470
	AND CL.IdLeadStatus = L.IdLeadStatus
WHERE L.IdLeadStatus IN (
		10
		,30
		,40
		,50
		,900
		,1000
		,1100
		)
	AND CL.IdLeadStatus IS NULL
GO

INSERT INTO dbo.Configuration_LeadStatus (
	IdWebsite
	,IdLeadStatus
	,[Name]
	,[Description]
	,[Key]
	)
SELECT 483
	,L.IdLeadStatus
	,L.[Name]
	,L.[Description]
	,L.[Key]
FROM dbo.LeadStatus L
LEFT JOIN dbo.Configuration_LeadStatus CL ON CL.IdWebsite = 483
	AND CL.IdLeadStatus = L.IdLeadStatus
WHERE L.IdLeadStatus IN (
		10
		,20
		,30
		,40
		,50
		,60
		,400
		)
	AND CL.IdLeadStatus IS NULL
GO

INSERT INTO dbo.Configuration_LeadStatus (
	IdWebsite
	,IdLeadStatus
	,[Name]
	,[Description]
	,[Key]
	)
SELECT 493
	,L.IdLeadStatus
	,L.[Name]
	,L.[Description]
	,L.[Key]
FROM dbo.LeadStatus L
LEFT JOIN dbo.Configuration_LeadStatus CL ON CL.IdWebsite = 493
	AND CL.IdLeadStatus = L.IdLeadStatus
WHERE L.IdLeadStatus IN (
		10
		,20
		,30
		,40
		,50
		,60
		,660
		)
	AND CL.IdLeadStatus IS NULL
GO

INSERT INTO dbo.Configuration_LeadStatus (
	IdWebsite
	,IdLeadStatus
	,[Name]
	,[Description]
	,[Key]
	)
SELECT 572
	,L.IdLeadStatus
	,L.[Name]
	,L.[Description]
	,L.[Key]
FROM dbo.LeadStatus L
LEFT JOIN dbo.Configuration_LeadStatus CL ON CL.IdWebsite = 572
	AND CL.IdLeadStatus = L.IdLeadStatus
WHERE L.IdLeadStatus IN (
		911
		,912
		,913
		,914
		,915
		,916
		,917
		,918
		)
	AND CL.IdLeadStatus IS NULL
GO

INSERT INTO dbo.Configuration_LeadStatus (
	IdWebsite
	,IdLeadStatus
	,[Name]
	,[Description]
	,[Key]
	)
SELECT 452
	,L.IdLeadStatus
	,L.[Name]
	,L.[Description]
	,L.[Key]
FROM dbo.LeadStatus L
LEFT JOIN dbo.Configuration_LeadStatus CL ON CL.IdWebsite = 452
	AND CL.IdLeadStatus = L.IdLeadStatus
WHERE L.IdLeadStatus IN (
		10
		,20
		,30
		,40
		,50
		,60
		,700
		)
	AND CL.IdLeadStatus IS NULL
GO

INSERT INTO dbo.Configuration_LeadStatus (
	IdWebsite
	,IdLeadStatus
	,[Name]
	,[Description]
	,[Key]
	)
SELECT 526
	,L.IdLeadStatus
	,L.[Name]
	,L.[Description]
	,L.[Key]
FROM dbo.LeadStatus L
LEFT JOIN dbo.Configuration_LeadStatus CL ON CL.IdWebsite = 526
	AND CL.IdLeadStatus = L.IdLeadStatus
WHERE L.IdLeadStatus IN (
		10
		,20
		,30
		,40
		,50
		,90
		)
	AND CL.IdLeadStatus IS NULL
GO

INSERT INTO dbo.Configuration_LeadStatus (
	IdWebsite
	,IdLeadStatus
	,[Name]
	,[Description]
	,IsCommon
	,[Key]
	)
SELECT 526
	,L.IdLeadStatus
	,L.[Name]
	,L.[Description]
	,0
	,L.[Key]
FROM dbo.LeadStatus L
LEFT JOIN dbo.Configuration_LeadStatus CL ON CL.IdWebsite = 526
	AND CL.IdLeadStatus = L.IdLeadStatus
WHERE L.IdLeadStatus IN (
		800
		,919
		,920
		,921
		,922
		,923
		,924
		,925
		,926
		,620
		,700
		)
	AND CL.IdLeadStatus IS NULL
GO

INSERT INTO dbo.Configuration_LeadStatus (
	IdWebsite
	,IdLeadStatus
	,[Name]
	,[Description]
	,[Key]
	)
SELECT 487
	,L.IdLeadStatus
	,L.[Name]
	,L.[Description]
	,L.[Key]
FROM dbo.LeadStatus L
LEFT JOIN dbo.Configuration_LeadStatus CL ON CL.IdWebsite = 487
	AND CL.IdLeadStatus = L.IdLeadStatus
WHERE L.IdLeadStatus IN (
		10
		,20
		,30
		,40
		,50
		,60
		)
	AND CL.IdLeadStatus IS NULL
GO

INSERT INTO dbo.Configuration_LeadStatus (
	IdWebsite
	,IdLeadStatus
	,[Name]
	,[Description]
	,[Key]
	)
SELECT 0
	,L.IdLeadStatus
	,L.[Name]
	,L.[Description]
	,L.[Key]
FROM dbo.LeadStatus L
LEFT JOIN dbo.Configuration_LeadStatus CL ON CL.IdWebsite = 0
	AND CL.IdLeadStatus = L.IdLeadStatus
WHERE L.IdLeadStatus IN (
		10
		,20
		,30
		,40
		,50
		,60
		)
	AND CL.IdLeadStatus IS NULL
GO

INSERT INTO Configuration_LeadStatus_AppUser (
	IdLeadStatus
	,IdAppUser
	)
SELECT L.IdLeadStatus
	,AC.IdAppUser
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN Roles R ON ACR.IdRole = R.IdRole
INNER JOIN LeadStatus L ON L.IdLeadStatus IN (
		10
		,20
		,30
		,40
		,50
		,90
		,800
		,919
		,920
		,921
		,922
		,923
		,924
		,925
		,926
		,620
		,700
		)
LEFT JOIN Configuration_LeadStatus_AppUser CLA ON CLA.IdAppUser = AC.IdAppUser
	AND CLA.IdLeadStatus = L.IdLeadStatus
WHERE R.IdWebsite = 526
	AND AC.IdAccountGroup = 526
	AND R.RoleName IN (
		'City Realty Consultant'
		,'City Realty Manager'
		,'Clearing Center Consultant'
		,'Clearing Center Manager'
		,'Master Admin'
		)
	AND CLA.IdAppUser IS NULL
GO

