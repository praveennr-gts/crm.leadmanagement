IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ActivityTypeQuestionAnswerTVP')
CREATE TYPE [dbo].[ActivityTypeQuestionAnswerTVP] AS TABLE(
	[IdActivityTypeQuestion] [int] NULL,
	[Answer] [varchar](MAX) NULL
)
GO