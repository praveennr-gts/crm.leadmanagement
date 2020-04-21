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

