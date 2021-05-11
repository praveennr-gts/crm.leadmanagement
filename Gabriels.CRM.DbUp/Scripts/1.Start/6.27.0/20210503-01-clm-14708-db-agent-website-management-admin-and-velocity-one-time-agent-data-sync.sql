IF OBJECT_ID(N'Cache_Agent', N'U') IS NOT NULL
BEGIN
	ALTER TABLE Cache_Agent ADD AgentLogo NVARCHAR(600)
		,AgentAddress1 NVARCHAR(300)
		,AgentAddress2 NVARCHAR(300)
		,AgentAddressZip NVARCHAR(24)
		,AgentAddressNeighborhood NVARCHAR(400)
		,AgentPhoneHome NVARCHAR(100)
END
GO

IF OBJECT_ID(N'InternalProcessing_Cache_Agent', N'U') IS NOT NULL
BEGIN
	ALTER TABLE InternalProcessing_Cache_Agent ADD AgentLogo NVARCHAR(600)
		,AgentAddress1 NVARCHAR(300)
		,AgentAddress2 NVARCHAR(300)
		,AgentAddressZip NVARCHAR(24)
		,AgentAddressNeighborhood NVARCHAR(400)
		,AgentPhoneHome NVARCHAR(100)
END
GO

IF OBJECT_ID(N'InternalProcessing_Agent_ContactInfo', N'U') IS NOT NULL
BEGIN
	ALTER TABLE InternalProcessing_Agent_ContactInfo ADD AgentLogo NVARCHAR(600)
		,AgentPhoneHome NVARCHAR(100)
		,VimeoUrl VARCHAR(500)
		,PinterestUrl VARCHAR(500)
END
GO

IF OBJECT_ID(N'InternalProcessing_Agent_ContactInfo', N'U') IS NOT NULL
BEGIN
	ALTER TABLE Cache_Agent_ContactInfo ADD AgentLogo NVARCHAR(600)
		,AgentPhoneHome NVARCHAR(100)
		,VimeoUrl VARCHAR(500)
		,PinterestUrl VARCHAR(500)
END
GO
