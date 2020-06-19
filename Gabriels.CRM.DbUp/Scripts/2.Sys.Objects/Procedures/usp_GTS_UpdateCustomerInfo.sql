SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GTS_UpdateCustomerInfo') IS NOT NULL
	DROP PROCEDURE usp_GTS_UpdateCustomerInfo
GO

CREATE PROCEDURE [dbo].[usp_GTS_UpdateCustomerInfo] @IdLead INT
	,@IdAgent_Sales VARCHAR(50) = NULL
	,@IdAgent_SIM VARCHAR(50) = NULL
	,@IdAgent_CSM VARCHAR(50) = NULL
	,@IdContractTerm INT = NULL
	,@IdWebsite INT = NULL
	,@BetaSiteUrl VARCHAR(500) = NULL
	,@ProductionLaunchUrl VARCHAR(500) = NULL
	,@ImplementationCycle INT = NULL
	,@ImplementationType INT = NULL
	,@Powering_Affinity INT = NULL
	,@Powering_Xcelerate INT = NULL
	,@IdAccountGroup INT = NULL
	,@AdminGroupId INT = NULL
	,@SiteName VARCHAR(500) = NULL
	,@AdminSiteUrl VARCHAR(500) = NULL
	,@BetaSiteStatus INT = NULL
	,@Implementation_Affinity INT = NULL
	,@Implementation_Xcelerate INT = NULL
	,@CustomerTier INT = NULL
	,@EstimatedLaunchDate DATETIME = NULL
	,@Monthly_AdvanceAgentWebsite INT = NULL AS

BEGIN
	IF NOT EXISTS (
			SELECT *
			FROM dbo.GTS_CustomerInfo
			WHERE IdLead = @IdLead
			)
	BEGIN
		INSERT INTO dbo.GTS_CustomerInfo (
			IdLead
			,IdAgent_Sales
			,IdAgent_SIM
			,IdAgent_CSM
			,IdContractTerm
			,IdWebsite
			,BetaSiteUrl
			,ProductionLaunchUrl
			,ImplementationCycle
			,ImplementationType
			,Powering_Affinity
			,Powering_Xcelerate
			,IdAccountGroup
			,AdminGroupId
			,SiteName
			,AdminSiteUrl
			,BetaSiteStatus
			,Implementation_Affinity
			,Implementation_Xcelerate
			,CustomerTier
			,EstimatedLaunchDate
			,Monthly_AdvanceAgentWebsite
			)
		VALUES (
			@IdLead
			,-- IdLead - int
			ISNULL(@IdAgent_Sales, '')
			,-- IdAgent_Sales - varchar(50)
			ISNULL(@IdAgent_SIM, '')
			,-- IdAgent_SIM - varchar(50)
			ISNULL(@IdAgent_CSM, '')
			,-- IdAgent_CSM - varchar(50)
			ISNULL(@IdContractTerm, 0)
			,-- IdContractTerm - int
			ISNULL(@IdWebsite, 0)
			,-- IdWebsite - int
			ISNULL(@BetaSiteUrl, '')
			,ISNULL(@ProductionLaunchUrl, '')
			,ISNULL(@ImplementationCycle, 0)
			,ISNULL(@ImplementationType, 0)
			,ISNULL(@Powering_Affinity, 0)
			,ISNULL(@Powering_Xcelerate, 0)
			,ISNULL(@IdAccountGroup, 0)
			,ISNULL(@AdminGroupId, 0)
			,ISNULL(@SiteName, '')
			,ISNULL(@AdminSiteUrl, '')
			,ISNULL(@BetaSiteStatus, 0)
			,ISNULL(@Implementation_Affinity, 0)
			,ISNULL(@Implementation_Xcelerate, 0)
			,ISNULL(@CustomerTier, 0)
			,ISNULL(@EstimatedLaunchDate, '')
			,ISNULL(@Monthly_AdvanceAgentWebsite, '')
			)
	END
	ELSE
	BEGIN
		UPDATE dbo.GTS_CustomerInfo
		SET IdAgent_Sales = COALESCE(@IdAgent_Sales, IdAgent_Sales, '')
			,IdAgent_SIM = COALESCE(@IdAgent_SIM, IdAgent_SIM, '')
			,IdAgent_CSM = COALESCE(@IdAgent_CSM, IdAgent_CSM, '')
			,IdContractTerm = COALESCE(@IdContractTerm, IdContractTerm, 0)
			,IdWebsite = COALESCE(@IdWebsite, IdWebsite, 0)
			,BetaSiteUrl = COALESCE(@BetaSiteUrl, BetaSiteUrl, '')
			,ProductionLaunchUrl = COALESCE(@ProductionLaunchUrl, ProductionLaunchUrl, '')
			,ImplementationCycle = COALESCE(@ImplementationCycle, ImplementationCycle, 0)
			,ImplementationType = COALESCE(@ImplementationType, ImplementationType, 0)
			,Powering_Affinity = COALESCE(@Powering_Affinity, Powering_Affinity, 0)
			,Powering_Xcelerate = COALESCE(@Powering_Xcelerate, Powering_Xcelerate, 0)
			,IdAccountGroup = COALESCE(@IdAccountGroup, IdAccountGroup, 0)
			,AdminGroupId = COALESCE(@AdminGroupId, AdminGroupId, 0)
			,SiteName = COALESCE(@SiteName, SiteName, '')
			,AdminSiteUrl = COALESCE(@AdminSiteUrl, AdminSiteUrl, '')
			,BetaSiteStatus = COALESCE(@BetaSiteStatus, BetaSiteStatus, 0)
			,Implementation_Affinity = COALESCE(@Implementation_Affinity, Implementation_Affinity, 0)
			,Implementation_Xcelerate = COALESCE(@Implementation_Xcelerate, Implementation_Xcelerate, 0)
			,CustomerTier = COALESCE(@CustomerTier, CustomerTier, 0)
			,EstimatedLaunchDate = COALESCE(@EstimatedLaunchDate, EstimatedLaunchDate, '')
			,Monthly_AdvanceAgentWebsite = COALESCE(@Monthly_AdvanceAgentWebsite, Monthly_AdvanceAgentWebsite, '')
		WHERE IdLead = @IdLead
	END
END
GO

GRANT EXEC
	ON [dbo].usp_GTS_UpdateCustomerInfo
	TO [crm]