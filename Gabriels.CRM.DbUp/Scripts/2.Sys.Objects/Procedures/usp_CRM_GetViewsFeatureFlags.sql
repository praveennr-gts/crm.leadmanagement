SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sysobjects WHERE id = object_id(N'[dbo].[usp_CRM_GetViewsFeatureFlags]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1 )
BEGIN
    DROP PROCEDURE [dbo].[usp_CRM_GetViewsFeatureFlags]
END
GO 

CREATE PROCEDURE [dbo].[usp_CRM_GetViewsFeatureFlags]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT v.IdView
		,v.Name
		,f.IdFeatureFlag FeatureFlags_IdFeatureFlag
		,f.Name FeatureFlags_Name
		,f.DisplayName FeatureFlags_DisplayName
		,f.CreatedDate FeatureFlags_CreatedDate
	FROM Views v
	INNER JOIN ViewsFeatureFlags vf ON v.IdView = vf.IdView
	INNER JOIN FeatureFlags f ON f.IdFeatureFlag= vf.IdFeatureFlag
END
GO

GRANT EXEC ON [dbo].[usp_CRM_GetViewsFeatureFlags] TO [crm]
