SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Cache_UpdateZillowReview') IS NOT NULL
	DROP PROCEDURE usp_Cache_UpdateZillowReview
GO

CREATE PROCEDURE [dbo].[usp_Cache_UpdateZillowReview]	
		  @IdAppUserContext INT,
          @Name varchar(500) = NULL,
          @Photo varchar(500) = NULL,
          @ProfileUrl varchar(500) = NULL,
          @Title varchar(500) = NULL,
          @Specialties varchar(500) = NULL,
          @RecentSaleCount int = NULL,
          @ReviewCount int = NULL,
          @AvgRating float = NULL,
          @Rating_LocalKnowledge float = NULL,
          @Rating_ProcessExpertise float = NULL,
          @Rating_Responsiveness float = NULL,
          @Rating_NegotiationSkills float = NULL,
          @RawData varchar(max) = NULL,
		  @ReviewRequestURL VARCHAR(500)=NULL
AS
BEGIN

	DECLARE @IdAppUser INT

	SELECT @IdAppUser=IdAppUser 
	from AppUser_Contexts 
	WHERE IdAppUserContext=@IdAppUserContext


	DELETE FROM dbo.Cache_ZillowReview
	WHERE IdAppUser = @IdAppUser

	INSERT INTO dbo.Cache_ZillowReview
			( IdAppUser ,
			  Name ,
			  Photo ,
			  ProfileUrl ,
			  Title ,
			  Specialties ,
			  RecentSaleCount ,
			  ReviewCount ,
			  AvgRating ,
			  Rating_LocalKnowledge ,
			  Rating_ProcessExpertise ,
			  Rating_Responsiveness ,
			  Rating_NegotiationSkills ,
			  RawData ,
			  DateModified,
			  ReviewRequestURL
			)
	VALUES  ( @IdAppUser,
			  @Name,
			  @Photo,
			  @ProfileUrl,
			  @Title ,
			  @Specialties ,
			  @RecentSaleCount ,
			  @ReviewCount ,
			  @AvgRating ,
			  @Rating_LocalKnowledge ,
			  @Rating_ProcessExpertise ,
			  @Rating_Responsiveness ,
			  @Rating_NegotiationSkills ,
			  @RawData ,
			  GETDATE(),
			  @ReviewRequestURL
			)
END

GO

GRANT EXEC
	ON [dbo].usp_Cache_UpdateZillowReview
	TO [crm]