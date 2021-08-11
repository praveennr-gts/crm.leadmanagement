SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Utility_GetCustomSESConfiguration]
AS
BEGIN
	SELECT IdAccountGroup
		,IdAccount
		,SESAccessKeyConfiguration AS Configuration
	FROM Configuration_CustomSMTP
	WHERE SESAccessKeyConfiguration IS NOT NULL
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetCustomSESConfiguration
	TO [crm]