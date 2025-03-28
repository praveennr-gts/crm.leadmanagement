SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_BrokerWebsite_SaveMLSOffices] @IdAppUser INT
	,@IdMLS INT
	,@OfficeId NVARCHARTVP READONLY
	,@OfficeStatus BIT = 1
	,@IsDeleted BIT = 0
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdWebsite INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser
		AND DefaultContext = 1

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	

	IF (@IsDeleted = 0)
	BEGIN
		UPDATE BrokerWebsite_MLSOffices
		SET OfficeStatus = @OfficeStatus
			,DateUpdated = GETDATE()
		FROM BrokerWebsite_MLSOffices a WITH (NOLOCK)
		INNER JOIN @OfficeId b ON a.OfficeId = b.[Value]
		WHERE IdWebsite = @IdWebsite
			AND IdMLS = @IdMLS

		INSERT INTO BrokerWebsite_MLSOffices (
			IdAppuser
			,IdWebsite
			,IdMLS
			,OfficeId
			,OfficeStatus
			,DateCreated
			,DateUpdated
			)
		SELECT @IdAppuser
			,@IdWebsite
			,@IdMLS
			,[value]
			,@OfficeStatus
			,GETDATE()
			,GETDATE()
		FROM @OfficeId a
		LEFT JOIN BrokerWebsite_MLSOffices b WITH (NOLOCK) ON a.[value] = b.OfficeId
			AND b.IdWebsite = @IdWebsite
			AND b.IdMLS = @IdMLS
		WHERE b.OfficeId IS NULL
	END
	ELSE
	BEGIN
		INSERT INTO Archive_BrokerWebsite_MLSOffices (
			IdAppuser
			,IdWebsite
			,IdMLS
			,OfficeId
			,OfficeStatus
			,DateCreated
			,DateUpdated
			,DateDeleted
			)
		SELECT a.IdAppuser
			,a.IdWebsite
			,a.IdMLS
			,a.OfficeId
			,a.OfficeStatus
			,a.DateCreated
			,a.DateUpdated
			,GETDATE()
		FROM BrokerWebsite_MLSOffices a WITH (NOLOCK)
		INNER JOIN @OfficeId b ON a.OfficeId = b.[Value]
		WHERE a.IdWebsite = @IdWebsite
			AND a.IdMLS = @IdMLS

		DELETE a
		FROM BrokerWebsite_MLSOffices a
		INNER JOIN @OfficeId b ON a.OfficeId = b.[Value]
		WHERE a.IdWebsite = @IdWebsite
			AND a.IdMLS = @IdMLS
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_SaveMLSOffices
	TO [crm]