IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'AdminMode') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('AdminMode', 'AdminMode') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='expiredlistingmanager') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='expiredlistingmanager') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'AdminMode')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='expiredlistingmanager'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'AdminMode'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'AdminMode') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('AdminMode', 'AdminMode') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='media/agent_headshot') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='media/agent_headshot') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'AdminMode')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='media/agent_headshot'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'AdminMode'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'AdminMode') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('AdminMode', 'AdminMode') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='aeprojectmanager') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='aeprojectmanager') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'AdminMode')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='aeprojectmanager'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'AdminMode'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'AdminMode') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('AdminMode', 'AdminMode') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='settings') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='settings') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'AdminMode')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='settings'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'AdminMode'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'enableAgentBranding') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('enableAgentBranding', 'EnableAgentBranding') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='agentbranding') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='agentbranding') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableAgentBranding')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='agentbranding'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableAgentBranding'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'enableApprovalQueue') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('enableApprovalQueue', 'EnableApprovalQueue') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='AQProjectManager') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='AQProjectManager') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableApprovalQueue')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='AQProjectManager'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableApprovalQueue'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'enableAssistanceOnDemandManager') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('enableAssistanceOnDemandManager', 'EnableAssistanceOnDemandManager') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='AODTaskManager') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='AODTaskManager') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableAssistanceOnDemandManager')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='AODTaskManager'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableAssistanceOnDemandManager'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'enableBHS') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('enableBHS', 'EnableBhs') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='realplusleadmanager') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='realplusleadmanager') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableBHS')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='realplusleadmanager'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableBHS'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'enableContactManager') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('enableContactManager', 'EnableContactManager') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='contactmanager') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='contactmanager') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableContactManager')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='contactmanager'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableContactManager'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'enableDeal') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('enableDeal', 'EnableDeal') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='dealmanager') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='dealmanager') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableDeal')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='dealmanager'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableDeal'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'enableDripMarketing') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('enableDripMarketing', 'EnableDripMarketing') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='workflowmanager') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='workflowmanager') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableDripMarketing')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='workflowmanager'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableDripMarketing'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'enableListingDocumentPrintOrder') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('enableListingDocumentPrintOrder', 'EnableListingDocumentPrintOrder') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='printmanager') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='printmanager') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableListingDocumentPrintOrder')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='printmanager'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableListingDocumentPrintOrder'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'enablePocketListing') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('enablePocketListing', 'EnablePocketListing') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='pocketlistingmanager') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='pocketlistingmanager') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enablePocketListing')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='pocketlistingmanager'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enablePocketListing'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'enableProjectManager') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('enableProjectManager', 'EnableProjectManager') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='aeprojectmanager') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='aeprojectmanager') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableProjectManager')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='aeprojectmanager'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableProjectManager'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'enablePropertyMarketingPackagesAndServices') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('enablePropertyMarketingPackagesAndServices', 'EnablePropertyMarketingPackagesAndServices') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='PMPTaskManager') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='PMPTaskManager') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enablePropertyMarketingPackagesAndServices')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='PMPTaskManager'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enablePropertyMarketingPackagesAndServices'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'enableReporting') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('enableReporting', 'EnableReporting') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='reportmanager') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='reportmanager') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableReporting')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='reportmanager'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableReporting'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'enableRSVP') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('enableRSVP', 'EnableRsvp') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='rsvpmanager') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='rsvpmanager') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableRSVP')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='rsvpmanager'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableRSVP'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'enableServiceProvider') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('enableServiceProvider', 'EnableServiceProvider') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='serviceprovidermanager') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='serviceprovidermanager') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableServiceProvider')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='serviceprovidermanager'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableServiceProvider'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'enableTheSpreadsheet') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('enableTheSpreadsheet', 'EnableTheSpreadsheet') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='spreadsheet/incoming') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='spreadsheet/incoming') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableTheSpreadsheet')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='spreadsheet/incoming'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableTheSpreadsheet'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'enableTheSpreadsheet') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('enableTheSpreadsheet', 'EnableTheSpreadsheet') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='spreadsheet/outgoing') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='spreadsheet/outgoing') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableTheSpreadsheet')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='spreadsheet/outgoing'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'enableTheSpreadsheet'))
END
IF NOT EXISTS(SELECT 1 FROM FeatureFlags WHERE Name = 'SIR') 
BEGIN
	INSERT INTO FeatureFlags(Name, DisplayName) 
	VALUES('SIR', 'Sir') 
END

IF EXISTS(SELECT TOP 1 IdView FROM Views WHERE Name ='templatemanager/sir_branding') AND NOT EXISTS(SELECT 1 FROM ViewsFeatureFlags WHERE IdView = (SELECT TOP 1 IdView FROM Views WHERE Name ='templatemanager/sir_branding') AND IdFeatureFlag = (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'SIR')) 
BEGIN
	INSERT INTO ViewsFeatureFlags(IdView, IdFeatureFlag)
	VALUES((SELECT TOP 1 IdView FROM Views WHERE Name ='templatemanager/sir_branding'), (SELECT TOP 1 IdFeatureFlag FROM FeatureFlags WHERE Name = 'SIR'))
END
