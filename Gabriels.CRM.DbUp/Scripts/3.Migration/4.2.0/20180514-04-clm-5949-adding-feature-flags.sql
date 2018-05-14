DECLARE @featureflag NVARCHAR(25) = '"enableAgentBranding"';
DECLARE @value NVARCHAR(25)='false'
DECLARE @IDACCG INT = 533, @IDACC INT = 0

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
