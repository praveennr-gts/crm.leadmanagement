IF OBJECT_ID('Configuration_Campaigns') IS NULL
BEGIN
	CREATE TABLE Configuration_Campaigns (
		IdWebsite INT NOT NULL
		,ShowInActiveCampaigns BIT
		,ShowAllCampaigns BIT
		)

	ALTER TABLE Configuration_Campaigns ADD CONSTRAINT PK_Configuration_Campaigns_IdWebsite PRIMARY KEY (IdWebsite)
END
GO

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_Campaigns WHERE IdWebsite = 487)
BEGIN
INSERT INTO Configuration_Campaigns (
	IdWebsite
	,ShowInActiveCampaigns
	,ShowAllCampaigns
	)
SELECT 487
	,1
	,1
END
GO