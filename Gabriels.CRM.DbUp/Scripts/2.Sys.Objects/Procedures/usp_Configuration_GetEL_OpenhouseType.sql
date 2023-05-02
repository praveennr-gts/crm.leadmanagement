SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Configuration_GetEL_OpenhouseType] 
AS
BEGIN
	SELECT [IdOpenhouseType]
	,[Name]
	FROM EL_Specifications_OpenhouseType WITH (NOLOCK)
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetEL_OpenhouseType
	TO [crm]