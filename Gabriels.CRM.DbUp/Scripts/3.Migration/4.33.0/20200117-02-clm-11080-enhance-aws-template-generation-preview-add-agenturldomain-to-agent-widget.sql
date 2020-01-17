IF NOT EXISTS(Select Top 1 1 FROM EmailTemplateToken WHERE Token = 'AgentUrlDomain')
INSERT INTO EmailTemplateToken(Token, Description) 
VALUES ('AgentUrlDomain','Agent Domain associated with AgentUrl')