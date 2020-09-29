SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetRSVPEventRecipientsById') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetRSVPEventRecipientsById
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetRSVPEventRecipientsById]
	@IdRSVPEvent INT
AS
BEGIN

	SELECT DISTINCT 
		b.AgentNameFirst + ' ' + b.AgentNameLast AS Name
	FROM dbo.CalendarEvent a
		INNER JOIN dbo.vw_AppUser_AppUserContexts c 
			ON a.IdAppUser = c.IdAppUser
			AND c.ActiveContext = 1
		LEFT JOIN dbo.Cache_Agent b 
			ON c.IdAccountGroup = b.IdAccountGroup 
			AND c.IdAgent = b.IdAgent
	WHERE IdRSVPEvent = @IdRSVPEvent 
		AND a.IdEventStatus >= 0
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetRSVPEventRecipientsById
	TO [crm]