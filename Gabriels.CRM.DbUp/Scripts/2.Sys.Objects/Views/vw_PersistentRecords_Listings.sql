SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_PersistentRecords_Listings') IS NOT NULL
	DROP VIEW [dbo].[vw_PersistentRecords_Listings]
GO


CREATE VIEW [dbo].[vw_PersistentRecords_Listings]
AS

	SELECT
		IdAccountGroup, IdWebsite, IdRecord_Web, [Address], AddrDisplay,
		Price, Agent1Name, Agent1Email
	FROM [ext].[vw_PersistentRecords_Endeca_Listings_History]

GO


