SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateCampaign_ListingSearch') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateCampaign_ListingSearch
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateCampaign_ListingSearch] @Name VARCHAR(500)
	,@IdContact IntTVP READONLY
	,@Frequency INT
	,@SerializedSearchParameters VARCHAR(MAX) = NULL
	,@CreatedBy VARCHAR(50) = NULL
	,@IdAccountGroup INT = NULL
	,@IdAppUserContext INT = NULL
	,@Active BIT = 1
	,@IdTemplate INT
	,@AlertType INT
	,@ScheduleType TINYINT = NULL
AS
BEGIN
	DECLARE @IdCampaign INT
		,@IdAccount INT
		,@SQL NVARCHAR(MAX)
		,@SQL1 NVARCHAR(MAX)
		,@MinIdLead INT
		,@MaxIdLead INT
		,@IdLead INT
		,@ClientDefaultIdTemplate INT
		,@DefaultIdTemplate INT
		,@IdAppUser INT

	SELECT 
		@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount),
		@IdAppUser = IdAppUser
	FROM [ext].[vw_AppUser_AppUserContexts]
	WHERE IdAppUserContext = @IdAppUserContext

	INSERT INTO CRM.dbo.Campaign (
		Name
		,IdLead
		,Active
		,DateCreated
		,CreatedBy
		,IdCampaignType
		,IdAccountGroup
		,IdListing
		,IdAppUser
		,IdAccount
		)
	SELECT Name = @Name
		,IdLead = 0
		,Active = 'Y'
		,DateCreated = GETDATE()
		,CreatedBy = ISNULL(@CreatedBy, '')
		,IdCampaignType = 10
		,IdAccountGroup = @IdAccountGroup
		,IdListing = ''
		,IdAppUser = @IdAppUser
		,IdAccount = @IdAccount;

	SELECT @IdCampaign = SCOPE_IDENTITY()

	INSERT INTO Campaign_Leads (
		IdCampaign
		,IdLead
		)
	SELECT @IdCampaign
		,a.IdLead
	FROM [ext].[vw_Lead] a
	INNER JOIN @IdContact b ON a.IdContact = b.Value

	SELECT @MinIdLead = Min(IdLead)
		,@MaxIdLead = Max(IdLead)
	FROM Campaign_Leads
	WHERE IdCampaign = @IdCampaign

	DECLARE @IdWebsite INT
		,@DefaultConfig BIT = 1
		,@ActivityType INT = NULL

	SELECT @IdWebsite = IdWebsite
	FROM [ext].[vw_Cache_ParentAccounts]
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SET @ClientDefaultIdTemplate = (SELECT TOP 1 IdTemplate FROM Configuration_ListingSearchTemplates WHERE IdWebsite = @IdWebsite)

	SET @ClientDefaultIdTemplate = (
			SELECT TOP 1 IdTemplate
			FROM Configuration_ListingSearchTemplates
			WHERE IdWebsite = @IdWebsite
			)
	SET @DefaultIdTemplate = (
			SELECT TOP 1 IdTemplate
			FROM Configuration_ListingSearchTemplates
			WHERE IdWebsite = 0
			)

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_ListingSearchTemplates
			WHERE IdWebsite = @IdWebsite
				AND IsDefault = 1
			)
		AND ISNULL(@IdTemplate, '') = ''
	BEGIN
		SELECT @IdTemplate = IdTemplate
		FROM Configuration_ListingSearchTemplates
		WHERE IdWebsite = @IdWebsite
			AND IsDefault = 1
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM [ext].[vw_Configuration_LeadActivity]
			WHERE IdWebsite = @IdWebsite
			)
		SET @DefaultConfig = 0

	SELECT @ActivityType = ActivityType
	FROM [ext].[vw_Configuration_LeadActivity]
	WHERE IdWebsite = CASE 
			WHEN @DefaultConfig = 0
				THEN @IdWebsite
			ELSE 0
			END
		AND [Description] = 'Listing Alert Added'

	IF @ActivityType IS NOT NULL
	BEGIN
		WHILE @MinIdLead <= @MaxIdLead
		BEGIN
			SELECT @IdLead = IdLead
			FROM Campaign_Leads
			WHERE IdLead = @MinIdLead

			EXEC CRM.dbo.usp_CRM_AppendLeadActivity @IdLead = @IdLead
				,@ActivityType = @ActivityType
				,@Comments = 'Listing Alert Added'
				,@IdAgent = ''
				,@IdAppUser = @IdAppUser

			SELECT @MinIdLead = Min(IdLead)
			FROM Campaign_Leads
			WHERE IdLead > @MinIdLead
				AND IdCampaign = @IdCampaign
		END
	END

	INSERT INTO dbo.ListingAlerts (
		Frequency
		,SerializedSearchParameters
		,[Name]
		,active
		,DateCreated
		,CreatedBy
		,IdCampaignType
		,IdAccountGroup
		,IdAppUser
		,IdCampaign
		,AlertType
		,IdTemplate
		,ScheduleType
		)
	VALUES (
		ISNULL(@Frequency, 1)
		,@SerializedSearchParameters
		,@Name
		,1
		,GETDATE()
		,@CreatedBy
		,10
		,@IdAccountGroup
		,@IdAppUser
		,@IdCampaign
		,CASE 
			WHEN (@AlertType = 0)
				THEN 5
			ELSE @AlertType
			END
		,CASE 
			WHEN (@IdTemplate = 0)
				THEN COALESCE(@ClientDefaultIdTemplate, @DefaultIdTemplate, 0)
			ELSE @IdTemplate
			END
		,@ScheduleType
		)

	SELECT @IdCampaign AS IdCampaign
END
GO

GRANT EXEC
	ON usp_CRM_CreateCampaign_ListingSearch
	TO crm
GO
