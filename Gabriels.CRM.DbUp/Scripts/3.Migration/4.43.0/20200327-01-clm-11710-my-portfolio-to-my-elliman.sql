UPDATE LeadType
SET [Name] = 'My Elliman'
	,[Description] = 'My Elliman'
	,[Key] = 'my-elliman'
WHERE [Key] = 'my-elliman-users'

UPDATE Configuration_WebsiteLeadTypes
SET [Name] = 'My Elliman'
	,[Key] = 'my-elliman'
WHERE [Key] = 'my-elliman-users'
GO
