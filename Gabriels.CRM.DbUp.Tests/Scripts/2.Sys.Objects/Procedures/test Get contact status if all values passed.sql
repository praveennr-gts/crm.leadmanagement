

USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [TestDashBoardContactStatusCount].[test Get contact status if all values passed]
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

	DECLARE @IdAgent NVARCHAR(50) = '1486-4016858'
		,@IdAccount INT = 1486
		,@IdAccountGroup INT = 10
		,@IdContactStatus INT =10
		,@AccountHierarchy NVARCHAR(50)='10/10/11/2144/2190/103/1486'
		
		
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
	SELECT @IdAgent,@IdAccount,@IdAccountGroup,GETDATE(),1,1,'Test','satish',@IdContactStatus,@AccountHierarchy
	UNION
	SELECT @IdAgent,@IdAccount,@IdAccountGroup,GETDATE(),1,1,'Test','prasad',50,@AccountHierarchy
	UNION
	SELECT @IdAgent,@IdAccount,@IdAccountGroup,GETDATE(),1,1,'Test','Pooja',60,@AccountHierarchy
	UNION
	SELECT @IdAgent,@IdAccount,@IdAccountGroup,GETDATE(),1,1,'m','abcde',60,@AccountHierarchy
	UNION
	SELECT @IdAgent,@IdAccount,@IdAccountGroup,GETDATE(),1,1,'K','abcde',50,@AccountHierarchy
	
	

	
	INSERT INTO LEAD (
		IDWEBSITE
		,IDCONTACT
		,IdLeadStatus
		)
	SELECT 258,1,10
	UNION ALL
	SELECT 258,2,20
	UNION ALL
	SELECT 258,3,30
	UNION ALL
	SELECT 258,4,10
	UNION ALL
	SELECT 258,5,50
	UNION ALL
	SELECT 258,6,60	
	UNION ALL
	SELECT 258,7,60
	UNION ALL
	SELECT 258,8,50	
	

	INSERT INTO expected(IdLeadStatus,Name,Cnt)
	SELECT 10,'New',2
	UNION ALL
	SELECT 20,'Engaged',1
	UNION ALL
	SELECT 30,'Hot',1
	UNION ALL
	SELECT 40,'Warm',0
	UNION ALL
	SELECT 50,'Cold',2
	UNION ALL
	SELECT 60,'Closed',2
	
	INSERT INTO actual
	 EXECUTE [dbo].[usp_Report_GetLeadStatusCount]
		 @IdAccountGroup =  @IdAccountGroup    
		 , @IdAccount =  @IdAccount
		 , @IdAgent = @IdAgent

		
	EXECUTE tSQLt.AssertEqualsTable 'expected'
		,'actual';
END
GO

