

-- SELECT * FROM [dbo].[Configuration_EnvironmentVariable] WHERE [VariableName] LIKE '%Stripe%'
-- GO

-- Replace old StripePublishableApiKey with split publishable API keys for agent website and property website: StripePublishableApiKeyAgentWebsite & StripePublishableApiKeyPropertyWebsite

DECLARE @OldValue varchar(4000);

IF EXISTS (SELECT [VariableValue] FROM [dbo].[Configuration_EnvironmentVariable] WHERE [VariableName] = 'StripePublishableApiKey')
BEGIN 
	SET @OldValue = (SELECT [VariableValue] FROM [dbo].[Configuration_EnvironmentVariable] WHERE [VariableName] = 'StripePublishableApiKey');

	DELETE FROM [dbo].[Configuration_EnvironmentVariable] WHERE [VariableName] = 'StripePublishableApiKeyAgentWebsite'
	DELETE FROM [dbo].[Configuration_EnvironmentVariable] WHERE [VariableName] = 'StripePublishableApiKeyPropertyWebsite'

	INSERT INTO [dbo].[Configuration_EnvironmentVariable]
           ([VariableName]
           ,[VariableValue])
     VALUES
           ('StripePublishableApiKeyAgentWebsite'
           ,@OldValue)

	INSERT INTO [dbo].[Configuration_EnvironmentVariable]
           ([VariableName]
           ,[VariableValue])
     VALUES
           ('StripePublishableApiKeyPropertyWebsite'
           ,@OldValue)

--	DELETE FROM [dbo].[Configuration_EnvironmentVariable] WHERE [VariableName] = 'StripePublishableApiKey'
END
GO


-- SELECT * FROM [dbo].[Configuration_EnvironmentVariable] WHERE [VariableName] LIKE '%Stripe%'
-- GO

-- Replace old StripeSecretApiKey with split secret API keys for agent website and property website: StripeSecretApiKeyAgentWebsite & StripeSecretApiKeyPropertyWebsite

DECLARE @OldValue varchar(4000);

IF EXISTS (SELECT [VariableValue] FROM [dbo].[Configuration_EnvironmentVariable] WHERE [VariableName] = 'StripeSecretApiKey')
BEGIN 
	SET @OldValue = (SELECT [VariableValue] FROM [dbo].[Configuration_EnvironmentVariable] WHERE [VariableName] = 'StripeSecretApiKey');

	DELETE FROM [dbo].[Configuration_EnvironmentVariable] WHERE [VariableName] = 'StripeSecretApiKeyAgentWebsite'
	DELETE FROM [dbo].[Configuration_EnvironmentVariable] WHERE [VariableName] = 'StripeSecretApiKeyPropertyWebsite'

	INSERT INTO [dbo].[Configuration_EnvironmentVariable]
           ([VariableName]
           ,[VariableValue])
     VALUES
           ('StripeSecretApiKeyAgentWebsite'
           ,@OldValue)

	INSERT INTO [dbo].[Configuration_EnvironmentVariable]
           ([VariableName]
           ,[VariableValue])
     VALUES
           ('StripeSecretApiKeyPropertyWebsite'
           ,@OldValue)

--	DELETE FROM [dbo].[Configuration_EnvironmentVariable] WHERE [VariableName] = 'StripeSecretApiKey'
END
GO

-- SELECT * FROM [dbo].[Configuration_EnvironmentVariable] WHERE [VariableName] LIKE '%Stripe%'
-- GO