SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetPreviewCampaignTemplates]
AS
BEGIN
	SELECT *
	FROM Configuration_PreviewCampaignTemplate WITH (NOLOCK)
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetPreviewCampaignTemplates
	TO [crm]