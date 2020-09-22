SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_DeleteCampaign_ListingSearch') IS NOT NULL
	DROP PROCEDURE usp_CRM_DeleteCampaign_ListingSearch
GO

CREATE PROCEDURE [dbo].[usp_CRM_DeleteCampaign_ListingSearch]
	@IdCampaign INT,
	@IdAgent VARCHAR(50),
	@IdAppUserContext INT
AS
BEGIN   

	DECLARE @RecordType INT

	SELECT 
		@RecordType	=	RecordType 
	FROM [ext].[vw_AppUser_AppUserContexts]
	WHERE IdAppUserContext = @IdAppUserContext;

	UPDATE dbo.ListingAlerts
		SET Active = 0
	WHERE IdCampaign = @IdCampaign 
		AND (
				CreatedBy = ISNULL(@IdAgent, CreatedBy) 
				OR @RecordType > 2
			)
	
END  
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteCampaign_ListingSearch
	TO [crm]