--setting feature flag for all users as default true
DECLARE @featureflag NVARCHAR(25) = '"enableAutoConvertToLead"';
DECLARE @value NVARCHAR(25)='true'

UPDATE Configuration_Feature
SET
	Configuration = REPLACE(Configuration, ',' + @featureflag + ' : true', '')

UPDATE Configuration_Feature
SET
	Configuration = REPLACE(Configuration, ',' + @featureflag + ' : false', '')

UPDATE Configuration_Feature
SET
	Configuration = REPLACE(Configuration, '}',',' + @featureflag + ' : ' + @value + '}')

-- disabling it 
SELECT @value ='false'

-- for  GGSIR (10/83246)
DECLARE @IDWEBSITE INT = 561


UPDATE A
SET A.Configuration=REPLACE(A.Configuration, ',' + @featureflag + ' : true', '')
FROM Configuration_Feature A INNER JOIN Cache_ParentAccounts B ON A.IdAccountGroup = B.IdAccountGroup AND A.IdAccount=B.IdAccount
where B.IdWebsite=@IDWEBSITE

UPDATE A
SET A.Configuration=REPLACE(A.Configuration, ',' + @featureflag + ' : false', '')
FROM Configuration_Feature A INNER JOIN Cache_ParentAccounts B ON A.IdAccountGroup = B.IdAccountGroup AND A.IdAccount=B.IdAccount
where B.IdWebsite=@IDWEBSITE

UPDATE A
SET A.Configuration=REPLACE(A.Configuration, '}',',' + @featureflag + ' : ' + @value + '}')
FROM Configuration_Feature A INNER JOIN Cache_ParentAccounts B ON A.IdAccountGroup = B.IdAccountGroup AND A.IdAccount=B.IdAccount
where B.IdWebsite=@IDWEBSITE

SELECT * FROM Configuration_Feature A 
INNER JOIN Cache_ParentAccounts B ON A.IdAccountGroup = B.IdAccountGroup AND A.IdAccount=B.IdAccount
where B.IdWebsite=@IDWEBSITE


-- for  TTR (279/905)
SELECT @IDWEBSITE  = 279

UPDATE A
SET A.Configuration=REPLACE(A.Configuration, ',' + @featureflag + ' : true', '')
FROM Configuration_Feature A INNER JOIN Cache_ParentAccounts B ON A.IdAccountGroup = B.IdAccountGroup AND A.IdAccount=B.IdAccount
where B.IdWebsite=@IDWEBSITE

UPDATE A
SET A.Configuration=REPLACE(A.Configuration, ',' + @featureflag + ' : false', '')
FROM Configuration_Feature A INNER JOIN Cache_ParentAccounts B ON A.IdAccountGroup = B.IdAccountGroup AND A.IdAccount=B.IdAccount
where B.IdWebsite=@IDWEBSITE

UPDATE A
SET A.Configuration=REPLACE(A.Configuration, '}',',' + @featureflag + ' : ' + @value + '}')
FROM Configuration_Feature A INNER JOIN Cache_ParentAccounts B ON A.IdAccountGroup = B.IdAccountGroup AND A.IdAccount=B.IdAccount
where B.IdWebsite=@IDWEBSITE

SELECT * FROM Configuration_Feature A 
INNER JOIN Cache_ParentAccounts B ON A.IdAccountGroup = B.IdAccountGroup AND A.IdAccount=B.IdAccount
where B.IdWebsite=@IDWEBSITE


-- for  Kuper (10/874)
SELECT @IDWEBSITE  = 452

UPDATE A
SET A.Configuration=REPLACE(A.Configuration, ',' + @featureflag + ' : true', '')
FROM Configuration_Feature A INNER JOIN Cache_ParentAccounts B ON A.IdAccountGroup = B.IdAccountGroup AND A.IdAccount=B.IdAccount
where B.IdWebsite=@IDWEBSITE

UPDATE A
SET A.Configuration=REPLACE(A.Configuration, ',' + @featureflag + ' : false', '')
FROM Configuration_Feature A INNER JOIN Cache_ParentAccounts B ON A.IdAccountGroup = B.IdAccountGroup AND A.IdAccount=B.IdAccount
where B.IdWebsite=@IDWEBSITE

UPDATE A
SET A.Configuration=REPLACE(A.Configuration, '}',',' + @featureflag + ' : ' + @value + '}')
FROM Configuration_Feature A INNER JOIN Cache_ParentAccounts B ON A.IdAccountGroup = B.IdAccountGroup AND A.IdAccount=B.IdAccount
where B.IdWebsite=@IDWEBSITE

SELECT * FROM Configuration_Feature A 
INNER JOIN Cache_ParentAccounts B ON A.IdAccountGroup = B.IdAccountGroup AND A.IdAccount=B.IdAccount
where B.IdWebsite=@IDWEBSITE





