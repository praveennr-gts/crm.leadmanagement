SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetFollowUpJobs_MatchingAgent') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetFollowUpJobs_MatchingAgent
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetFollowUpJobs_MatchingAgent] ---561,'monthly','{"hot-30": 14, "warm-40": 30, "cold-50": 180}'
	@IdWebsite INT
	,@Type VARCHAR(30)
	,@Rules VARCHAR(1000)
AS
BEGIN
	DECLARE @IdType INT
		,@IdWebsite_Status INT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_ContactStatus WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
		SET @IdWebsite_Status = @IdWebsite

	IF @Type = 'Daily'
		SET @IdType = 1

	IF @Type = 'weekly'
		SET @IdType = 7

	IF @Type = 'monthly'
		SET @IdType = 30
	SET @Rules = LTRIM(RTRIM(@Rules))
	SET @Rules = REPLACE(@Rules, '"', '')
	SET @Rules = REPLACE(@Rules, ' ', '')

	IF LEFT(@Rules, 1) = '{'
		AND RIGHT(@Rules, 1) = '}'
	BEGIN
		SET @Rules = STUFF(LEFT(@Rules, LEN(@Rules) - 1), 1, 1, '')
	END

	CREATE TABLE #RulesSplit (Rules VARCHAR(100))

	INSERT INTO #RulesSplit
	SELECT a.Value
	FROM dbo.Split(@Rules, ',') a
	WHERE ISNULL(a.Value, '') <> ''

	CREATE TABLE #RuleStauses (
		StatusName VARCHAR(100)
		,IdActiviteDays INT
		)

	INSERT INTO #RuleStauses
	SELECT left(Rules, charindex(':', Rules) - 1)
		,right(Rules, len(Rules) - charindex(':', Rules))
	FROM #RulesSplit

	SELECT *
	FROM #RuleStauses

	SELECT DISTINCT a.IdAgent, c.AccountHierarchy
	FROM contact a WITH (NOLOCK)
	INNER JOIN lead b WITH (NOLOCK) ON a.idcontact = b.idcontact
	INNER JOIN Cache_ParentAccounts c WITH (NOLOCK) ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
	---AND c.IdWebsite = @IdWebsite
	INNER JOIN dbo.Configuration_ContactStatus d WITH (NOLOCK) ON a.IdContactStatus = d.IdContactStatus
		AND d.IdWebsite = @IdWebsite_Status
	INNER JOIN #RuleStauses e ON d.[Key] = e.StatusName
	WHERE a.Active = 1
		AND isnull(a.idagent, '') <> ''
		AND (
			(
				d.Name = 'hot'
				AND b.DateLastActive > DateAdd(dd, - (@IdType + e.IdActiviteDays), Getdate())
				AND b.DateLastActive < DateAdd(dd, - e.IdActiviteDays, Getdate())
				)
			OR (
				d.Name = 'New'
				AND b.DateLastActive > DateAdd(dd, - (@IdType + e.IdActiviteDays), Getdate())
				AND b.DateLastActive < DateAdd(dd, - e.IdActiviteDays, Getdate())
				)
			OR (
				d.Name = 'warm'
				AND b.DateLastActive > DateAdd(dd, - (@IdType + e.IdActiviteDays), Getdate())
				AND b.DateLastActive < DateAdd(dd, - e.IdActiviteDays, Getdate())
				)
			OR (
				d.Name = 'cold'
				AND b.DateLastActive > DateAdd(dd, - (@IdType + e.IdActiviteDays), Getdate())
				AND b.DateLastActive < DateAdd(dd, - e.IdActiviteDays, Getdate())
				)
			OR (
				d.Name = 'Closed'
				AND b.DateLastActive > DateAdd(dd, - (@IdType + e.IdActiviteDays), Getdate())
				AND b.DateLastActive < DateAdd(dd, - e.IdActiviteDays, Getdate())
				)
			OR (
				d.Name = 'Network'
				AND b.DateLastActive > DateAdd(dd, - (@IdType + e.IdActiviteDays), Getdate())
				AND b.DateLastActive < DateAdd(dd, - e.IdActiviteDays, Getdate())
				)
			OR (
				d.Name = 'Business'
				AND b.DateLastActive > DateAdd(dd, - (@IdType + e.IdActiviteDays), Getdate())
				AND b.DateLastActive < DateAdd(dd, - e.IdActiviteDays, Getdate())
				)
			)
END
GO

GRANT EXEC
	ON [dbo].[usp_Utility_GetFollowUpJobs_MatchingAgent]
	TO [crm]