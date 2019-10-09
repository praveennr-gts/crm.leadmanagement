SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetCustomerResponsiveLaunchDate') IS NOT NULL
	DROP PROCEDURE usp_Report_GetCustomerResponsiveLaunchDate
GO

CREATE PROCEDURE [dbo].[usp_Report_GetCustomerResponsiveLaunchDate] -- 434,435,''
	@IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@IdAgent NVARCHARTVP READONLY
AS
BEGIN
	DECLARE @AgentFlag BIT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1;

	WITH #ActiveClients
	AS (
		SELECT a.IdLead
			,b.FirstName + ' ' + b.LastName AS [Client Name]
			,c.DateCreated AS [Launch Date]
		FROM dbo.Lead a
		INNER JOIN dbo.Contact b ON a.IdContact = b.idcontact
		INNER JOIN dbo.GTS_CustomerLaunch c ON a.Idlead = c.Idlead
		LEFT JOIN @IdAgent T ON b.IdAgent = T.Value
		WHERE b.IdContactStatus = 1000
			AND c.IdLaunchStatus = 1000
			AND (
				@AgentFlag = 0
				OR T.Value IS NOT NULL
				)
		)
	SELECT a.[Client Name]
		,CONVERT(VARCHAR, a.[Launch Date], 120) AS 'Launch Date'
		,ISNULL(CONVERT(VARCHAR, b.DateCreated, 120), '') AS 'Responsive Launch Date'
	FROM #ActiveClients a
	LEFT JOIN GTS_CustomerLaunch b ON a.Idlead = b.idlead
		AND IdLaunchStatus = 1100
	ORDER BY a.[Client Name]
END
GO

GRANT EXEC
	ON [dbo].[usp_Report_GetCustomerResponsiveLaunchDate]
	TO [crm]