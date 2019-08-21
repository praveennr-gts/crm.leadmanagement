SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetDealCommission_Soleil') IS NOT NULL
	DROP PROCEDURE usp_Report_GetDealCommission_Soleil
GO

CREATE PROCEDURE [dbo].[usp_Report_GetDealCommission_Soleil]
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdUser INT,
	@StartDate DATETIME,
	@EndDate DATETIME
AS
BEGIN

	--12/04/14: SIRSOLEIL-18, only return "Under Contract" deals in the report (IdDealStatus 10 = Under Contract, IdDealStatus 20 = Closed)

	IF @StartDate = @EndDate
		BEGIN
			SET @EndDate = DATEADD(D, 1, @StartDate)
		END


	SELECT
		LeadName			= '<a href="/LeadDetail/'+CONVERT(VARCHAR(20),ISNULL(c.IdLead,''))+'">'+ISNULL(d.Firstname+' '+d.LastName,'')+'</a>',
		AddressDisplay		= a.AddressDisplay,
		Side				= 'BUY',
		Agent				= b.AgentNameFirst + ' ' + b.AgentNameLast, 
		ClosingDate			= CONVERT(VARCHAR, a.ClosingDate, 101),
		ContractPrice		= CONVERT(VARCHAR, a.ContractPrice),
		CommissionSplit		= (a.CommissionBuy + a.CommissionList) / a.ContractPrice * 100,
		Commission			= CONVERT(VARCHAR, a.CommissionBuy) 
	FROM dbo.Deal a WITH (NOLOCK)
		LEFT JOIN (SELECT DISTINCT IdAgent, AgentNameFirst, AgentNameLast
					FROM dbo.Cache_Agent WITH (NOLOCK)) b
			ON a.IdAgentBuy = b.IdAgent
		LEFT JOIN dbo.Lead c WITH (NOLOCK)
			ON a.IdLead=c.IdLead
		LEFT JOIN dbo.Contact d WITH (NOLOCK)
			ON c.IdContact=d.IdContact
	WHERE a.ContractPrice IS NOT NULL
		AND a.ContractPrice > 0
		AND a.IdAccount = @IdAccount
		AND a.IdAccountGroup = @IdAccountGroup
		AND a.ClosingDate >= @StartDate
		AND a.ClosingDate < @EndDate
		AND a.IdDealStatus = 10
		AND a.Active = 'Y'
		AND a.IdDealSide in(1,3)
		
		UNION

	SELECT
		LeadName			= '<a href="/LeadDetail/'+CONVERT(VARCHAR(20),ISNULL(c.IdLead,''))+'">'+ISNULL(d.Firstname+' '+d.LastName,'')+'</a>',
		AddressDisplay		= a.AddressDisplay, 
		Side				= 'LIST',
		Agent				= b.AgentNameFirst + ' ' + b.AgentNameLast, 
		ClosingDate			= CONVERT(VARCHAR, a.ClosingDate, 101),
		ContractPrice		= CONVERT(VARCHAR, a.ContractPrice),
		CommissionSplit		= (a.CommissionBuy + a.CommissionList) / a.ContractPrice * 100,
		Commission			= CONVERT(VARCHAR, a.CommissionList) 
	FROM dbo.Deal a WITH (NOLOCK)
		LEFT JOIN (SELECT DISTINCT IdAgent, AgentNameFirst, AgentNameLast FROM dbo.Cache_Agent WITH (NOLOCK)) b
			ON a.IdAgentList = b.IdAgent
		LEFT JOIN dbo.Lead c WITH (NOLOCK)
			ON a.IdLead=c.IdLead
		LEFT JOIN dbo.Contact d WITH (NOLOCK)
			ON c.IdContact=d.IdContact
	WHERE a.ContractPrice IS NOT NULL
		AND a.ContractPrice > 0
		AND a.IdAccount = @IdAccount
		AND a.IdAccountGroup = @IdAccountGroup
		AND a.ClosingDate >= @StartDate
		AND a.ClosingDate < @EndDate
		AND a.IdDealStatus = 10
		AND a.Active = 'Y'
		AND a.IdDealSide in(2,3)
		

	--ORDER BY ClosingDate, Agent, ContractPrice

	UNION

	SELECT
		LeadName			= '<a href="/LeadDetail/'+CONVERT(VARCHAR(20),ISNULL(c.IdLead,''))+'">'+ISNULL(d.Firstname+' '+d.LastName,'')+'</a>',
		AddressDisplay		= a.AddressDisplay, 
		Side				= 'Commision not Entered',
		Agent				= b.AgentNameFirst + ' ' + b.AgentNameLast, 
		ClosingDate			= CONVERT(VARCHAR, a.ClosingDate, 101),
		ContractPrice		= CONVERT(VARCHAR, a.ContractPrice),
		CommissionSplit		= (a.CommissionBuy + a.CommissionList) / a.ContractPrice * 100,
		Commission			= CONVERT(VARCHAR, a.CommissionList) 
	FROM dbo.Deal a WITH (NOLOCK)
		LEFT JOIN (SELECT DISTINCT IdAgent, AgentNameFirst, AgentNameLast FROM dbo.Cache_Agent WITH (NOLOCK)) b
			ON a.IdAgentList = b.IdAgent
		LEFT JOIN dbo.Lead c WITH (NOLOCK)
			ON a.IdLead=c.IdLead
		LEFT JOIN dbo.Contact d WITH (NOLOCK)
			ON c.IdContact=d.IdContact
	WHERE a.ContractPrice IS NOT NULL
		AND a.ContractPrice > 0
		AND a.IdAccount = @IdAccount
		AND a.IdAccountGroup = @IdAccountGroup
		AND a.ClosingDate >= @StartDate
		AND a.ClosingDate < @EndDate
		AND a.IdDealStatus = 10
		AND a.Active = 'Y'
		AND a.IdDealSide in(0)
		

	ORDER BY ClosingDate, Agent, ContractPrice

END


GO

GRANT EXEC
	ON [dbo].usp_Report_GetDealCommission_Soleil
	TO [crm]

