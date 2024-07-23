IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'BrokerWebsite_TrialPeriod'
		)
BEGIN
	CREATE TABLE BrokerWebsite_TrialPeriod (
		Id INT Identity(1, 1)
		,IdAppUser [INT] NOT NULL
		,IdWebsite [INT] NOT NULL
		,TrialStartDate [datetime] NOT NULL
		,TrialEndDate [datetime] NOT NULL
		,IsPaymentCompleted [bit] NOT NULL
		,DateCreated DATETIME NOT NULL
		)
END
GO

DROP PROCEDURE IF EXISTS usp_BrokerWebsite_AddAdminUser;
GO

DROP PROCEDURE IF EXISTS usp_BrokerWebsite_DeleteAdminUser;
GO

DROP PROCEDURE IF EXISTS usp_BrokerWebsite_GetAdminUser;
GO

DROP PROCEDURE IF EXISTS usp_BrokerWebsite_UpdateAdminUser;
GO