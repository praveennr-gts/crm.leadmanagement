SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_GetEL_Representation]
AS
BEGIN
	SELECT [IdRep]
		,[Name]
	FROM [Configuration_EnterListings_Representation] WITH (NOLOCK)
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetEL_Representation
	TO [crm]