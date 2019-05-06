SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('trg_CRM_Queue_Email_SendEmailToRedis') IS NOT NULL
	DROP TRIGGER trg_CRM_Queue_Email_SendEmailToRedis
GO

CREATE TRIGGER dbo.trg_CRM_Queue_Email_SendEmailToRedis ON dbo.Queue_Email
AFTER INSERT, UPDATE
AS
BEGIN
	
	RETURN;

	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @IdEmail INT
	DECLARE @RequiresReview BIT

	DECLARE EmailCursor CURSOR 
							READ_ONLY 
							LOCAL 
							--STATIC 
							FORWARD_ONLY
	FOR
	SELECT IdEmail
		,RequiresReview
	FROM inserted

	OPEN EmailCursor

	FETCH NEXT
	FROM EmailCursor
	INTO @IdEmail
		,@RequiresReview

	WHILE @@FETCH_STATUS = 0
	BEGIN
		IF(ISNULL(@RequiresReview, 0) = 0)
			EXEC usp_CRM_Redis_AddEmail @IdEmail

		FETCH NEXT
		FROM EmailCursor
		INTO @IdEmail
			,@RequiresReview
	END

	CLOSE EmailCursor

	DEALLOCATE EmailCursor
END
GO

