SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetSingleInvoiceSubscriptionId] @IdAppUser INT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @CurrentUserRole INT = NULL
		,@BWAdminRole INT = NULL
		,@BWMasterRole INT = NULL
		,@BWFreeRole INT = NULL
		,@BrokerIdWebsite INT = 0
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdWebsite INT
		,@SubscriptionId VARCHAR(300) = NULL
		,@IdAppUserContext INT
	DECLARE @UserList AS TABLE (IdAppUser INT)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@IdAppUserContext = IdAppUserContext
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUser = @IdAppUser
		AND DefaultContext = 1

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM Roles
			WHERE IdWebsite = @IdWebsite
				AND RoleName IN (
					'BW Master'
					,'BW Admin'
					,'BW Free Subscription'
					)
			)
	BEGIN
		SET @BrokerIdWebsite = @IdWebsite
	END

	SELECT @BWMasterRole = IdRole
	FROM Roles
	WHERE IdWebsite = @BrokerIdWebsite
		AND RoleName = 'BW Master'

	SELECT @BWAdminRole = IdRole
	FROM Roles
	WHERE IdWebsite = @BrokerIdWebsite
		AND RoleName = 'BW Admin'

	SELECT @BWFreeRole = IdRole
	FROM Roles
	WHERE IdWebsite = @BrokerIdWebsite
		AND RoleName = 'BW Free Subscription'

	SELECT @CurrentUserRole = IdRole
	FROM AppUser_Context_Roles
	WHERE IdAppUserContext = @IdAppUserContext

	IF (@CurrentUserRole = @BWMasterRole)
		OR (@CurrentUserRole = @BWAdminRole)
		OR (@CurrentUserRole = @BWFreeRole)
	BEGIN
		INSERT INTO @UserList (IdAppUser)
		SELECT DISTINCT IdAppUser
		FROM AppUser_Contexts A
		INNER JOIN AppUser_Context_Roles B ON A.IdAppUserContext = B.IdAppUserContext
		WHERE B.IdRole = @BWMasterRole AND A.IdAccountGroup = @IdAccountGroup

		INSERT INTO @UserList (IdAppUser)
		SELECT DISTINCT IdAppUser
		FROM AppUser_Contexts A
		INNER JOIN AppUser_Context_Roles B ON A.IdAppUserContext = B.IdAppUserContext
		WHERE B.IdRole = @BWAdminRole AND A.IdAccountGroup = @IdAccountGroup

		INSERT INTO @UserList (IdAppUser)
		SELECT DISTINCT IdAppUser
		FROM AppUser_Contexts A
		INNER JOIN AppUser_Context_Roles B ON A.IdAppUserContext = B.IdAppUserContext
		WHERE B.IdRole = @BWFreeRole AND A.IdAccountGroup = @IdAccountGroup

		SELECT @SubscriptionId = A.SubscriptionId
		FROM Payments_Logs A
		INNER JOIN Configuration_PaymentTypes B ON A.IdPaymentType = B.IdPaymentType
		WHERE A.IdAppUser IN (
				SELECT IdAppUser
				FROM @UserList
				)
			AND B.PaymentType IN (
				'MonthlyPropertyWebsite'
				,'MonthlyBrokerAgentWebsite'
				,'MonthlyBrokerWebsite'
				)
			AND A.PaymentStatus IN (
				'paid'
				,'canceled'
				)
	END

	SELECT @SubscriptionId AS SubscriptionId
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetSingleInvoiceSubscriptionId
	TO [crm]