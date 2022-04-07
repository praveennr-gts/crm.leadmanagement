SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Configuration_GetPhoneTypes]
AS
BEGIN
	SELECT *
	FROM Configuration_PhoneTypes
	ORDER BY Name
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetPhoneTypes
	TO [crm]