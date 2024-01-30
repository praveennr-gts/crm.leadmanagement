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

	IF ISNULL(@IdTicket, '') = ''
	BEGIN
		SELECT - 1
	END
	ELSE
	BEGIN
		EXEC [usp_CRM_SupportService_Process_TicketRouting] @IdTicket = @IdTicket

		SELECT @IdTicket AS IdTicket
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_CreateTicket
	TO [crm]