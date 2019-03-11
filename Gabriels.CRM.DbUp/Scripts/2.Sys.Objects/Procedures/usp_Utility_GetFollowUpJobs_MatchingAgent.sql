SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetFollowUpJobs_MatchingAgent') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetFollowUpJobs_MatchingAgent
GO

CREATE PROCEDURE usp_Utility_GetFollowUpJobs_MatchingAgent @IdWebsite INT
	,@Type VARCHAR(30)
	,@Rules VARCHAR(1000)
AS
BEGIN
	DECLARE @IdType INT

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

	SELECT DISTINCT a.IdAgent
	FROM contact a
	INNER JOIN lead b ON a.idcontact = b.idcontact
	INNER JOIN Cache_ParentAccounts c ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
		AND c.IdWebsite = @IdWebsite
	INNER JOIN LeadStatus d ON b.IdLeadStatus = d.IdLeadStatus
	INNER JOIN #RuleStauses e ON d.NAME = e.StatusName
	WHERE a.Active = 1
		AND isnull(a.idagent, '') <> ''
		AND (
			(
				e.StatusName = 'hot'
				AND b.DateLastActive > DateAdd(dd, - (@IdType + e.IdActiviteDays), Getdate())
				AND b.DateLastActive < DateAdd(dd, - e.IdActiviteDays, Getdate())
				)
			OR (
				e.StatusName = 'New'
				AND b.DateLastActive > DateAdd(dd, - (@IdType + e.IdActiviteDays), Getdate())
				AND b.DateLastActive < DateAdd(dd, - e.IdActiviteDays, Getdate())
				)
			OR (
				e.StatusName = 'warm'
				AND b.DateLastActive > DateAdd(dd, - (@IdType + e.IdActiviteDays), Getdate())
				AND b.DateLastActive < DateAdd(dd, - e.IdActiviteDays, Getdate())
				)
			OR (
				e.StatusName = 'cold'
				AND b.DateLastActive > DateAdd(dd, - (@IdType + e.IdActiviteDays), Getdate())
				AND b.DateLastActive < DateAdd(dd, - e.IdActiviteDays, Getdate())
				)
			OR (
				e.StatusName = 'Closed'
				AND b.DateLastActive > DateAdd(dd, - (@IdType + e.IdActiviteDays), Getdate())
				AND b.DateLastActive < DateAdd(dd, - e.IdActiviteDays, Getdate())
				)
			OR (
				e.StatusName = 'Network'
				AND b.DateLastActive > DateAdd(dd, - (@IdType + e.IdActiviteDays), Getdate())
				AND b.DateLastActive < DateAdd(dd, - e.IdActiviteDays, Getdate())
				)
			OR (
				e.StatusName = 'Business'
				AND b.DateLastActive > DateAdd(dd, - (@IdType + e.IdActiviteDays), Getdate())
				AND b.DateLastActive < DateAdd(dd, - e.IdActiviteDays, Getdate())
				)
			)
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetFollowUpJobs
	TO [crm]