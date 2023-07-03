IF OBJECT_ID(N'Task', N'U') IS NULL
BEGIN
	CREATE TABLE [dbo].Task (
		[IdTask] [INT] IDENTITY(1, 1) NOT NULL
		,[Subject] [VARCHAR](500) NULL
		,[Notes] [VARCHAR](MAX) NULL
		,[IdContact] [INT] NULL
		,[IdAppUserContext] [INT] NULL
		,[DueDate] [DATETIME] NULL
		,[IdTaskPriority] [INT] NULL
		,[IdTaskStatus] [INT] NULL
		,[TaskCreatedDate] [DATETIME] NOT NULL
		,[TaskCompletedDate] [DATETIME] NULL
		)
END
GO

IF OBJECT_ID(N'Configuration_TaskStatus', N'U') IS NULL
BEGIN
	CREATE TABLE [dbo].Configuration_TaskStatus (
		[IdTaskStatus] [INT] NOT NULL
		,[Name] [VARCHAR](200) NOT NULL
		)
END
GO

IF OBJECT_ID(N'Configuration_TaskPriority', N'U') IS NULL
BEGIN
	CREATE TABLE [dbo].Configuration_TaskPriority (
		[IdTaskPriority] [INT] NOT NULL
		,[Name] [VARCHAR](200) NOT NULL
		)
END
GO



