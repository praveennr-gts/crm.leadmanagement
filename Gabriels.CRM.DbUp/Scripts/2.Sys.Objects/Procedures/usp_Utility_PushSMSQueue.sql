SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_PushSMSQueue') IS NOT NULL
	DROP PROCEDURE usp_Utility_PushSMSQueue
GO

CREATE PROCEDURE [dbo].[usp_Utility_PushSMSQueue] @IdAccountGroup INT
	,@IdAccount INT
	,@ToPhoneNumber VARCHAR(50)
	,@Body VARCHAR(MAX)
	,@Attachments VARCHAR(MAX) = NULL
	,@IdContact INT = NULL
	,@IdAppUser INT = NULL
AS
BEGIN
	INSERT INTO [dbo].[Queue_SMS] (
		[IdAccountGroup]
		,[IdAccount]
		,[ToPhoneNumber]
		,[Body]
		,[Attachments]
		,[ProcessStatus]
		,[IdContact]
		,[IdAppUser]
		,[DateCreated]
		)
	VALUES (
		@IdAccountGroup
		,@IdAccount
		,[dbo].[udf_FormatPhoneNumber](@ToPhoneNumber)
		,@Body
		,@Attachments
		,0
		,@IdContact
		,@IdAppUser
		,GETDATE()
		)
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_PushSMSQueue
	TO [crm]