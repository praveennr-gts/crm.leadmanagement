INSERT INTO NotificationType (
	IdNotificationType
	,Description
	,IsActive
	)
VALUES (
	69
	,'Your Own Domain Set-Up'
	,1
	)
	,(
	70
	,'Purchase of Domain and SSL Certificate'
	,1
	)

INSERT INTO EventTemplateAssociation (
	IdAccountGroup
	,IdAccount
	,IdEmailTemplate
	,IdNotificationType
	)
SELECT 10
	,0
	,83228
	,69

UNION

SELECT 10
	,0
	,83227
	,70