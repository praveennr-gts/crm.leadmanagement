SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetCustomSMTPConfiguration]
AS
BEGIN
	SELECT IdSMTPConfig ,
			ServiceType,
			DefaultFromEmail,			
			ConnectionString,
			ISNULL(ConfigurationSet,'') AS ConfigurationSet
	FROM dbo.Configuration_CustomSMTP
	WHERE Active = 'Y'
END
GO
GRANT EXEC
	ON [usp_Utility_GetCustomSMTPConfiguration]
	TO CRM