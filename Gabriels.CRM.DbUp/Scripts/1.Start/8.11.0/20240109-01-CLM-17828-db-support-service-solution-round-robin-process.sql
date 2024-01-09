IF OBJECT_ID(N'Configuration_SupportService_TicketRouting', N'U') IS NULL
BEGIN
	CREATE TABLE Configuration_SupportService_TicketRouting (
		RoutingUserList VARCHAR(MAX)
		,LastAssignedUser INT
		,DateModified DATETIME
		)
END