IF NOT EXISTS(Select 1 FROM LeadType WHERE Name='Contact Upload/Added') AND NOT EXISTS(Select 1 FROM LeadType WHERE IdLeadType=70)
Insert Into LeadType(IdLeadType,Name,Description,[Key])
Select 70,'Contact Upload/Added','Contact Upload/Added','contact-upload-added'


GO 

IF NOT EXISTS(Select 1 FROM Configuration_WebsiteLeadTypes Where IdWebsite=170 AND IdLeadType=70)
Insert Into Configuration_WebsiteLeadTypes(IdWebsite,IdLeadType,Name,[Key],Enabled)
Select 170,70,'Contact Upload/Added','contact-upload-added',1

GO

IF NOT EXISTS(Select 1 FROM Configuration_WebsiteLeadTypes Where IdWebsite=526 AND IdLeadType=70)
Insert Into Configuration_WebsiteLeadTypes(IdWebsite,IdLeadType,Name,[Key],Enabled)
Select 526,70,'Contact Upload/Added','contact-upload-added',1

GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Contact_ContactTypes
		WHERE Name='Undefined'
		)
BEGIN

	INSERT INTO Contact_ContactTypes (
		[Name]
		,LeadType
		,[Key]
		)
	SELECT 'Undefined'
		,'Undefined'
		,'Undefined'
END
GO

DECLARE @IdWebsite TABLE (IdWebsite INT)

DECLARE @IdContactType INT

Select @IdContactType = IdContactType
FROM Contact_ContactTypes
		WHERE Name='Undefined'

INSERT INTO @IdWebsite
SELECT DISTINCT IdWebsite
FROM Configuration_Website_ContactTypes

INSERT INTO Configuration_Website_ContactTypes (
	IdWebsite
	,IdContactType
	,Name
	,Enabled
	)
SELECT a.IdWebsite
	,@IdContactType
	,'Undefined'
	,1
FROM @IdWebsite a
LEFT JOIN Configuration_Website_ContactTypes b ON a.IdWebsite = b.IdWebsite
	AND b.IdContactType = @IdContactType
WHERE b.IdWebsite IS NULL

GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableLeadFunctionality', 'true')
where IdAccountGroup NOT IN(526,170)

GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableLeadFunctionality', 'true')
where IdAccountGroup=170 AND IdAccount=82278

GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableLeadFunctionality', 'false')
where IdAccountGroup IN(526,170) AND IdAccount=0

