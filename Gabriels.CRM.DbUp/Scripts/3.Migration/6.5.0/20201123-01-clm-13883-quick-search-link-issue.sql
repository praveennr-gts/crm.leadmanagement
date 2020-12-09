UPDATE Configuration_QuickSearch SET JSON = REPLACE(JSON, '\/', '/')
UPDATE Configuration_QuickSearch SET JSON = REPLACE(JSON, '/templatemanager/general', '/templatedetail/{0}')
