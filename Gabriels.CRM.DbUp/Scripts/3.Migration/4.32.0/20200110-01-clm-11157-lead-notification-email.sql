DECLARE @Id INT

SELECT @Id = MAX(IdSMTPConfig)
FROM Configuration_CustomSMTP

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_CustomSMTP
		WHERE IdAccountGroup = 10
			AND IdAccount = 749
		)
BEGIN
	INSERT INTO Configuration_CustomSMTP (
		IdSMTPConfig
		,IdAccountGroup
		,IdAccount
		,ServiceType
		,DefaultFromEmail
		,ConnectionString
		,Active
		)
	SELECT @Id + 1
		,10
		,749
		,'SMTP'
		,'@kurfiss.com'
		,'{"host": "172.20.0.52", "port": "25" }'
		,'Y'
END
GO

INSERT INTO EventTemplateAssociation (
	IdAccount
	,IdAccountGroup
	,IdEventType
	,IdEmailTemplate
	,IdNotificationType
	)
SELECT IdAccount
	,IdAccountGroup
	,IdEventType
	,IdEmailTemplate
	,IdNotificationType
FROM (
	SELECT 749 IdAccount
		,10 IdAccountGroup
		,A.IdEventType
		,A.IdEmailTemplate
		,A.IdNotificationType
	FROM EventTemplateAssociation A
	LEFT JOIN EventTemplateAssociation ET ON ET.IdAccountGroup = 10
		AND ET.IdAccount = 749
		AND ET.IdNotificationType = A.IdNotificationType
		AND A.IdEmailTemplate = ET.IdEmailTemplate
	WHERE A.IdAccountGroup = 0
		AND A.IdAccount = 0
		AND A.IdNotificationType IN (
			8
			,1
			,2
			,5
			,20
			,21
			,7
			)
		AND ET.IdEmailTemplate IS NULL
	) A
GO
