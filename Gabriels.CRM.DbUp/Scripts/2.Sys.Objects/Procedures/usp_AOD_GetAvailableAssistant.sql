SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AOD_GetAvailableAssistant') IS NOT NULL
	DROP PROCEDURE usp_AOD_GetAvailableAssistant
GO

CREATE PROCEDURE [dbo].[usp_AOD_GetAvailableAssistant] @IdAppUserContext INT
	,@AODRequests dbo.type_AODTaskRequests READONLY
	,@IncludeBreakdown BIT = 0
AS
BEGIN
	/*
	DECLARE @Requests dbo.type_AODTaskRequests
	INSERT INTO @Requests(IdTaskType, StartDate, EndDate)
		VALUES (1, NULL, '2017-08-31 10:00:00'), (1, '2017-09-02 10:00:00', '2017-09-02 10:00:00')

	EXEC [usp_AOD_GetAvailableAssistant] @IdAppUser = 3, @AODRequests = @Requests, @IncludeBreakdown = 1
	*/
	SET NOCOUNT ON;

	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@RequestsCount INT
		,@IdAppUser INT

	-- define idaccount and idaccount group
	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@IdAppUser = IdAppUser
	FROM dbo.AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	-- get total number of requests
	SELECT @RequestsCount = COUNT(*)
	FROM @AODRequests

	-- create table to store requests - need this to create an identifying request number through the identity column
	CREATE TABLE #AODRequests (
		[IdRequest] INT IDENTITY(1, 1)
		,[IdTaskType] INT NOT NULL
		,[StartDate] DATETIME NULL
		,[EndDate] DATETIME NOT NULL
		,[AvailabilityType] BIT NOT NULL
		)

	-- get request availability types
	INSERT INTO #AODRequests
	SELECT requests.[IdTaskType]
		,requests.[StartDate]
		,requests.[EndDate]
		,taskTypes.[AvailabilityType]
	FROM @AODRequests requests
	INNER JOIN AOD_TaskType taskTypes ON requests.IdTaskType = taskTypes.IdTaskType

	-- full availability (1) can handle full (1) AND partial availability (0) tasks
	-- partial availability (0) can ONLY handle partial availability (0) tasks
	-- get list of users with matching availability types and types
	SELECT DISTINCT AR.IdRequest
		,AA.IdAppUser
		,AA.[Name] AS [AssistantName]
	-- add them to a temporary table
	INTO #AvailableAssistant
	FROM #AODRequests AR
	OUTER APPLY
		-- get availability for each aod request
		(
		SELECT AA.IdAppUser
			,LTRIM(RTRIM(ISNULL(AP.FirstName, '') + ' ' + ISNULL(AP.LastName, ''))) AS [Name]
		FROM AOD_AssistantAvailability AA
		INNER JOIN AppUser AP ON AA.IdAppUser = AP.IdAppUser
		INNER JOIN AOD_Assistants A ON A.IdAppUser = AP.IdAppUser
		WHERE 1 = 1
			-- check availability type
			AND AA.AvailabilityType >= AR.AvailabilityType
			-- check dates match
			AND (
				-- if this is an open ended task, then the end date of the request needs to be before the end date of any availability interval
				(
					AR.StartDate IS NULL
					AND (AR.EndDate <= AA.EndDate)
					)
				OR
				-- if this is a fixed task, then both the start date and the end date of the request need to fit into an availability interval
				(
					AR.StartDate IS NOT NULL
					AND (
						AR.StartDate BETWEEN AA.StartDate
							AND AA.EndDate
						)
					AND (
						AR.EndDate BETWEEN AA.StartDate
							AND AA.EndDate
						)
					)
				)
			-- check that users belong to the same account and account group
			AND AP.IdAccountGroup = @IdAccountGroup
			AND AP.IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
		) AA

	-- return the matched data
	SELECT IdAppUser
		,[AssistantName]
	FROM #AvailableAssistant AA
	WHERE IdAppUser IS NOT NULL
	-- group by id user
	GROUP BY IdAppUser
		,[AssistantName]
	-- and return only the mathing users that can handle all of the requests
	HAVING COUNT(*) = @RequestsCount

	-- if the a breakdown is required
	IF @IncludeBreakdown = 1
		SELECT AA.[IdRequest]
			,AA.[IdAppUser]
			,AA.[AssistantName]
		FROM #AvailableAssistant AA
		INNER JOIN #AODRequests AR ON AA.[IdRequest] = AR.[IdRequest]
END
GO

GRANT EXEC
	ON [dbo].[usp_AOD_GetAvailableAssistant]
	TO [crm]