SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateListingSearch_Status') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateListingSearch_Status
GO

CREATE  PROCEDURE usp_CRM_UpdateListingSearch_Status @IdCampaign INT
	,@Active BIT
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @RecordType INT
		,@IdAppUser INT
		,@IdAgent VARCHAR(30)

	SELECT @RecordType = b.RecordType
		,@IdAppUser = b.IdAppUser
		,@IdAgent = b.IdRecord
	FROM [172.20.21.21].CRM.dbo.AppUser_Contexts a
	INNER JOIN [172.20.21.21].CRM.dbo.AppUser b ON a.IdAppUser = b.IdAppUser
	WHERE a.IdAppUserContext = @IdAppUserContext

	UPDATE dbo.ListingAlerts
	SET Active = ISNULL(@Active, Active)
	WHERE IdCampaign = @IdCampaign
		AND (
			IdAppUser = @IdAppUser
			OR CreatedBy = @IdAgent
			OR @RecordType > 2
			)
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateListingSearch_Status
	TO [crm]