SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('udf_CRM_GetAccountHierarchy') IS NOT NULL
	DROP FUNCTION udf_CRM_GetAccountHierarchy
GO

-- =============================================
CREATE FUNCTION [dbo].[udf_CRM_GetAccountHierarchy] (
	@IdAccountGroup INT
	,@IdAccount INT
	)
RETURNS VARCHAR(200)
AS
BEGIN
	DECLARE @Result VARCHAR(200);

	SELECT @Result = a.AccountHierarchy
	FROM Cache_ParentAccounts a
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount

	-- Return the result of the function
	RETURN ISNULL(@Result, Convert(varchar,@IdAccount))
END
GO

GRANT EXEC
	ON [dbo].udf_CRM_GetAccountHierarchy
	TO [crm]