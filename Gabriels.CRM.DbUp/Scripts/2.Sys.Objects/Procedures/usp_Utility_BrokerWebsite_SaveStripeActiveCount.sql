SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_Utility_BrokerWebsite_SaveStripeActiveCount] @IdAppuser INT
	,@IdPaymentType INT
	,@ActiveCount INT
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM BrokerWebsite_StripeActiveCount
			WHERE IdAppuser = @IdAppuser
				AND IdPaymentType = @IdPaymentType
			)
	BEGIN
		DELETE
		FROM BrokerWebsite_StripeActiveCount
		WHERE IdAppuser = @IdAppuser
			AND IdPaymentType = @IdPaymentType
	END

	INSERT INTO BrokerWebsite_StripeActiveCount (
		IdAppuser
		,IdPaymentType
		,ActiveCount
		,DateCreated
		)
	SELECT @IdAppuser
		,@IdPaymentType
		,@ActiveCount
		,GETDATE()
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_BrokerWebsite_SaveStripeActiveCount
	TO [crm]