IF NOT EXISTS(SELECT * FROM Configuration_EnvironmentVariable where VariableName = 'StripeUrl')
BEGIN
	INSERT INTO Configuration_EnvironmentVariable
	(
		VariableName, VariableValue
	)
	VALUES
	(
		'StripeUrl', 'https://js.stripe.com/v3/'
	)
END
GO


	

