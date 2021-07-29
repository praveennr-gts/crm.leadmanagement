SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Configuration_GetTemplateConfigTokens]
AS
BEGIN
	SELECT [Year] = DATEPART(YYYY, GETDATE())
END
GO
GRANT EXEC
	ON [usp_Configuration_GetTemplateConfigTokens]
	TO CRM