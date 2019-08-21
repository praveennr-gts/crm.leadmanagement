SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_CallPartnerCheckInActivity') IS NOT NULL
	DROP PROCEDURE usp_Report_CallPartnerCheckInActivity
GO

CREATE PROCEDURE [dbo].[usp_Report_CallPartnerCheckInActivity] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent VARCHAR(50) = NULL
	,@IdContact INT = NULL
AS
BEGIN
	DECLARE @IdActivityTypeCallPartnerCheckIn INT
		,@IdQuestion1 INT
		,@IdQuestion2 INT
		,@IdQuestion3 INT

	SELECT @IdQuestion1 = IdActivityTypeQuestion
	FROM ActivityType_Questions
	WHERE Question = 'How would you rate this partner''s current status (Excellent, Good, Average, Bad)?'

	SELECT @IdQuestion2 = IdActivityTypeQuestion
	FROM ActivityType_Questions
	WHERE Question = 'How would you rate their understanding of the platform(s) on a scale from 1-10 (10 being the highest) and why?'

	SELECT @IdQuestion3 = IdActivityTypeQuestion
	FROM ActivityType_Questions
	WHERE Question = 'What next steps do you feel are most important with this partner (Training, Escalation & To Whom, Follow Up Call or Standing Meeting, etc.)?'

	SELECT @IdActivityTypeCallPartnerCheckIn = ActivityType
	FROM ActivityType
	WHERE [Description] = 'Call - Partner Check In'

	SELECT f.AgentNameFirst + ' ' + f.AgentNameLast AS CSM
		,a.FirstName+' '+a.LastName AS 'Customer'
		,c.DateCreated AS 'Date Conducted'
		,c.IdLeadActivity AS 'IdLeadActivity'
		,q1.Answer AS 'Question 1 Response'
		,q2.Answer AS 'Question 2 Response'
		,q3.Answer AS 'Question 3 Response'
	FROM Contact a
	INNER JOIN Lead b ON a.IdContact = b.IdContact
	INNER JOIN LeadActivity c ON b.IdLead = c.IdLead
		AND c.ActivityType = @IdActivityTypeCallPartnerCheckIn
	LEFT JOIN ActivityType_Questions_Answers q1 ON c.IdLeadActivity = q1.IdLeadActivity
		AND q1.IdActivityTypeQuestion = @IdQuestion1
	LEFT JOIN ActivityType_Questions_Answers q2 ON c.IdLeadActivity = q2.IdLeadActivity
		AND q2.IdActivityTypeQuestion = @IdQuestion2
	LEFT JOIN ActivityType_Questions_Answers q3 ON c.IdLeadActivity = q3.IdLeadActivity
		AND q3.IdActivityTypeQuestion = @IdQuestion3
	LEFT JOIN Cache_Agent f ON a.IdAgent = f.IdAgent
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
		AND Convert(date,c.DateCreated) >= @StartDate
		AND Convert(date,c.DateCreated) <= @EndDate
		AND a.IdContact = ISNULL(@IdContact, a.IdContact)
END

	GO

GRANT EXEC
	ON [dbo].usp_Report_CallPartnerCheckInActivity
	TO [crm]

