SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Configuration_GetEL_FinancialTimePeriod] 
AS
BEGIN
	SELECT [IdTimePeriod]
	,[Name]
	FROM EL_Specifications_FinancialTimePeriod WITH (NOLOCK)
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetEL_FinancialTimePeriod
	TO [crm]