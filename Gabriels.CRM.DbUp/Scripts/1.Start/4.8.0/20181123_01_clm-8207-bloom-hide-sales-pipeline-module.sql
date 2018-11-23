IF NOT EXISTS(
			SELECT 1 
			FROM Configuration_Feature 
			WHERE IdAccountGroup = 279 AND Configuration LIKE '%enableSalesPipelineWidget%'
			)
BEGIN
	 UPDATE Configuration_Feature 
	 SET Configuration =  LEFT(Configuration,LEN(Configuration)-1)+',"enableSalesPipelineWidget":false}' 
	 FROM Configuration_Feature WHERE  IdAccountGroup = 279 
END