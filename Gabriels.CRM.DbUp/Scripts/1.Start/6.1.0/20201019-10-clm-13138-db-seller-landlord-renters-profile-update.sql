DECLARE @Table TABLE (TableName VARCHAR(800))
DECLARE @SQL VARCHAR(MAX)

INSERT INTO @Table
SELECT 'SellerPreference'

UNION

SELECT 'LandlordPreference'

UNION

SELECT 'RenterPreference'

SET @SQL = ''

SELECT @SQL = @SQL + ' ALTER TABLE ' + TableName + ' DROP CONSTRAINT ' + I.CONSTRAINT_NAME
FROM @Table T
INNER JOIN INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE I ON T.TableName = I.TABLE_NAME
INNER JOIN sys.key_constraints S ON OBJECT_NAME(S.parent_object_id) = T.TableName
	AND I.COLUMN_NAME = 'IdContact'
	AND I.CONSTRAINT_NAME = S.[name]

EXEC (@SQL)

SET @SQL = ''

SELECT @SQL = @SQL + ' IF NOT EXISTS(SELECT TOP 1 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = ''IdPreference'' AND TABLE_NAME = ''' + TableName + ''') 
BEGIN  SELECT * INTO #' + TableName + '_CLM_12666 FROM ' + TableName + ' ALTER TABLE ' + TableName + ' ADD IdPreference INT IDENTITY(1,1) NOT NULL 
TRUNCATE TABLE ' + TableName + ' INSERT INTO ' + TableName + '(IdContact,IdListing,Address1,Address2,Country,State,City,Zip,Bedrooms,Bathrooms,MinPrice,MaxPrice' + CASE 
		WHEN TableName = 'RenterPreference'
			THEN ',Budget'
		ELSE ''
		END + ') 
SELECT IdContact,IdListing,Address1,Address2,Country,State,City,Zip,Bedrooms,Bathrooms,MinPrice,MaxPrice' + CASE 
		WHEN TableName = 'RenterPreference'
			THEN ',Budget'
		ELSE ''
		END + ' FROM #' + TableName + '_CLM_12666 
ORDER BY IdContact ALTER TABLE ' + TableName + ' ADD CONSTRAINT PK_' + TableName + ' PRIMARY KEY(IdPreference)  END '
FROM @Table

SET @SQL = @SQL + ' IF NOT EXISTS(SELECT TOP 1 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = ''RenterBudget'') BEGIN 
CREATE TABLE RenterBudget(IdContact INT NOT NULL, RenterBudget DECIMAL(14,2)) 
ALTER TABLE RenterBudget ADD CONSTRAINT FK_RenterBudget_IdContact FOREIGN KEY(IdContact) REFERENCES Contact(IdContact)
INSERT INTO RenterBudget(IdContact,RenterBudget)
SELECT DISTINCT IdContact, Budget FROM RenterPreference WHERE ISNULL(Budget,0.00) <> 0.00
END 
IF EXISTS(SELECT TOP 1 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = ''RenterPreference'' AND COLUMN_NAME = ''Budget'') BEGIN 
ALTER TABLE RenterPreference DROP COLUMN Budget END'

EXEC (@SQL)

SET @SQL = ''

SELECT @SQL = @SQL + ' IF NOT EXISTS(SELECT TOP 1 1 FROM sys.types WHERE [name] = ''' + TableName + 'TVP'') 
CREATE TYPE ' + TableName + 'TVP As TABLE ([IdPreference] [int],
	[IdListing] [nvarchar](25) NULL,
	[Address1] [nvarchar](150) NULL,
	[Address2] [nvarchar](150) NULL,
	[Country] [nvarchar](30) NULL,
	[State] [nvarchar](50) NULL,
	[City] [nvarchar](50) NULL,
	[Zip] [nvarchar](20) NULL,
	[Bedrooms] [int] NULL,
	[Bathrooms] [int] NULL,
	[MinPrice] [decimal](18, 0) NULL,
	[MaxPrice] [decimal](18, 0) NULL,
	[Action] [varchar](20) NULL)'
FROM @Table

EXEC (@SQL)