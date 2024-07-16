SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GetCustomerClosedDeals] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent NVARCHARTVP READONLY
	,@IdLeadType IntTVP ReadOnly
AS
BEGIN
	IF (
			@StartDate IS NULL
			OR @EndDate IS NULL
			)
	BEGIN
		SELECT '<span style=''display: block;text-align:center''>Date interval must be added in order to see results</span>' Message

		RETURN
	END

	DECLARE @AgentFlag BIT = 0
		,@IdWebsite INT = 0
		,@LoginIdAgent VARCHAR(300)

	SELECT @LoginIdAgent = CASE 
			WHEN RecordType = 3
				THEN NULL
			ELSE IdAgent
			END
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
	BEGIN
		SET @AgentFlag = 1
	END

	DECLARE @ReportRecords AS TABLE (
		CompanyName VARCHAR(500)
		,SaleAgent VARCHAR(200)
		,DateClosed VARCHAR(300)
		,AffinityPowering INT
		,AffinityImplementation INT
		,VelocityPowering INT
		,VelocityImplementation INT
		,LeadSource VARCHAR(200)
		)
	DECLARE @FinalReportData AS TABLE (
		CompanyName VARCHAR(500)
		,SaleAgent VARCHAR(200)
		,DateClosed VARCHAR(300)
		,AffinityPowering VARCHAR(300)
		,AffinityImplementation VARCHAR(300)
		,VelocityPowering VARCHAR(300)
		,VelocityImplementation VARCHAR(300)
		,LeadSource VARCHAR(200)
		)

	INSERT INTO @ReportRecords (
		CompanyName
		,SaleAgent
		,DateClosed
		,AffinityPowering
		,AffinityImplementation
		,VelocityPowering
		,VelocityImplementation
		,LeadSource
		)
	SELECT DISTINCT ISNULL(C.FirstName, '') + ' ' + ISNULL(C.LastName, '')
		,ISNULL(F.FirstName, '') + ' ' + ISNULL(F.LastName, '')
		,CAST(E.DateCreated AS VARCHAR)
		,D.Powering_Affinity
		,D.Implementation_Affinity
		,D.Powering_Xcelerate
		,D.Implementation_Xcelerate
		,G.Name
	FROM Deal A WITH (NOLOCK)
	INNER JOIN Lead B WITH (NOLOCK) ON A.IdLead = B.IdLead
	INNER JOIN Contact C WITH (NOLOCK) ON B.IdContact = C.IdContact
	INNER JOIN GTS_CustomerInfo D WITH (NOLOCK) ON B.IdLead = D.IdLead
	LEFT JOIN GTS_CustomerLaunch E WITH (NOLOCK) ON B.IdLead = E.IdLead
		AND E.IdLaunchStatus = 100
	LEFT JOIN vw_AppUser_AppUserContexts F WITH (NOLOCK) ON D.IdAgent_Sales = F.IdAgent
		AND F.IdAccountGroup = @IdAccountGroup
	LEFT JOIN Configuration_WebsiteLeadTypes G WITH (NOLOCK) ON G.IdLeadType = B.IdLeadType
		AND G.IdWebsite = @IdWebsite
	LEFT JOIN @IdAgent T ON D.IdAgent_Sales = T.Value
	WHERE CONVERT(VARCHAR, A.ClosingDate, 101) >= @StartDate
		AND CONVERT(VARCHAR, A.ClosingDate, 101) <= @EndDate
		AND C.IdAccountGroup = @IdAccountGroup
		AND C.IdAccount = @IdAccount
		AND C.Active = 1
		AND D.IdAgent_Sales = ISNULL(@LoginIdAgent, D.IdAgent_Sales)
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)
		AND (
			NOT EXISTS (
				SELECT TOP 1 1
				FROM @IdLeadType
				)
			OR B.IdLeadType IN (
				SELECT Value
				FROM @IdLeadType
				)
			)

	INSERT INTO @FinalReportData (
		CompanyName
		,SaleAgent
		,DateClosed
		,AffinityPowering
		,AffinityImplementation
		,VelocityPowering
		,VelocityImplementation
		,LeadSource
		)
	SELECT CompanyName
		,SaleAgent
		,DateClosed
		,AffinityPowering
		,AffinityImplementation
		,VelocityPowering
		,VelocityImplementation
		,LeadSource
	FROM @ReportRecords

	INSERT INTO @FinalReportData (
		CompanyName
		,SaleAgent
		,DateClosed
		,AffinityPowering
		,AffinityImplementation
		,VelocityPowering
		,VelocityImplementation
		,LeadSource
		)
	SELECT ''
		,''
		,''
		,''
		,''
		,''
		,''
		,''

	DECLARE @ClosedLead AS TABLE (
		Id INT Identity
		,Total INT
		)

	INSERT INTO @ClosedLead (Total)
	SELECT COUNT(*)
	FROM @ReportRecords

	DECLARE @AffPow AS TABLE (
		Id INT Identity
		,Total INT
		)

	INSERT INTO @AffPow (Total)
	SELECT SUM(AffinityPowering)
	FROM @ReportRecords

	DECLARE @AffImp AS TABLE (
		Id INT Identity
		,Total INT
		)

	INSERT INTO @AffImp (Total)
	SELECT SUM(AffinityImplementation)
	FROM @ReportRecords

	DECLARE @VelPow AS TABLE (
		Id INT Identity
		,Total INT
		)

	INSERT INTO @VelPow (Total)
	SELECT SUM(VelocityPowering)
	FROM @ReportRecords

	DECLARE @VelImp AS TABLE (
		Id INT Identity
		,Total INT
		)

	INSERT INTO @VelImp (Total)
	SELECT SUM(VelocityImplementation)
	FROM @ReportRecords

	DECLARE @LeadSourceCountDetails AS TABLE (
		Id INT Identity
		,[LeadSource] VARCHAR(200)
		,[Count] INT
		)

	INSERT INTO @LeadSourceCountDetails (
		[LeadSource]
		,[Count]
		)
	SELECT [LeadSource]
		,COUNT([LeadSource])
	FROM @ReportRecords
	WHERE ISNULL([LeadSource], '') <> ''
	GROUP BY [LeadSource]

	DECLARE @SaleAgentCountDetails AS TABLE (
		Id INT Identity
		,[SaleAgent] VARCHAR(200)
		,[Count] INT
		)

	INSERT INTO @SaleAgentCountDetails (
		[SaleAgent]
		,[Count]
		)
	SELECT CASE 
			WHEN ISNULL([SaleAgent], '') = ''
				THEN 'No Agent'
			ELSE [SaleAgent]
			END
		,COUNT([SaleAgent])
	FROM @ReportRecords
	GROUP BY SaleAgent

	DECLARE @MinId INT = 1
		,@MaxId INT
		,@MaxIdAgent INT
		,@MaxIdLeadType INT
		,@SaleAgentCount VARCHAR(300)
		,@LeadSourceCount VARCHAR(300)
		,@TotalClosedDeal VARCHAR(300)
		,@TotalAffPow VARCHAR(300)
		,@TotalAffImp VARCHAR(300)
		,@TotalVelPow VARCHAR(300)
		,@TotalVelImp VARCHAR(300)

	SET @MaxIdAgent = (
			SELECT MAX(Id)
			FROM @SaleAgentCountDetails
			)
	SET @MaxIdLeadType = (
			SELECT MAX(Id)
			FROM @LeadSourceCountDetails
			)

	IF @MaxIdAgent < @MaxIdLeadType
	BEGIN
		SET @MaxId = @MaxIdLeadType
	END
	ELSE
	BEGIN
		SET @MaxId = @MaxIdAgent
	END

	WHILE (@MinId <= @MaxId)
	BEGIN
		SET @LeadSourceCount = (
				SELECT [LeadSource] + ' - ' + CAST([Count] AS VARCHAR)
				FROM @LeadSourceCountDetails
				WHERE Id = @MinId
				)
		SET @SaleAgentCount = (
				SELECT [SaleAgent] + ' - ' + CAST([Count] AS VARCHAR)
				FROM @SaleAgentCountDetails
				WHERE Id = @MinId
				)
		SET @TotalClosedDeal = (
				SELECT 'Total - ' + CAST([Total] AS VARCHAR)
				FROM @ClosedLead
				WHERE Id = @MinId
				)
		SET @TotalAffPow = (
				SELECT 'Total - ' + CAST([Total] AS VARCHAR)
				FROM @AffPow
				WHERE Id = @MinId
				)
		SET @TotalAffImp = (
				SELECT 'Total - ' + CAST([Total] AS VARCHAR)
				FROM @AffImp
				WHERE Id = @MinId
				)
		SET @TotalVelPow = (
				SELECT 'Total - ' + CAST([Total] AS VARCHAR)
				FROM @VelPow
				WHERE Id = @MinId
				)
		SET @TotalVelImp = (
				SELECT 'Total - ' + CAST([Total] AS VARCHAR)
				FROM @VelImp
				WHERE Id = @MinId
				)

		INSERT INTO @FinalReportData (
			SaleAgent
			,DateClosed
			,AffinityPowering
			,AffinityImplementation
			,VelocityPowering
			,VelocityImplementation
			,LeadSource
			)
		SELECT @SaleAgentCount
			,@TotalClosedDeal
			,@TotalAffPow
			,@TotalAffImp
			,@TotalVelPow
			,@TotalVelImp
			,@LeadSourceCount

		SET @MinId = @MinId + 1
	END

	SELECT '<center>' + ISNULL(CompanyName, '') + '</center>' AS [Company Name]
		,'<center>' + ISNULL([SaleAgent], '') + '</center>' AS [Sale Agent]
		,'<center>' + ISNULL(DateClosed, '') + '</center>' AS [Date Closed]
		,'<center>' + ISNULL(AffinityPowering, '') + '</center>' AS [Affinity Powering]
		,'<center>' + ISNULL(AffinityImplementation, '') + '</center>' AS [Affinity Implementation]
		,'<center>' + ISNULL(VelocityPowering, '') + '</center>' AS [Velocity Powering]
		,'<center>' + ISNULL(VelocityImplementation, '') + '</center>' AS [Velocity Implementation]
		,'<center>' + ISNULL(LeadSource, '') + '</center>' AS [Lead Source]
	FROM @FinalReportData
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetCustomerClosedDeals
	TO [crm]