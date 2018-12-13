
UPDATE A SET Configuration = dbo.fn_UpdateConfiguration(Configuration,'enableSalesPipelineWidget','false')
FROM Configuration_Feature A 
	WHERE IdAccountGroup = 528 and IdAccount in (select IdAccount from Cache_ParentAccounts where IdWebsite = 528)