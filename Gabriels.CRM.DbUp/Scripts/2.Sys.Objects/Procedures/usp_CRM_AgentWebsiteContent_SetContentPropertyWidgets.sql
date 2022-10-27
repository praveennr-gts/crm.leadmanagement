SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteContent_SetContentPropertyWidgets') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteContent_SetContentPropertyWidgets
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteContent_SetContentPropertyWidgets] @IdAppUser INT
	,@Widgets WidgetTVP READONLY
AS
BEGIN
	UPDATE A
	SET A.Title = B.Title
		,A.WidgetTitle = B.WidgetTitle
		,A.Rows = B.Rows
	FROM AgentWebsite_ContentPropertyWidgets A
	INNER JOIN @Widgets B ON A.Id = B.Id
	WHERE A.IdAppUser = @IdAppUser

	INSERT INTO AgentWebsite_ContentPropertyWidgets (
		IdAppuser
		,Title
		,WidgetTitle
		,Rows
		)
	SELECT @IdAppuser
		,Title
		,WidgetTitle
		,Rows
	FROM @Widgets
	WHERE Id IS NULL
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteContent_SetContentPropertyWidgets]
	TO [crm]