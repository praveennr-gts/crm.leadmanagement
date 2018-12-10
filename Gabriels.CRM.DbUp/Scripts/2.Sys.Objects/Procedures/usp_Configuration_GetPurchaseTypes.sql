SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetPurchaseTypes') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetPurchaseTypes
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetPurchaseTypes]

AS
BEGIN

SELECT * FROM dbo.ContactPurchaseType

END
GO


GRANT EXEC
	ON [dbo].usp_Configuration_GetPurchaseTypes
	TO [crm]