SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Schedule_ProcessLeadRouting]
AS
BEGIN
	--07/08/15: CLM-1239 - Logic for new routing type "Round Robin - Floor Duty" added
	--Turn counting off
	SET NOCOUNT ON

	--------------------------------------------------------------------------
	-- Temporary Variables
	--------------------------------------------------------------------------
	DECLARE @IdLead INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@RoutingAgentList VARCHAR(4000)
		,@RoutingAgentListTVP NVarCharTVP
		,@DateModified DATETIME
		,@OrderNo INT

	--------------------------------------------------------------------------
	-- Get Round Robin Floor Duty Routing List for Update
	--------------------------------------------------------------------------
	SELECT IdAccountGroup = a.IdAccountGroup
		,IdAccount = a.IdAccount
		,RoutingAgentList_Old = a.RoutingAgentList
		,DateModified = a.DateModified
		,IdLeadRoutingFloorDuty = b.IdLeadRoutingFloorDuty
		,RoutingAgentList_New = b.RoutingAgentList
		,StartDate = b.StartDate
		,EndDate = b.EndDate
		,FreezeRouting = b.FreezeRouting
		,OrderNo = ROW_NUMBER() OVER (
			PARTITION BY 1 ORDER BY a.IdAccountGroup
				,a.IdAccount
			)
	INTO #RoundRobinRoutingList
	FROM dbo.Configuration_LeadRouting a
	INNER JOIN dbo.Configuration_LeadRouting_FloorDuty b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE a.RoutingMode = 2
		AND a.Active = 'Y'
		AND GETDATE() >= b.StartDate
		AND GETDATE() < b.EndDate
		AND b.IsApplied = 0

	--------------------------------------------------------------------------
	-- Get Leads to End Routing
	--------------------------------------------------------------------------
	--Checks to determine whether previous leads need to have routing end and agents manually assigned
	--Check 1: Shift is an unfrozen shift and the previous shift had a different routing list
	--Check 2: Shift is an unfrozen shift, previous shift has the same routing list, but some leads were from several shifts before that have 
	--			a different routing list (created during a frozen period)
	SELECT DISTINCT a.IdLead
		,a.LastActivated
	INTO #EndRoutingList
	FROM dbo.Process_LeadRouting a
	INNER JOIN dbo.Lead b ON a.IdLead = b.IdLead
	INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
	LEFT JOIN Configuration_LeadRouting_FloorDuty d ON c.IdAccountGroup = d.IdAccountGroup
		AND c.IdAccount = d.IdAccount
		AND a.LastActivated >= d.StartDate
		AND a.LastActivated < d.EndDate
	WHERE EXISTS (
			SELECT *
			FROM #RoundRobinRoutingList
			WHERE IdAccountGroup = c.IdAccountGroup
				AND IdAccount = c.IdAccount
				AND a.LastActivated < StartDate
				AND FreezeRouting = 0
				AND (
					RoutingAgentList_Old <> RoutingAgentList_New
					OR RoutingAgentList_New <> ISNULL(d.RoutingAgentList, '')
					)
			)
		AND ISNULL(A.NotifiedAgentList, '') <> ''

	--------------------------------------------------------------------------
	-- End Routing for Affected Leads
	--------------------------------------------------------------------------
	SELECT @IdLead = MIN(IdLead)
	FROM #EndRoutingList

	WHILE @IdLead IS NOT NULL
	BEGIN
		EXEC usp_Utility_CompleteLeadRouting @IdLead = @IdLead
			,@Comments = 'Automated Lead Routing Completed. Please Assign Manually.'

		SELECT @IdLead = MIN(IdLead)
		FROM #EndRoutingList
		WHERE IdLead > @IdLead
	END

	--------------------------------------------------------------------------
	-- Update Round Robin Floor Duty Routing Lists
	--------------------------------------------------------------------------
	SELECT @OrderNo = MIN(OrderNo)
	FROM #RoundRobinRoutingList

	WHILE @OrderNo IS NOT NULL
	BEGIN
		SELECT @IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
			,@RoutingAgentList = RoutingAgentList_New
			,@DateModified = GETDATE()
		FROM #RoundRobinRoutingList

		INSERT INTO @RoutingAgentListTVP
		SELECT a.Value
		FROM dbo.Split(@RoutingAgentList, ',') a
		WHERE ISNULL(a.Value, '') <> ''

		EXEC usp_CRM_UpdateLeadRoutingConfiguration @IdAccountGroup = @IdAccountGroup
			,@IdAccount = @IdAccount
			,@Active = 'Y'
			,@RoutingMode = 2
			,@RoutingAgentList = @RoutingAgentListTVP
			,@DateModified = @DateModified

		SELECT @OrderNo = MIN(OrderNo)
		FROM #RoundRobinRoutingList
		WHERE OrderNo > @OrderNo
	END

	--------------------------------------------------------------------------
	-- Mark Floor Duty Picked Up
	--------------------------------------------------------------------------
	UPDATE dbo.Configuration_LeadRouting_FloorDuty
	SET IsApplied = 1
	WHERE IdLeadRoutingFloorDuty IN (
			SELECT IdLeadRoutingFloorDuty
			FROM #RoundRobinRoutingList
			)

	DELETE P
	FROM dbo.Process_LeadRouting P
	INNER JOIN [Lead] L ON P.IdLead = L.IdLead
	INNER JOIN Contact C ON L.IdContact = C.IdContact
	WHERE C.Active = 0

	--------------------------------------------------------------------------
	-- Return List of Leads for Routing
	--------------------------------------------------------------------------
	--Turn counting back on
	SET NOCOUNT OFF

	SELECT IdLead = a.IdLead
		,Seq = ROW_NUMBER() OVER (
			PARTITION BY c.IdAccount
			,c.IdAccountGroup ORDER BY a.LastActivated
			)
	FROM dbo.Process_LeadRouting a WITH (NOLOCK)
	INNER JOIN Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
	INNER JOIN Contact c WITH (NOLOCK) ON b.IdContact = c.IdContact
		AND c.Active = 1
	WHERE DATEADD(MINUTE, Interval, LastActivated) < GETDATE()
		AND ISNULL(IsRouting, 0) = 0
END
GO


GRANT EXEC
	ON [dbo].usp_Schedule_ProcessLeadRouting
	TO [crm]