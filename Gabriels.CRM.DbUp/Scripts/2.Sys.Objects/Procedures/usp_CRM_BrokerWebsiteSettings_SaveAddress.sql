SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteSettings_SaveAddress] @IdWebsite INT
	,@Address VARCHAR(300)
	,@City VARCHAR(200)
	,@State VARCHAR(30)
	,@Zipcode VARCHAR(30)
	,@BrandingLogo VARCHAR(500) = NULL
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM BrokerWebsite_Settings_Address
			WHERE IdWebsite = @IdWebsite
			)
		UPDATE BrokerWebsite_Settings_Address
		SET Address = @Address
			,City = @City
			,STATE = @State
			,Zipcode = @Zipcode
		WHERE IdWebsite = @IdWebsite
	ELSE
	BEGIN
		INSERT INTO BrokerWebsite_Settings_Address (
			IdWebsite
			,Address
			,City
			,STATE
			,Zipcode
			)
		SELECT @IdWebsite
			,@Address
			,@City
			,@State
			,@Zipcode
	END

	IF ISNULL(@BrandingLogo, '') <> ''
	BEGIN
		UPDATE Configuration_Website_Settings
		SET LogoUrl = @BrandingLogo
		WHERE IdWebsite = @IdWebsite
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteSettings_SaveAddress
	TO [crm]