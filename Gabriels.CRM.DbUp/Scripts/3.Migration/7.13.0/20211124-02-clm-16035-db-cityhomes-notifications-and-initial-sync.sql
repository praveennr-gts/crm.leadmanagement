UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableUiNotification', 'true')
where IdAccountGroup IN(526,170,680) AND IdAccount=0