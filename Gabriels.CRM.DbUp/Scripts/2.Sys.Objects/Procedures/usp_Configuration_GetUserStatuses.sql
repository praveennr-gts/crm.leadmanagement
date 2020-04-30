SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetUserStatuses') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetUserStatuses
GO

CREATE PROCEDURE usp_Configuration_GetUserStatuses
AS
BEGIN
	SELECT *
	FROM Configuration_UserStatus
END


GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetUserStatuses
	TO [crm]