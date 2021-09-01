SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [ext].[vw_Languages]
AS
	SELECT
		IdLanguage
		,LanguageName
		,LanguageLocalName
	FROM [CRM_AffinityData].[facade].[vw_Languages]
GO