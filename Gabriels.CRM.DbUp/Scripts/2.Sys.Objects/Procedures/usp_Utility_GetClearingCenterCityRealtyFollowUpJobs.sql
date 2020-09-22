SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetClearingCenterCityRealtyFollowUpJobs') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetClearingCenterCityRealtyFollowUpJobs
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetClearingCenterCityRealtyFollowUpJobs]
	@Interval INT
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
		,d.IdAppUser
		,d.AccountHierarchy
		,CASE 
			WHEN d.RecordType = 2
				THEN d.IdAgent
			ELSE NULL
			END AS IdAgent
		,'city-realty' AS AssignmentType
		,d.IdAppUserContext
	FROM Configuration_FollowUpLead a
	INNER JOIN Roles b ON a.IdWebsite = b.IdWebsite
	INNER JOIN AppUser_Context_Roles c ON b.IdRole = c.IdRole
	INNER JOIN dbo.vw_AppUser_AppUserContexts d ON c.IdAppUserContext = d.IdAppUserContext AND d.DefaultContext = 1	
	WHERE convert(TIME(0), DateAdd(minute, - @Interval, Dateadd(hh, @UTCOffSetHours, Getdate()))) < convert(TIME(0), a.DailyRunTime)
		AND convert(TIME(0), a.DailyRunTime) < Convert(TIME(0), Dateadd(hh, @UTCOffSetHours, Getdate()))
		AND a.AssignmentType = ISNULL(@AssignmentType, 'city-realty')
		AND b.RoleName IN (
			'City Realty Consultant'
			,'City Realty Manager'
			)
		AND @ReturnCityRealtyUsers = 1
		AND d.Active = 'Y'
	
	UNION
	
	SELECT a.IdWebsite
		,'Weekly' AS Type
		,a.Rules
		,IdAppUser
		,d.AccountHierarchy
		,CASE 
			WHEN d.RecordType = 2
				THEN d.IdAgent
			ELSE NULL
			END AS IdAgent
		,'city-realty' AS AssignmentType
		,d.IdAppUserContext
	FROM Configuration_FollowUpLead a
	INNER JOIN Roles b ON a.IdWebsite = b.IdWebsite
	INNER JOIN AppUser_Context_Roles c ON b.IdRole = c.IdRole
	INNER JOIN dbo.vw_AppUser_AppUserContexts d ON c.IdAppUserContext = d.IdAppUserContext AND d.DefaultContext = 1
	WHERE convert(TIME(0), DateAdd(minute, - @Interval, Dateadd(hh, @UTCOffSetHours, Getdate()))) < convert(TIME(0), a.WeeklyRunTime)
		AND convert(TIME(0), a.WeeklyRunTime) < Convert(TIME(0), Dateadd(hh, @UTCOffSetHours, Getdate()))
		AND a.AssignmentType = ISNULL(@AssignmentType, 'city-realty')
		AND b.RoleName IN (
			'City Realty Consultant'
			,'City Realty Manager'
			)
		AND @ReturnCityRealtyUsers = 1
		AND d.Active = 'Y'
	
	UNION
	
	SELECT a.IdWebsite
		,'Monthly' AS Type
		,a.Rules
		,d.IdAppUser
		,d.AccountHierarchy
		,CASE 
			WHEN d.RecordType = 2
				THEN d.IdAgent
			ELSE NULL
			END AS IdAgent
		,'city-realty' AS AssignmentType
		,d.IdAppUserContext
	FROM Configuration_FollowUpLead a
	INNER JOIN Roles b ON a.IdWebsite = b.IdWebsite
	INNER JOIN AppUser_Context_Roles c ON b.IdRole = c.IdRole
	INNER JOIN dbo.vw_AppUser_AppUserContexts d ON c.IdAppUserContext = d.IdAppUserContext AND d.DefaultContext = 1
	WHERE convert(TIME(0), DateAdd(minute, - @Interval, Dateadd(hh, @UTCOffSetHours, Getdate()))) < convert(TIME(0), a.MonthlyRunTime)
		AND convert(TIME(0), a.MonthlyRunTime) < Convert(TIME(0), Dateadd(hh, @UTCOffSetHours, Getdate()))
		AND a.AssignmentType = ISNULL(@AssignmentType, 'city-realty')
		AND b.RoleName IN (
			'City Realty Consultant'
			,'City Realty Manager'
			)
		AND @ReturnCityRealtyUsers = 1
		AND d.Active = 'Y'
	
	UNION
	
	SELECT a.IdWebsite
		,'Daily' AS Type
		,a.Rules
		,d.IdAppUser
		,d.AccountHierarchy
		,CASE 
			WHEN d.RecordType = 2
				THEN d.IdAgent
			ELSE NULL
			END AS IdAgent
		,'clearing-center' AS AssignmentType
		,d.IdAppUserContext
	FROM Configuration_FollowUpLead a
	INNER JOIN Roles b ON a.IdWebsite = b.IdWebsite
	INNER JOIN AppUser_Context_Roles c ON b.IdRole = c.IdRole
	INNER JOIN dbo.vw_AppUser_AppUserContexts d ON c.IdAppUserContext = d.IdAppUserContext AND d.DefaultContext = 1
	WHERE convert(TIME(0), DateAdd(minute, - @Interval, Dateadd(hh, @UTCOffSetHours, Getdate()))) < convert(TIME(0), a.DailyRunTime)
		AND convert(TIME(0), a.DailyRunTime) < Convert(TIME(0), Dateadd(hh, @UTCOffSetHours, Getdate()))
		AND a.AssignmentType = ISNULL(@AssignmentType, 'clearing-center')
		AND b.RoleName IN (
			'Clearing Center Consultant'
			,'Clearing Center Manager'
			)
		AND @ReturnClearingCenterUsers = 1
		AND d.Active = 'Y'
	
	UNION
	
	SELECT a.IdWebsite
		,'Weekly' AS Type
		,a.Rules
		,d.IdAppUser
		,d.AccountHierarchy
		,CASE 
			WHEN d.RecordType = 2
				THEN d.IdAgent
			ELSE NULL
			END AS IdAgent
		,'clearing-center' AS AssignmentType
		,d.IdAppUserContext
	FROM Configuration_FollowUpLead a
	INNER JOIN Roles b ON a.IdWebsite = b.IdWebsite
	INNER JOIN AppUser_Context_Roles c ON b.IdRole = c.IdRole
	INNER JOIN dbo.vw_AppUser_AppUserContexts d ON c.IdAppUserContext = d.IdAppUserContext AND d.DefaultContext = 1
	WHERE convert(TIME(0), DateAdd(minute, - @Interval, Dateadd(hh, @UTCOffSetHours, Getdate()))) < convert(TIME(0), a.WeeklyRunTime)
		AND convert(TIME(0), a.WeeklyRunTime) < Convert(TIME(0), Dateadd(hh, @UTCOffSetHours, Getdate()))
		AND a.AssignmentType = ISNULL(@AssignmentType, 'clearing-center')
		AND b.RoleName IN (
			'Clearing Center Consultant'
			,'Clearing Center Manager'
			)
		AND @ReturnClearingCenterUsers = 1
		AND d.Active = 'Y'
	
	UNION
	
	SELECT a.IdWebsite
		,'Monthly' AS Type
		,a.Rules
		,d.IdAppUser
		,d.AccountHierarchy
		,CASE 
			WHEN d.RecordType = 2
				THEN d.IdAgent
			ELSE NULL
			END AS IdAgent
		,'clearing-center' AS AssignmentType
		,d.IdAppUserContext
	FROM Configuration_FollowUpLead a
	INNER JOIN Roles b ON a.IdWebsite = b.IdWebsite
	INNER JOIN AppUser_Context_Roles c ON b.IdRole = c.IdRole
	INNER JOIN dbo.vw_AppUser_AppUserContexts d ON c.IdAppUserContext = d.IdAppUserContext AND d.DefaultContext = 1
	WHERE convert(TIME(0), DateAdd(minute, - @Interval, Dateadd(hh, @UTCOffSetHours, Getdate()))) < convert(TIME(0), a.MonthlyRunTime)
		AND convert(TIME(0), a.MonthlyRunTime) < Convert(TIME(0), Dateadd(hh, @UTCOffSetHours, Getdate()))
		AND a.AssignmentType = ISNULL(@AssignmentType, 'clearing-center')
		AND b.RoleName IN (
			'Clearing Center Consultant'
			,'Clearing Center Manager'
			)
		AND @ReturnClearingCenterUsers = 1
		AND d.Active = 'Y'
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetClearingCenterCityRealtyFollowUpJobs
	TO [crm]
