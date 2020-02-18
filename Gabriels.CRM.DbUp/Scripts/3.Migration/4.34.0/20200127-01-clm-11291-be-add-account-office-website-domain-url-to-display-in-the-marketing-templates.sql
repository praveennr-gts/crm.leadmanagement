IF NOT EXISTS(Select Top 1 1 FROM EmailTemplateToken WHERE Token = 'AgentOfficeAccountWebsiteUrl')
INSERT INTO EmailTemplateToken(Token, Description) 
VALUES ('AgentOfficeAccountWebsiteUrl','Agent Office Account Website Url')

GO 

IF NOT EXISTS(Select Top 1 1 FROM EmailTemplateToken WHERE Token = 'AgentOfficeAccountWebsiteUrlDomain')
INSERT INTO EmailTemplateToken(Token, Description) 
VALUES ('AgentOfficeAccountWebsiteUrlDomain','Agent Office Account Website Domain associated with Agents office')
