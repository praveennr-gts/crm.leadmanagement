SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsite_SaveDomain] @IdAppUser INT
	,@DomainName VARCHAR(500) = NULL
	,@SSLCertificate BIT = 0
	,@IsYourDomain BIT = 0
	,@SubscriptionId VARCHAR(100) = NULL
AS
BEGIN
	DECLARE @IdAppUserContext INT
		,@CustomDomainCost DECIMAL(10, 2) = 0.00
		,@SSLCost DECIMAL(10, 2) = 0.00
		,@TotalCost DECIMAL(10, 2) = 0.00
		,@NotifiData VARCHAR(MAX)
		,@IdRequest INT

	UPDATE dbo.AppUser
	SET DomainName = @DomainName
	WHERE IdAppUser = @IdAppUser

	INSERT INTO AgentWebsite_Domain_Request (
		IdAppUser
		,DomainName
		,SSLCertificate
		,IsYourDomain
		,SubscriptionId
		,ProcessStatus
		)
	SELECT @IdAppUser
		,@DomainName
		,@SSLCertificate
		,@IsYourDomain
		,@SubscriptionId
		,0

	SET @IdRequest = SCOPE_IDENTITY()

	SELECT @IdAppUserContext = IdAppUserContext
	FROM AppUser_Contexts
	WHERE IdAppUser = @IdAppUser

	IF @IsYourDomain = 0
		AND ISNULL(@DomainName, '') <> ''
	BEGIN
		SELECT @CustomDomainCost = Cost
		FROM Configuration_PaymentTypes
		WHERE PaymentType = 'AgentWebsiteCustomDomain'
	END

	IF @SSLCertificate = 1
	BEGIN
		SELECT @SSLCost = Cost
		FROM Configuration_PaymentTypes
		WHERE PaymentType = 'AgentWebsiteSSLCertificate'
	END

	SET @TotalCost = @CustomDomainCost + @SSLCost
	SET @NotifiData = (
			SELECT A.DomainName AS AgentWebsiteDomainName
				,CASE 
					WHEN A.SSLCertificate = 1
						THEN 'Yes'
					ELSE 'No'
					END AS AgentWebsiteSSLCertificate
				,@TotalCost AS AgentWebsiteTotalAmount
				,RequestDate AS AgentWebsitePurchaseDate
				,'http://velocity.sothebysrealty.com/login_with_email/' + B.Token + '/DashboardPage' AS AgentWebsiteGoToAccount
			FROM AgentWebsite_Domain_Request A
			LEFT JOIN AppUser_TemporaryLoginTokenDetails B ON A.IdAppUser = B.IdAppUser
			WHERE IdRequest = @IdRequest
			FOR JSON AUTO
			)
	SET @NotifiData = REPLACE(REPLACE(@NotifiData, '[', ''), ']', '')

	IF @IsYourDomain = 0
		AND ISNULL(@DomainName, '') <> ''
	BEGIN
		EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 70
			,@Comments = 'Your Purchase Was Successful'
			,@IdAppUserContext = @IdAppUserContext
			,@NotificationData = @NotifiData
	END

	IF @IsYourDomain = 1
		AND ISNULL(@DomainName, '') <> ''
	BEGIN
		EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 69
			,@Comments = 'Update Your DNS for Your Custom Domain'
			,@IdAppUserContext = @IdAppUserContext
			,@NotificationData = '{}'
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_AgentWebsite_SaveDomain]
	TO [crm]
