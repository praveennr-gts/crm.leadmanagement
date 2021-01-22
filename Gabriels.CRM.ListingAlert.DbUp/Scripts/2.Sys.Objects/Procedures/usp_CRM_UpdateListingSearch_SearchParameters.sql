SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_UpdateListingSearch_SearchParameters] @IdCampaign INT
	,@SerializedSearchParameters VARCHAR(MAX) = NULL
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @RecordType INT
		,@IdAppUser INT
		,@IdAgent VARCHAR(30)

	SELECT @RecordType = RecordType
		,@IdAppUser = IdAppUser
		,@IdAgent = IdAgent
	FROM ext.vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	UPDATE dbo.ListingAlerts
	SET SerializedSearchParameters = ISNULL(@SerializedSearchParameters, SerializedSearchParameters)
	WHERE IdCampaign = @IdCampaign
		AND (
			IdAppUser = @IdAppUser
			OR CreatedBy = @IdAgent
			OR @RecordType > 2
			)
END
GO

GRANT EXEC
	ON  [usp_CRM_UpdateListingSearch_SearchParameters]
	TO CRM
	
