SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCustomWidgetConfigurationByIdWidgetTemplate') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCustomWidgetConfigurationByIdWidgetTemplate
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCustomWidgetConfigurationByIdWidgetTemplate] @IdCustomWidgetTemplate AS INT
	,@IdAccountGroup INT
	,@IdAccount INT
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(200)

	SELECT @AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT IdCustomWidget
		,IdCustomWidgetTemplate
		,IdAccount
		,IdAccountGroup
		,Name
		,DefaultConfiguration
		,WidgetConfiguration
	FROM dbo.CustomWidget_Configuration
	WHERE IdCustomWidgetTemplate = @IdCustomWidgetTemplate
		AND (
			(AccountHierarchy = @AccountHierarchy)
			OR (
				IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
					OR @IdAccountGroup <> 10
					OR (
						dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount) IN (
							517
							,3001
							,689
							)
						AND IdAccount = 83246
						)
					)
				)
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCustomWidgetConfigurationByIdWidgetTemplate
	TO [crm]