SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsite_SaveMLS] @IdAppUser INT
	,@IdMLS NVARCHAR(100)
	,@IsApproved BIT
	,@IsActive BIT
	,@IsDeleted BIT = 0
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdWebsite INT

	SELECT @IdAccountGroup = IdAccountgroup
		,@IdAccount = IdAccount
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUser = @IdAppUser
		AND DefaultContext = 1

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF (@IsDeleted = 0)
	BEGIN
		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM BrokerWebsite_MLS
				WHERE IdWebsite = @IdWebsite
					AND IdMLS = @IdMLS
				)
		BEGIN
			INSERT INTO BrokerWebsite_MLS (
				IdAppuser
				,IdWebsite
				,IdMLS
				,IsApproved
				,IsActive
				,DateCreated
				,DateUpdated
				)
			SELECT @IdAppUser
				,@IdWebsite
				,@IdMLS
				,@IsApproved
				,@IsActive
				,GETDATE()
				,GETDATE()
		END
		ELSE
		BEGIN
			UPDATE BrokerWebsite_MLS
			SET IsActive = @IsActive
				,DateUpdated = GETDATE()
			WHERE IdWebsite = @IdWebsite
				AND IdMLS = @IdMLS
		END
	END
	ELSE
	BEGIN
		IF EXISTS (
				SELECT TOP 1 1
				FROM BrokerWebsite_MLS WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
					AND IdMLS = @IdMLS
				)
		BEGIN
			INSERT INTO Archive_BrokerWebsite_MLS (
				IdAppuser
				,IdWebsite
				,IdMLS
				,IsApproved
				,IsActive
				,DateCreated
				,DateUpdated
				,DateDeleted
				)
			SELECT IdAppuser
				,IdWebsite
				,IdMLS
				,IsApproved
				,IsActive
				,DateCreated
				,DateUpdated
				,GETDATE()
			FROM BrokerWebsite_MLS
			WHERE IdWebsite = @IdWebsite
				AND IdMLS = @IdMLS

			DELETE
			FROM BrokerWebsite_MLS
			WHERE IdWebsite = @IdWebsite
				AND IdMLS = @IdMLS
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_SaveMLS
	TO [crm]