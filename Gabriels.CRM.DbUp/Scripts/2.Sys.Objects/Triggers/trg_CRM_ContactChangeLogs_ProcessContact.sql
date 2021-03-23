SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER TRIGGER dbo.trg_CRM_ContactChangeLogs_ProcessContact ON dbo.ContactChangeLogs
AFTER INSERT, UPDATE
AS
BEGIN
	
	SET NOCOUNT ON;

	DECLARE @IdContactChangeLog INT
	DECLARE @IdContact INT
	DECLARE @Action VARCHAR(50)

	DECLARE ContactCursor CURSOR 
							READ_ONLY 
							LOCAL 
							--STATIC 
							FORWARD_ONLY
	FOR
	SELECT IdContactChangeLog, IdContact, [Action]
	FROM inserted
	WHERE IsProcessed = 0

	OPEN ContactCursor

	FETCH NEXT
	FROM ContactCursor
	INTO @IdContactChangeLog, @IdContact, @Action

	WHILE @@FETCH_STATUS = 0
	BEGIN
		EXEC usp_CRM_ElasticSearch_SyncContact @IdContactChangeLog, @IdContact, @Action

		FETCH NEXT
		FROM ContactCursor
		INTO @IdContactChangeLog, @IdContact, @Action
	END

	CLOSE ContactCursor

	DEALLOCATE ContactCursor
END
GO

