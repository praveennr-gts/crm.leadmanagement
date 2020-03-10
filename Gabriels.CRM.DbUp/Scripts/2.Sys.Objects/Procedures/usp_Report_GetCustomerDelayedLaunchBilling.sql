SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetCustomerDelayedLaunchBilling') IS NOT NULL
	DROP PROCEDURE usp_Report_GetCustomerDelayedLaunchBilling
GO

CREATE PROCEDURE [usp_Report_GetCustomerDelayedLaunchBilling] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
AS
BEGIN
	-------------------------------------------------------------------------
	-- Temp Tables
	-------------------------------------------------------------------------
	CREATE TABLE #Customers (
		[IdLead] INT
		,[Site Name] VARCHAR(500)
		,[IdCampaign] INT
		,[IdDripMarketingWorkflow] INT
		,[Beta Site Delivered] DATE
		,[Delayed Launch Support & Maintenance] DATE
		,[Full Monthly Service] DATE
		,[Powering Fee] INT
		)

	-------------------------------------------------------------------------
	-- Get Delayed Launch Customers
	-------------------------------------------------------------------------
	INSERT INTO #Customers (
		[IdLead]
		,[Site Name]
		,[IdCampaign]
		,[IdDripMarketingWorkflow]
		,[Powering Fee]
		)
	SELECT [IdLead] = a.IdLead
		,[Site Name] = ISNULL(e.FirstName, '') + ' ' + ISNULL(e.LastName, '')
		,[IdCampaign] = c.IdCampaign
		,[IdDripMarketingWorkflow] = d.IdDripMarketingWorkflow
		,[Powering Fee] = ISNULL(a.Powering_Affinity, 0) + ISNULL(a.Powering_Xcelerate, 0)
	FROM dbo.GTS_CustomerInfo a
	INNER JOIN dbo.Lead b ON a.IdLead = b.IdLead
	INNER JOIN dbo.Campaign c ON b.IdLead = c.IdLead
	INNER JOIN dbo.Campaign_DripMarketing d ON c.IdCampaign = d.IdCampaign
	INNER JOIN dbo.Contact e ON b.IdContact = e.IdContact
	WHERE b.IdLeadStatus = 1200 -- "Customer - Implementation" Status
		AND c.IdCampaignType = 50 -- Drip Marketing
		AND d.IdDripMarketingWorkflow = 1020 -- SIP Notice - Step 2 Beta Site Delivered
		AND d.Sequence >= 7 -- Delayed Launch Period Begins, Delayed Launch Support & Maintenance Billing Starts

	-------------------------------------------------------------------------
	-- Populate Dates
	-------------------------------------------------------------------------
	--Beta Site Delivered Date
	UPDATE a
	SET [Beta Site Delivered] = b.DateCreated
	FROM #Customers a
	INNER JOIN dbo.GTS_CustomerLaunch b ON a.IdLead = b.IdLead
	WHERE b.IdLaunchStatus = 200

	--Delayed Launch Period Begins, Delayed Launch Support & Maintenance Billing Starts
	UPDATE a
	SET [Delayed Launch Support & Maintenance] = c.ScheduledDateTime
	FROM #Customers a
	INNER JOIN dbo.DripMarketingWorkflowTask b ON a.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
	INNER JOIN dbo.Queue_DripEmail c ON a.IdCampaign = c.IdCampaign
		AND b.IdDripMarketingWorkflowTask = c.IdDripMarketingWorkflowTask
	WHERE b.Sequence = 7

	--Site Considered Launched, Full Monthly Service Charges are in Effect
	UPDATE a
	SET [Full Monthly Service] = c.ScheduledDateTime
	FROM #Customers a
	INNER JOIN dbo.DripMarketingWorkflowTask b ON a.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
	INNER JOIN dbo.Queue_DripEmail c ON a.IdCampaign = c.IdCampaign
		AND b.IdDripMarketingWorkflowTask = c.IdDripMarketingWorkflowTask
	WHERE b.Sequence = 9

	-------------------------------------------------------------------------
	-- Return Details
	-------------------------------------------------------------------------
	SELECT [Site Name]
		,[Beta Site Delivered] = CONVERT(VARCHAR, [Beta Site Delivered], 101)
		,[Delayed Launch Support & Maintenance] = CONVERT(VARCHAR, [Delayed Launch Support & Maintenance], 101)
		,[Full Monthly Service] = CONVERT(VARCHAR, [Full Monthly Service], 101)
		,[Powering Fee]
	FROM #Customers
	ORDER BY [Site Name]
END
GO

GRANT EXEC
	ON [dbo].[usp_Report_GetCustomerDelayedLaunchBilling]
	TO [crm]