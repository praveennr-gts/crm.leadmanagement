SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SupportService_GetTicketCommentById] @IdComment INT
AS
BEGIN
	SELECT IdComment
		,IdTicket
		,Comment
		,AttachedName
		,AttachedUrl
		,DateCreated
		,DateUpdated
		,Author
	FROM SupportService_Ticket_Comments
	WHERE IdComment = @IdComment
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_GetTicketCommentById
	TO [crm]