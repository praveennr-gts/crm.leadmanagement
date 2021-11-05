IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ListingSearchTemplates
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_ListingSearchTemplates
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_AgentCampaignMatch
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_AgentCampaignMatch
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_InternalRecipients
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_InternalRecipients
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM ListingAlerts
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE ListingAlerts
	SET IdAccountGroup = 680
	WHERE IdAccountGroup = 618
END
GO
