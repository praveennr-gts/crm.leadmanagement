SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AddContactFamilyMember') IS NOT NULL
	DROP PROCEDURE usp_AddContactFamilyMember
GO

CREATE PROCEDURE [dbo].[usp_AddContactFamilyMember] @IdContact INT
	,@FirstName VARCHAR(32)
	,@LastName VARCHAR(32)
	,@IdContactRelationshipType INT
	,@Birthday DATE = NULL
	,@Notes VARCHAR(Max) = NULL
	,@Email VARCHAR(100) = NULL
AS
BEGIN
	DECLARE @IdContactFamilyMember INT

	SET NOCOUNT ON;

	INSERT INTO ContactFamilyMembers (
		IdContact
		,FirstName
		,LastName
		,IdContactRelationshipType
		,Birthday
		,Notes
		,Email
		)
	SELECT @IdContact
		,@FirstName
		,@LastName
		,@IdContactRelationshipType
		,@Birthday
		,@Notes
		,@Email

	SET @IdContactFamilyMember = SCOPE_IDENTITY()

	IF ISNULL(@Birthday, '') <> ''
	BEGIN
		DECLARE @IdAgent VARCHAR(30)
			,@IdAccountGroup INT
			,@IdAccount INT
			,@IdAppUser INT
			,@ContactName VARCHAR(100)
			,@CalendarTitle VARCHAR(500)
			,@IdLead INT

		SELECT @IdAgent = IdAgent
			,@IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
			,@ContactName = ISNULL(FirstName, '') + ' ' + ISNULL(LastName, '')
		FROM Contact
		WHERE IdContact = @IdContact

		SELECT @IdLead = IdLead
		FROM Lead
		WHERE IdContact = @IdContact

		SELECT @IdAppUser = IdAppuser
		FROM AppUser
		WHERE IdAccountGroup = @IdAccountGroup
			AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
			AND IdRecord = @IdAgent
			AND Active = 'Y'

		IF @IdAppUser > 0
		BEGIN
			DECLARE @CurrentYear INT
				,@CurrentMonth INT
				,@CurrentDay INT
				,@Birthday1 INT
				,@BirthMonth INT
				,@StartDate DATETIME
				,@EndDate DATETIME

			SELECT @CurrentYear = DATEPART(year, getdate())
				,@CurrentMonth = DATEPART(month, getdate())
				,@CurrentDay = DATEPART(day, getdate())

			SELECT @Birthday1 = DATEPART(day, @Birthday)
				,@BirthMonth = DATEPART(month, @Birthday)

			IF @CurrentMonth <= @BirthMonth
			BEGIN
				IF @CurrentDay <= @Birthday1
				BEGIN
					SELECT @StartDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:00:00')

					SELECT @EndDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:30:00')
				END
				ELSE
				BEGIN
					SET @CurrentYear = @CurrentYear + 1

					SELECT @StartDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:00:00')

					SELECT @EndDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:30:00')
				END
			END
			ELSE
			BEGIN
				SET @CurrentYear = @CurrentYear + 1

				SELECT @StartDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:00:00')

				SELECT @EndDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:30:00')
			END

			SET @CalendarTitle = @ContactName + '-' + @FirstName + ' ' + @LastName + ' ' + 'Family Member Birthday'

			EXEC usp_CRM_CreateCalendarEvent @IdAccountGroup = @IdAccountGroup
				,@IdAccount = @IdAccount
				,@IdAgent = @IdAgent
				,@IdAppUser = @IdAppUser
				,@IdEventType = 10
				,@Title = @CalendarTitle
				,@Description = @CalendarTitle
				,@IsAllDay = 'N'
				,@StartDate = @StartDate
				,@EndDate = @EndDate
				,@IsPrivate = 'Y'
				,@IdLead = @IdLead
				,@Return = 0
		END
	END
			
END
GO

GRANT EXEC
	ON [dbo].usp_AddContactFamilyMember
	TO [crm]