SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetListingMarketingAutomationCampaignStats') IS NOT NULL
    DROP PROCEDURE usp_Report_GetListingMarketingAutomationCampaignStats
GO

CREATE PROCEDURE [dbo].[usp_Report_GetListingMarketingAutomationCampaignStats]
	@IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent NVARCHARTVP READONLY

AS
BEGIN
	DECLARE @AgentFlag BIT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1

	IF @StartDate = @EndDate
	BEGIN
		SET @EndDate = DATEADD(D, 1, @StartDate)
	END

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

	Select b.IdCampaign, b.Name as Campaign,e.ValidationStatus,Count(*) as StatusCount INTO #Campaigns
	FROM MkListingAutomation_Campaign a
	Inner Join Campaign b
	ON a.IdCampaign=b.IdCampaign
	Inner Join Queue_DripEmail c
	ON b.IdCampaign = c.IdCampaign
	Inner Join dbo.vw_AppUser_AppUserContexts d
	ON c.AuthenticationToken = d.AuthenticationToken
	Left Join CampaignEmail e
	ON c.IdCampaign=e.IdCampaign
	WHere c.DateCreated>=@StartDate
	AND c.DateCreated<=@EndDate
	AND d.IdAccountGroup=@IdAccountGroup
	AND d.IdAgent IN(Select Value FROM @IdAgent)
	AND ValidationStatus IN(1,10)
	GRoup BY  b.IdCampaign, b.Name,e.ValidationStatus,e.ValidationStatus

	Declare @CampaignResult Table(IdCampaign INT,Campaign VARCHAR(500),Opens INT,Clicked INT)

	Insert Into @CampaignResult(IdCampaign)
	Select Distinct IdCampaign
	From #Campaigns

	Update a
	Set a.Campaign=b.Name
	From @CampaignResult a
	Inner Join Campaign b
	On a.IdCampaign=b.IdCampaign

	Update a
	Set a.Opens=b.StatusCount
	From @CampaignResult a
	Inner Join #Campaigns b
	On a.IdCampaign=b.IdCampaign
	where ValidationStatus=1

	Update a
	Set a.Clicked=b.StatusCount
	From @CampaignResult a
	Inner Join #Campaigns b
	On a.IdCampaign=b.IdCampaign
	where ValidationStatus=10

	Select Campaign,Opens,Clicked, 1 as 'eblasts sent'
	from @CampaignResult

END
GO

GRANT EXEC 
	ON [dbo].usp_Report_GetListingMarketingAutomationCampaignStats 
	TO [crm]
