SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SupportService_DeleteTicketCommentAttachment] @IdAppUser INT
	,@IdTicket INT
	,@IdComment INT
	,@AttachedUrl VARCHAR(500)
AS
BEGIN
	UPDATE SupportService_Ticket_Comments
	SET AttachedName = NULL
		,AttachedUrl = NULL
	FROM SupportService_Ticket_Comments
	WHERE IdComment = @IdComment
		AND Author = @IdAppUser
		AND IdTicket = @IdTicket
		AND AttachedUrl = @AttachedUrl
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_DeleteTicketCommentAttachment
	TO [crm]