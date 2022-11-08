SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Configuration_GetEL_Languages] 
AS
BEGIN
	SELECT
		IdLanguage
	,LanguageName
	,LanguageLocalName
	FROM [crm].[Languages];
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetEL_Languages
	TO [crm]