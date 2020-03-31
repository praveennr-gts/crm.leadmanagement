IF EXISTS (
		SELECT TOP 1 1
		FROM ChartWidget_Configuration
		WHERE IdAccountGroup = 434
			AND IdAccount = 435
			AND Active = 'Y'
			AND Title = 'Key Leads'
		)
BEGIN
	UPDATE ChartWidget_Configuration
	SET Active = 'N'
	WHERE IdAccountGroup = 434
		AND IdAccount = 435
		AND Active = 'Y'
		AND Title = 'Key Leads'
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM ChartWidget_Configuration
		WHERE IdAccountGroup = 0
			AND IdAccount = 0
			AND Active = 'Y'
			AND Type = 'PropertyMarketingPackages'
		)
BEGIN
	UPDATE ChartWidget_Configuration
	SET IdAccountGroup = 10
		,IdAccount = 948
	WHERE IdAccountGroup = 0
		AND IdAccount = 0
		AND Active = 'Y'
		AND Type = 'PropertyMarketingPackages'
END
GO