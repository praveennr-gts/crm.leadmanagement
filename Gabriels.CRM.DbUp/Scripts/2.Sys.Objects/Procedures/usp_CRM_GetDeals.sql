SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetDeals') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetDeals
GO

create PROCEDURE [dbo].[usp_CRM_GetDeals]-- 493,495
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdAgent VARCHAR(50) = NULL
AS
BEGIN

	SELECT
		a.IdDeal,
		a.IdAccountGroup,
		a.IdAccount,
		a.IdLead,
		a.IdListing,
		a.AddressDisplay,
		a.ListingPrice,
		a.MLSId,
		a.ContractPrice,
		a.ClosingDate,
		a.IdDealSide,
		a.IdAgentBuy,
		a.IdAgentList,
		DateCreated		= a.DateCreated,
		a.CreatedBy,
		ISNULL(a.IdAppuser,''),
		a.IdDealStatus,
		a.IdDealType,
		ISNULL(c.Name,'') as 'LeadName',
		c.IdContact,
		ISNULL(a.PaidDate,'') as PaidDate
	FROM dbo.Deal a
	LEFT JOIN dbo.Lead b
	ON a.IdLead=b.IdLead
	LEFT JOIN dbo.Contact c
	ON b.IdContact=c.IdContact
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount
		AND (a.IdAgentBuy = @IdAgent OR a.IdAgentList = @IdAgent OR @IdAgent IS NULL OR a.CreatedBy = @IdAgent)
		AND a.Active = 'Y'

END

GO

GRANT EXEC ON [dbo].usp_CRM_GetDeals TO [crm]