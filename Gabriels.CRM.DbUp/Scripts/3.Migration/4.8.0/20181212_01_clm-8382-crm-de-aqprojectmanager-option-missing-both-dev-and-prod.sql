DECLARE @IdRole INT
	,@IdPermission INT

IF EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Master Admin'
			AND IdWebsite = 526
		)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Master Admin'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'view-aq-task'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
	END
END
ELSE
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	SELECT 'Master Admin'
		,526

	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Master Admin'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'view-aq-task'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
		
		UNION ALL
		
		SELECT @IdRole
			,IdPermission
		FROM RolePermissions
		WHERE IdRole IN (
				SELECT IdRole
				FROM Roles
				WHERE RoleName = 'Master Admin'
					AND IdWebsite = 0
				)
			AND IdPermission <> @IdPermission
	END
END

IF EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Default Agent'
			AND IdWebsite = 526
		)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Default Agent'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'view-aq-task'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
	END
END
ELSE
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	SELECT 'Default Agent'
		,526

	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Default Agent'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'view-aq-task'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
		
		UNION ALL
		
		SELECT @IdRole
			,IdPermission
		FROM RolePermissions
		WHERE IdRole IN (
				SELECT IdRole
				FROM Roles
				WHERE RoleName = 'Default Agent'
					AND IdWebsite = 0
				)
			AND IdPermission <> @IdPermission
	END
END

IF EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'AQ – Approval person'
			AND IdWebsite = 526
		)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'AQ – Approval person'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'view-aq-task'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
	END
END
ELSE
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	SELECT 'AQ – Approval person'
		,526

	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'AQ – Approval person'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'view-aq-task'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
		
		UNION ALL
		
		SELECT @IdRole
			,IdPermission
		FROM RolePermissions
		WHERE IdRole IN (
				SELECT IdRole
				FROM Roles
				WHERE RoleName = 'AQ – Approval person'
					AND IdWebsite = 0
				)
			AND IdPermission <> @IdPermission
	END
END

IF EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Admin - General Manager'
			AND IdWebsite = 526
		)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Admin - General Manager'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'view-aq-task'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
	END
END
ELSE
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	SELECT 'Admin - General Manager'
		,526

	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Admin - General Manager'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'view-aq-task'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
		
		UNION ALL
		
		SELECT @IdRole
			,IdPermission
		FROM RolePermissions
		WHERE IdRole IN (
				SELECT IdRole
				FROM Roles
				WHERE RoleName = 'Admin - General Manager'
					AND IdWebsite = 0
				)
			AND IdPermission <> @IdPermission
	END
END

IF EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Assistant Administrator'
			AND IdWebsite = 526
		)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Assistant Administrator'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'view-aq-task'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
	END
END
ELSE
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	SELECT 'Assistant Administrator'
		,526

	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Assistant Administrator'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'view-aq-task'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
		
		UNION ALL
		
		SELECT @IdRole
			,IdPermission
		FROM RolePermissions
		WHERE IdRole IN (
				SELECT IdRole
				FROM Roles
				WHERE RoleName = 'Assistant Administrator'
					AND IdWebsite = 0
				)
			AND IdPermission <> @IdPermission
	END
END

IF EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Marketing Manager'
			AND IdWebsite = 526
		)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Marketing Manager'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'view-aq-task'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
	END
END
ELSE
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	SELECT 'Marketing Manager'
		,526

	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Marketing Manager'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'view-aq-task'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
		
		UNION ALL
		
		SELECT @IdRole
			,IdPermission
		FROM RolePermissions
		WHERE IdRole IN (
				SELECT IdRole
				FROM Roles
				WHERE RoleName = 'Marketing Manager'
					AND IdWebsite = 0
				)
			AND IdPermission <> @IdPermission
	END
END

IF EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Master Admin'
			AND IdWebsite = 526
		)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Master Admin'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'aq-task-admin'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
	END
END

IF EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'AQ – Approval person'
			AND IdWebsite = 526
		)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'AQ – Approval person'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'aq-task-admin'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
	END
END

IF EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Admin - General Manager'
			AND IdWebsite = 526
		)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Admin - General Manager'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'aq-task-admin'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
	END
END

IF EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Assistant Administrator'
			AND IdWebsite = 526
		)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Assistant Administrator'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'aq-task-admin'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
	END
END

IF EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Marketing Manager'
			AND IdWebsite = 526
		)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Marketing Manager'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'aq-task-admin'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
	END
END

------
IF EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Master Admin'
			AND IdWebsite = 526
		)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Master Admin'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'aq-approval'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
	END
END

IF EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'AQ – Approval person'
			AND IdWebsite = 526
		)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'AQ – Approval person'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'aq-approval'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
	END
END

IF EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Admin - General Manager'
			AND IdWebsite = 526
		)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Admin - General Manager'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'aq-approval'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
	END
END

IF EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Assistant Administrator'
			AND IdWebsite = 526
		)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Assistant Administrator'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'aq-approval'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
	END
END

IF EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Marketing Manager'
			AND IdWebsite = 526
		)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Marketing Manager'
				AND IdWebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'aq-approval'
			)

	IF NOT EXISTS (
			SELECT *
			FROM RolePermissions
			WHERE IdRole = @IdRole
				AND IdPermission = @IdPermission
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,@IdPermission
	END
END