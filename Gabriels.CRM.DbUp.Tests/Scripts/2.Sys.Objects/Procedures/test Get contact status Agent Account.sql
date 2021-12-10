
USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [TestDashBoardContactStatusCount].[test Get contact status of Agent Account]
AS
BEGIN
	DROP TABLE	IF EXISTS actual;
	DROP TABLE	IF EXISTS expected;
	
	EXEC tSQLt.FakeTable @TableName = 'Contact' ,@Identity = 1,@Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'Lead' ,@Identity = 1,@Defaults = 1;
	EXEC tSQLt.FakeTable @TableName = 'ContactTag' ,@Identity = 1,@Defaults = 1;
	
	

	CREATE TABLE actual (
	      IdLeadStatus INT
		  ,Name NVARCHAR(20)
		  ,Cnt INT
		)

	CREATE TABLE expected (
	      IdLeadStatus INT
		  ,Name NVARCHAR(20)
		  ,Cnt INT
		)

	DECLARE @IdAgent NVARCHAR(50) = 'df1812072109526601245'
		,@IdAccount INT = 601
		,@IdAccountGroup INT = 526
		,@IdContactStatus INT =10
		,@AccountHierarchy NVARCHAR(50)='526/526/1/777/12/601'
		
		
	   INSERT INTO contact (
		IdAgent
		,IdAccount
		,IdAccountGroup
		,DateCreated
		,Active
		,SubscribedToEmails
		,FirstName
		,LastName
		,IdContactStatus
		,AccountHierarchy
		)
	SELECT @IdAgent,@IdAccount,@IdAccountGroup,GETDATE(),1,1,'Test','Ganesh',@IdContactStatus,@AccountHierarchy
	UNION
	SELECT @IdAgent,@IdAccount,@IdAccountGroup,GETDATE(),1,1,'Test','Raju',20,@AccountHierarchy
	UNION 
	SELECT @IdAgent,@IdAccount,@IdAccountGroup,GETDATE(),1,1,'Test','Nagesh',30,@AccountHierarchy
	UNION
	SELECT @IdAgent,@IdAccount,@IdAccountGroup,GETDATE(),1,1,'Test','satish',40,@AccountHierarchy
	UNION
	SELECT @IdAgent,@IdAccount,@IdAccountGroup,GETDATE(),1,1,'Test','prasad',50,@AccountHierarchy
	UNION
	SELECT @IdAgent,@IdAccount,@IdAccountGroup,GETDATE(),1,1,'Test','Pooja',60,@AccountHierarchy
	
	

	
	INSERT INTO LEAD (
		IDWEBSITE
		,IDCONTACT
		,IdLeadStatus
		)
	SELECT 526,1,10
	UNION ALL
	SELECT 526,2,20
	UNION ALL
	SELECT 526,3,30
	UNION ALL
	SELECT 526,4,40
	UNION ALL
	SELECT 526,5,50
	UNION ALL
	SELECT 526,6,60	
	
	INSERT INTO expected
	SELECT 10,'New',1
    UNION ALL
    SELECT 20,'Engaged',1
	UNION ALL
    SELECT 30,'Hot',1
    UNION ALL
    SELECT 40,'Warm',1
    UNION ALL
    SELECT 50,'Cold',1
    UNION ALL
    SELECT 60,'Closed',	1
	
	INSERT INTO actual
	 EXECUTE [dbo].[usp_Report_GetLeadStatusCount]
		 @IdAccountGroup =  @IdAccountGroup        	
		,@IdAgent = @IdAgent;
	
	EXECUTE tSQLt.AssertEqualsTable 'expected'
		,'actual';
END
GO

