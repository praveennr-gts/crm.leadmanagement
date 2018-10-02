SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('ext.vw_DE_Endeca_ListingsAgents') IS NOT NULL
	DROP VIEW [ext].[vw_DE_Endeca_ListingsAgents]
GO

CREATE VIEW [ext].[vw_DE_Endeca_ListingsAgents]
AS

	SELECT
		IdListing_Web,
		FieldName,
		Value
	FROM [$DEEndecaServer$].[$DEEndecaDBName$].dbo.Endeca_ListingsAgents


GO
