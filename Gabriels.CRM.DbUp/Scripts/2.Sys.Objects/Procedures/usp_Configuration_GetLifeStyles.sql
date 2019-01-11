SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetLifeStyles') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetLifeStyles
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetLifeStyles]
AS
BEGIN
	SELECT *
	FROM Configuration_LifeStyle
	ORDER BY Name
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetLifeStyles
	TO [crm]