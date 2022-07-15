SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE 	OR ALTER PROC usp_CRM_PostWelComeEmailNotificationForCityHomeAppUsers
AS
BEGIN
	IF OBJECT_ID(N'tempdb..#CityHomeAppUsers') IS NOT NULL
	BEGIN
		DROP TABLE #CityHomeAppUsers
	END

	;with cte_PostEmails
	AS
	(
	SELECT IdAppUser		
		,DATEDIFF(HH, DateCreated, GETDATE()) AS HoursDiff
		,EmailNotification24Hrs
		,EmailNotification48Hrs	
	FROM PostEmails_CityHomeAppUsers
	WHERE DATEDIFF(HH, DateCreated, GETDATE()) IN (24,48)
	)
	SELECT * INTO #CityHomeAppUsers 
	FROM cte_PostEmails 
	

	IF EXISTS (
			SELECT TOP 1 1
			FROM #CityHomeAppUsers
			WHERE HoursDiff = 24
				AND EmailNotification24Hrs = 0
			)
	BEGIN
		INSERT INTO Queue_EmailNotification (
			IdNotificationType
			,ProcessStatus
			,Comments
			,IdAppUser
			)
		SELECT IdNotificationType = 57
			,ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			,Comments = 'Thank You Again - 24 Hours Post Initial'
			,IdAppUser = a.IdAppUser
		FROM #CityHomeAppUsers a
		WHERE HoursDiff = 24
			AND EmailNotification24Hrs = 0

		UPDATE A
		SET A.EmailNotification24Hrs = 1
		FROM PostEmails_CityHomeAppUsers A
		INNER JOIN #CityHomeAppUsers B ON B.IdAppUser = A.IdAppUser
		WHERE HoursDiff = 24
			AND A.EmailNotification24Hrs = 0
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM #CityHomeAppUsers
			WHERE HoursDiff = 48
				AND EmailNotification48Hrs = 0
			)
	BEGIN
		INSERT INTO Queue_EmailNotification (
			IdNotificationType
			,ProcessStatus
			,Comments
			,IdAppUser
			)
		SELECT IdNotificationType = 58
			,ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			,Comments = 'Logging Into Velocity - 48 Hours Post Initial Registration'
			,IdAppUser = a.IdAppUser
		FROM #CityHomeAppUsers a
		WHERE HoursDiff = 48
			AND EmailNotification48Hrs = 0

		UPDATE A
		SET A.EmailNotification48Hrs = 1
		FROM PostEmails_CityHomeAppUsers A
		INNER JOIN #CityHomeAppUsers B ON B.IdAppUser = A.IdAppUser
		WHERE HoursDiff = 48
			AND A.EmailNotification48Hrs = 0
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_PostWelComeEmailNotificationForCityHomeAppUsers]
	TO [crm]