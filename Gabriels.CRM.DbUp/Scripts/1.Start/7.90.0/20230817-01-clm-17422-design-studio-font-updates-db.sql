IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Configuration_AgentWebsite_Fonts'
		)
BEGIN
	CREATE TABLE Configuration_AgentWebsite_Fonts (
		[IdWebsite] INT
		,[Name] NVARCHAR(300)
		,[URL] NVARCHAR(300)
		,[Type] NVARCHAR(300)
		)

	INSERT INTO Configuration_AgentWebsite_Fonts (
		[IdWebsite]
		,[Name]
		,[URL]
		,[Type]
		)
	SELECT 0
		,'Arial'
		,NULL
		,NULL
	
	UNION ALL
	
	SELECT 0
		,'Montserrat'
		,'https://fonts.googleapis.com/css?family=Montserrat:300,400,600,700&display=swap'
		,'css'
	
	UNION ALL
	
	SELECT 0
		,'Montserrat'
		,'https://fonts.gstatic.com/Montserrat.woff2'
		,'woff2'
	
	UNION ALL
	
	SELECT 0
		,'Montserrat'
		,'https://fonts.gstatic.com/Montserrat.ttf'
		,'ttf'
	
	UNION ALL
	
	SELECT 0
		,'Open Sans'
		,'https://fonts.googleapis.com/css?family=Open Sans:300,400,600,700&display=swap'
		,'css'
	
	UNION ALL
	
	SELECT 0
		,'Open Sans'
		,'https://fonts.gstatic.com/s/opensans/v35/memvYaGs126MiZpBA-UvWbX2vVnXBbObj2OVTS-muw.woff2'
		,'woff2'
	
	UNION ALL
	
	SELECT 0
		,'Open Sans'
		,'https://fonts.gstatic.com/s/opensans/v35/memvYaGs126MiZpBA-UvWbX2vVnXBbObj2OVTS-muw.ttf'
		,'ttf'
	
	UNION ALL
	
	SELECT 0
		,'Roboto'
		,'https://fonts.googleapis.com/css?family=Roboto:300,400,600,700&display=swap'
		,'css'
	
	UNION ALL
	
	SELECT 0
		,'Tahoma'
		,'https://fonts.googleapis.com/css?family=Tahoma:300,400,600,700&display=swap'
		,'css'
	
	UNION ALL
	
	SELECT 0
		,'Times New Roman'
		,'https://fonts.googleapis.com/css?family=Times New Roman:300,400,600,700&display=swap'
		,'css'
	
	UNION ALL
	
	SELECT 0
		,'Verdana'
		,'https://fonts.googleapis.com/css?family=Verdana:300,400,600,700&display=swap'
		,'css'
	
	UNION ALL
	
	SELECT 180
		,'Gothic A1'
		,'https://fonts.googleapis.com/css?family=Verdana:300,400,600,700&display=swap'
		,'css'
	
	UNION ALL
	
	SELECT 180
		,'Playfair Display'
		,'https://fonts.googleapis.com/css?family=Verdana:300,400,600,700&display=swap'
		,'css'
END