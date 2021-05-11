IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 526
			AND IdNotificationType = 20
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 526
		,20
		,''
		,'leads@mail.rechat.com,praveen@gabriels.net,ragul@gabriels.net,ramkumar@gabriels.net,praveennrjobs@gmail.com'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 0
			AND IdNotificationType = 0
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 0
		,0
		,''
		,'praveen@gabriels.net,ragul@gabriels.net,ramkumar@gabriels.net,praveennrjobs@gmail.com'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 618
			AND IdNotificationType = 20
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 618
		,20
		,''
		,'puvanesh@gabriels.net,praveen@gabriels.net,ragul@gabriels.net,ramkumar@gabriels.net,praveennrjobs@gmail.com'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 526
			AND IdNotificationType = 40
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 526
		,40
		,''
		,'senthil@gabriels.net,praveen@gabriels.net,ragul@gabriels.net,ramkumar@gabriels.net'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 581
			AND IdNotificationType = 21
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 581
		,21
		,''
		,'info@chantre.com,praveen@gabriels.net,ragul@gabriels.net,ramkumar@gabriels.net'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 581
			AND IdNotificationType = 20
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 581
		,20
		,''
		,'info@chantre.com,praveen@gabriels.net,ragul@gabriels.net,ramkumar@gabriels.net'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 170
			AND IdNotificationType = 20
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 170
		,20
		,''
		,'webleads@christiesrealestate.com,praveen@gabriels.net,ragul@gabriels.net,ramkumar@gabriels.net'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 483
			AND IdNotificationType = 22
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 483
		,22
		,'Info@WaterPointe.com,bdean@waterpointe.com'
		,''

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 483
			AND IdNotificationType = 21
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 483
		,21
		,'Info@WaterPointe.com,bdean@waterpointe.com'
		,''

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 483
			AND IdNotificationType = 20
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 483
		,20
		,'Info@WaterPointe.com,bdean@waterpointe.com'
		,''

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 483
			AND IdNotificationType = 12
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 483
		,12
		,'Info@WaterPointe.com,bdean@waterpointe.com'
		,''

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 483
			AND IdNotificationType = 11
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 483
		,11
		,'Info@WaterPointe.com,bdean@waterpointe.com'
		,''

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 483
			AND IdNotificationType = 10
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 483
		,10
		,'Info@WaterPointe.com,bdean@waterpointe.com'
		,''

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 479
			AND IdNotificationType = 20
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 479
		,20
		,'relocation@listsothebysrealty.com'
		,''

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 479
			AND IdNotificationType = 21
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 479
		,21
		,'relocation@listsothebysrealty.com'
		,''

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 478
			AND IdNotificationType = 20
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 478
		,20
		,'usvisothebysintl@gmail.com'
		,''

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 478
			AND IdNotificationType = 21
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 478
		,21
		,'usvisothebysintl@gmail.com'
		,''

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 478
			AND IdNotificationType = 22
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 478
		,22
		,'usvisothebysintl@gmail.com'
		,''

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 478
			AND IdNotificationType = 25
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 478
		,25
		,'usvisothebysintl@gmail.com'
		,''

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 295
			AND IdNotificationType = 20
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 295
		,20
		,'denise@tcsothebysrealty.com'
		,''

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 295
			AND IdNotificationType = 21
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 295
		,21
		,'denise@tcsothebysrealty.com'
		,''

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 346
			AND IdNotificationType = 20
		)
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 346
		,20
		,'greg.cornelius@sothebysrealty.com'
		,''