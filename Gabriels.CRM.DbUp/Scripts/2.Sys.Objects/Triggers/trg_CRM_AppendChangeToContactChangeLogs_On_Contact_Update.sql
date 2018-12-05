SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('trg_CRM_AppendChangeToContactChangeLogs_On_Contact_Update') IS NOT NULL
    DROP TRIGGER trg_CRM_AppendChangeToContactChangeLogs_On_Contact_Update
GO

CREATE TRIGGER dbo.trg_CRM_AppendChangeToContactChangeLogs_On_Contact_Update
   ON  dbo.Contact 
   AFTER UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for trigger here
    IF UPDATE (SubscribedToEmails)
	BEGIN
		INSERT INTO ContactChangeLogs(IdContact, [Action], [Source])
		SELECT I.IdContact, 'update', 'Contact.SubscribedToEmails update'
		FROM inserted as I
	END
	
END

GO