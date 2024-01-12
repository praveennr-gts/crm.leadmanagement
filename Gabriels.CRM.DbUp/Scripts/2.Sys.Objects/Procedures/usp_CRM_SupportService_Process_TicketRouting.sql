SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SupportService_Process_TicketRouting] @IdTicket INT
AS
BEGIN
	DECLARE @RoutingUserList VARCHAR(MAX)
		,@NewUser INT

	SELECT @RoutingUserList = RoutingUserList
	FROM Configuration_SupportService_TicketRouting

	SELECT @NewUser = Value
	FROM dbo.Split(@RoutingUserList, ',')
	WHERE Id = 1

	UPDATE SupportService_Tickets
	SET GTSAssignee = @NewUser
	WHERE IdTicket = @IdTicket

	SET @RoutingUserList = RIGHT(REPLACE(@RoutingUserList, @NewUser, ''), LEN(@RoutingUserList) - 1)
	SET @RoutingUserList = RIGHT(@RoutingUserList, LEN(@RoutingUserList) - 1) + ',' + CAST(@NewUser AS VARCHAR)

	UPDATE Configuration_SupportService_TicketRouting
	SET RoutingUserList = @RoutingUserList
		,LastAssignedUser = @NewUser
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_Process_TicketRouting
	TO [crm]