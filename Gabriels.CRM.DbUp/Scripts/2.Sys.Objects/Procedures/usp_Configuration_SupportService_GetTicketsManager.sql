SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_SupportService_GetTicketsManager] @IdAppUser INT = 0
AS
BEGIN
	DECLARE @TicketsTotal INT = 0
		,@TicketsOpened INT = 0
		,@RecordType INT
		,@IsSupportMember BIT = 0

	SELECT @RecordType = RecordType
	FROM vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

	IF EXISTS (
			SELECT TOP 1 1
			FROM vw_AppUser_AppUserContexts A WITH (NOLOCK)
			INNER JOIN AppUser_Context_Roles B WITH (NOLOCK) ON A.IdAppUserContext = B.IdAppUserContext
				AND A.ActiveContext = 1
			INNER JOIN Roles C WITH (NOLOCK) ON C.IdRole = B.IdRole
				AND C.IdWebsite = 493
			WHERE A.IdAppUser = @IdAppUser
				AND A.IdAccountGroup = 493
				AND C.RoleName = 'Support Team Member'
			)
	BEGIN
		SET @IsSupportMember = 1
	END

	SET @TicketsTotal = (
			SELECT COUNT(*)
			FROM SupportService_Tickets
			WHERE 1 = CASE 
					WHEN @RecordType > 2
						THEN 1
					WHEN @RecordType = 2
						AND @IsSupportMember = 0
						AND IdAppUser = @IdAppUser
						THEN 1
					WHEN @RecordType = 2
						AND @IsSupportMember = 1
						AND GTSAssignee = @IdAppUser
						THEN 1
					ELSE 0
					END
			)
	SET @TicketsOpened = (
			SELECT COUNT(*)
			FROM SupportService_Tickets
			WHERE ISNULL(DateCompleted, '') = ''
				AND 1 = CASE 
					WHEN @RecordType > 2
						THEN 1
					WHEN @RecordType = 2
						AND @IsSupportMember = 0
						AND IdAppUser = @IdAppUser
						THEN 1
					WHEN @RecordType = 2
						AND @IsSupportMember = 1
						AND GTSAssignee = @IdAppUser
						THEN 1
					ELSE 0
					END
			)

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_SupportService_TicketsManager
			WHERE IdAppuser = @IdAppuser
			)
	BEGIN
		SELECT IdAppUser
			,PerPage
			,SortColumn
			,SortMode
			,@TicketsTotal AS TicketsTotal
			,@TicketsOpened AS TicketsOpened
		FROM Configuration_SupportService_TicketsManager
		WHERE IdAppuser = @IdAppuser
	END
	ELSE
	BEGIN
		SELECT IdAppUser
			,PerPage
			,SortColumn
			,SortMode
			,@TicketsTotal AS TicketsTotal
			,@TicketsOpened AS TicketsOpened
		FROM Configuration_SupportService_TicketsManager
		WHERE IdAppuser = 0
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_SupportService_GetTicketsManager
	TO [crm]