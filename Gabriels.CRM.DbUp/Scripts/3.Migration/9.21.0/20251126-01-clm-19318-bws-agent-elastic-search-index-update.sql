ALTER TABLE Configuration_ElasticSearch
ALTER COLUMN Alias_Agents [varchar](max)
GO

UPDATE Configuration_ElasticSearch
SET Alias_Agents = REPLACE(Alias_Listings, 'listings', 'agents')
WHERE idwebsite >= 5000