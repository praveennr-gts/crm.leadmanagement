UPDATE A SET Configuration = dbo.fn_UpdateConfiguration(Configuration,'enableSalesPipelineWidget','false')
FROM Configuration_Feature A 
	WHERE IdAccountGroup = 10 and IdAccount = 83246