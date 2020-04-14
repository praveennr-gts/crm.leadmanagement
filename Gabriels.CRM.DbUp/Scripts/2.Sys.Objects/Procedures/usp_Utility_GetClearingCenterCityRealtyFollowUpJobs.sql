SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetClearingCenterCityRealtyFollowUpJobs') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetClearingCenterCityRealtyFollowUpJobs
GO

CREATE PROCEDURE usp_Utility_GetClearingCenterCityRealtyFollowUpJobs @Interval INT
	,@AssignmentType VARCHAR(100) = NULL
AS
BEGIN
	DECLARE @ReturnCityRealtyUsers BIT = 0
		,@ReturnClearingCenterUsers BIT = 0
		,@UTCOffSetHours INT = 0

	IF ISNULL(@AssignmentType, '') = ''
	BEGIN
		SET @ReturnCityRealtyUsers = 1
		SET @ReturnClearingCenterUsers = 1
	END

	IF ISNULL(@AssignmentType, '') = 'city-realty'
		SET @ReturnCityRealtyUsers = 1

	IF ISNULL(@AssignmentType, '') = 'clearing-center'
		SET @ReturnClearingCenterUsers = 1

	SELECT a.IdWebsite
		,'Daily' AS Type
		,a.Rules
		,e.IdAppUser
		,e.AccountHierarchy
		,CASE 
			WHEN e.RecordType = 2
				THEN e.IdRecord
			ELSE NULL
			END AS IdAgent
		,'city-realty' AS AssignmentType
	FROM Configuration_FollowUpLead a
	INNER JOIN Roles b ON a.IdWebsite = b.IdWebsite
	INNER JOIN AppUser_Context_Roles c ON b.IdRole = c.IdRole
	INNER JOIN AppUser_Contexts d ON c.IdAppUserContext = d.IdAppUserContext
	INNER JOIN AppUser e ON d.IdAppUser = e.IdAppUser
	WHERE convert(TIME(0), DateAdd(minute, - @Interval, Dateadd(hh, @UTCOffSetHours, Getdate()))) < convert(TIME(0), a.DailyRunTime)
		AND convert(TIME(0), a.DailyRunTime) < Convert(TIME(0), Dateadd(hh, @UTCOffSetHours, Getdate()))
		AND a.AssignmentType = ISNULL(@AssignmentType, 'city-realty')
		AND b.RoleName IN (
			'City Realty Consultant'
			,'City Realty Manager'
			)
		AND @ReturnCityRealtyUsers = 1
		AND e.Active = 'Y'
	
	UNION
	
	SELECT a.IdWebsite
		,'Weekly' AS Type
		,a.Rules
		,e.IdAppUser
		,e.AccountHierarchy
		,CASE 
			WHEN e.RecordType = 2
				THEN e.IdRecord
			ELSE NULL
			END AS IdAgent
		,'city-realty' AS AssignmentType
	FROM Configuration_FollowUpLead a
	INNER JOIN Roles b ON a.IdWebsite = b.IdWebsite
	INNER JOIN AppUser_Context_Roles c ON b.IdRole = c.IdRole
	INNER JOIN AppUser_Contexts d ON c.IdAppUserContext = d.IdAppUserContext
	INNER JOIN AppUser e ON d.IdAppUser = e.IdAppUser
	WHERE convert(TIME(0), DateAdd(minute, - @Interval, Dateadd(hh, @UTCOffSetHours, Getdate()))) < convert(TIME(0), a.WeeklyRunTime)
		AND convert(TIME(0), a.WeeklyRunTime) < Convert(TIME(0), Dateadd(hh, @UTCOffSetHours, Getdate()))
		AND a.AssignmentType = ISNULL(@AssignmentType, 'city-realty')
		AND b.RoleName IN (
			'City Realty Consultant'
			,'City Realty Manager'
			)
		AND @ReturnCityRealtyUsers = 1
		AND e.Active = 'Y'
	
	UNION
	
	SELECT a.IdWebsite
		,'Monthly' AS Type
		,a.Rules
		,e.IdAppUser
		,e.AccountHierarchy
		,CASE 
			WHEN e.RecordType = 2
				THEN e.IdRecord
			ELSE NULL
			END AS IdAgent
		,'city-realty' AS AssignmentType
	FROM Configuration_FollowUpLead a
	INNER JOIN Roles b ON a.IdWebsite = b.IdWebsite
	INNER JOIN AppUser_Context_Roles c ON b.IdRole = c.IdRole
	INNER JOIN AppUser_Contexts d ON c.IdAppUserContext = d.IdAppUserContext
	INNER JOIN AppUser e ON d.IdAppUser = e.IdAppUser
	WHERE convert(TIME(0), DateAdd(minute, - @Interval, Dateadd(hh, @UTCOffSetHours, Getdate()))) < convert(TIME(0), a.MonthlyRunTime)
		AND convert(TIME(0), a.MonthlyRunTime) < Convert(TIME(0), Dateadd(hh, @UTCOffSetHours, Getdate()))
		AND a.AssignmentType = ISNULL(@AssignmentType, 'city-realty')
		AND b.RoleName IN (
			'City Realty Consultant'
			,'City Realty Manager'
			)
		AND @ReturnCityRealtyUsers = 1
		AND e.Active = 'Y'
	
	UNION
	
	SELECT a.IdWebsite
		,'Daily' AS Type
		,a.Rules
		,e.IdAppUser
		,e.AccountHierarchy
		,CASE 
			WHEN e.RecordType = 2
				THEN e.IdRecord
			ELSE NULL
			END AS IdAgent
		,'clearing-center' AS AssignmentType
	FROM Configuration_FollowUpLead a
	INNER JOIN Roles b ON a.IdWebsite = b.IdWebsite
	INNER JOIN AppUser_Context_Roles c ON b.IdRole = c.IdRole
	INNER JOIN AppUser_Contexts d ON c.IdAppUserContext = d.IdAppUserContext
	INNER JOIN AppUser e ON d.IdAppUser = e.IdAppUser
	WHERE convert(TIME(0), DateAdd(minute, - @Interval, Dateadd(hh, @UTCOffSetHours, Getdate()))) < convert(TIME(0), a.DailyRunTime)
		AND convert(TIME(0), a.DailyRunTime) < Convert(TIME(0), Dateadd(hh, @UTCOffSetHours, Getdate()))
		AND a.AssignmentType = ISNULL(@AssignmentType, 'clearing-center')
		AND b.RoleName IN (
			'Clearing Center Consultant'
			,'Clearing Center Manager'
			)
		AND @ReturnClearingCenterUsers = 1
		AND e.Active = 'Y'
	
	UNION
	
	SELECT a.IdWebsite
		,'Weekly' AS Type
		,a.Rules
		,e.IdAppUser
		,e.AccountHierarchy
		,CASE 
			WHEN e.RecordType = 2
				THEN e.IdRecord
			ELSE NULL
			END AS IdAgent
		,'clearing-center' AS AssignmentType
	FROM Configuration_FollowUpLead a
	INNER JOIN Roles b ON a.IdWebsite = b.IdWebsite
	INNER JOIN AppUser_Context_Roles c ON b.IdRole = c.IdRole
	INNER JOIN AppUser_Contexts d ON c.IdAppUserContext = d.IdAppUserContext
	INNER JOIN AppUser e ON d.IdAppUser = e.IdAppUser
	WHERE convert(TIME(0), DateAdd(minute, - @Interval, Dateadd(hh, @UTCOffSetHours, Getdate()))) < convert(TIME(0), a.WeeklyRunTime)
		AND convert(TIME(0), a.WeeklyRunTime) < Convert(TIME(0), Dateadd(hh, @UTCOffSetHours, Getdate()))
		AND a.AssignmentType = ISNULL(@AssignmentType, 'clearing-center')
		AND b.RoleName IN (
			'Clearing Center Consultant'
			,'Clearing Center Manager'
			)
		AND @ReturnClearingCenterUsers = 1
		AND e.Active = 'Y'
	
	UNION
	
	SELECT a.IdWebsite
		,'Monthly' AS Type
		,a.Rules
		,e.IdAppUser
		,e.AccountHierarchy
		,CASE 
			WHEN e.RecordType = 2
				THEN e.IdRecord
			ELSE NULL
			END AS IdAgent
		,'clearing-center' AS AssignmentType
	FROM Configuration_FollowUpLead a
	INNER JOIN Roles b ON a.IdWebsite = b.IdWebsite
	INNER JOIN AppUser_Context_Roles c ON b.IdRole = c.IdRole
	INNER JOIN AppUser_Contexts d ON c.IdAppUserContext = d.IdAppUserContext
	INNER JOIN AppUser e ON d.IdAppUser = e.IdAppUser
	WHERE convert(TIME(0), DateAdd(minute, - @Interval, Dateadd(hh, @UTCOffSetHours, Getdate()))) < convert(TIME(0), a.MonthlyRunTime)
		AND convert(TIME(0), a.MonthlyRunTime) < Convert(TIME(0), Dateadd(hh, @UTCOffSetHours, Getdate()))
		AND a.AssignmentType = ISNULL(@AssignmentType, 'clearing-center')
		AND b.RoleName IN (
			'Clearing Center Consultant'
			,'Clearing Center Manager'
			)
		AND @ReturnClearingCenterUsers = 1
		AND e.Active = 'Y'
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetClearingCenterCityRealtyFollowUpJobs
	TO [crm]
