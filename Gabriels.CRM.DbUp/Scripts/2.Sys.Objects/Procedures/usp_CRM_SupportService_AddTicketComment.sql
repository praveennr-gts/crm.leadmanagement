SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SupportService_AddTicketComment] @IdAppUser INT
	,@IdTicket INT
	,@Comment VARCHAR(MAX)
	,@AttachedName VARCHAR(200) = NULL
	,@AttachedUrl VARCHAR(500) = NULL
AS
BEGIN
	DECLARE @IdComment INT
		,@IdTicketCompletedStatusType INT
		,@IdTicketReopenedStatusType INT

	SELECT @IdTicketCompletedStatusType = IdTicketStatusType
	FROM Configuration_SupportService_TicketStatusTypes
	WHERE Name = 'Completed'

	SELECT @IdTicketReopenedStatusType = IdTicketStatusType
	FROM Configuration_SupportService_TicketStatusTypes
	WHERE Name = 'Reopened'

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

	SET @IdComment = SCOPE_IDENTITY()

	UPDATE SupportService_Tickets
	SET IdTicketStatusType = @IdTicketReopenedStatusType
		,DateCompleted = NULL
	WHERE IdTicket = @IdTicket
		AND IdTicketStatusType = @IdTicketCompletedStatusType

	IF ISNULL(@IdComment, '') = ''
	BEGIN
		SELECT - 1
	END
	ELSE
	BEGIN
		SELECT @IdComment AS IdComment
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_AddTicketComment
	TO [crm]