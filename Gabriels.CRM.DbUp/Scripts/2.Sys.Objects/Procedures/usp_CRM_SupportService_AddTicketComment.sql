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
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_AddTicketComment
	TO [crm]