SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetFollowUpJobs') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetFollowUpJobs
GO

CREATE PROCEDURE usp_Utility_GetFollowUpJobs @Interval INT
AS
BEGIN
	CREATE TABLE #MatchingClients (
		IdWebsite INT
		,UTCOffSetHours INT
		)

	INSERT INTO #MatchingClients
	SELECT b.IdWebsite
		,ISNULL(a.UTCOffSetMinutes / 60, 0)
	FROM Configuration_Feature a
	INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE [dbo].[udf_CRM_GetConfigurationInfoKeyValue](a.Configuration, 'enableFollowUpLead') = 'true'

	CREATE TABLE #MatchingConfig (
		IdWebsite INT
		,MatchingIdWebsite INT
		)

	INSERT INTO #MatchingConfig (
		IdWebsite
		,MatchingIdWebsite
		)
	SELECT a.IdWebsite
		,MAX(b.IdWebsite)
	FROM #MatchingClients a
	INNER JOIN Configuration_FollowUpLead b ON a.IdWebsite = b.IdWebsite
		OR b.IdWebsite = 0
	GROUP BY a.IdWebsite

	CREATE TABLE #MatchingJobs (
		IdWebsite INT
		,Type VARCHAR(30)
		,Rules VARCHAR(1000)
		)

	INSERT INTO #MatchingJobs (
		IdWebsite
		,Type
		,Rules
		)
	SELECT a.IdWebsite
		,'Daily'
		,c.Rules
	FROM #MatchingClients a
	INNER JOIN #MatchingConfig b ON a.IdWebsite = b.IdWebsite
	INNER JOIN Configuration_FollowUpLead c ON b.MatchingIdWebsite = c.IdWebsite
	WHERE convert(TIME(0), DateAdd(minute, - @Interval, Dateadd(hh, UTCOffSetHours, Getdate()))) < convert(TIME(0), c.DailyRunTime)
		AND convert(TIME(0), c.DailyRunTime) < Convert(TIME(0), Dateadd(hh, UTCOffSetHours, Getdate()))
	
	UNION
	
	SELECT a.IdWebsite
		,'Weekly'
		,c.Rules
	FROM #MatchingClients a
	INNER JOIN #MatchingConfig b ON a.IdWebsite = b.IdWebsite
	INNER JOIN Configuration_FollowUpLead c ON b.MatchingIdWebsite = c.IdWebsite
	WHERE convert(TIME(0), DateAdd(minute, - @Interval, Dateadd(hh, UTCOffSetHours, Getdate()))) < convert(TIME(0), c.WeeklyRunTime)
		AND convert(TIME(0), c.WeeklyRunTime) < Convert(TIME(0), Dateadd(hh, UTCOffSetHours, Getdate()))
	
	UNION
	
	SELECT a.IdWebsite
		,'Monthly'
		,c.Rules
	FROM #MatchingClients a
	INNER JOIN #MatchingConfig b ON a.IdWebsite = b.IdWebsite
	INNER JOIN Configuration_FollowUpLead c ON b.MatchingIdWebsite = c.IdWebsite
	WHERE convert(TIME(0), DateAdd(minute, - @Interval, Dateadd(hh, UTCOffSetHours, Getdate()))) < convert(TIME(0), c.MonthlyRunTime)
		AND convert(TIME(0), c.MonthlyRunTime) < Convert(TIME(0), Dateadd(hh, UTCOffSetHours, Getdate()))

	SELECT *
	FROM #MatchingJobs
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetFollowUpJobs
	TO [crm]