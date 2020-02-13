
--/****** Object:  Index [IDX_Cache_Agent_IdWebsite]    Script Date: 1/29/2020 6:32:02 AM ******/
--DROP INDEX [IDX_Cache_Agent_IdWebsite] ON [dbo].[Cache_Agent]
--GO

--ALTER TABLE Cache_Agent ALTER Column  [IdWebsite] INT NOT NULL
--GO

--SET ANSI_PADDING ON
--GO

--/****** Object:  Index [IDX_Cache_Agent_IdWebsite]    Script Date: 1/29/2020 6:32:02 AM ******/
--CREATE NONCLUSTERED INDEX [IDX_Cache_Agent_IdWebsite] ON [dbo].[Cache_Agent]
--(
--	[IdWebsite] ASC
--)
--INCLUDE ( 	[IdAgent],
--	[AgentNameFirst],
--	[AgentNameLast],
--	[AgentEmail],
--	[AgentPhoto],
--	[AgentPhonePrimary],
--	[AgentPhoneOffice],
--	[AgentPhoneMobile],
--	[AgentUrl],
--	[AgentTitle],
--	[AgentDesignation]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 100) ON [PRIMARY]
--GO

--IF NOT EXISTS(SELECT TOP 1 1
--FROM information_schema.table_constraints  
--WHERE constraint_type = 'PRIMARY KEY'   
--AND table_name = 'Cache_Agent')
--ALTER TABLE Cache_Agent ADD  CONSTRAINT [PK_Cache_Agent] PRIMARY KEY CLUSTERED 
--(
--	[IdWebsite] ASC,
--	[IdAgent] ASC
--)
--GO

--DROP INDEX [IX_Cache_Agent_ContactInfo_IdWebsite] ON [dbo].[Cache_Agent_ContactInfo]
--GO

--ALTER TABLE Cache_Agent_ContactInfo ALTER Column  [IdWebsite] INT NOT NULL

--GO

--SET ANSI_PADDING ON
--GO

--/****** Object:  Index [IX_Cache_Agent_ContactInfo_IdWebsite]    Script Date: 1/29/2020 6:37:35 AM ******/
--CREATE NONCLUSTERED INDEX [IX_Cache_Agent_ContactInfo_IdWebsite] ON [dbo].[Cache_Agent_ContactInfo]
--(
--	[IdWebsite] ASC
--)
--INCLUDE ( 	[AdminGroup],
--	[IdAccount],
--	[IdAccountGroup],
--	[IdAgent],
--	[AgentNameFirst],
--	[AgentNameLast],
--	[AgentEmail],
--	[AgentPhoto],
--	[AgentPhonePrimary],
--	[AgentPhoneOffice],
--	[AgentPhoneMobile],
--	[AgentUrl],
--	[AgentProfile],
--	[AgentTitle],
--	[AgentDesignation],
--	[AccountAddress1],
--	[AccountAddress2],
--	[AccountAddressCity],
--	[AccountAddressState],
--	[AccountAddressZip],
--	[AccountAddressCountry],
--	[PrimaryContactPhone1],
--	[PrimaryContactEmail],
--	[AgentFax],
--	[AgentDecodeSpokenLanguages],
--	[GTSAgentId]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
--GO

--IF NOT EXISTS(SELECT TOP 1 1
--FROM information_schema.table_constraints  
--WHERE constraint_type = 'PRIMARY KEY'   
--AND table_name = 'Cache_Agent_ContactInfo')
--ALTER TABLE Cache_Agent_ContactInfo ADD  CONSTRAINT [PK_Cache_Agent_ContactInfo] PRIMARY KEY CLUSTERED 
--(
--	[IdWebsite] ASC,
--	[IdAgent] ASC
--)
--GO

--ALTER TABLE Calendar_ExternalSync ALTER COLUMN [IdCalendar] INT NOT NULL

--GO

--ALTER TABLE Calendar_ExternalSync ALTER COLUMN [SyncProviderType] INT NOT NULL

--GO

--IF NOT EXISTS(SELECT TOP 1 1
--FROM information_schema.table_constraints  
--WHERE constraint_type = 'PRIMARY KEY'   
--AND table_name = 'Calendar_ExternalSync')
--ALTER TABLE [dbo].[Calendar_ExternalSync] ADD  CONSTRAINT [PK_Calendar_ExternalSync] PRIMARY KEY CLUSTERED 
--(
--	[IdCalendar] ASC,
--	[SyncProviderType] ASC
--)
--GO

--ALTER TABLE Configuration_WebsiteLeadTypes ALTER COLUMN [IdWebsite] INT NOT NULL

--GO

--ALTER TABLE Configuration_WebsiteLeadTypes ALTER COLUMN [IdLeadType] INT NOT NULL

--GO

--IF NOT EXISTS(SELECT TOP 1 1
--FROM information_schema.table_constraints  
--WHERE constraint_type = 'PRIMARY KEY'   
--AND table_name = 'Configuration_WebsiteLeadTypes')
--ALTER TABLE Configuration_WebsiteLeadTypes ADD  CONSTRAINT [PK_Configuration_WebsiteLeadTypes] PRIMARY KEY CLUSTERED 
--(
--	[IdWebsite] ASC,
--	[IdLeadType] ASC
--)
--GO

--IF NOT EXISTS(SELECT TOP 1 1
--FROM information_schema.table_constraints  
--WHERE constraint_type = 'PRIMARY KEY'   
--AND table_name = 'ContactTag')
--ALTER TABLE ContactTag ADD  CONSTRAINT [PK_ContactTag] PRIMARY KEY CLUSTERED 
--(
--	[IdNo] ASC
--)
--GO

--IF NOT EXISTS(SELECT TOP 1 1
--FROM information_schema.table_constraints  
--WHERE constraint_type = 'PRIMARY KEY'   
--AND table_name = 'Deal')
--ALTER TABLE Deal ADD  CONSTRAINT [PK_Deal] PRIMARY KEY CLUSTERED 
--(
--	[IdDeal] ASC
--)
--GO

--IF NOT EXISTS(SELECT TOP 1 1
--FROM information_schema.table_constraints  
--WHERE constraint_type = 'PRIMARY KEY'   
--AND table_name = 'PropertyWebsiteRequest')
--ALTER TABLE PropertyWebsiteRequest ADD  CONSTRAINT [PK_PropertyWebsiteRequest] PRIMARY KEY CLUSTERED 
--(
--	[IdRequest] ASC
--)
--GO

--IF NOT EXISTS(SELECT TOP 1 1
--FROM information_schema.table_constraints  
--WHERE constraint_type = 'PRIMARY KEY'   
--AND table_name = 'Queue_DripEmail')
--ALTER TABLE Queue_DripEmail ADD  CONSTRAINT [PK_Queue_DripEmail] PRIMARY KEY CLUSTERED 
--(
--	[IdDripEmail] ASC
--)
--GO

--IF NOT EXISTS(SELECT TOP 1 1
--FROM information_schema.table_constraints  
--WHERE constraint_type = 'PRIMARY KEY'   
--AND table_name = 'CampaignEmail')
--ALTER TABLE CampaignEmail ADD  CONSTRAINT [PK_CampaignEmail] PRIMARY KEY CLUSTERED 
--(
--	[IdCampaignEmail] ASC
--)
--GO