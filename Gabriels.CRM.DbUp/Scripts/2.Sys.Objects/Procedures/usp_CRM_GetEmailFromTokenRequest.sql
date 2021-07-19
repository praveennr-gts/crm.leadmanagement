SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetEmailFromTokenRequest] @Token NVARCHAR(500)
AS
BEGIN
	SELECT ISNULL(Email, '') AS Email
	FROM TokenRequest
	WHERE Token = @Token
		AND Active = 1
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_GetEmailFromTokenRequest]
	TO [crm]
GO

