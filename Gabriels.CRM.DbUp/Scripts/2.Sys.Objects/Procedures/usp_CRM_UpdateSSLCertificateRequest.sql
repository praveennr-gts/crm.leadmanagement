SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_UpdateSSLCertificateRequest] @Id INT
	,@StepNo INT
AS
BEGIN
	IF @StepNo = 4
	BEGIN
		UPDATE SSL_Certificate_Request
		SET StepNo = @StepNo
			,ProcessStatus = 1
			,IsCompleted = 1
			,DateCompleted = GETDATE()
		WHERE Id = @Id
	END
	ELSE
	BEGIN
		UPDATE SSL_Certificate_Request
		SET StepNo = @StepNo
		WHERE Id = @Id
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateSSLCertificateRequest
	TO [crm]