SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Configuration_GetEL_OpenhouseTime] 
AS
BEGIN
	SELECT [IdTime]
	,[Name]
	FROM EL_Specifications_OpenhouseTime WITH (NOLOCK)
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetEL_OpenhouseTime
	TO [crm]