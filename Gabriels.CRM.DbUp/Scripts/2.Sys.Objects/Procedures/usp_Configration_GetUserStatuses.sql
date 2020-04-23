SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configration_GetUserStatuses') IS NOT NULL
	DROP PROCEDURE usp_Configration_GetUserStatuses
GO

CREATE PROCEDURE usp_Configration_GetUserStatuses
AS
BEGIN
	SELECT *
	FROM Configuration_UserStatus
END


GO

GRANT EXEC
	ON [dbo].usp_Configration_GetUserStatuses
	TO [crm]