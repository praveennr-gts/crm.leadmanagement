Delete FROM Configuration_EnvironmentVariable WHERE VariableName='GooogeAnaliticsAccountId'

GO

IF NOT EXISTS(Select 1 FROM Configuration_EnvironmentVariable WHERE VariableName='GoogleAnalyticsAccountId')
Insert Into Configuration_EnvironmentVariable(VariableName,VariableValue)
Select 'GoogleAnalyticsAccountId','UA-31997847-13'