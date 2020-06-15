IF NOT EXISTS(Select 1 FROM Configuration_EnvironmentVariable WHERE VariableName='GooogeAnaliticsAccountId')
Insert Into Configuration_EnvironmentVariable(VariableName,VariableValue)
Select 'GooogeAnaliticsAccountId','UA-31997847-13'