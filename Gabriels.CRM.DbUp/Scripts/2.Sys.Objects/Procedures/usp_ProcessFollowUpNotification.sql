
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_ProcessFollowUpNotification') IS NOT NULL
	DROP PROCEDURE usp_ProcessFollowUpNotification
GO

CREATE PROCEDURE usp_ProcessFollowUpNotification @IdWebsite int,
@IdAgent varchar(30),
@FollowUpLeadTVP [FollowUpLeadTVP] READONLY,
@Type varchar(30)

AS
BEGIN

  DECLARE @IdAccountPrimary int,
          @IdAccountGroup int,
          @IdAppUser int,
          @AgentName varchar(200),
          @AgentEmail varchar(200),
          @LeadCount int,
          @DailyEventVerbiage varchar(500) = 'Your Follow Up List Is Ready',
          @WeeklyEventVerbiage varchar(500) = 'Don''t Miss The Opportunity To Follow Up',
          @MonthlyEventVerbiage varchar(500) = 'Attention: Follow Ups Needing Your Attention',
          @EmailSubject varchar(500),
          @EmailBody varchar(max),
          @IdSMTPConfig int = 0,
          @FollowUpSMS bit,
          @FollowUpEmail bit,
          @FollowUpCalendar bit,
          @Date date,
          @LeadDetails varchar(max),
          @FromAddress varchar(200) = 'Xcelerate CRM <gts.xcelerate@gmail.com>',
          @AgentPhone varchar(20),
          @ClientContactDetailsUrl varchar(500)


  SELECT
    @IdAccountPrimary = dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount),
    @IdAccountGroup = a.IdAccountGroup,
    @IdAppUser = a.IdAppUser,
    @AgentName = a.FirstName + ' ' + a.LastName,
    @FollowUpSMS = FollowUpSMS,
    @FollowUpEmail = FollowUpEmail,
    @FollowUpCalendar = FollowUpCalendar,
    @AgentEmail = a.Email,
    @AgentPhone = ISNULL(a.ContactEmail, b.AgentPhoneMobile)
  FROM AppUser a
  INNER JOIN Cache_Agent b
    ON a.IdAccountGroup = b.IdAccountGroup
    AND a.IdAccount = b.IdAccount
  WHERE b.IdWebsite = @IdWebsite
  AND a.IdRecord = @IdAgent

  SELECT
    @ClientContactDetailsUrl = 'http://' + WebsiteUrl + '/ContactDetail/'
  FROM Configuration_AccountGroupCRMUrlAssociation
  WHERE IdAccountGroup = @IdAccountGroup
  AND (IdAccount = @IdAccountPrimary
  OR IdAccount = 0)


  IF @FollowUpEmail = 1
    OR (@FollowUpSMS = 1
    AND @Type = 'Daily')
  BEGIN

    IF @Type = 'Daily'
      SELECT
        @EmailSubject = Subject,
        @EmailBody = Body,
        @Date = CONVERT(date, GETDATE())
      FROM EmailTemplate
      WHERE IdAccountGroup = 0
      AND IdAccount = 0
      AND Name = 'Your Follow Up List Daily'
    ELSE
    IF @Type = 'Weekly'
      SELECT
        @EmailSubject = Subject,
        @EmailBody = Body,
        @Date = CONVERT(date, DATEADD(wk, DATEDIFF(wk, 6, GETDATE()), 0))
      FROM EmailTemplate
      WHERE IdAccountGroup = 0
      AND IdAccount = 0
      AND Name = 'Your Follow Up List Weekly'
    ELSE
      SELECT
        @EmailSubject = Subject,
        @EmailBody = Body,
        @Date = CONVERT(date, DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()) - 1, 0))
      FROM EmailTemplate
      WHERE IdAccountGroup = 0
      AND IdAccount = 0
      AND Name = 'Your Follow Up List Monthly'

    SELECT
      @LeadCount = COUNT(*)
    FROM @FollowUpLeadTVP

    SELECT
      @IdSMTPConfig = IdSMTPConfig
    FROM Configuration_CustomSMTP
    WHERE IdAccountGroup = @IdAccountGroup
    AND (IdAccount = @IdAccountPrimary
    OR IdAccount = 0)

    SET @LeadDetails = '<font face="arial" size="2"><br><br>'
    + '<table border="1" cellspacing = "0">'
    + '<tr><td><b>Name</b></td><td><b>Status</b></td><td><b>Email</b></td><td><b>Phone</b></td></tr>'

    SELECT
      @LeadDetails = @LeadDetails
      + '<tr>'
      + '<td>' + '<a target="_blank" href="' + @ClientContactDetailsUrl + CONVERT(varchar(20), ISNULL(IdContact, '')) + '">' + Name + +'</a></td>'
      + '<td>' + StatusName + '</td>'
      + '<td>' + ISNULL(Email, 'N/A') + '</td>'
      + '<td>' + ISNULL(Phone, '') + '</td>'
      + '</tr>'
    FROM @FollowUpLeadTVP

    SET @EmailSubject = REPLACE(@EmailSubject, '{{Date}}', @Date)

    SET @EmailBody = REPLACE(
    REPLACE(
    REPLACE(@EmailBody, '{{AgentName}}', @AgentName),
    '{{Number}}', CONVERT(varchar, @LeadCount)),
    '{{LeadDetails}}', @LeadDetails)
  END

  IF @FollowUpEmail = 1
    INSERT INTO Queue_Email (FromAddress, ReplyToAddress, ToAddress, CCAddress, BCCAddress, [Subject], Body, Headers, Attachments, DateCreated, IdSMTPConfig)
      VALUES (@FromAddress, '', @AgentEmail, '', '', @EmailSubject, @EmailBody, '', '', GETDATE(), @IdSMTPConfig)


  IF @FollowUpSMS = 1
    AND @Type = 'Daily'
    INSERT INTO Queue_SMS (IdAccountGroup, IdAccount, ToPhoneNumber, Body, Attachments, ProcessStatus, IdLead, IdAppUser, DateCreated)
      SELECT
        @IdAccountGroup,
        @IdAccountPrimary,
        @AgentPhone,
        @EmailBody,
        '',
        0,
        '',
        @IdAppUser,
        GETDATE()

  IF @FollowUpCalendar = 1
  BEGIN

    DECLARE @Tile varchar(500),
            @StartDate datetime,
            @EndDate datetime

    IF @Type = 'Daily'
      SELECT
        @Tile = @DailyEventVerbiage,
        @StartDate = GETDATE(),
        @EndDate = DATEADD(MINUTE, 30, GETDATE())
    ELSE
    IF @Type = 'Weekly'
      SELECT
        @Tile = @WeeklyEventVerbiage,
        @StartDate = GETDATE(),
        @EndDate = DATEADD(MINUTE, 30, GETDATE())
    ELSE
      SELECT
        @Tile = @MonthlyEventVerbiage,
        @StartDate = GETDATE(),
        @EndDate = DATEADD(MINUTE, 30, GETDATE())


    EXEC usp_crm_creausp_CRM_CreateCalendarEvent @IdAccountGroup = @IdAccountGroup,
                                     @IdAccount = @IdAccountPrimary,
                                     @IdAgent = @IdAgent,
                                     @IdAppUser = @IdAppUser,
                                     @IdEventType = 10,
                                     @Title = @Tile,
                                     @Description = @Tile,
                                     @IsAllDay = 'N',
                                     @StartDate = @StartDate,
                                     @EndDate = @EndDate,
                                     @IsPrivate = 'Y',
                                     @Return = 0

  END

END


GO

GRANT EXEC
	ON [dbo].usp_ProcessFollowUpNotification
	TO [crm]