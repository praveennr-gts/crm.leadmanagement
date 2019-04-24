SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_LeadActivity') IS NOT NULL
	DROP PROCEDURE usp_Configuration_LeadActivity
GO

CREATE PROCEDURE [dbo].[usp_Configuration_LeadActivity] @IdAccount INT
	,@IdAccountGroup INT
	,@IdTeam INT = NULL
	,@IdAgent VARCHAR(50) = NULL
	,@IsCustomer BIT = 0
AS
BEGIN
	IF @IdAccount = 435
		AND @IdAccountGroup = 434
	BEGIN
		SELECT a.ActivityType
			,a.[Description]
			,'Y' AS AllowLogActivity
			,b.IdCategory
			,b.CategoryName
		FROM dbo.ActivityType a WITH (NOLOCK)
		LEFT JOIN dbo.Configuration_ActivityTypeCategories b WITH (NOLOCK) ON a.IdCategory = b.IdCategory
		WHERE ActivityType >= 3000
			AND (
				(
					@IsCustomer = 0
					AND ISNULL(IsLeadActivityType, 0) = 1
					)
				OR (
					@IsCustomer = 1
					AND ISNULL(IsCustomerActivityType, 0) = 1
					)
				)
			OR ActivityType IN (
				1
				,30
				,40
				,1000
				,1010
				)
	END
	ELSE IF @IdAccount = 4039
		AND @IdAccountGroup = 10
	BEGIN
		SELECT ActivityType
			,[Description]
			,'Y' AS AllowLogActivity
		FROM dbo.ActivityType WITH (NOLOCK)
		WHERE ActivityType < 100
			OR (
				ActivityType >= 1000
				AND ActivityType < 3000
				)
			OR (
				ActivityType BETWEEN 130
					AND 137
				)
	END
	ELSE IF @IdAccount = 601
		AND @IdAccountGroup = 10
	BEGIN
		SELECT ActivityType
			,[Description]
			,'Y' AS AllowLogActivity
		FROM dbo.ActivityType WITH (NOLOCK)
		WHERE ActivityType < 100
			OR (
				ActivityType >= 1000
				AND ActivityType < 3000
				)
			OR (
				ActivityType BETWEEN 138
					AND 141
				)
	END
	ELSE IF @IdAccount = 4246
		AND @IdAccountGroup = 10
	BEGIN
		SELECT ActivityType
			,[Description]
			,'Y' AS AllowLogActivity
		FROM dbo.ActivityType WITH (NOLOCK)
		WHERE ActivityType < 100
			OR (
				ActivityType >= 1000
				AND ActivityType < 3000
				)
			OR ActivityType = 142
	END
	ELSE IF @IdAccount = 517
		AND @IdAccountGroup = 10
	BEGIN
		SELECT ActivityType
			,[Description]
			,'Y' AS AllowLogActivity
		FROM dbo.ActivityType WITH (NOLOCK)
		WHERE ActivityType < 100
			OR (
				ActivityType >= 1000
				AND ActivityType < 3000
				)
			OR ActivityType IN (
				138
				,143
				,144
				,145
				,146
				,147
				,148
				,149
				)
	END
	ELSE IF @IdAccount = 83246
		AND @IdAccountGroup = 10
	BEGIN
		SELECT ActivityType
			,[Description]
			,'Y' AS AllowLogActivity
		FROM dbo.ActivityType WITH (NOLOCK)
		WHERE ActivityType < 100
			OR (
				ActivityType >= 1000
				AND ActivityType < 3000
				)
			OR ActivityType IN (
				138
				,143
				,144
				,145
				,146
				,147
				,148
				,149
				)
	END
	ELSE IF @IdAccount = 484
		AND @IdAccountGroup = 483
	BEGIN
		SELECT ActivityType
			,[Description]
			,'Y' AS AllowLogActivity
		FROM dbo.ActivityType WITH (NOLOCK)
		WHERE ActivityType < 100
			OR (
				ActivityType >= 1000
				AND ActivityType < 3000
				)
			OR (
				ActivityType BETWEEN 150
					AND 155
				)
	END
	ELSE IF @IdAccount = 2777
		AND @IdAccountGroup = 10
	BEGIN
		SELECT ActivityType
			,[Description]
			,'Y' AS AllowLogActivity
		FROM dbo.ActivityType WITH (NOLOCK)
		WHERE ActivityType < 100
			OR (
				ActivityType >= 1000
				AND ActivityType < 3000
				)
			OR ActivityType = 155
	END
	ELSE IF @IdAccount = 537
		AND @IdAccountGroup = 526
	BEGIN
		SELECT ActivityType
			,[Description]
			,'Y' AS AllowLogActivity
		FROM dbo.ActivityType WITH (NOLOCK)
		WHERE ActivityType IN (
				23
				,144
				,156
				,157
				,158
				,1
				,30
				,163
				,40
				)
			OR (
				ActivityType >= 1000
				AND ActivityType < 3000
				)
		ORDER BY CASE ActivityType
				WHEN 23
					THEN 157
				WHEN 144
					THEN 156
				WHEN 156
					THEN 23
				WHEN 157
					THEN 144
				ELSE ActivityType
				END
	END
	ELSE IF @IdAccount = 578
		AND @IdAccountGroup = 577
	BEGIN
		SELECT ActivityType
			,[Description]
			,'Y' AS AllowLogActivity
		FROM dbo.ActivityType WITH (NOLOCK)
		WHERE ActivityType IN (
				159
				,160
				,161
				,162
				)
			OR (
				ActivityType >= 1000
				AND ActivityType < 3000
				)
	END
	ELSE IF @IdAccount = 916
		AND @IdAccountGroup = 10
	BEGIN
		SELECT ActivityType
			,[Description]
			,'Y' AS AllowLogActivity
		FROM dbo.ActivityType WITH (NOLOCK)
		WHERE ActivityType < 100
			OR (
				ActivityType >= 1000
				AND ActivityType < 3000
				)
			OR ActivityType = 164
	END
	ELSE
	BEGIN
		SELECT ActivityType
			,[Description]
			,'Y' AS AllowLogActivity
		FROM dbo.ActivityType WITH (NOLOCK)
		WHERE ActivityType < 100
			OR (
				ActivityType >= 1000
				AND ActivityType < 3000
				)
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_LeadActivity
	TO [crm]