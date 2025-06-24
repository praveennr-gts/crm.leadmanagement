IF OBJECT_ID(N'Configuration_PropertyWebsite_WithoutStripeActivation', N'U') IS NULL
BEGIN
	CREATE TABLE Configuration_PropertyWebsite_WithoutStripeActivation (
		IdWebsite INT
		,LaunchDate DATETIME
		)
END
GO