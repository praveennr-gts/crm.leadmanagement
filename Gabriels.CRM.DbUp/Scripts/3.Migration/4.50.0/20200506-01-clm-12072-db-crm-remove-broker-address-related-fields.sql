IF EXISTS (
		SELECT TOP 1 IdEmailTemplate
		FROM EmailTemplate WITH (NOLOCK)
		WHERE CHARINDEX('{{BrokerAddress1}}', Body) > 0
		)
	UPDATE EmailTemplate
	SET Body = REPLACE(Body, '{{BrokerAddress1}}', '{{AgentAddress1}}')
	WHERE CHARINDEX('{{BrokerAddress1}}', Body) > 0

IF EXISTS (
		SELECT TOP 1 IdEmailTemplate
		FROM EmailTemplate WITH (NOLOCK)
		WHERE CHARINDEX('{{BrokerAddress2}}', Body) > 0
		)
	UPDATE EmailTemplate
	SET Body = REPLACE(Body, '{{BrokerAddress2}}', '{{AgentAddress2}}')
	WHERE CHARINDEX('{{BrokerAddress2}}', Body) > 0

IF EXISTS (
		SELECT TOP 1 IdEmailTemplate
		FROM EmailTemplate WITH (NOLOCK)
		WHERE CHARINDEX('{{BrokerAddressCity}}', Body) > 0
		)
	UPDATE EmailTemplate
	SET Body = REPLACE(Body, '{{BrokerAddressCity}}', '{{AgentAddressCity}}')
	WHERE CHARINDEX('{{BrokerAddressCity}}', Body) > 0

IF EXISTS (
		SELECT TOP 1 IdEmailTemplate
		FROM EmailTemplate WITH (NOLOCK)
		WHERE CHARINDEX('{{BrokerAddressState}}', Body) > 0
		)
	UPDATE EmailTemplate
	SET Body = REPLACE(Body, '{{BrokerAddressState}}', '{{AgentAddressState}}')
	WHERE CHARINDEX('{{BrokerAddressState}}', Body) > 0

IF EXISTS (
		SELECT TOP 1 IdEmailTemplate
		FROM EmailTemplate WITH (NOLOCK)
		WHERE CHARINDEX('{{BrokerAddressZip}}', Body) > 0
		)
	UPDATE EmailTemplate
	SET Body = REPLACE(Body, '{{BrokerAddressZip}}', '{{AgentAddressZip}}')
	WHERE CHARINDEX('{{BrokerAddressZip}}', Body) > 0

IF EXISTS (
		SELECT TOP 1 IdEmailTemplate
		FROM EmailTemplate WITH (NOLOCK)
		WHERE CHARINDEX('{{BrokerAddressCountry}}', Body) > 0
		)
	UPDATE EmailTemplate
	SET Body = REPLACE(Body, '{{BrokerAddressCountry}}', '{{AgentAddressCountry}}')
	WHERE CHARINDEX('{{BrokerAddressCountry}}', Body) > 0
GO