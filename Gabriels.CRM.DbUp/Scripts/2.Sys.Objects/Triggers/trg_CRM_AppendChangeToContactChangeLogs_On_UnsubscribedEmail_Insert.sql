SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('trg_CRM_AppendChangeToContactChangeLogs_On_UnsubscribedEmail_Insert') IS NOT NULL
    DROP TRIGGER trg_CRM_AppendChangeToContactChangeLogs_On_UnsubscribedEmail_Insert
GO

CREATE TRIGGER dbo.trg_CRM_AppendChangeToContactChangeLogs_On_UnsubscribedEmail_Insert
   ON  dbo.Configuration_UnsubscribedEmails 
   AFTER INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for trigger here
    INSERT INTO ContactChangeLogs(IdContact, [Action], [Source])
	SELECT DISTINCT C.IdContact, 'update', 'Configuration_UnsubscribedEmails record insert'
	FROM inserted as I INNER JOIN ContactEmails CE ON I.Email = CE.Email
		INNER JOIN Contact C ON CE.IdContact = C.IdContact
		INNER JOIN Cache_ParentAccounts CPA ON CPA.IdAccountGroup = C.IdAccountGroup AND CPA.IdAccount = C.IdAccount
	WHERE CPA.IdWebsite = I.IdWebsite

END

GO