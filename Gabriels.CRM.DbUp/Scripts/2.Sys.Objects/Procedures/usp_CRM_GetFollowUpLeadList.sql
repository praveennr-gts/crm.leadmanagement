SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetFollowUpLeadList') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetFollowUpLeadList
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetFollowUpLeadList] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAgent VARCHAR(50) = NULL
AS
BEGIN
	DECLARE @IdWebsite INT,@IdWebsite_Status INT = 0

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
		
	IF EXISTS (
		SELECT TOP 1 1
		FROM dbo.Configuration_LeadStatus WITH (NOLOCK)
		WHERE IdWebsite = @IdWebsite
		)
	SET @IdWebsite_Status = @IdWebsite	

	IF @IdAccountGroup = 434
		AND @IdAccount = 435
	BEGIN
		SELECT *
		FROM (
			SELECT a.IdLead
				,b.IdContact
				,b.Name
				,a.IdLeadStatus
				,DATEDIFF(DAY, a.DateLastActive, GETDATE()) AS LastActiveDaysElapsed
				,c.name AS 'LeadStatus'
			FROM dbo.Lead a WITH (NOLOCK)
			INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
			LEFT JOIN dbo.Configuration_LeadStatus c WITH (NOLOCK) ON a.IdLeadStatus = c.IdLeadStatus
				AND c.IdWebsite = @IdWebsite_Status
			WHERE b.IdAccountGroup = @IdAccountGroup
				AND b.IdAccount = @IdAccount
				AND b.IdAgent = ISNULL(@IdAgent, b.IdAgent)
			) TEMP
		WHERE (
				TEMP.IdLeadStatus = 145
				AND TEMP.LastActiveDaysElapsed > 14
				)
			OR (
				TEMP.IdLeadStatus = 160
				AND TEMP.LastActiveDaysElapsed > 5
				)
			OR (
				TEMP.IdLeadStatus = 170
				AND TEMP.LastActiveDaysElapsed > 2
				)
			OR (
				TEMP.IdLeadStatus = 180
				AND TEMP.LastActiveDaysElapsed > 1
				)
		-- OR	(Temp.LastActiveDaysElapsed>180 AND Temp.IdLeadStatus > 10 AND Temp.IdLeadStatus < 1000)
		ORDER BY CASE TEMP.IdLeadStatus
				WHEN 145
					THEN 1
				WHEN 160
					THEN 2
				WHEN 170
					THEN 3
				WHEN 180
					THEN 4
				END
			,TEMP.LastActiveDaysElapsed
	END
	ELSE
	BEGIN
		SELECT *
		FROM (
			SELECT a.IdLead
				,b.IdContact
				,b.Name
				,a.IdLeadStatus
				,DATEDIFF(DAY, a.DateLastActive, GETDATE()) AS LastActiveDaysElapsed
			FROM dbo.Lead a WITH (NOLOCK)
			INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
			LEFT JOIN dbo.Configuration_LeadStatus c WITH(NOLOCK) ON a.IdLeadStatus = c.IdLeadStatus
				AND c.IdWebsite = @IdWebsite_Status
			WHERE b.IdAccountGroup = @IdAccountGroup
				AND b.IdAccount = @IdAccount
				AND b.IdAgent = ISNULL(@IdAgent, b.IdAgent)
			) TEMP
		WHERE (
				TEMP.IdLeadStatus = 30
				AND TEMP.LastActiveDaysElapsed > 30
				)
			OR (
				TEMP.IdLeadStatus = 40
				AND TEMP.LastActiveDaysElapsed > 60
				)
			OR (
				TEMP.IdLeadStatus = 35
				AND TEMP.LastActiveDaysElapsed > 7
				)
		-- OR	(Temp.LastActiveDaysElapsed>180 AND Temp.IdLeadStatus > 10 AND Temp.IdLeadStatus < 1000)
		ORDER BY CASE TEMP.IdLeadStatus
				WHEN 35
					THEN 1
				WHEN 30
					THEN 2
				WHEN 40
					THEN 3
				END
			,TEMP.LastActiveDaysElapsed
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetFollowUpLeadList
	TO [crm]