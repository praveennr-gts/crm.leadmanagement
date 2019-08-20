Delete from NotificationType where Description in('Xcelerate Connect - Send Link','Xcelerate Connect - Agent Comments','Xcelerate Connect - Lead Comments','Xcelerate Connect - Lead Activity - Change Category / Login')

GO

Delete from EventTemplateAssociation where idnotificationtype in (
Select IdNotificationType From NotificationType where Description in('Xcelerate Connect - Send Link','Xcelerate Connect - Agent Comments','Xcelerate Connect - Lead Comments','Xcelerate Connect - Lead Activity - Change Category / Login'))

GO

Delete from Configuration_EnvironmentVariable where VariableName = 'XcelerateConnectUrl'
