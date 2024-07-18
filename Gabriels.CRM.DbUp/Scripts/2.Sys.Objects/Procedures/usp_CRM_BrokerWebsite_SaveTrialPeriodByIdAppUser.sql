SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_BrokerWebsite_SaveTrialPeriodByIdAppUser] @IdAppUser INT
AS
BEGIN
	DECLARE @IdWebsite INT
		,@IdAccountGroup INT
		,@IdAccount INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM AppUser_Contexts
	WHERE IdAppUser = @IdAppUser

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM BrokerWebsite_TrialPeriod
			WHERE IdAppUser = @IdAppUser
			)
	BEGIN
		INSERT INTO BrokerWebsite_TrialPeriod (
			IdAppUser
			,IdWebsite
			,TrialStartDate
			,TrialEndDate
			,IsPaymentCompleted
			,DateCreated
			)
		SELECT @IdAppUser
			,@IdWebsite
			,GETDATE()
			,DATEADD(DD, 14, GETDATE())
			,0
			,GETDATE()
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_SaveTrialPeriodByIdAppUser
	TO [crm]