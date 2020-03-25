IF OBJECT_ID('Configuration_LeadNotification') IS NULL
BEGIN
	CREATE TABLE Configuration_LeadNotification (
		IdWebsite INT
		,IdNotificationType INT
		,IdLeadType INT
		,RecordType TINYINT
		,[Subject] VARCHAR(200)
		)

	ALTER TABLE Configuration_LeadNotification ADD CONSTRAINT FK_Configuration_LeadNotification_IdNotificationType FOREIGN KEY (IdNotificationType) REFERENCES NotificationType (IdNotificationType)

	EXEC (
			'
DECLARE @IdNotificationType INT,@IdNotificationType_Assign INT ,@IdNotificationType_Missed INT,@ListWithUs INT, @JoinOurTeam INT ,@Referral INT

SELECT  @IdNotificationType = IdNotificationType FROM NotificationType WHERE [Description] = ''Lead Routing Confirmation''

SELECT  @IdNotificationType_Assign = IdNotificationType FROM NotificationType WHERE [Description] = ''Lead Reassign''

SELECT  @IdNotificationType_Missed = IdNotificationType FROM NotificationType WHERE [Description] = ''Missed Lead Routing''

SELECT @ListWithUs = IdLeadType FROM Configuration_WebsiteLeadTypes WHERE IdWebsite = 616 AND [Name] = ''List with us''

SELECT @JoinOurTeam = IdLeadType FROM Configuration_WebsiteLeadTypes WHERE IdWebsite = 616 AND [Name] = ''Join our team''

SELECT @Referral = IdLeadType FROM Configuration_WebsiteLeadTypes WHERE IdWebsite = 616 AND [Name] = ''Referral''

INSERT INTO Configuration_LeadNotification(IdWebsite,IdNotificationType,IdLeadType,RecordType,[Subject])
SELECT 616,@IdNotificationType,NULL,1,''New Lead Confirmation Required on a Property Inquiry''
UNION ALL
SELECT 616,@IdNotificationType,NULL,2,''New Lead Confirmation Required on Client Contact Request''
UNION ALL
SELECT 616,@IdNotificationType,@ListWithUs,NULL,''New Lead Confirmation Required on List with us Request''
UNION ALL
SELECT 616,@IdNotificationType,@JoinOurTeam,NULL,''New Lead Confirmation Required on Join our team Request''
UNION ALL
SELECT 616,@IdNotificationType,@Referral,NULL,''New Lead Confirmation Required on Referral Request''
UNION ALL
SELECT 616,@IdNotificationType_Assign,NULL,NULL,''Lead Reassign''
UNION ALL
SELECT 616,@IdNotificationType_Missed,NULL,NULL,''Missed Lead Routing'''
			)
END
GO