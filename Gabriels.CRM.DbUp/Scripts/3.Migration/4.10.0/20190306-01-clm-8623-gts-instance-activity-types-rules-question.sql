DECLARE @IdActivityTypeCallPartnerCheckIn INT

SELECT @IdActivityTypeCallPartnerCheckIn = ActivityType
FROM ActivityType
WHERE [Description] = 'Call - Partner Check In'

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType_Questions
		WHERE ActivityType = @IdActivityTypeCallPartnerCheckIn
			AND Question = 'How would you rate this partner''s current status (Excellent, Good, Average, Bad)?'
		)
	INSERT INTO ActivityType_Questions (
		ActivityType
		,Question
		,DateCreated
		,[Enabled]
		)
	SELECT @IdActivityTypeCallPartnerCheckIn
		,'How would you rate this partner''s current status (Excellent, Good, Average, Bad)?'
		,GETDATE()
		,1

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType_Questions
		WHERE ActivityType = @IdActivityTypeCallPartnerCheckIn
			AND Question = 'How would you rate their understanding of the platform(s) on a scale from 1-10 (10 being the highest) and why?'
		)
	INSERT INTO ActivityType_Questions (
		ActivityType
		,Question
		,DateCreated
		,[Enabled]
		)
	SELECT @IdActivityTypeCallPartnerCheckIn
		,'How would you rate their understanding of the platform(s) on a scale from 1-10 (10 being the highest) and why?'
		,GETDATE()
		,1

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType_Questions
		WHERE ActivityType = @IdActivityTypeCallPartnerCheckIn
			AND Question = 'What next steps do you feel are most important with this partner (Training, Escalation & To Whom, Follow Up Call or Standing Meeting, etc.)?'
		)
	INSERT INTO ActivityType_Questions (
		ActivityType
		,Question
		,DateCreated
		,[Enabled]
		)
	SELECT @IdActivityTypeCallPartnerCheckIn
		,'What next steps do you feel are most important with this partner (Training, Escalation & To Whom, Follow Up Call or Standing Meeting, etc.)?'
		,GETDATE()
		,1