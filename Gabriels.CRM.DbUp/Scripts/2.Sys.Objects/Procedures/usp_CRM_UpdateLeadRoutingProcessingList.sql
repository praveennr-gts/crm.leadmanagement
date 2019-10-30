SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateLeadRoutingProcessingList') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateLeadRoutingProcessingList
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateLeadRoutingProcessingList] @IdAccountGroup INT
	,@IdAccount INT
	,@IdRoutingEntity VARCHAR(50)
AS
BEGIN
	SET NOCOUNT ON

	----------------------------------------------------------------------------
	-- Temp Variables & Tables
	----------------------------------------------------------------------------
	DECLARE @RoutingList VARCHAR(MAX)
		,@ProcessingList VARCHAR(MAX)
		,@RoutingMode INT
		,@MaxOrderNo INT
		,@AccountHierarchy NVARCHAR(200)

	SELECT @AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	CREATE TABLE #ActiveRoutingEntities (
		OrderNo INT
		,IdRoutingEntity VARCHAR(50)
		)

	CREATE TABLE #ProcessingRoutingEntities (
		OrderNo INT
		,IdRoutingEntity VARCHAR(50)
		)

	CREATE TABLE #InactiveRoutingEntities (IdRoutingEntity VARCHAR(50))

	----------------------------------------------------------------------------
	-- Get Lead Routing Configuration Information
	----------------------------------------------------------------------------
	SELECT @RoutingList = RoutingAgentList
		,@ProcessingList = ProcessingAgentList
		,@RoutingMode = RoutingMode
	FROM Configuration_LeadRouting
	WHERE (AccountHierarchy = @AccountHierarchy)
		OR (
			IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
			)

	----------------------------------------------------------------------------
	-- Get Inactive Routing Entities
	----------------------------------------------------------------------------
	--Round Robin or Round Robin Floor Duty (Entity = Agent)
	IF @RoutingMode IN (
			0
			,2
			)
	BEGIN
		INSERT INTO #InactiveRoutingEntities (IdRoutingEntity)
		SELECT IdRecord
		FROM dbo.AppUser
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
			AND LeadRoutingEnabled = 'N'
	END
			--Pool Round Robin (Entity = Agent Team)
	ELSE IF @RoutingMode = 1
	BEGIN
		INSERT INTO #InactiveRoutingEntities (IdRoutingEntity)
		SELECT IdTeam
		FROM dbo.Team a
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
			AND (
				Active = 'N' --Inactive Team
				OR NOT EXISTS (
					SELECT *
					FROM dbo.TeamAgentAssociation x
					LEFT JOIN dbo.AppUser y ON x.IdAgent = y.IdRecord
					WHERE x.IdTeam = a.IdTeam
						AND ISNULL(y.LeadRoutingEnabled, 'Y') = 'Y'
					)
				) --No Lead Routing Agents on Team
	END

	----------------------------------------------------------------------------
	-- Get Full Routing Entities List (Active Entities Only)
	----------------------------------------------------------------------------
	INSERT INTO #ActiveRoutingEntities (
		OrderNo
		,IdRoutingEntity
		)
	SELECT OrderNo = a.Id
		,IdRoutingEntity = a.Value
	FROM dbo.Split(@RoutingList, ',') a
	WHERE ISNULL(a.Value, '') <> ''
		AND NOT EXISTS (
			SELECT *
			FROM #InactiveRoutingEntities
			WHERE IdRoutingEntity = a.Value
			)

	----------------------------------------------------------------------------
	-- Get Current Processing Entities List (Active Entities Only)
	----------------------------------------------------------------------------
	INSERT INTO #ProcessingRoutingEntities (
		OrderNo
		,IdRoutingEntity
		)
	SELECT OrderNo = a.Id
		,IdRoutingEntity = a.Value
	FROM dbo.Split(@ProcessingList, ',') a
	WHERE ISNULL(a.Value, '') <> ''
		AND EXISTS (
			SELECT *
			FROM #ActiveRoutingEntities
			WHERE IdRoutingEntity = a.Value
			)

	----------------------------------------------------------------------------
	-- Generate New Processing Agents List
	----------------------------------------------------------------------------
	---- Insert New, Missing or Reactived Agents ----
	SELECT @MaxOrderNo = MAX(OrderNo)
	FROM #ProcessingRoutingEntities

	INSERT INTO #ProcessingRoutingEntities (
		OrderNo
		,IdRoutingEntity
		)
	SELECT OrderNo = a.OrderNo + @MaxOrderNo
		,IdRoutingEntity = a.IdRoutingEntity
	FROM #ActiveRoutingEntities a
	WHERE NOT EXISTS (
			SELECT *
			FROM #ProcessingRoutingEntities
			WHERE IdRoutingEntity = a.IdRoutingEntity
			)

	---- Push Notified IdRoutingEntity to End of List ----
	SELECT @MaxOrderNo = MAX(OrderNo)
	FROM #ProcessingRoutingEntities

	UPDATE #ProcessingRoutingEntities
	SET OrderNo = OrderNo + @MaxOrderNo
	WHERE IdRoutingEntity IN (
			SELECT a.Value
			FROM dbo.Split(@IdRoutingEntity, ',') a
			WHERE ISNULL(a.Value, '') <> ''
			)

	----------------------------------------------------------------------------
	-- Update Lead Routing Configuration
	----------------------------------------------------------------------------
	UPDATE Configuration_LeadRouting
	SET ProcessingAgentList = STUFF((
				SELECT ',' + IdRoutingEntity
				FROM #ProcessingRoutingEntities
				ORDER BY OrderNo
				FOR XML PATH('')
				), 1, 1, '')
	WHERE (AccountHierarchy = @AccountHierarchy)
		OR (
			IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
			)

	SET NOCOUNT OFF
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateLeadRoutingProcessingList
	TO [crm]