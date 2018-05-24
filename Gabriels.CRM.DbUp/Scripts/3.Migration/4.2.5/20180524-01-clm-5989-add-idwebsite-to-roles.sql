--ADD COLUMN
IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'IdWebsite'
          AND Object_ID = Object_ID(N'Roles'))
BEGIN
    ALTER TABLE Roles ADD IdWebsite INT NOT NULL default(0)
END

--UPDATE IDWEBSITE - REMOVE FROM NAME AND PUT IN SEPARATE COLUMN
UPDATE R
	SET IdWebsite = RR.IdWebsite
FROM Roles R INNER JOIN (SELECT IdRole, 
						(SELECT TOP 1 VALUE 
						FROM fn_split (RoleName, ' - ')
						ORDER BY ID DESC) AS IdWebsite
					FROM Roles) AS RR 
			ON R.IdRole = RR.IdRole
WHERE ISNUMERIC(RR.IdWebsite) = 1

UPDATE Roles
SET RoleName = REPLACE(RoleName, ' - ' + CAST(IdWebsite AS NVARCHAR(10)), '')

