UPDATE Configuration_Feature 
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableConfluenceHelp', 'true') 
WHERE  IdAccount IN (select IdAccount from Cache_ParentAccounts where IdWebsite = 526) and IdAccountGroup = 526