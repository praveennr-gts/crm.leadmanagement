IF OBJECT_ID('Configuration_DocuSign') IS NULL
	CREATE TABLE dbo.[Configuration_DocuSign] (
		[IdWebsite] INT NOT NULL
		,[LoginUrl] [VARCHAR](500) NULL
		,PRIMARY KEY (IdWebsite)
		)
GO

DELETE FROM Configuration_DocuSign WHERE IdWebsite IN (0, 170)

INSERT INTO dbo.[Configuration_DocuSign] (
	[IdWebsite]
	,[LoginUrl]
	)
VALUES (
	0
	,NULL
	)
	,(
	170
	,'https://account-d.docusign.com/organizations/df89084c-b1b0-4655-9d33-023f5954c276/saml2/login/sp/d3b15c74-ceba-4276-baa1-7a3388079164'
	)
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableDocuSignSSO', 'true')
WHERE IdAccountGroup = 170
	AND IdAccount = 170
GO

