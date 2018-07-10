SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GTS_GetCustomerInfo') IS NOT NULL
	DROP PROCEDURE usp_GTS_GetCustomerInfo
GO

create  PROCEDURE [dbo].[usp_GTS_GetCustomerInfo]
	@IdLead INT
AS
BEGIN

	SELECT
		a.IdLead, b.IdContact, IdAgent_Sales, IdAgent_SIM, IdAgent_CSM, IdContractTerm, a.IdWebsite, BetaSiteUrl, ProductionLaunchUrl,
		ImplementationCycle, ImplementationType, Implementation_Affinity, Implementation_Xcelerate,
		Powering_Affinity, Powering_Xcelerate, IdAccountGroup, AdminGroupId, SiteName, AdminSiteUrl,
		BetaSiteStatus, CustomerTier, ISNULL(EstimatedLaunchDate,'') AS EstimatedLaunchDate, ISNULL(Monthly_AdvanceAgentWebsite,'') AS Monthly_AdvanceAgentWebsite
	FROM dbo.GTS_CustomerInfo a
		Left Join Lead b
			ON a.Idlead=b.IdLead
	WHERE a.IdLead = @IdLead

END

GO

GRANT EXEC ON [dbo].usp_GTS_GetCustomerInfo TO [crm]