UPDATE Configuration_PaymentTypes
SET PaymentType = 'MonthlyAgentWebsite'
WHERE PaymentType = 'AgentWebsite'
GO

UPDATE Configuration_PaymentTypes
SET PaymentType = 'AgentWebsiteCustomDomain'
WHERE PaymentType = 'CustomDomain'
GO

DELETE
FROM Configuration_PaymentTypes
WHERE PaymentType = 'PropertyWebsite'
GO

