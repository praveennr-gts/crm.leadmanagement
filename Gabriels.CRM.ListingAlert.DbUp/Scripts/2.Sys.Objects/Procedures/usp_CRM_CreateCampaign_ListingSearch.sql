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
	,@IdAppUser INT = NULL
	,@Active BIT = 1
	,@IdTemplate INT
	,@AlertType INT AS

BEGIN
	DECLARE @IdCampaign INT
		,@IdAccount INT
		,@SQL NVARCHAR(MAX)
		,@SQL1 NVARCHAR(MAX)
		,@MinIdLead INT
		,@MaxIdLead INT
		,@IdLead INT
	DECLARE @Campaign TABLE (IdCampaign INT)

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
	FROM [172.20.21.21].CRM.dbo.AppUser
	WHERE IdAppUser = @IdAppUser

	SET @SQL = 'INSERT INTO Campaign (Name,IdLead,Active,DateCreated,CreatedBy,IdCampaignType,IdAccountGroup,IdListing,IdAppUser,IdAccount)   
  VALUES (''' + @Name + ''',' + CAST(0 AS VARCHAR) + ',''Y'',GetDate(),''' + @CreatedBy + ''',10,' + CAST(@IdAccountGroup AS VARCHAR) + ','''',' + CAST(@IdAppUser AS VARCHAR) + ',' + CAST(@IdAccount AS VARCHAR) + ')
  SELECT SCOPE_IDENTITY()'

	INSERT INTO @Campaign
	EXEC [172.20.21.21].[CRM]..sp_executesql @SQL

	SELECT @IdCampaign = IdCampaign
	FROM @Campaign

	INSERT INTO Campaign_Leads (
		IdCampaign
		,IdLead
		)
	SELECT @IdCampaign
		,a.IdLead
	FROM [172.20.21.21].[CRM].dbo.Lead a
	INNER JOIN @IdContact b ON a.IdContact = b.Value

	SELECT @MinIdLead = Min(IdLead)
		,@MaxIdLead = Max(IdLead)
	FROM Campaign_Leads
	WHERE IdCampaign = @IdCampaign

	DECLARE @IdWebsite INT
		,@DefaultConfig BIT = 1
		,@ActivityType INT = NULL

	SELECT @IdWebsite = IdWebsite
	FROM [172.20.21.21].[CRM].dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_ListingSearchTemplates WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
				AND IsDefault = 1
			)
		AND ISNULL(@IdTemplate, '') = ''
	BEGIN
		SELECT @IdTemplate = IdTemplate
		FROM Configuration_ListingSearchTemplates WITH (NOLOCK)
		WHERE IdWebsite = @IdWebsite
			AND IsDefault = 1
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM [172.20.21.21].[CRM].dbo.Configuration_LeadActivity
			WHERE IdWebsite = @IdWebsite
			)
		SET @DefaultConfig = 0

	SELECT @ActivityType = ActivityType
	FROM [172.20.21.21].[CRM].dbo.Configuration_LeadActivity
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

			SET @SQL1 = '
   
  EXEC usp_CRM_AppendLeadActivity @IdLead = ' + CAST(@IdLead AS VARCHAR) + '								
								,@ActivityType = ' + CAST(@ActivityType AS VARCHAR) + '							
								,@Comments = ''Listing Alert Added''
								,@IdAgent = ''''
								,@IdAppUser = ' + CAST(@IdAppUser AS VARCHAR) + '

  '

			EXEC [172.20.21.21].[CRM]..sp_executesql @SQL1

			SELECT @MinIdLead = Min(IdLead)
			FROM Campaign_Leads
			WHERE IdLead > @MinIdLead
				AND IdCampaign = @IdCampaign

			SET @SQL1 = ''
		END
	END

	INSERT INTO dbo.ListingAlerts (
		Frequency
		,SerializedSearchParameters
		,[Name]
		,Idlead
		,active
		,DateCreated
		,CreatedBy
		,IdCampaignType
		,IdAccountGroup
		,IdAppUser
		,IdCampaign
		,AlertType
		,IdTemplate
		)
	VALUES (
		@Frequency
		,@SerializedSearchParameters
		,@Name
		,@IdLead
		,1
		,GETDATE()
		,@CreatedBy
		,10
		,@IdAccountGroup
		,@IdAppUser
		,@IdCampaign
		,@AlertType
		,@IdTemplate
		)

	SELECT @IdCampaign AS IdCampaign
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CreateCampaign_ListingSearch
	TO [crm]