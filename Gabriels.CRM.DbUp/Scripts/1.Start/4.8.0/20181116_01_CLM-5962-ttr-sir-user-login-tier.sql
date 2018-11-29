BEGIN TRANSACTION TTR;

BEGIN TRY
	UPDATE CalendarRecurringEvent
	SET IdAccount = 0
	WHERE IdAccountGroup = 279
		AND ISNULL(IdAgent, '') = ''

	UPDATE CalendarRecurringEvent
	SET IdAccount = b.Idaccount
	FROM CalendarRecurringEvent a
	INNER JOIN Cache_agent b ON a.IdAgent = b.Idagent
	WHERE a.IdAccountGroup = 279
		AND ISNULL(a.IdAgent, '') <> ''
		AND b.IdWebsite = 279

	UPDATE Campaign
	SET IdAccount = b.Idaccount
	FROM Campaign a
	INNER JOIN Cache_agent b ON a.CreatedBy = b.Idagent
	WHERE a.IdAccountGroup = 279
		AND b.IdWebsite = 279
		AND a.Active = 'Y'

	UPDATE Configuration_AccountGroupCRMUrlAssociation
	SET IdAccount = 0
	WHERE IdAccountGroup = 279

	UPDATE Configuration_CustomSMTP
	SET IdAccount = 0
	WHERE IdAccountGroup = 279
		AND Active = 'Y'

	UPDATE Configuration_Feature
	SET IdAccount = 0
	WHERE IdAccountGroup = 279

	UPDATE Configuration_LeadRouting
	SET IdAccount = 0
	WHERE IdAccountGroup = 279
		AND Active = 'Y'

	UPDATE Configuration_LeadRouting_Zipcode
	SET IdAccount = b.Idaccount
	FROM Configuration_LeadRouting_Zipcode a
	INNER JOIN Cache_agent b ON a.Idagent = b.Idagent
	WHERE a.IdAccountGroup = 279
		AND b.IdWebsite = 279

	UPDATE Configuration_MPS_LeadAggregationAgentEmail
	SET IdAccount = b.Idaccount
	FROM Configuration_MPS_LeadAggregationAgentEmail a
	INNER JOIN Cache_agent b ON a.Idagent = b.Idagent
	WHERE a.IdAccountGroup = 279
		AND b.IdWebsite = 279

	UPDATE Configuration_TwilioSMSService
	SET IdAccount = 0
	WHERE IdAccountGroup = 279

	UPDATE Configuration_Tags
	SET IdAccount = 0
	WHERE IdAccountGroup = 279
		AND ISNULL(Idappuser, '') = ''

	UPDATE Configuration_Tags
	SET IdAccount = b.IdAccount
	FROM Configuration_Tags a
	INNER JOIN Appuser b ON a.IdAppUser = b.IdAppUser
	WHERE a.IdAccountGroup = 279
		AND ISNULL(a.Idappuser, '') <> ''

	UPDATE Contact
	SET IdAccount = 0
	WHERE IdAccountGroup = 279
		AND ISNULL(Idagent, '') = ''

	UPDATE Contact
	SET IdAccount = b.Idaccount
	FROM Contact a
	INNER JOIN Cache_agent b ON a.Idagent = b.Idagent
	WHERE a.IdAccountGroup = 279
		AND ISNULL(a.Idagent, '') <> ''
		AND b.IdWebsite = 279

	UPDATE ContactGroup
	SET IdAccount = 0
	WHERE IdAccountGroup = 279

	UPDATE CustomForm_Configuration
	SET IdAccount = 0
	WHERE IdAccountGroup = 279

	UPDATE Deal
	SET IdAccount = 0
	WHERE IdAccountGroup = 279
		AND ISNULL(CreatedBy, '') = ''

	UPDATE Deal
	SET IdAccount = b.Idaccount
	FROM Deal a
	INNER JOIN Cache_Agent b ON a.CreatedBy = b.IdAgent
	WHERE a.IdAccountGroup = 279
		AND ISNULL(CreatedBy, '') <> ''
		AND b.IdWebsite = 279

	UPDATE DripMarketingWorkflow
	SET IdAccount = 0
	WHERE IdAccountGroup = 279
		AND ISNULL(IdAgent, '') = ''

	UPDATE DripMarketingWorkflow
	SET IdAccount = b.Idaccount
	FROM DripMarketingWorkflow a
	INNER JOIN Cache_Agent b ON a.Idagent = b.IdAgent
	WHERE a.IdAccountGroup = 279
		AND ISNULL(a.Idagent, '') <> ''
		AND b.IdWebsite = 279

	UPDATE EmailTemplate
	SET IdAccount = 0
	WHERE IdAccountGroup = 279
		AND ISNULL(CreatedBy, '') = ''

	UPDATE EmailTemplate
	SET IdAccount = b.Idaccount
	FROM EmailTemplate a
	INNER JOIN Cache_Agent b ON a.CreatedBy = b.IdAgent
	WHERE a.IdAccountGroup = 279
		AND ISNULL(a.CreatedBy, '') <> ''
		AND b.IdWebsite = 279

	UPDATE File_Protected
	SET IdAccount = b.Idaccount
	FROM File_Protected a
	INNER JOIN Cache_Agent b ON a.IdAgent = b.IdAgent
	WHERE a.IdAccountGroup = 279
		AND ISNULL(a.IdAgent, '') <> ''
		AND b.IdWebsite = 279

	UPDATE Listing_PocketListing
	SET IdAccount = 0
	WHERE IdAccountGroup = 279
		AND ISNULL(Idagent, '') = ''

	UPDATE Listing_PocketListing
	SET IdAccount = b.Idaccount
	FROM Listing_PocketListing a
	INNER JOIN Cache_Agent b ON a.IdAgent = b.IdAgent
	WHERE a.IdAccountGroup = 279
		AND ISNULL(a.IdAgent, '') <> ''
		AND b.IdWebsite = 279

	UPDATE ListingEnhancementConfig
	SET IdAccount = 0
	WHERE IdAccountGroup = 279

	UPDATE MyMarketingMattersConfig
	SET IdAccount = 0
	WHERE IdAccountGroup = 279

	UPDATE Report_Configuration
	SET IdAccount = 0
	WHERE IdAccountGroup = 279

	UPDATE ServiceProvider
	SET IdAccount = 0
	WHERE IdAccountGroup = 279

	UPDATE SpamEmails
	SET IdAccount = 0
	WHERE IdAccountGroup = 279

	UPDATE TemplateTheme
	SET IdAccount = 0
	WHERE IdAccountGroup = 279

	UPDATE EventTemplateAssociation
	SET IdAccount = 0
	WHERE Idaccountgroup = 279
		AND ISNULL(IdEventType, '') <> ''

	UPDATE File_Public
	SET IdAccount = 0
	WHERE IdAccountGroup = 279
		AND ISNULL(Idagent, '') = ''

	UPDATE File_Public
	SET IdAccount = b.IdAccount
	FROM File_Public a
	INNER JOIN Cache_Agent b ON a.IdAgent = b.IdAgent
	WHERE a.IdAccountGroup = 279
		AND b.IdWebsite = 279
		AND ISNULL(a.Idagent, '') <> ''

	UPDATE Log_ConvertPortfolioUser
	SET IdAccount = 0
	WHERE IdAccountGroup = 279

	UPDATE Team
	SET IdAccount = 0
	WHERE IdAccountGroup = 279

	INSERT INTO EventTemplateAssociation
	SELECT IdAccount
		,Idaccountgroup
		,NULL
		,19512
		,20
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = 279
	
	UNION ALL
	
	SELECT IdAccount
		,Idaccountgroup
		,NULL
		,19603
		,21
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = 279

	COMMIT TRANSACTION TTR;
END TRY

BEGIN CATCH
	ROLLBACK TRANSACTION TTR;
END CATCH