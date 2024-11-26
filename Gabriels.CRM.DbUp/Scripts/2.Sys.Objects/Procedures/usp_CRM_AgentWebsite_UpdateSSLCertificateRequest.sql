SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsite_UpdateSSLCertificateRequest] @Id INT
	,@ProcessStatus INT
	,@RetryStatus INT
AS
BEGIN
	IF @ProcessStatus = 1
	BEGIN
		UPDATE AgentWebsite_SSL_Certificate_Request
		SET ProcessStatus = @ProcessStatus
			,DateCompleted = GETDATE()
			,RetryStatus = 4
		WHERE Id = @Id
	END
	ELSE
	BEGIN
		UPDATE AgentWebsite_SSL_Certificate_Request
		SET ProcessStatus = @ProcessStatus
			,RetryStatus = @RetryStatus
		WHERE Id = @Id
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsite_UpdateSSLCertificateRequest
	TO [crm]