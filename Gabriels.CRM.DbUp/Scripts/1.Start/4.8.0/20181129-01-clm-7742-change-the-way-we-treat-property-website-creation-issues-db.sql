IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'PropertyWebsiteServiceURL'
		)
	ALTER TABLE Configuration_Website_Settings ADD PropertyWebsiteServiceURL VARCHAR(500)
GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13001/GeneratePropertyWebsite'
Where IdWebsite=288

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.5.50:13001/GeneratePropertyWebsite'
Where IdWebsite=493

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13002/GeneratePropertyWebsite'
Where IdWebsite=328

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13003/GeneratePropertyWebsite'
Where IdWebsite=401

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13004/GeneratePropertyWebsite'
Where IdWebsite=499

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13005/GeneratePropertyWebsite'
Where IdWebsite=514

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13006/GeneratePropertyWebsite'
Where IdWebsite=391

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13007/GeneratePropertyWebsite'
Where IdWebsite=338

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13008/GeneratePropertyWebsite'
Where IdWebsite=530

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13009/GeneratePropertyWebsite'
Where IdWebsite=242

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13010/GeneratePropertyWebsite'
Where IdWebsite=222

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13011/GeneratePropertyWebsite'
Where IdWebsite=510

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13012/GeneratePropertyWebsite'
Where IdWebsite=478

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13013/GeneratePropertyWebsite'
Where IdWebsite=274

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13014/GeneratePropertyWebsite'
Where IdWebsite=452

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13016/GeneratePropertyWebsite'
Where IdWebsite=345

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13017/GeneratePropertyWebsite'
Where IdWebsite=479

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13100/GeneratePropertyWebsite'
Where IdWebsite=449

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13018/GeneratePropertyWebsite'
Where IdWebsite=529

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13019/GeneratePropertyWebsite'
Where IdWebsite=346

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13020/GeneratePropertyWebsite'
Where IdWebsite=258

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13001/GeneratePropertyWebsite'
Where IdWebsite=398

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13001/GeneratePropertyWebsite'
Where IdWebsite=395

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13001/GeneratePropertyWebsite'
Where IdWebsite=561

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13021/GeneratePropertyWebsite'
Where IdWebsite=558

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13022/GeneratePropertyWebsite'
Where IdWebsite=279

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13023/GeneratePropertyWebsite'
Where IdWebsite=397

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13024/GeneratePropertyWebsite'
Where IdWebsite=524

GO

Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13025/GeneratePropertyWebsite'
Where IdWebsite=536

GO

	Update Configuration_Website_Settings
SET PropertyWebsiteServiceURL='http://172.20.2.113:13026/GeneratePropertyWebsite'
Where IdWebsite=581

GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'PropertyWebsiteRequest'
			AND COLUMN_NAME = 'ListingAddress'
		)
	ALTER TABLE PropertyWebsiteRequest ADD ListingAddress VARCHAR(500)
GO

