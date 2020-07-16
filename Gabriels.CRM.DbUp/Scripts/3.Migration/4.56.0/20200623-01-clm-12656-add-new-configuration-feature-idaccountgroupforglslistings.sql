UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'idAccountGroupForGLSListings', '10')
WHERE IdAccountGroup IN (
		10
		,279
		)
GO