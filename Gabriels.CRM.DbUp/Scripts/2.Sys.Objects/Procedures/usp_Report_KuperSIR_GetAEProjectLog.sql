SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_KuperSIR_GetAEProjectLog') IS NOT NULL
	DROP PROCEDURE usp_Report_KuperSIR_GetAEProjectLog
GO

CREATE PROCEDURE [dbo].[usp_Report_KuperSIR_GetAEProjectLog] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent NVARCHARTVP READONLY
AS
BEGIN
	DECLARE @AgentFlag BIT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1

	--------------------------------------------------------
	-- Clean Dates
	--------------------------------------------------------
	IF @StartDate = @EndDate
	BEGIN
		SET @EndDate = DATEADD(D, 1, @StartDate)
	END

	CREATE TABLE #AgentName (
		IdLogAEProject INT
		,Name VARCHAR(200)
		)

	INSERT INTO #AgentName
	SELECT a.IdLogAEProject
		,b.AgentNameFirst + ' ' + b.AgentNameLast
	FROM dbo.Log_KuperSIR_AEProject a WITH (NOLOCK)
	LEFT JOIN dbo.Cache_Agent b WITH (NOLOCK) ON ',' + a.IdAgents + ',' LIKE '%,' + b.IdAgent + ',%'
		AND b.IdWebsite = 452
	WHERE a.DateCreated > @StartDate
		AND a.DateCreated < @EndDate
		AND ISNULL(a.Active, 'Y') = 'Y'

	CREATE TABLE #AEProjectLog (
		IdLogAEProject INT
		,DATE VARCHAR(100)
		,Staff VARCHAR(200)
		,Project VARCHAR(MAX)
		,Interaction VARCHAR(MAX)
		,Rating INT
		,Comments VARCHAR(MAX)
		,Attachment VARCHAR(MAX)
		,[Remove AE Project] VARCHAR(MAX)
		)

	INSERT INTO #AEProjectLog
	SELECT IdLogAEProject
		,[Date] = CONVERT(VARCHAR, a.DateCreated, 101)
		,[Staff] = ap.FirstName + ' ' + ap.LastName
		,[Project] = b.Name + CASE 
			WHEN a.Category <> ''
				THEN '<br/>[' + a.Category + ']'
			ELSE ''
			END + '<br/>' + a.[Description] + CASE 
			WHEN d.Title IS NOT NULL
				THEN '<br/><a href="/ListingDetail/' + d.IdRecord + '" target="_blank">' + d.Title + '</a>'
			ELSE ''
			END
		,[Interaction] = 'Via: ' + a.InteractionVia + '<br/>Time: ' + CONVERT(VARCHAR, a.TimeSpent) + ' mins' + '<br/>Cost: ' + CONVERT(VARCHAR, a.ProjectValue) + CASE 
			WHEN a.IsCharged = 'Y'
				THEN ' (CHARGED)'
			ELSE ''
			END
		,
		--[Agent]			= c.AgentNameFirst + ' ' + c.AgentNameLast,
		[Rating] = a.Rating
		,[Comments] = [a].[Comments]
		,(
			CASE 
				WHEN (
						ISNULL(a.Projectfiles, '') <> ''
						AND ISNULL(a.ProjectUrls, '') <> ''
						)
					THEN '<a href="' + Replace(a.Projectfiles, ',', '" target="_blank"><i class="icon-link icon"></i></a> 
			<br/> <a href="') + '" target="_blank"><i class="icon-link icon"></i></a><br/>' + '<a href="' + Replace(a.ProjectUrls, ',', '" target="_blank"><i class="icon-link icon"></i></a>
			 <br/> <a href="') + '" target="_blank"><i class="icon-link icon"></i></a><br/>'
				WHEN (
						ISNULL(a.Projectfiles, '') <> ''
						AND ISNULL(a.ProjectUrls, '') = ''
						)
					THEN '<a href="' + Replace(a.Projectfiles, ',', '" target="_blank"><i class="icon-link icon"></i></a> 
			<br/> <a href="') + '" target="_blank"><i class="icon-link icon"></i></a>'
				WHEN (
						ISNULL(a.Projectfiles, '') = ''
						AND ISNULL(a.ProjectUrls, '') <> ''
						)
					THEN '<a href="' + Replace(a.ProjectUrls, ',', '" target="_blank"><i class="icon-link icon"></i></a> 
			<br/> <a href="') + '" target="_blank"><i class="icon-link icon"></i></a>'
				ELSE ''
				END
			) AS Attachment
		,[Remove AE Project] = '<center><button data-action="Delete" class="btn btn-danger btn-reportAction" data-id="' + CONVERT(VARCHAR, a.[IdLogAEProject]) + '"><i class="icon-trash"></i></button></center>'
	FROM dbo.Log_KuperSIR_AEProject a WITH (NOLOCK)
	INNER JOIN dbo.Configuration_KuperSIR_AEProject b WITH (NOLOCK) ON a.IdAEProject = b.IdAEProject
	LEFT JOIN dbo.AppUser ap WITH (NOLOCK) ON a.IdAppUser = ap.IdAppUser
	--LEFT JOIN dbo.Cache_Agent c ON a.IdAgents = c.IdAgent AND c.IdWebsite = 452 --Kuper SIR
	LEFT JOIN dbo.RecordLookup d WITH (NOLOCK) ON a.IdListings = d.IdRecord
	LEFT JOIN @IdAgent T ON a.IdAgents = T.Value
	WHERE a.DateCreated > @StartDate
		AND a.DateCreated < @EndDate
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)
		AND (
			ap.IdAppUser = @IdUser
			OR EXISTS (
				SELECT *
				FROM dbo.AppUser WITH (NOLOCK)
				WHERE dbo.udf_IsUserAuthorized(IdAppUser, 'view-reports') = 1
					AND IdAppUser = @IdUser
				)
			)
		AND ISNULL(a.Active, 'Y') = 'Y'
	ORDER BY a.DateCreated DESC

	SELECT DISTINCT #AEProjectLog.DATE
		,#AEProjectLog.Staff
		,#AEProjectLog.Project
		,#AEProjectLog.Interaction
		,STUFF((
				SELECT DISTINCT ', ' + #AgentName.Name
				FROM #AgentName
				INNER JOIN #AEProjectLog ae ON #AgentName.IdLogAEProject = ae.IdLogAEProject
				WHERE #AEProjectLog.IdLogAEProject = ae.IdLogAEProject
				FOR XML PATH('')
				), 1, 1, '') Agent
		,#AEProjectLog.Rating
		,#AEProjectLog.Comments
		,#AEProjectLog.Attachment
		,#AEProjectLog.[Remove AE Project]
	FROM #AEProjectLog
END
GO

GRANT EXEC
	ON [dbo].[usp_Report_KuperSIR_GetAEProjectLog]
	TO [crm]