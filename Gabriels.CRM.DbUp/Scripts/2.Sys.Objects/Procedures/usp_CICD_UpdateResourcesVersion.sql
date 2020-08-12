SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CICD_UpdateResourcesVersion') IS NOT NULL
	DROP PROCEDURE usp_CICD_UpdateResourcesVersion
GO

CREATE PROCEDURE [dbo].[usp_CICD_UpdateResourcesVersion]
AS
BEGIN
	UPDATE Configuration_EnvironmentVariable
		SET VariableValue = (SELECT LOWER(NEWID()))
			WHERE VariableName = 'ApplicationResourceVersion'
END
GO
GRANT EXEC
	ON [dbo].[usp_CICD_UpdateResourcesVersion]
	TO [crm]