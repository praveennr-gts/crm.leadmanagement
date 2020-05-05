SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetBuyerTypes') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetBuyerTypes
GO

CREATE PROCEDURE usp_Configuration_GetBuyerTypes 
@IdWebsite INT

As
Begin

IF EXISTS (Select Top 1 1 FROM Configuration_BuyerTypes WHERE IdWebsite=@IdWebsite)
Select Id
FROM Configuration_BuyerTypes
Where IdWebsite=@IdWebsite

ELSE

Select Id
FROM Configuration_BuyerTypes
Where IdWebsite=0

END

GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetBuyerTypes
	TO [crm]