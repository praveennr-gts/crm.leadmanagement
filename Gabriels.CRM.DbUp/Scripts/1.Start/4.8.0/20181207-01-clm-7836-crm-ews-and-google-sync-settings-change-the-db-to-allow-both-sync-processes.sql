IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'SyncProcessRunningStatus'
		)
	CREATE TABLE [dbo].[SyncProcessRunningStatus] (
		[IdSync] [int] IDENTITY(1, 1) NOT NULL
		,[ProcessType] [int] NULL
		,[ProcessName] [varchar](100) NULL
		,[ProcessStartTime] [datetime] NULL
		,[ProcessEndTime] [datetime] NULL
		,[ProcessStatus] [int] NULL DEFAULT(0)
		)