IF NOT EXISTS(Select 1 FROM EmailTemplateToken WHERE Token='AgentPhoneBroker')
Insert Into EmailTemplateToken(Token,Description)
Select 'AgentPhoneBroker','Agent Phone Broker' 