SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('trg_CRM_AppendChangeToContactChangeLogs_On_Lead_Update') IS NOT NULL
    DROP TRIGGER trg_CRM_AppendChangeToContactChangeLogs_On_Lead_Update
GO

CREATE TRIGGER dbo.trg_CRM_AppendChangeToContactChangeLogs_On_Lead_Update
   ON  dbo.Lead 
   AFTER UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for trigger here
    IF UPDATE (DateLastActive)
	BEGIN
		INSERT INTO ContactChangeLogs(IdContact, [Action], [Source])
		SELECT I.IdContact, 'update', 'Lead.DateLastActive update'
		FROM inserted as I
		WHERE I.IdContact > 0
	END

	
	IF UPDATE (DateAssigned)
	BEGIN
		INSERT INTO ContactChangeLogs(IdContact, [Action], [Source])
		SELECT I.IdContact, 'update', 'Lead.DateAssigned update'
		FROM inserted as I
		WHERE I.IdContact > 0
	END

	
END

GO