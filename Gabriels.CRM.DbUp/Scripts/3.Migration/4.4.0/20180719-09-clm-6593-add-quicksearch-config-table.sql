IF NOT EXISTS (SELECT
    1
  FROM INFORMATION_SCHEMA.TABLES
  WHERE TABLE_NAME = 'Configuration_QuickSearch')
BEGIN

  CREATE TABLE Configuration_QuickSearch (
    IdWebsite int PRIMARY KEY,
    Json varchar(max)
  )

END