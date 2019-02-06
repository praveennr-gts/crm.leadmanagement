IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_ActivityTypeCategories'
		)
	CREATE TABLE Configuration_ActivityTypeCategories (
		IdCategory INT PRIMARY KEY
		,CategoryName VARCHAR(500)
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_ActivityTypeStatusUpdateMapping'
		)
	CREATE TABLE Configuration_ActivityTypeStatusUpdateMapping (
		IdWebsite INT
		,IdActivityType INT
		,IdLeadStatus INT
		,ClientPlatFormUsageCount INT
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ActivityType'
			AND COLUMN_NAME = 'IdCategory'
		)
BEGIN
	ALTER TABLE ActivityType ADD IdCategory INT
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ActivityType'
			AND COLUMN_NAME = 'IsLeadActivityType'
		)
BEGIN
	ALTER TABLE ActivityType ADD IsLeadActivityType BIT
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ActivityType'
			AND COLUMN_NAME = 'IsCustomerActivityType'
		)
BEGIN
	ALTER TABLE ActivityType ADD IsCustomerActivityType BIT
END
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeCategories
		WHERE IdCategory = 1
		)
	INSERT INTO Configuration_ActivityTypeCategories
	VALUES (
		1
		,'Email'
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3000
		)
	INSERT INTO ActivityType
	VALUES (
		3000
		,'Email Sent - General'
		,1
		,1
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3001
		)
	INSERT INTO ActivityType
	VALUES (
		3001
		,'Email Sent - Presentation Follow Up'
		,1
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3002
		)
	INSERT INTO ActivityType
	VALUES (
		3002
		,'Email Sent - Proposal Follow Up'
		,1
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3003
		)
	INSERT INTO ActivityType
	VALUES (
		3003
		,'Email Sent - Agreements Sent Follow Up'
		,1
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeCategories
		WHERE IdCategory = 2
		)
	INSERT INTO Configuration_ActivityTypeCategories
	VALUES (
		2
		,'Call'
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3004
		)
	INSERT INTO ActivityType
	VALUES (
		3004
		,'Call - General'
		,2
		,1
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3042
		)
	INSERT INTO ActivityType
	VALUES (
		3042
		,'Call - Decision Maker'
		,2
		,1
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3005
		)
	INSERT INTO ActivityType
	VALUES (
		3005
		,'Call - Presentation Follow Up'
		,2
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3006
		)
	INSERT INTO ActivityType
	VALUES (
		3006
		,'Call - Proposal Follow Up'
		,2
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3007
		)
	INSERT INTO ActivityType
	VALUES (
		3007
		,'Call - Agreements Sent'
		,2
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeCategories
		WHERE IdCategory = 3
		)
	INSERT INTO Configuration_ActivityTypeCategories
	VALUES (
		3
		,'Presentation'
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3008
		)
	INSERT INTO ActivityType
	VALUES (
		3008
		,'Presentation Scheduled - Affinity'
		,3
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3009
		)
	INSERT INTO ActivityType
	VALUES (
		3009
		,'Presentation Scheduled - Xcelerate'
		,3
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3010
		)
	INSERT INTO ActivityType
	VALUES (
		3010
		,'Presentation Scheduled - Both'
		,3
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3011
		)
	INSERT INTO ActivityType
	VALUES (
		3011
		,'Presentation Delivered - Affinity'
		,3
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3012
		)
	INSERT INTO ActivityType
	VALUES (
		3012
		,'Presentation Delivered - Xcelerate'
		,3
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3013
		)
	INSERT INTO ActivityType
	VALUES (
		3013
		,'Presentation Delivered - Both'
		,3
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3014
		)
	INSERT INTO ActivityType
	VALUES (
		3014
		,'Presentation Follow Up'
		,3
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeCategories
		WHERE IdCategory = 4
		)
	INSERT INTO Configuration_ActivityTypeCategories
	VALUES (
		4
		,'Proposal'
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3015
		)
	INSERT INTO ActivityType
	VALUES (
		3015
		,'Proposal Delivered - Affinity'
		,4
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3016
		)
	INSERT INTO ActivityType
	VALUES (
		3016
		,'Proposal Delivered - Xcelerate'
		,4
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3017
		)
	INSERT INTO ActivityType
	VALUES (
		3017
		,'Proposal Delivered - Both'
		,4
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3018
		)
	INSERT INTO ActivityType
	VALUES (
		3018
		,'Proposal Follow Up'
		,4
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeCategories
		WHERE IdCategory = 5
		)
	INSERT INTO Configuration_ActivityTypeCategories
	VALUES (
		5
		,'Agreements'
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3019
		)
	INSERT INTO ActivityType
	VALUES (
		3019
		,'Agreements Delivered - Affinity'
		,5
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3020
		)
	INSERT INTO ActivityType
	VALUES (
		3020
		,'Agreements Delivered - Xcelerate'
		,5
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3021
		)
	INSERT INTO ActivityType
	VALUES (
		3021
		,'Agreements Delivered - Both'
		,5
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3022
		)
	INSERT INTO ActivityType
	VALUES (
		3022
		,'Agreements Follow Up'
		,5
		,1
		,0
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3023
		)
	INSERT INTO ActivityType
	VALUES (
		3023
		,'Email Sent - Platform Review'
		,1
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3024
		)
	INSERT INTO ActivityType
	VALUES (
		3024
		,'Email - Training'
		,1
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3025
		)
	INSERT INTO ActivityType
	VALUES (
		3025
		,'Email - Implementation Follow Up'
		,1
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3026
		)
	INSERT INTO ActivityType
	VALUES (
		3026
		,'Call - Platform Review'
		,2
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3027
		)
	INSERT INTO ActivityType
	VALUES (
		3027
		,'Call - Data Review'
		,2
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3028
		)
	INSERT INTO ActivityType
	VALUES (
		3028
		,'Call - Training'
		,2
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3029
		)
	INSERT INTO ActivityType
	VALUES (
		3029
		,'Call - Implementation Follow Up'
		,2
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3030
		)
	INSERT INTO ActivityType
	VALUES (
		3030
		,'Call - Standing Meeting'
		,2
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3031
		)
	INSERT INTO ActivityType
	VALUES (
		3031
		,'Call - Partner Check In'
		,2
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeCategories
		WHERE IdCategory = 6
		)
	INSERT INTO Configuration_ActivityTypeCategories
	VALUES (
		6
		,'Partner Check In - Not Able To Conduct'
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeCategories
		WHERE IdCategory = 7
		)
	INSERT INTO Configuration_ActivityTypeCategories
	VALUES (
		7
		,'Testimonial'
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeCategories
		WHERE IdCategory = 8
		)
	INSERT INTO Configuration_ActivityTypeCategories
	VALUES (
		8
		,'Implementation'
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3032
		)
	INSERT INTO ActivityType
	VALUES (
		3032
		,'Implementation Kick Off Call - Affinity'
		,8
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3033
		)
	INSERT INTO ActivityType
	VALUES (
		3033
		,'Implementation Kick Off Call - Xcelerate'
		,8
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3034
		)
	INSERT INTO ActivityType
	VALUES (
		3034
		,'Implementation Review Meeting'
		,8
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3035
		)
	INSERT INTO ActivityType
	VALUES (
		3035
		,'Beta Site Delivered'
		,8
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeCategories
		WHERE IdCategory = 9
		)
	INSERT INTO Configuration_ActivityTypeCategories
	VALUES (
		9
		,'Launch'
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3036
		)
	INSERT INTO ActivityType
	VALUES (
		3036
		,'Launch - Affinity'
		,9
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3037
		)
	INSERT INTO ActivityType
	VALUES (
		3037
		,'Launch - Xcelerate'
		,9
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3038
		)
	INSERT INTO ActivityType
	VALUES (
		3038
		,'Launch - Both'
		,9
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeCategories
		WHERE IdCategory = 10
		)
	INSERT INTO Configuration_ActivityTypeCategories
	VALUES (
		10
		,'Lost'
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3039
		)
	INSERT INTO ActivityType
	VALUES (
		3039
		,'Customer - Lost Affinity'
		,10
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3040
		)
	INSERT INTO ActivityType
	VALUES (
		3040
		,'Customer - Lost Xcelerate'
		,10
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 3041
		)
	INSERT INTO ActivityType
	VALUES (
		3041
		,'Customer - Lost Both'
		,10
		,0
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeStatusUpdateMapping
		WHERE IdWebsite = 434
			AND IdActivityType = (
				SELECT ActivityType
				FROM ActivityType
				WHERE ActivityType >= 3000
					AND Description = 'Presentation Scheduled - Affinity'
				)
		)
	INSERT INTO Configuration_ActivityTypeStatusUpdateMapping
	VALUES (
		434
		,(
			SELECT ActivityType
			FROM ActivityType
			WHERE ActivityType >= 3000
				AND Description = 'Presentation Scheduled - Affinity'
			)
		,(
			SELECT IdLeadStatus
			FROM LeadStatus
			WHERE NAME = 'Presentation Scheduled'
			)
		,NULL
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeStatusUpdateMapping
		WHERE IdWebsite = 434
			AND IdActivityType = (
				SELECT ActivityType
				FROM ActivityType
				WHERE ActivityType >= 3000
					AND Description = 'Presentation Scheduled - Xcelerate'
				)
		)
	INSERT INTO Configuration_ActivityTypeStatusUpdateMapping
	VALUES (
		434
		,(
			SELECT ActivityType
			FROM ActivityType
			WHERE ActivityType >= 3000
				AND Description = 'Presentation Scheduled - Xcelerate'
			)
		,(
			SELECT IdLeadStatus
			FROM LeadStatus
			WHERE NAME = 'Presentation Scheduled'
			)
		,NULL
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeStatusUpdateMapping
		WHERE IdWebsite = 434
			AND IdActivityType = (
				SELECT ActivityType
				FROM ActivityType
				WHERE ActivityType >= 3000
					AND Description = 'Presentation Scheduled - Both'
				)
		)
	INSERT INTO Configuration_ActivityTypeStatusUpdateMapping
	VALUES (
		434
		,(
			SELECT ActivityType
			FROM ActivityType
			WHERE ActivityType >= 3000
				AND Description = 'Presentation Scheduled - Both'
			)
		,(
			SELECT IdLeadStatus
			FROM LeadStatus
			WHERE NAME = 'Presentation Scheduled'
			)
		,NULL
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeStatusUpdateMapping
		WHERE IdWebsite = 434
			AND IdActivityType = (
				SELECT ActivityType
				FROM ActivityType
				WHERE ActivityType >= 3000
					AND Description = 'Presentation Delivered - Affinity'
				)
		)
	INSERT INTO Configuration_ActivityTypeStatusUpdateMapping
	VALUES (
		434
		,(
			SELECT ActivityType
			FROM ActivityType
			WHERE ActivityType >= 3000
				AND Description = 'Presentation Delivered - Affinity'
			)
		,(
			SELECT IdLeadStatus
			FROM LeadStatus
			WHERE NAME = 'Presentation Delivered'
			)
		,NULL
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeStatusUpdateMapping
		WHERE IdWebsite = 434
			AND IdActivityType = (
				SELECT ActivityType
				FROM ActivityType
				WHERE ActivityType >= 3000
					AND Description = 'Presentation Delivered - Xcelerate'
				)
		)
	INSERT INTO Configuration_ActivityTypeStatusUpdateMapping
	VALUES (
		434
		,(
			SELECT ActivityType
			FROM ActivityType
			WHERE ActivityType >= 3000
				AND Description = 'Presentation Delivered - Xcelerate'
			)
		,(
			SELECT IdLeadStatus
			FROM LeadStatus
			WHERE NAME = 'Presentation Delivered'
			)
		,NULL
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeStatusUpdateMapping
		WHERE IdWebsite = 434
			AND IdActivityType = (
				SELECT ActivityType
				FROM ActivityType
				WHERE ActivityType >= 3000
					AND Description = 'Presentation Delivered - Both'
				)
		)
	INSERT INTO Configuration_ActivityTypeStatusUpdateMapping
	VALUES (
		434
		,(
			SELECT ActivityType
			FROM ActivityType
			WHERE ActivityType >= 3000
				AND Description = 'Presentation Delivered - Both'
			)
		,(
			SELECT IdLeadStatus
			FROM LeadStatus
			WHERE NAME = 'Presentation Delivered'
			)
		,NULL
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeStatusUpdateMapping
		WHERE IdWebsite = 434
			AND IdActivityType = (
				SELECT ActivityType
				FROM ActivityType
				WHERE ActivityType >= 3000
					AND Description = 'Proposal Delivered - Affinity'
				)
		)
	INSERT INTO Configuration_ActivityTypeStatusUpdateMapping
	VALUES (
		434
		,(
			SELECT ActivityType
			FROM ActivityType
			WHERE ActivityType >= 3000
				AND Description = 'Proposal Delivered - Affinity'
			)
		,(
			SELECT IdLeadStatus
			FROM LeadStatus
			WHERE NAME = 'Proposal Delivered'
			)
		,NULL
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeStatusUpdateMapping
		WHERE IdWebsite = 434
			AND IdActivityType = (
				SELECT ActivityType
				FROM ActivityType
				WHERE ActivityType >= 3000
					AND Description = 'Proposal Delivered - Xcelerate'
				)
		)
	INSERT INTO Configuration_ActivityTypeStatusUpdateMapping
	VALUES (
		434
		,(
			SELECT ActivityType
			FROM ActivityType
			WHERE ActivityType >= 3000
				AND Description = 'Proposal Delivered - Xcelerate'
			)
		,(
			SELECT IdLeadStatus
			FROM LeadStatus
			WHERE NAME = 'Proposal Delivered'
			)
		,NULL
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeStatusUpdateMapping
		WHERE IdWebsite = 434
			AND IdActivityType = (
				SELECT ActivityType
				FROM ActivityType
				WHERE ActivityType >= 3000
					AND Description = 'Proposal Delivered - Both'
				)
		)
	INSERT INTO Configuration_ActivityTypeStatusUpdateMapping
	VALUES (
		434
		,(
			SELECT ActivityType
			FROM ActivityType
			WHERE ActivityType >= 3000
				AND Description = 'Proposal Delivered - Both'
			)
		,(
			SELECT IdLeadStatus
			FROM LeadStatus
			WHERE NAME = 'Proposal Delivered'
			)
		,NULL
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeStatusUpdateMapping
		WHERE IdWebsite = 434
			AND IdActivityType = (
				SELECT ActivityType
				FROM ActivityType
				WHERE ActivityType >= 3000
					AND Description = 'Agreements Delivered - Affinity'
				)
		)
	INSERT INTO Configuration_ActivityTypeStatusUpdateMapping
	VALUES (
		434
		,(
			SELECT ActivityType
			FROM ActivityType
			WHERE ActivityType >= 3000
				AND Description = 'Agreements Delivered - Affinity'
			)
		,(
			SELECT IdLeadStatus
			FROM LeadStatus
			WHERE NAME = 'Agreements Delivered'
			)
		,NULL
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeStatusUpdateMapping
		WHERE IdWebsite = 434
			AND IdActivityType = (
				SELECT ActivityType
				FROM ActivityType
				WHERE ActivityType >= 3000
					AND Description = 'Agreements Delivered - Xcelerate'
				)
		)
	INSERT INTO Configuration_ActivityTypeStatusUpdateMapping
	VALUES (
		434
		,(
			SELECT ActivityType
			FROM ActivityType
			WHERE ActivityType >= 3000
				AND Description = 'Agreements Delivered - Xcelerate'
			)
		,(
			SELECT IdLeadStatus
			FROM LeadStatus
			WHERE NAME = 'Agreements Delivered'
			)
		,NULL
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeStatusUpdateMapping
		WHERE IdWebsite = 434
			AND IdActivityType = (
				SELECT ActivityType
				FROM ActivityType
				WHERE ActivityType >= 3000
					AND Description = 'Customer - Lost Xcelerate'
				)
			AND ClientPlatFormUsageCount = 2
		)
	INSERT INTO Configuration_ActivityTypeStatusUpdateMapping
	VALUES (
		434
		,(
			SELECT ActivityType
			FROM ActivityType
			WHERE ActivityType >= 3000
				AND Description = 'Customer - Lost Xcelerate'
			)
		,(
			SELECT IdLeadStatus
			FROM LeadStatus
			WHERE NAME = 'Customer - Xcelerate'
			)
		,2
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeStatusUpdateMapping
		WHERE IdWebsite = 434
			AND IdActivityType = (
				SELECT ActivityType
				FROM ActivityType
				WHERE ActivityType >= 3000
					AND Description = 'Customer - Lost Affinity'
				)
			AND ClientPlatFormUsageCount = 2
		)
	INSERT INTO Configuration_ActivityTypeStatusUpdateMapping
	VALUES (
		434
		,(
			SELECT ActivityType
			FROM ActivityType
			WHERE ActivityType >= 3000
				AND Description = 'Customer - Lost Affinity'
			)
		,(
			SELECT IdLeadStatus
			FROM LeadStatus
			WHERE NAME = 'Customer - Affinity'
			)
		,2
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeStatusUpdateMapping
		WHERE IdWebsite = 434
			AND IdActivityType = (
				SELECT ActivityType
				FROM ActivityType
				WHERE ActivityType >= 3000
					AND Description = 'Customer - Lost Affinity'
				)
			AND ClientPlatFormUsageCount = 1
		)
	INSERT INTO Configuration_ActivityTypeStatusUpdateMapping
	VALUES (
		434
		,(
			SELECT ActivityType
			FROM ActivityType
			WHERE ActivityType >= 3000
				AND Description = 'Customer - Lost Affinity'
			)
		,(
			SELECT IdLeadStatus
			FROM LeadStatus
			WHERE NAME = 'Customer - Lost'
			)
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeStatusUpdateMapping
		WHERE IdWebsite = 434
			AND IdActivityType = (
				SELECT ActivityType
				FROM ActivityType
				WHERE ActivityType >= 3000
					AND Description = 'Customer - Lost Xcelerate'
				)
			AND ClientPlatFormUsageCount = 1
		)
	INSERT INTO Configuration_ActivityTypeStatusUpdateMapping
	VALUES (
		434
		,(
			SELECT ActivityType
			FROM ActivityType
			WHERE ActivityType >= 3000
				AND Description = 'Customer - Lost Xcelerate'
			)
		,(
			SELECT IdLeadStatus
			FROM LeadStatus
			WHERE NAME = 'Customer - Lost'
			)
		,1
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ActivityTypeStatusUpdateMapping
		WHERE IdWebsite = 434
			AND IdActivityType = (
				SELECT ActivityType
				FROM ActivityType
				WHERE ActivityType >= 3000
					AND Description = 'Customer - Lost Both'
				)
		)
	INSERT INTO Configuration_ActivityTypeStatusUpdateMapping
	VALUES (
		434
		,(
			SELECT ActivityType
			FROM ActivityType
			WHERE ActivityType >= 3000
				AND Description = 'Customer - Lost Both'
			)
		,(
			SELECT IdLeadStatus
			FROM LeadStatus
			WHERE NAME = 'Customer - Lost'
			)
		,NULL
		)