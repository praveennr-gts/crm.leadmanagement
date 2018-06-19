
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetLifeStyles') IS NOT NULL
    DROP PROCEDURE usp_Configuration_GetLifeStyles
GO
Create Procedure [dbo].[usp_Configuration_GetLifeStyles]
As
Begin

Select * from Configuration_LifeStyle

END
GO

GRANT EXEC ON [dbo].usp_Configuration_GetLifeStyles TO [crm]
