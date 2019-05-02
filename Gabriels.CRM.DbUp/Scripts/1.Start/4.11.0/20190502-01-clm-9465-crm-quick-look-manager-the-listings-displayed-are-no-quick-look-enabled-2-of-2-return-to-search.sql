IF NOT EXISTS (
		SELECT 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'DailyQuickLook_Listings'
		)
	CREATE TABLE [dbo].[DailyQuickLook_Listings] (
		[DateAdded] [datetime] NULL
		,[IdAccountGroup] [int] NULL
		,[IdAccount] [int] NULL
		,[AddedByIdAppUser] [int] NULL
		,[IdListing] [varchar](50) NULL
		,[IsRemoved] [bit] NULL
		,[DateUpdated] [datetime] NULL
		,[UpdatedByIdAppUser] [int] NULL
		) 