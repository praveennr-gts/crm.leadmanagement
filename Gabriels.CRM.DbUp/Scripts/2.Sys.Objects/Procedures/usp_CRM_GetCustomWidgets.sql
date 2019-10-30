SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCustomWidgets') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCustomWidgets
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCustomWidgets] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUser INT= NULL
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(200)

	SELECT @AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT IdCustomWidget
		,IdCustomWidgetTemplate
		,Name
		,DefaultConfiguration
		,WidgetConfiguration
	FROM dbo.CustomWidget_Configuration
	WHERE (
			(AccountHierarchy = @AccountHierarchy)
			OR (
				IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
					OR @IdAccountGroup <> 10 -- Indepdent broker get company wide widget access
					)
				)
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCustomWidgets
	TO [crm]