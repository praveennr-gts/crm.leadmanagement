IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3043
			AND Description = 'Testimonial'
			AND IdCategory = 7
		)
	INSERT INTO ActivityType (
		ActivityType
		,Description
		,IdCategory
		,IsLeadActivityType
		,IsCustomerActivityType
		)
	SELECT 3043
		,'Testimonial'
		,7
		,0
		,1