SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_AE_ProjectManager_ProcessStaffRouting') IS NOT NULL
	DROP PROCEDURE usp_Utility_AE_ProjectManager_ProcessStaffRouting
GO

CREATE PROCEDURE [dbo].[usp_Utility_AE_ProjectManager_ProcessStaffRouting]
AS
BEGIN
	
	SET NOCOUNT ON;
	
	-- Exit when the Round Robin Routing Mode is OFF
	IF EXISTS(SELECT 1 FROM AE_StaffRouting_Config WHERE RoutingMode = 20 AND Active = 'N')
		RETURN;
	
	SELECT ROW_NUMBER() OVER(ORDER BY IdTask) AS Rno,* 
	INTO #AE_Process_StaffRouting
	FROM AE_Process_StaffRouting
	WHERE DATEADD(minute,Interval,LastActivated) < GETDATE();
	
	IF NOT EXISTS(SELECT 1 FROM #AE_Process_StaffRouting)
		RETURN;
	
	--Get List of Staffs for each website
	SELECT C.IdWebsite, AP.IdAppUser
	INTO #StaffUsers
	FROM Cache_ParentAccounts P
		INNER JOIN AE_Project_Config C
		ON P.IdWebsite = C.IdWebsite
		INNER JOIN dbo.vw_AppUser_AppUserContexts AP
		ON AP.IdAccountGroup = P.IdAccountGroup
		AND AP.IdAccount = P.IdAccount
		AND AP.RecordType>=3 and AP.Active='Y'
		AND AP.DefaultContext = 1
		AND NOT EXISTS(SELECT 1 FROM AE_Project_Config PC -- Exclude Default Assignee
						WHERE Ap.IdAppUser = PC.DefaultAssignee);
	
	-- Get Staff Users with their current task count
	SELECT AP.IdWebsite, AP.IdAppUser, COUNT(T.IdTask) AS TaskCount
	INTO #TaskCountByStaff
	FROM #StaffUsers AP
		LEFT JOIN AE_Tasks T
		ON AP.IdAppUser = T.Assignee	
	GROUP BY AP.IdWebsite, AP.IdAppUser
	ORDER BY TaskCount, Ap.IdAppUser;	
	
	-- Routing Process
	DECLARE @i INT = 1, @Count INT = 0;
	SELECT @Count = COUNT(*) FROM #AE_Process_StaffRouting
	WHILE(@i <= @Count)
	BEGIN
	
		DECLARE @IdTask INT, @NotifiedStaffList VARCHAR(4000), @LatestNotifiedStaff INT, @IdWebsite INT, @NewStaff INT, @VerificationCode VARCHAR(4000)
				,@Interval INT;
		SELECT  
			@IdTask = IdTask 
			,@NotifiedStaffList = NotifiedStaffList
			,@LatestNotifiedStaff = LatestNotifiedStaff
			,@IdWebsite = IdWebsite
			,@VerificationCode = VerificationCode
		FROM #AE_Process_StaffRouting WHERE Rno = @i;
	
		IF EXISTS(SELECT 1 FROM #TaskCountByStaff WHERE IdWebsite = @IdWebsite AND IdAppUser NOT IN(SELECT Value FROM dbo.Split(@NotifiedStaffList,',')))
		BEGIN
			-- Pick the next least tasked staff to route the task
			SELECT TOP 1 @NewStaff = IdAppUser 
			FROM #TaskCountByStaff WHERE IdWebsite = @IdWebsite AND IdAppUser NOT IN(SELECT Value FROM dbo.Split(@NotifiedStaffList,','))
			ORDER BY TaskCount, IdAppUser;
			
			--Get Interval
			SELECT @Interval = Interval FROM AE_StaffRouting_Config WHERE RoutingMode = 20 AND IdWebsite = @IdWebsite;
			
			UPDATE AE_Process_StaffRouting SET 
				NotifiedStaffList		= ISNULL(@NotifiedStaffList+',','')+ CAST(@NewStaff AS VARCHAR(10))
				,LatestNotifiedStaff	= @NewStaff
				,VerificationCode		= NEWID()
				,LastActivated			= GETDATE()
				,Interval				= @Interval
			WHERE VerificationCode = @VerificationCode;
			
			--Notification Queue for Staff Routing Confirmation
			INSERT AE_Queue_EmailNotification
				(IdNotificationType, IdTask, IdWebsite)
			VALUES(106, @IdTask, @IdWebsite);			
		END
		ELSE
		BEGIN -- Stop Routing if there is no staffs to route
			INSERT INTO Archive_AE_Process_StaffRouting
				(IdTask,Interval,LastActivated,VerificationCode,NotifiedStaffList,LatestNotifiedStaff,IdWebsite)
			SELECT IdTask,Interval,LastActivated,VerificationCode,NotifiedStaffList,LatestNotifiedStaff,IdWebsite
			FROM AE_Process_StaffRouting 
			WHERE VerificationCode = @VerificationCode;
			
			DELETE FROM AE_Process_StaffRouting WHERE VerificationCode = @VerificationCode;
		END
			
		SET @i = @i + 1;
	END
				
    
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_AE_ProjectManager_ProcessStaffRouting
	TO [crm]