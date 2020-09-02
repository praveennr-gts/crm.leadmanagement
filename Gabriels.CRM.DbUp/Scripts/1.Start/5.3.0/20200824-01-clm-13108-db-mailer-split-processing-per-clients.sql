IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Client_QueueEmail_Table'
		)
BEGIN
	CREATE TABLE [dbo].[Configuration_Client_QueueEmail_Table] (
		[IdWebsite] [int] NULL
		,[TableName] [varchar](100) NOT NULL
		,PRIMARY KEY CLUSTERED ([TableName] ASC) WITH (
			PAD_INDEX = OFF
			,STATISTICS_NORECOMPUTE = OFF
			,IGNORE_DUP_KEY = OFF
			,ALLOW_ROW_LOCKS = ON
			,ALLOW_PAGE_LOCKS = ON
			) ON [PRIMARY]
		) ON [PRIMARY]
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Queue_Email_GGSIR'
		)
BEGIN
	CREATE TABLE [dbo].[Queue_Email_GGSIR] (
		[IdEmail] [int] IDENTITY(1, 1) NOT NULL
		,[FromAddress] [varchar](4000) NULL
		,[ReplyToAddress] [varchar](4000) NULL
		,[ToAddress] [varchar](4000) NOT NULL
		,[CCAddress] [varchar](4000) NULL
		,[BCCAddress] [varchar](4000) NULL
		,[Subject] [varchar](200) NOT NULL
		,[Body] [nvarchar](max) NULL
		,[Headers] [varchar](max) NULL
		,[Attachments] [varchar](max) NULL
		,[DateCreated] [datetime] NOT NULL
		,[IdSMTPConfig] [int] NOT NULL
		,[IdCampaignEmail] [int] NULL
		,[CampaignPublicAccessUrl] [varchar](500) NULL
		,[ValidationGuid] [varchar](500) NULL
		,[BodyText] [varchar](max) NULL
		,[PriorityType] [int] NULL
		,[RequiresReview] [bit] NULL
		,[IsPriority] [bit] NULL
		) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

	ALTER TABLE [dbo].[Queue_Email_GGSIR] ADD CONSTRAINT [DF_Queue_Email_GGSIR_CCAddress] DEFAULT('')
	FOR [CCAddress]

	ALTER TABLE [dbo].[Queue_Email_GGSIR] ADD CONSTRAINT [DF_Queue_Email_GGSIR_BCCAddress] DEFAULT('')
	FOR [BCCAddress]

	ALTER TABLE [dbo].[Queue_Email_GGSIR] ADD CONSTRAINT [DF_Queue_Email_GGSIR_Body] DEFAULT('')
	FOR [Body]

	ALTER TABLE [dbo].[Queue_Email_GGSIR] ADD CONSTRAINT [DF_Queue_Email_GGSIR_IdSMTPConfig] DEFAULT((0))
	FOR [IdSMTPConfig]

	ALTER TABLE [dbo].[Queue_Email_GGSIR] ADD CONSTRAINT [DF_Queue_Email_GGSIR_PriorityType] DEFAULT((3))
	FOR [PriorityType]

	ALTER TABLE [dbo].[Queue_Email_GGSIR] ADD CONSTRAINT [DF_Queue_Email_GGSIR_RequiresReview] DEFAULT((0))
	FOR [RequiresReview]

	ALTER TABLE [dbo].[Queue_Email_GGSIR] ADD DEFAULT((0))
	FOR [IsPriority]
END