SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetEnvironmentVariable') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetEnvironmentVariable
GO

CREATE  PROCEDURE [dbo].[usp_CRM_GetEnvironmentVariable]
	@VariableName VARCHAR(500)
AS
BEGIN
	SELECT VariableValue
	FROM dbo.Configuration_EnvironmentVariable
	WHERE VariableName = @VariableName
END

GO

GRANT EXEC 
		ON [dbo].usp_CRM_GetEnvironmentVariable 
		TO [crm]