SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactsRankByIds') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactsRankByIds
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetContactsRankByIds]
	@IdContacts IntTVP ReadOnly
AS
BEGIN
	SELECT [value] as IdContact, 
	dbo.udf_CRM_GetContactBuyersRank([value], NULL) AS 'Rank'
	FROM @IdContacts
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactsRankByIds
	TO [crm]