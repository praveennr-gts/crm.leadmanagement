

UPDATE [Templates]
SET IdAccount = 0, IdAccountGroup = 0, Active = 'Y'
WHERE IdWebsite = 0
GO

UPDATE [Templates]
SET IdAccountgroup = b.IdAccountgroup, Active = 'Y'
FROM [Templates] a
INNER JOIN AppUser_Contexts b
ON a.CreatedBy = b.Idappuser
WHERE b.IsDefault = 1
AND a.idwebsite <> 0
AND ISNULL(a.Createdby,'') <> ''
GO

UPDATE [Templates]
SET IdAccount = b.IdAccount, Active = 'Y'
FROM [Templates] a
INNER JOIN AppUser_Contexts b
ON a.CreatedBy = b.Idappuser
WHERE b.IsDefault = 1
AND a.idwebsite <> 0
AND ISNULL(a.Createdby,'') <> ''
GO

UPDATE [Templates]
SET IdAgent = CASE WHEN b.RecordType = 2 THEN b.IdAgent ELSE '' END
FROM [Templates] a
INNER JOIN AppUser_Contexts b
ON a.CreatedBy = b.Idappuser
WHERE b.IsDefault = 1
AND a.idwebsite <> 0
AND ISNULL(a.Createdby,'') <> ''
GO

UPDATE [Templates]
SET AccountHierarchy = b.AccountHierarchy
FROM [Templates] a
INNER JOIN AppUser_Contexts b
ON a.CreatedBy = b.Idappuser
WHERE b.IsDefault = 1
AND a.idwebsite <> 0
AND ISNULL(a.Createdby,'') <> ''
GO


DECLARE @IdWebsite INT, @IdAccountgroup INT, @IdAccount INT, @MinId INT, @MaxId INT, @AccountHierarchy NVARCHAR(300)

CREATE TABLE #TEMP(Id INT Identity(1,1), IdWebsite INT)

INSERT INTO #TEMP(IdWebsite)
SELECT DISTINCT IdWebsite 
FROM Templates
WHERE IdWebsite <> 0

SET @MinId = 1
SET @MaxId = (SELECT MAX(Id) FROM #TEMP)

WHILE(@MinId <= @MaxId)
BEGIN

SET @IdWebsite = (SELECT IdWebsite FROM #TEMP WHERE Id = @MinId)

SET @IdAccountgroup = (SELECT Top 1 IdAccountgroup FROM Cache_ParentAccounts WHERE IdWebsite = @IdWebsite)

SET @IdAccount = (SELECT Top 1 IdAccount FROM Cache_ParentAccounts WHERE IdWebsite = @IdWebsite and IdAccount <> 0)

SET @AccountHierarchy = (SELECT Top 1 AccountHierarchy FROM Cache_ParentAccounts WHERE IdWebsite = @IdWebsite and IdAccount <> 0)

UPDATE [Templates]
SET IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount), IdAccountgroup = @IdAccountgroup,
IdAgent = '', AccountHierarchy = @AccountHierarchy
WHERE IdWebsite = @IdWebsite
AND ISNULL(Createdby,'') = ''

SET @MinId = @MinId + 1

END
GO