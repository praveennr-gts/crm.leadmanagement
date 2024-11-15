SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_GetEL_OpenhouseTime]
AS
BEGIN
	SELECT [IdTime]
		,[Name]
	FROM EL_Specifications_OpenhouseTime WITH (NOLOCK)
	ORDER BY CASE Name
			WHEN 'Time'
				THEN 1
			WHEN 'By appointment only'
				THEN 2
			WHEN 'Custom'
				THEN 3
			ELSE 4
			END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetEL_OpenhouseTime
	TO [crm]