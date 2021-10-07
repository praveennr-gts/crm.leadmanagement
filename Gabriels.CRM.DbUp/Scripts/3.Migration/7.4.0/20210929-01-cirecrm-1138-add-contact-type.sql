
IF (
		SELECT COUNT(*) CNT
		FROM Contact_ContactTypes
		WHERE [NAME] IN (
				'Past Client'
				,'Prospect'
				)
		) = 0
BEGIN
	INSERT INTO Contact_ContactTypes (
		[Name]
		,LeadType
		,[Key]
		)
	SELECT 'Past Client'
		,NULL
		,'past-client'
	
	UNION ALL
	
	SELECT 'Prospect'
		,NULL
		,'prospect'

	INSERT INTO Configuration_Website_ContactTypes (
		Idwebsite
		,Idcontacttype
		,[Name]
		,[Enabled]
		)
	SELECT 170
		,Idcontacttype
		,[NAME]
		,1
	FROM Contact_ContactTypes
	WHERE [NAME] IN (
			'Past Client'
			,'Prospect'
			)
END
GO