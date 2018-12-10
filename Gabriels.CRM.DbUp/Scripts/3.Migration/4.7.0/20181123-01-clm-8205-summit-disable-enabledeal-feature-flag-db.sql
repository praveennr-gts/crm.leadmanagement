UPDATE Configuration_Feature 
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableDeal', 'false') 
WHERE  IdAccount IN (select IdAccount from Cache_ParentAccounts where IdWebsite = 280) and IdAccountGroup = 10