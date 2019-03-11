SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetFollowUpLeads_ByIdAgent') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetFollowUpLeads_ByIdAgent
GO

CREATE PROCEDURE usp_Utility_GetFollowUpLeads_ByIdAgent @IdWebsite INT
	,@Type VARCHAR(30)
	,@Rules VARCHAR(1000)
	,@IdAgent VARCHAR(30)
AS
BEGIN
	DECLARE @IdType INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdAppUser INT
		,@IdPermission INT
		,@FollowUpSMS BIT
		,@FollowUpEmail BIT
		,@FollowUpCalendar BIT
		,@FollowUpLead FollowUpLeadTVP
		,@AgentEmail VARCHAR(200)
		,@AgentPhone VARCHAR(20)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAppUser = IdAppUser
		,@FollowUpSMS = FollowUpSMS
		,@FollowUpEmail = FollowUpEmail
		,@FollowUpCalendar = FollowUpCalendar
	FROM AppUser
	WHERE IdRecord = @IdAgent

	IF dbo.udf_IsUserAuthorized(@IdappUser, 'view-followup-lead') = 1
	BEGIN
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

		INSERT INTO @FollowUpLead
		SELECT a.NAME AS 'Contact Name'
			,e.StatusName
			,f.Email AS 'Contact Email'
			,g.Phone AS 'Contact Phone'
		FROM contact a
		INNER JOIN lead b ON a.idcontact = b.idcontact
		INNER JOIN Cache_ParentAccounts c ON a.IdAccountGroup = c.IdAccountGroup
			AND a.IdAccount = c.IdAccount
			AND c.IdWebsite = @IdWebsite
		INNER JOIN LeadStatus d ON b.IdLeadStatus = d.IdLeadStatus
		INNER JOIN #RuleStauses e ON d.NAME = e.StatusName
		LEFT JOIN ContactEmails f ON a.IdContact = f.IdContact
			AND f.[Primary] = 1
		LEFT JOIN ContactPhones g ON a.IdContact = g.IdContact
			AND g.[Primary] = 1
		WHERE a.Active = 1
			AND isnull(a.idagent, '') = @IdAgent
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

		SELECT NAME AS 'Contact Name'
			,StatusName
			,Email AS 'Contact Email'
			,Phone AS 'Contact Phone'
		FROM @FollowUpLead
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetFollowUpLeads_ByIdAgent
	TO [crm]