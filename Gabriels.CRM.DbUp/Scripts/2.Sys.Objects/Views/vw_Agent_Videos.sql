SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [dbo].[vw_Agent_Videos]
AS
SELECT c.LanguageLocalName AS LANGUAGE
	,b.Description AS Title
	,a.PosterURL AS PreviewImage
	,a.VideoURL AS VideoURL
	,a.id AS VideoId
	,a.IdAccountgroup
	,a.IdAgent
	,b.IdLanguage
FROM [ext].[vw_CityHomes_Agents_Videos] a
LEFT JOIN [ext].[vw_CityHomes_Agents_Videos_LangTran] b ON a.Id = b.IdVideo
LEFT JOIN [ext].[vw_Languages] C ON b.IdLanguage = c.IdLanguage

UNION

SELECT c.LanguageLocalName AS LANGUAGE
	,b.Description AS Title
	,a.PosterURL AS PreviewImage
	,a.VideoURL AS VideoURL
	,a.id AS VideoId
	,a.IdAccountgroup
	,a.IdAgent
	,b.IdLanguage
FROM [ext].[vw_IndBrokersG2_Agents_Videos] a
LEFT JOIN [ext].[vw_IndBrokersG2_Agents_Videos_LangTran] b ON a.Id = b.IdVideo
LEFT JOIN [ext].[vw_Languages] C ON b.IdLanguage = c.IdLanguage

UNION

SELECT c.LanguageLocalName AS LANGUAGE
	,b.Description AS Title
	,a.PosterURL AS PreviewImage
	,a.VideoURL AS VideoURL
	,a.id AS VideoId
	,a.IdAccountgroup
	,a.IdAgent
	,b.IdLanguage
FROM [ext].[vw_CIRE_Agents_Videos] a
LEFT JOIN [ext].[vw_CIRE_Agents_Videos_LangTran] b ON a.Id = b.IdVideo
LEFT JOIN [ext].[vw_Languages] C ON b.IdLanguage = c.IdLanguage

UNION

SELECT c.LanguageLocalName AS LANGUAGE
	,b.Description AS Title
	,a.PosterURL AS PreviewImage
	,a.VideoURL AS VideoURL
	,a.id AS VideoId
	,a.IdAccountgroup
	,a.IdAgent
	,b.IdLanguage
FROM [ext].[vw_IndBrokers_Agents_Videos] a
LEFT JOIN [ext].[vw_IndBrokers_Agents_Videos_LangTran] b ON a.Id = b.IdVideo
LEFT JOIN [ext].[vw_Languages] C ON b.IdLanguage = c.IdLanguage

UNION

SELECT c.LanguageLocalName AS LANGUAGE
	,b.Description AS Title
	,a.PosterURL AS PreviewImage
	,a.VideoURL AS VideoURL
	,a.id AS VideoId
	,a.IdAccountgroup
	,a.IdAgent
	,b.IdLanguage
FROM [ext].[vw_SIRAffG1_Agents_Videos] a
LEFT JOIN [ext].[vw_SIRAffG1_Agents_Videos_LangTran] b ON a.Id = b.IdVideo
LEFT JOIN [ext].[vw_Languages] C ON b.IdLanguage = c.IdLanguage

UNION

SELECT c.LanguageLocalName AS LANGUAGE
	,b.Description AS Title
	,a.PosterURL AS PreviewImage
	,a.VideoURL AS VideoURL
	,a.id AS VideoId
	,a.IdAccountgroup
	,a.IdAgent
	,b.IdLanguage
FROM [ext].[vw_SIR_Agents_Videos] a
LEFT JOIN [ext].[vw_SIR_Agents_Videos_LangTran] b ON a.Id = b.IdVideo
LEFT JOIN [ext].[vw_Languages] C ON b.IdLanguage = c.IdLanguage
GO

