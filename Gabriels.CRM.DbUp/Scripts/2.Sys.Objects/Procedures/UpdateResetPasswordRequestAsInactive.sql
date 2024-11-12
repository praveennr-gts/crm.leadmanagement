SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[UpdateResetPasswordRequestAsInactive]
AS
BEGIN
	UPDATE TokenRequest
	SET Active = 0
	WHERE DATEDIFF(minute, RequestDate, GETDATE()) >= 30
END
GO

GRANT EXEC
	ON [dbo].UpdateResetPasswordRequestAsInactive
	TO [crm]