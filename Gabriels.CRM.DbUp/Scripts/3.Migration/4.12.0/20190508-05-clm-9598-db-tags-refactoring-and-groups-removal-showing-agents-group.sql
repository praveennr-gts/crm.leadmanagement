INSERT INTO Configuration_Tags (
	NAME
	,IsPredefined
	,IdAccountGroup
	,IdAccount
	,IsCompany
	,IsCompanySendOnly
	)
SELECT 'Showing Agents'
	,0
	,a.IdAccountGroup
	,a.IdAccount
	,0
	,1
FROM Configuration_Feature a
LEFT JOIN Configuration_Tags b ON a.IdAccountGroup = b.IdAccountGroup
	AND a.IdAccount = b.IdAccount
	AND b.NAME = 'Showing Agents'
	AND b.IsCompanySendOnly = 1
WHERE b.IdAccount IS NULL
GO

UPDATE Configuration_Tags
SET [key] = Lower(dbo.[fn_GenerateSlug](NAME) + '-' + convert(VARCHAR, IdTag))
WHERE NAME = 'Showing Agents'
	AND IsCompanySendOnly = 1
	AND [key] IS NULL

CREATE TABLE #ShowingAgents(IdNo INT IDENTITY(1,1),IdAccountGroup INT,IdAccount INT)

Insert Into #ShowingAgents(IdAccountGroup,IdAccount)
Select IdAccountGroup,IdAccount FROM Configuration_Feature

Declare @Min INT,@Max INT,@IdTag INT=0,@IdContactGroup INT

Select @IdContactGroup=IdContactGroup From ContactGroup Where Name='Showing Agents' AND IdAccountGroup=0

Select @Min=Min(IdNo),@Max=Max(IdNo) FROM #ShowingAgents

While @Min<=@Max
Begin

select  @Min,@Max

Select @IdTag=IdTag
From Configuration_Tags a
Inner Join #ShowingAgents b
On a.IdAccountGroup=b.IdAccountGroup and a.IdAccount=b.IdAccount
where a.NAME = 'Showing Agents' and a.IsCompanySendOnly = 1 and b.IdNo=@Min

IF @IdTag>0
INSERT INTO dbo.ContactTag (
			IdContact
			,IdTag
			,Active
			)
Select a.Idcontact,@IdTag,1
From Contact a
Inner Join #ShowingAgents b
on a.IdAccountGroup=b.IdAccountGroup AND (a.IdAccount=b.IdAccount OR a.IdAccount=0) and b.IdNo=@Min
Left Join ContactTag c
on a.IdContact=c.IdContact and c.IdTag=@IdTag and c.active=1
where c.IdContact is NULL and a.IdContactGroup=@IdContactGroup

set @Min=@Min+1

set @IdTag=0

END

