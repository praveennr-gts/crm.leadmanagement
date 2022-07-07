IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Feedback_RateSite'
		)
BEGIN
	INSERT INTO Configuration_Feedback_RateSite ([Rate the Site])
	SELECT '5 - Excellent'
	
	UNION ALL
	
	SELECT '4 - Good'
	
	UNION ALL
	
	SELECT '3 - Satisfactory'
	
	UNION ALL
	
	SELECT '2 - Unsatisfactory'
	
	UNION ALL
	
	SELECT '1 - Poor'

END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Feedback_VisitorType'
		)
BEGIN
	INSERT INTO Configuration_Feedback_VisitorType ([Visitor Type])
	SELECT 'Home Shopper'
	
	UNION ALL
	
	SELECT 'Agent'
	
	UNION ALL
	
	SELECT 'Broker'
	
	UNION ALL
	
	SELECT 'Seller'
END