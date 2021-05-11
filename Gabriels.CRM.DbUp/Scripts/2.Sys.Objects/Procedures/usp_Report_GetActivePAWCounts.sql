SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetActivePAWCounts] @IdAccountGroup INT = 1
	,@IdAccount INT = 1
	,@IdUser INT = ''
	,@IsRefresh INT = 0
AS
BEGIN
	DECLARE @START_DATE DATETIME
	DECLARE @END_DATE DATETIME
	DECLARE @FINAL_OUTPUT AS TABLE (
		TotalRecords INT
		,IdWebsite INT
		,CustomerName VARCHAR(100)
		,PAW_Count INT
		)

	--SET @START_DATE = DATEADD(mm, DATEDIFF(mm,0,getdate())-1,0)
	SET @START_DATE = CONVERT(DATETIME, CONVERT(VARCHAR, DATEADD(mm, DATEDIFF(mm, 0, getdate()) - 1, 0), 101) + ' 12:00:00 AM')
	--------- CONVERT(DATETIME,CONVERT(VARCHAR,DATEADD(MM,-2,GETDATE()),101)+' 12:00:00 AM')
	--SET @END_DATE = DATEADD(DAY, -(DAY(GETDATE())),GETDATE())
	SET @END_DATE = CONVERT(DATETIME, CONVERT(VARCHAR, DATEADD(DAY, - (DAY(GETDATE())), GETDATE()), 101) + ' 11:59:59 PM')

	--INSERT INTO @FINAL_OUTPUT 
	CREATE TABLE #temp (
		TotalRecords INT
		,IdWebsite INT
		,WebsiteName NVARCHAR(300)
		,Active_PAW INT
		)

	INSERT INTO #temp
	EXEC [172.20.20.20].[AdminTool_PremiumAgentWebsites].[atv4].[uspAdmin_Report_PAWAccounts_ActiveHistory] @IdAccountGroup = @IdAccountGroup --Int32 [Input]
		,@IdAccount = @IdAccount --Int32 [Input]
		,@SplitBy = N'Website' --String(7) [Input]
		,@DateFrom = @START_DATE --DateTime [Input]
		,@DateTo = @END_DATE --DateTime [Input]
		,@CurrentPage = 1 --Int64 [Input]
		,@PageSize = 1000 --Int32 [Input]
		,@SortByColumnName = NULL --String(255) [InputOutput]
		,@SortAscending = NULL --Boolean [InputOutput]
		,@SortableColumns = N'' --String(8000) [InputOutput]

	IF @IsRefresh = 1
	BEGIN
		TRUNCATE TABLE Cache_PAWCount;

		INSERT INTO Cache_PAWCount (
			Idwebsite
			,Customername
			,PAWCount
			)
		SELECT IdWebsite
			,WebsiteName
			,Active_PAW
		FROM #temp;

		UPDATE A
		SET Agentcount = (
				SELECT COUNT(*)
				FROM CRM.dbo.cache_Agent
				WHERE IdWebsite = A.idwebsite
				)
		FROM cache_PAWCount A
	END
	ELSE
		SELECT *
		FROM #temp
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetActivePAWCounts
	TO [crm]