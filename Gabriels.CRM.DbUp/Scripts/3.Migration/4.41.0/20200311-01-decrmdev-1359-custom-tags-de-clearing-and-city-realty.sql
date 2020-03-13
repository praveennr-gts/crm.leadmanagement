UPDATE AppUser
SET IdRecord = LOWER(IdRecord)
GO

UPDATE AppUser_Contexts
SET IdAgent = LOWER(IdAgent)
GO

UPDATE Cache_Agent
SET IdAgent = LOWER(IdAgent)
GO

UPDATE Cache_Agent_ContactInfo
SET IdAgent = LOWER(IdAgent)
GO