UPDATE
	Configuration_Feature
SET
	Configuration = dbo.[fn_UpdateConfiguration](
		Configuration,
		'enableNewListingsWidget',
		'true'
	)
WHERE
	IdAccountGroup = 526