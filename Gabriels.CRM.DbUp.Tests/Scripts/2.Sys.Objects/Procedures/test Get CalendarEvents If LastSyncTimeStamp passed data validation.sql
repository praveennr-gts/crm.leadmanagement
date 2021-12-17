
USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [TestGetCalendarEvent].[test Get CalendarEvents If LastSyncTimeStamp passed data validation]
AS
BEGIN
	DROP TABLE

	IF EXISTS actual;
		DROP TABLE

	IF EXISTS expected;
		EXEC tSQLt.FakeTable @TableName = 'CalendarEvent'
			,@Identity = 1
			,@Defaults = 1;

	EXEC tSQLt.FakeTable @TableName = 'Contact'
		,@Identity = 1
		,@Defaults = 1;

	EXEC tSQLt.FakeTable @TableName = 'Lead'
		,@Identity = 1
		,@Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'Calendar_ExternalSync'
		,@Identity = 1
		,@Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'RecordLookup'
		,@Identity = 1
		,@Defaults = 1;

	CREATE TABLE actual (
		IdAgent NVARCHAR(50)
		,IdCalendarEvent INT
		,IdEventType INT
		,IdEventStatus INT
		,Title VARCHAR(500)
		,Description VARCHAR(500)
		,IsPrivate CHAR(1)
		,IsAllDay CHAR(1)
		,StartDate DATETIME
		,EndDate DATETIME
		,IdLead INT
		,LeadName VARCHAR(50)
		,DateCreated DATETIME
		,AllowUpdate CHAR(1)
		,IdRecurringEvent INT
		,IdListing VARCHAR(50)
		,ListingTitle VARCHAR(200)
		,ExternalSyncId VARCHAR(200)
		,DateModified DATETIME
		,IdContact INT
		,IdAppUser INT
		,CreatedBy VARCHAR(50)
		)

	CREATE TABLE expected (
		IdAgent NVARCHAR(50)
		,IdCalendarEvent INT
		,IdEventType INT
		,IdEventStatus INT
		,Title VARCHAR(500)
		,Description VARCHAR(500)
		,IsPrivate CHAR(1)
		,IsAllDay CHAR(1)
		,StartDate DATETIME
		,EndDate DATETIME
		,IdLead INT
		,LeadName VARCHAR(50)
		,DateCreated DATETIME
		,AllowUpdate CHAR(1)
		,IdRecurringEvent INT
		,IdListing VARCHAR(50)
		,ListingTitle VARCHAR(200)
		,ExternalSyncId VARCHAR(200)
		,DateModified DATETIME
		,IdContact INT
		,IdAppUser INT
		,CreatedBy VARCHAR(50)
		)

	DECLARE @IdAgent NVARCHAR(50) = 'df1812072109526601245'
		,@IdAccount INT = 601
		,@IdAccountGroup INT = 526
		,@DateCreated DATETIME = GETDATE()
		,@Active BIT = 1
		,@SubscribedToEmails BIT = 1
		,@FirstName VARCHAR(50) = 'Test'
		,@LastName VARCHAR(50) = 'Ganesh'
		,@IdContactStatus INT = 10
		,@AccountHierarchy VARCHAR(50) = '526/526/1/777/12/601'
		,@IdWebSite INT = 526
		,@IdContact INT
		,@IdLead INT
		,@IdAppUserContext INT = 4875
		,@BdayDate DATETIME  = '2021-05-25'
		,@Anniversary  DATETIME
		,@PurchaseDate DATETIME



	INSERT INTO contact (
		IdAgent
		,IdAccount
		,IdAccountGroup
		,DateCreated
		,Active
		,SubscribedToEmails
		,FirstName
		,LastName
		,IdContactStatus
		,AccountHierarchy
		)
	SELECT @IdAgent
		,@IdAccount
		,@IdAccountGroup
		,@DateCreated
		,@Active
		,@SubscribedToEmails
		,@FirstName
		,@LastName
		,@IdContactStatus
		,@AccountHierarchy

	SET @IdContact = SCOPE_IDENTITY()

	INSERT INTO LEAD (
		IDWEBSITE
		,IDCONTACT
		)
	SELECT @IdWebSite
		,@IdContact

	SET @IdLead = SCOPE_IDENTITY()

	--INSERT INTO RecordLookup(IdRecord,Title)
	--SELECT '612-l-597-16_3281115'	       
	--       ,'640 Lloyds Lane, Mattituck, NY, 11952, $2,950,000, 6 ba / 5 bd'

	SET IDENTITY_INSERT CalendarEvent ON;

	INSERT INTO CalendarEvent (
		IdCalendarEvent
		,IdEventType
		,IdEventStatus
		,Title
		,Description
		,IsPrivate
		,IsAllDay
		,StartDate
		,EndDate
		,IdLead
		,IdContact
		,DateCreated		
		,IdListing
		,DateModified
		,IdAppUser
		,AccountHierarchy
		,IdRecurringEvent		
		)
	SELECT 1
		,10
		,10
		,'Testing'
		,'Testing desc'
		,'Y'
		,'N'
		,@BdayDate
		,DATEADD(MINUTE,30,@BdayDate)
		,@IdLead
		,@IdContact
		,'2021-05-24 07:00:00.000'		
		,'612-l-597-16_3281115'
		,'2020-05-24 07:00:00.000'
		,5400
		,'526/526/1/777/12/601'
		,0
	union
	SELECT 1
		,10
		,10
		,'Testing'
		,'Testing abcd'
		,'Y'
		,'Y'
		,'2021-05-27'
		,DATEADD(MINUTE,40,'2021-05-27')
		,@IdLead
		,@IdContact
		,GETDATE()		
		,'612-l-597-16_3281107'
		,GETDATE()
		,5400
		,'526/526/1/777/12/601'
		,0
	

	SET IDENTITY_INSERT CalendarEvent OFF;


	INSERT INTO expected (
		IdAgent
		,IdCalendarEvent
		,IdEventType
		,IdEventStatus
		,Title
		,Description
		,IsPrivate
		,IsAllDay
		,StartDate
		,EndDate
		,IdLead
		,LeadName
		,DateCreated
		,AllowUpdate
		,IdRecurringEvent
		,IdListing
		,ListingTitle
		,ExternalSyncId
		,DateModified
		,IdContact
		,IdAppUser
		,CreatedBy
		)
	SELECT 'df1812072109526601245'
		,IdCalendarEvent
		,IdEventType
		,IdEventStatus
		,Title
		,Description
		,IsPrivate
		,IsAllDay
		,StartDate
		,EndDate
		,IdLead
		,'Test Ganesh'
		,DateCreated
		,'Y'
		,IdRecurringEvent
		,IdListing
		,NULL
		,NULL
		,DateModified
		,IdContact
		,5400
		,'Barbara Russo'
	FROM CalendarEvent
	WHERE DateCreated>'2021-05-26 07:00:00.000'


	INSERT INTO actual
	EXEC tSQLt.ResultSetFilter 1
		 ,'EXECUTE [dbo].[usp_CRM_GetCalendarEvent] 
		 @IdAccountGroup =  526
        ,@IdAccount  = 601
		,@IdAppUserContext  = 4875
		,@LastSyncTimeStamp=''2021-05-26 07:00:00.000''';	
		
		

		EXECUTE tSQLt.AssertEqualsTable 'expected'
		,'actual';

		
END
GO

