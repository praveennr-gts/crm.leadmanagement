SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetChannels') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetChannels
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetChannels]
AS
BEGIN
	SELECT *
	FROM Configuration_Channel
	ORDER BY Name
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetChannels
	TO [crm]