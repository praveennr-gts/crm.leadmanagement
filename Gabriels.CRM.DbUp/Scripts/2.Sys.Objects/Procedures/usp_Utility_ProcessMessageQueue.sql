SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ProcessMessageQueue') IS NOT NULL
	DROP PROCEDURE usp_Utility_ProcessMessageQueue
GO

CREATE PROCEDURE [dbo].[usp_Utility_ProcessMessageQueue]
AS
BEGIN
	SELECT IdMessage
		,b.IdAccount
		,b.IdAccountGroup
		,b.FirstName
		,b.LastName
		,a.AuthenticationToken
		,a.IdAgents
		,a.Body
		,a.MessageVia
		,a.ProcessStatus
		,a.DateCreated
	FROM dbo.Queue_Message a
	INNER JOIN dbo.vw_AppUser_AppUserContexts b ON a.AuthenticationToken = b.AuthenticationToken
	WHERE a.ProcessStatus = 0
		AND b.Active = 'Y'
		AND 1= CASE WHEN b.ActiveContext = 1 THEN 1
		ELSE b.DefaultContext END
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessMessageQueue
	TO [crm]