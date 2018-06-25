
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetChannels') IS NOT NULL
    DROP PROCEDURE usp_Configuration_GetChannels
GO
Create Procedure [dbo].[usp_Configuration_GetChannels]
As
Begin

Select * from Configuration_Channel

END
GO

GRANT EXEC ON [dbo].usp_Configuration_GetChannels TO [crm]


