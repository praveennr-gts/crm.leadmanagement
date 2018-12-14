IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'PropertyWebsiteServiceURL'
		)
	ALTER TABLE Configuration_Website_Settings ADD PropertyWebsiteServiceURL VARCHAR(500)
GO


IF EXISTS(select * from Configuration_EnvironmentVariable where VariableName='CRMEnvironment' AND VariableValue='Production')
Begin

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13001/GeneratePropertyWebsite'
Where IdWebsite=288


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.5.50:13001/GeneratePropertyWebsite'
Where IdWebsite=493


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13002/GeneratePropertyWebsite'
Where IdWebsite=328


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13003/GeneratePropertyWebsite'
Where IdWebsite=401


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13004/GeneratePropertyWebsite'
Where IdWebsite=499


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13005/GeneratePropertyWebsite'
Where IdWebsite=514


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13006/GeneratePropertyWebsite'
Where IdWebsite=391


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13007/GeneratePropertyWebsite'
Where IdWebsite=338


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13008/GeneratePropertyWebsite'
Where IdWebsite=530


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13009/GeneratePropertyWebsite'
Where IdWebsite=242


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13010/GeneratePropertyWebsite'
Where IdWebsite=222



Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13011/GeneratePropertyWebsite'
Where IdWebsite=510


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13012/GeneratePropertyWebsite'
Where IdWebsite=478


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13013/GeneratePropertyWebsite'
Where IdWebsite=274


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13014/GeneratePropertyWebsite'
Where IdWebsite=452


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13016/GeneratePropertyWebsite'
Where IdWebsite=345


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13017/GeneratePropertyWebsite'
Where IdWebsite=479


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13100/GeneratePropertyWebsite'
Where IdWebsite=449


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13018/GeneratePropertyWebsite'
Where IdWebsite=529


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13019/GeneratePropertyWebsite'
Where IdWebsite=346


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13020/GeneratePropertyWebsite'
Where IdWebsite=258


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13001/GeneratePropertyWebsite'
Where IdWebsite=398


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13001/GeneratePropertyWebsite'
Where IdWebsite=395


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13001/GeneratePropertyWebsite'
Where IdWebsite=561


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13021/GeneratePropertyWebsite'
Where IdWebsite=558


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13022/GeneratePropertyWebsite'
Where IdWebsite=279


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13023/GeneratePropertyWebsite'
Where IdWebsite=397


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13024/GeneratePropertyWebsite'
Where IdWebsite=524


Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13025/GeneratePropertyWebsite'
Where IdWebsite=536


	Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13026/GeneratePropertyWebsite'
Where IdWebsite=581

END

GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'PropertyWebsiteRequest'
			AND COLUMN_NAME = 'ListingAddress'
		)
	ALTER TABLE PropertyWebsiteRequest ADD ListingAddress VARCHAR(500)
GO

IF EXISTS(select * from Configuration_EnvironmentVariable where VariableName='CRMEnvironment' AND Variablevalue='Development')
Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.5.50:13001/GeneratePropertyWebsite'




