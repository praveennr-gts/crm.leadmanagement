IF OBJECT_ID('Queue_Email_ListSIR') IS NULL
BEGIN

CREATE TABLE [dbo].[Queue_Email_ListSIR](
	[IdEmail] [int] IDENTITY(1,1) NOT NULL,
	[FromAddress] [varchar](4000) NULL,
	[ReplyToAddress] [varchar](4000) NULL,
	[ToAddress] [varchar](4000) NOT NULL,
	[CCAddress] [varchar](4000) NULL,
	[BCCAddress] [varchar](4000) NULL,
	[Subject] [varchar](200) NOT NULL,
	[Body] [nvarchar](max) NULL,
	[Headers] [varchar](max) NULL,
	[Attachments] [varchar](max) NULL,
	[DateCreated] [datetime] NOT NULL,
	[IdSMTPConfig] [int] NOT NULL,
	[IdCampaignEmail] [int] NULL,
	[CampaignPublicAccessUrl] [varchar](500) NULL,
	[ValidationGuid] [varchar](500) NULL,
	[BodyText] [varchar](max) NULL,
	[PriorityType] [int] NULL,
	[RequiresReview] [bit] NULL,
	[IsPriority] [bit] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]


ALTER TABLE [dbo].[Queue_Email_ListSIR] ADD  CONSTRAINT [DF_Queue_Email_ListSIR_CCAddress]  DEFAULT ('') FOR [CCAddress]


ALTER TABLE [dbo].[Queue_Email_ListSIR] ADD  CONSTRAINT [DF_Queue_Email_ListSIR_BCCAddress]  DEFAULT ('') FOR [BCCAddress]


ALTER TABLE [dbo].[Queue_Email_ListSIR] ADD  CONSTRAINT [DF_Queue_Email_ListSIR_Body]  DEFAULT ('') FOR [Body]


ALTER TABLE [dbo].[Queue_Email_ListSIR] ADD  CONSTRAINT [DF_Queue_Email_ListSIR_IdSMTPConfig]  DEFAULT ((0)) FOR [IdSMTPConfig]


ALTER TABLE [dbo].[Queue_Email_ListSIR] ADD  CONSTRAINT [DF_Queue_Email_ListSIR_PriorityType]  DEFAULT ((3)) FOR [PriorityType]


ALTER TABLE [dbo].[Queue_Email_ListSIR] ADD  CONSTRAINT [DF_Queue_Email_ListSIR_RequiresReview]  DEFAULT ((0)) FOR [RequiresReview]


ALTER TABLE [dbo].[Queue_Email_ListSIR] ADD  DEFAULT ((0)) FOR [IsPriority]

END


