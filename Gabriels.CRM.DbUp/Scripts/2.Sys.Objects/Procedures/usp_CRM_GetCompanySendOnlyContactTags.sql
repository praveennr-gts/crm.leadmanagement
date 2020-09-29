SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCompanySendOnlyContactTags') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCompanySendOnlyContactTags
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCompanySendOnlyContactTags] @IdAppUserContext INT
	WITH RECOMPILE
AS
BEGIN
		DECLARE @IdAccount INT
		,@IdAccountgroup INT
		,@AccountHierarchy VARCHAR(200)		
		

	SELECT @IdAccount = dbo.[udf_CRM_GetPrimaryAccount](IdAccountgroup, IdAccount)
		,@IdAccountgroup = IdAccountgroup
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.AppUser_Contexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	
	SELECT co.IdTag
		,Co.NAME AS NAME
		,co.IsPredefined
		,co.IsCompany
		,au.FirstName + ' ' + au.LastName AS 'UserName'
		,co.IsRestricted
		,co.[Key] AS 'Key'
		,co.IsCompanySendOnly
	FROM Configuration_Tags Co WITH (NOLOCK)
	LEFT JOIN AppUser au ON 
		 Co.IdAppUser = au.IdAppUser
	
	WHERE co.IdAccountGroup = @IdAccountGroup
		AND (
			co.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR co.IdAccount = 0
			OR co.AccountHierarchy LIKE @AccountHierarchy + '%'
			OR @AccountHierarchy LIKE co.AccountHierarchy + '%'
			)
		AND (
			 co.IsCompanySendOnly = 1
				)
		
	ORDER BY NAME
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCompanySendOnlyContactTags
	TO [crm]