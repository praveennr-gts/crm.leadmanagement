drop table #TagMigration

CREATE TABLE #TagMigration(IdNo INT IDENTITY(1,1),IdcontactGroup INT,IdAccount INT,IdAccountGroup INT,Name VARCHAR(1000),IsShared Char(1))

Insert into #TagMigration(IdcontactGroup,IdAccount,IdAccountGroup,Name,IsShared)
select IdcontactGroup,IdAccount,IdAccountGroup,Name,IsShared
From ContactGroup
Where IdAccountGroup<>0

Declare @Min INT,@Max INT,@IdTag INT

Select @Min=Min(IdNo),@Max=Max(IdNo) FROM #TagMigration

While @Min<=@Max
Begin

select @Min,@Max

INSERT INTO Configuration_Tags (
	NAME
	,IsPredefined
	,IdAccountGroup
	,IdAccount
	,IsCompany
	,IsCompanySendOnly
	)
SELECT a.Name
	,0
	,a.IdAccountGroup
	,a.IdAccount
	,CASE WHEN a.IsShared='Y' THEN 0 ELSE 1 END
	,CASE WHEN a.IsShared='Y' THEN 1 ELSE 0 END
FROM #TagMigration a
LEFT JOIN Configuration_Tags b ON a.IdAccountGroup = b.IdAccountGroup
	AND a.IdAccount = b.IdAccount
	AND b.NAME = a.Name
	AND (b.IsCompanySendOnly = 1 OR b.IsCompany=1)
WHERE b.IdAccount IS NULL AND a.IdNo=@Min

Select @IdTag=IdTag
From Configuration_Tags a
Inner Join #TagMigration b
On a.IdAccountGroup=b.IdAccountGroup and a.IdAccount=b.IdAccount
where a.NAME = b.Name and (a.IsCompanySendOnly = 1 AND a.IsCompany=1) and b.IdNo=@Min

IF @IdTag>0
INSERT INTO dbo.ContactTag (
			IdContact
			,IdTag
			,Active
			)
Select a.Idcontact,@IdTag,1
From Contact a
Inner Join #TagMigration b
on a.IdAccountGroup=b.IdAccountGroup AND (a.IdAccount=b.IdAccount OR a.IdAccount=0) and b.IdNo=@Min
Left Join ContactTag c
on a.IdContact=c.IdContact and c.IdTag=@IdTag and c.active=1
where c.IdContact is NULL and a.IdContactGroup=b.IdcontactGroup

set @Min=@Min+1

set @IdTag=0

END

UPDATE Configuration_Tags
SET [key] = Lower(dbo.[fn_GenerateSlug](NAME) + '-' + convert(VARCHAR, IdTag))
WHERE [key] IS NULL


