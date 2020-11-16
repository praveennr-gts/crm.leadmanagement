SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_UpdateMessageStatus') IS NOT NULL
BEGIN
	DROP PROCEDURE usp_Utility_UpdateMessageStatus
END

GO

CREATE PROCEDURE [dbo].[usp_Utility_UpdateMessageStatus] @IdMessage INT
	,@ProcessStatus INT = 1
	,@ProcessCount INT = 0
AS
BEGIN
	UPDATE dbo.Queue_Message
	SET ProcessStatus = @ProcessStatus
	WHERE IdMessage = @IdMessage

	INSERT INTO dbo.Log_MessageCenter (
		IdAccountGroup
		,IdAccount
		,FromIdAgent
		,ToIdAgent
		,Body
		,MessageVia
		,DateCreated
		)
	SELECT b.IdAccountGroup
		,b.IdAccount
		,''
		,a.IdAgents
		,a.Body
		,a.MessageVia
		,GETDATE()
	FROM dbo.Queue_Message a
	INNER JOIN dbo.vw_AppUser_AppUserContexts b ON a.AuthenticationToken = b.AuthenticationToken
	WHERE IdMessage = @IdMessage
		AND DefaultContext = 1
END
GO

GRANT EXEC
	ON [usp_Utility_UpdateMessageStatus]
	TO [crm]