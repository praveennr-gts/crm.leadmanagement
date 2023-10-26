SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_SupportService_GetProductTypes] @IdAppUser INT = 0
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_SupportService_ProductTypes
			WHERE IdAppUser = @IdAppUser
			)
	BEGIN
		SELECT IdProductType AS Id
			,Name AS [Value]
		FROM Configuration_SupportService_ProductTypes
		WHERE IdAppUser = @IdAppUser
	END
	ELSE
	BEGIN
		SELECT IdProductType AS Id
			,Name AS [Value]
		FROM Configuration_SupportService_ProductTypes
		WHERE IdAppUser = 0
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_SupportService_GetProductTypes
	TO [crm]