SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SupportService_CreateTicket] @IdAppUser INT
	,@IdProductType INT
	,@IdTicketType INT
	,@Title VARCHAR(200)
	,@Comment VARCHAR(MAX)
	,@AttachedName VARCHAR(200) = NULL
	,@AttachedUrl VARCHAR(500) = NULL
AS
BEGIN
	DECLARE @IdTicket INT
		,@RoutingUserList VARCHAR(MAX)
		,@NewUser INT

	INSERT INTO SupportService_Tickets (
		IdAppUser
		,DateCreated
		,Title
		,IdTicketType
		,IdProductType
		,IdTicketStatusType
		,IdTicketCostType
		)
	SELECT @IdAppUser
		,GETDATE()
		,@Title
		,@IdTicketType
		,@IdProductType
		,0
		,0

	SET @IdTicket = SCOPE_IDENTITY()

	INSERT INTO SupportService_Ticket_Comments (
		IdTicket
		,Comment
		,AttachedName
		,AttachedUrl
		,DateUpdated
		,Author
		)
	SELECT @IdTicket
		,@Comment
		,@AttachedName
		,@AttachedUrl
		,GETDATE()
		,@IdAppUser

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

	IF ISNULL(@IdTicket, '') = ''
	BEGIN
		SELECT - 1
	END
	ELSE
	BEGIN
		SELECT @IdTicket AS IdTicket
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_CreateTicket
	TO [crm]