SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_CallPartnerCheckInActivity') IS NOT NULL
	DROP PROCEDURE usp_Report_CallPartnerCheckInActivity
GO

CREATE PROCEDURE usp_Report_CallPartnerCheckInActivity @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent VARCHAR(50) = NULL
	,@IdContact INT = NULL
AS
BEGIN
	DECLARE @IdActivityTypeCallPartnerCheckIn INT

	SELECT @IdActivityTypeCallPartnerCheckIn = ActivityType
	FROM ActivityType
	WHERE [Description] = 'Call - Partner Check In'

	SELECT a.NAME AS 'Client Name'
		,c.DateCreated AS 'Added Date'
		,e.Question
		,d.Answer
	FROM Contact a
	INNER JOIN Lead b ON a.IdContact = b.IdContact
	INNER JOIN LeadActivity c ON b.IdLead = c.IdLead
		AND c.ActivityType = @IdActivityTypeCallPartnerCheckIn
	INNER JOIN ActivityType_Questions_Answers d ON c.IdLeadActivity = d.IdLeadActivity
	INNER JOIN ActivityType_Questions e ON d.IdActivityTypeQuestion = e.IdActivityTypeQuestion
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
		AND c.DateCreated >= @StartDate
		AND c.DateCreated <= @EndDate
		AND a.IdContact = ISNULL(@IdContact, a.IdContact)
END
GO

GRANT EXEC
	ON [dbo].usp_Report_CallPartnerCheckInActivity
	TO [crm]