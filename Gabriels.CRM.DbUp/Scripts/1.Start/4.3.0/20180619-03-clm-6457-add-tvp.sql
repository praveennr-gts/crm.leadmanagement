IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'IntTVP')
CREATE TYPE [dbo].[IntTVP] AS TABLE(
	[Value] [int] NULL
)