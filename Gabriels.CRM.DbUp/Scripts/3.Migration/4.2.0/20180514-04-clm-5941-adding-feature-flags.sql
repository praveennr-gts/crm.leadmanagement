DECLARE @featureflag NVARCHAR(25) = '"enablePocketListing"';
DECLARE @value NVARCHAR(25)='false'
DECLARE @IDACCG INT = 562, @IDACC INT = 563

UPDATE Configuration_Feature
SET
	Configuration = REPLACE(Configuration, ',' + @featureflag + ' : true', '')
WHERE IdAccountGroup = @IDACCG AND IdAccount = @IDACC

UPDATE Configuration_Feature
SET
	Configuration = REPLACE(Configuration, ',' + @featureflag + ' : false', '')
WHERE IdAccountGroup = @IDACCG AND IdAccount = @IDACC

UPDATE Configuration_Feature
SET
	Configuration = REPLACE(Configuration, '}',',' + @featureflag + ' : ' + @value + '}')
WHERE IdAccountGroup = @IDACCG AND IdAccount = @IDACC

SELECT * FROM Configuration_Feature
WHERE IdAccountGroup = @IDACCG AND IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IDACCG, @IDACC)

GO

DECLARE @featureflag NVARCHAR(25) = '"enableServiceProvider"';
DECLARE @value NVARCHAR(25)='false'
DECLARE @IDACCG INT = 562, @IDACC INT = 563

UPDATE Configuration_Feature
SET
	Configuration = REPLACE(Configuration, ',' + @featureflag + ' : true', '')
WHERE IdAccountGroup = @IDACCG AND IdAccount = @IDACC

UPDATE Configuration_Feature
SET
	Configuration = REPLACE(Configuration, ',' + @featureflag + ' : false', '')
WHERE IdAccountGroup = @IDACCG AND IdAccount = @IDACC

UPDATE Configuration_Feature
SET
	Configuration = REPLACE(Configuration, '}',',' + @featureflag + ' : ' + @value + '}')
WHERE IdAccountGroup = @IDACCG AND IdAccount = @IDACC

SELECT * FROM Configuration_Feature
WHERE IdAccountGroup = @IDACCG AND IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IDACCG, @IDACC)

GO

DECLARE @featureflag NVARCHAR(25) = '"enableRSVP"';
DECLARE @value NVARCHAR(25)='false'
DECLARE @IDACCG INT = 562, @IDACC INT = 563

UPDATE Configuration_Feature
SET
	Configuration = REPLACE(Configuration, ',' + @featureflag + ' : true', '')
WHERE IdAccountGroup = @IDACCG AND IdAccount = @IDACC

UPDATE Configuration_Feature
SET
	Configuration = REPLACE(Configuration, ',' + @featureflag + ' : false', '')
WHERE IdAccountGroup = @IDACCG AND IdAccount = @IDACC

UPDATE Configuration_Feature
SET
	Configuration = REPLACE(Configuration, '}',',' + @featureflag + ' : ' + @value + '}')
WHERE IdAccountGroup = @IDACCG AND IdAccount = @IDACC

SELECT * FROM Configuration_Feature
WHERE IdAccountGroup = @IDACCG AND IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IDACCG, @IDACC)

