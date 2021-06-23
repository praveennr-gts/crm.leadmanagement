SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_GetRegisterUserCities]
AS
BEGIN
	SELECT *
	FROM RegistrationCities
	ORDER BY DisplayName
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetRegisterUserCities
	TO [crm]