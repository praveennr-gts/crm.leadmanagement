SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Configuration_GetEL_PhoneType] 
AS
BEGIN
	SELECT [IdPhoneType]
	,[Name]
	FROM EL_Specifications_PhoneType WITH (NOLOCK)
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetEL_PhoneType
	TO [crm]