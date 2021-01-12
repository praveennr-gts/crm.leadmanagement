SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_UpdateCampaign_ListingSearch] @IdContact IntTVP READONLY
	,@IdAppUser INT
	,@IdAccountGroup INT
	,@IdAgent VARCHAR(50) = NULL
	,@Name VARCHAR(500) = NULL
	,@Frequency INT = NULL
	,@IdCampaign INT
	,@ScheduleType TINYINT = NULL
	,@IdAlertType INT = NULL
	,@IdTemplate INT = NULL
AS
BEGIN
	DECLARE @RecordType INT

	SELECT @RecordType = RecordType
	FROM [ext].[vw_AppUser_AppUserContexts]
	WHERE IdAppUser = @IdAppUser AND ActiveContext = 1

	DELETE
	FROM Campaign_Leads
	WHERE IdCampaign = @IdCampaign
		AND IdLead NOT IN (
			SELECT a.IdLead
			FROM [ext].[vw_Lead] a
			INNER JOIN @IdContact b ON a.IdContact = b.Value
			)

	INSERT INTO Campaign_Leads (
		IdCampaign
		,IdLead
		)
	SELECT @IdCampaign
		,a.IdLead
	FROM [ext].[vw_Lead] a
	INNER JOIN @IdContact b ON a.IdContact = b.Value
	LEFT JOIN Campaign_Leads c ON c.IdCampaign = @IdCampaign
		AND a.IdLead = c.IdLead
	WHERE c.IdLead IS NULL

	UPDATE dbo.ListingAlerts
	SET Frequency = ISNULL(@Frequency, Frequency)
		,Name = ISNULL(@Name, Name)
		,ScheduleType = ISNULL(@ScheduleType, ScheduleType)
		,IdAlertType = ISNULL(@IdAlertType, IdAlertType)
		,IdTemplate = ISNULL(@IdTemplate, IdTemplate)
	WHERE IdCampaign = @IdCampaign
		AND (
			IdAppUser = @IdAppUser
			OR CreatedBy = @IdAgent
			OR @RecordType > 2
			)
		AND IdAccountGroup = @IdAccountGroup
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_UpdateCampaign_ListingSearch
	TO [crm]
