SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER TRIGGER [dbo].[trg_CRM_ContactChangeLogs_ContactDateModifiedUpdate] ON [dbo].[ContactChangeLogs]
AFTER INSERT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Contacts TABLE (IdContact INT)

	INSERT INTO @Contacts
	SELECT IdContact
	FROM inserted
	WHERE IsProcessed = 0

	UPDATE A
	SET A.DateModified = GETDATE()
	FROM Contact A
	INNER JOIN @Contacts B ON A.IdContact = B.IdContact
END
GO

sp_settriggerorder @triggername = 'trg_CRM_ContactChangeLogs_ContactDateModifiedUpdate'
	,@order = 'FIRST'
	,@stmttype = 'INSERT'
GO

