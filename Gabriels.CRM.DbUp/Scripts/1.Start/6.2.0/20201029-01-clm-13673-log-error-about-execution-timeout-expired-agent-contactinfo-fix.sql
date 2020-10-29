SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS(SELECT 1 FROM sys.objects WHERE name = 'InternalProcessing_Agent_ContactInfo')
BEGIN

	CREATE TABLE [dbo].[InternalProcessing_Agent_ContactInfo](
		[AdminGroup] [varchar](50) NULL,
		[IdAccount] [int] NOT NULL,
		[IdAccountGroup] [int] NOT NULL,
		[IdWebsite] [int] NOT NULL,
		[IdAgent] [varchar](50) NOT NULL,
		[AgentNameFirst] [varchar](50) NULL,
		[AgentNameLast] [varchar](50) NULL,
		[AgentEmail] [varchar](150) NULL,
		[AgentPhoto] [varchar](300) NULL,
		[AgentPhonePrimary] [varchar](100) NULL,
		[AgentPhoneOffice] [varchar](100) NULL,
		[AgentPhoneMobile] [varchar](100) NULL,
		[AgentUrl] [varchar](500) NULL,
		[AgentProfile] [varchar](max) NULL,
		[AgentTitle] [varchar](200) NULL,
		[AgentDesignation] [varchar](max) NULL,
		[AccountAddress1] [nvarchar](300) NULL,
		[AccountAddress2] [nvarchar](300) NULL,
		[AccountAddressCity] [nvarchar](300) NULL,
		[AccountAddressState] [nvarchar](100) NULL,
		[AccountAddressZip] [nvarchar](24) NULL,
		[AccountAddressCountry] [nvarchar](100) NULL,
		[PrimaryContactPhone1] [nvarchar](50) NULL,
		[PrimaryContactEmail] [nvarchar](300) NULL,
		[AgentFax] [varchar](100) NULL,
		[AgentDecodeSpokenLanguages] [varchar](500) NULL,
		[GTSAgentId] [varchar](100) NULL,
		[FacebookUrl] [varchar](500) NULL,
		[TwitterUrl] [varchar](500) NULL,
		[InstagramUrl] [varchar](500) NULL,
		[LinkedInUrl] [varchar](500) NULL,
		[YoutubeUrl] [varchar](500) NULL,
		[AccountHierarchy] [nvarchar](400) NULL,
		[TeamName] [varchar](500) NULL,
	 CONSTRAINT [PK_InternalProcessing_Agent_ContactInfo] PRIMARY KEY CLUSTERED 
	(
		[IdWebsite] ASC,
		[IdAgent] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
	) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

END
GO