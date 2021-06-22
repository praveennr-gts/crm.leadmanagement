UPDATE a SET Email = SUBSTRING(Email,1,CHARINDEX('@',Email)-1)+'@sothebysrealty.com'
FROM AppUser a
INNER JOIN AppUser_Contexts b
ON a.IdAppuser = b.IdAppuser
WHERE Active = 'Y' AND b.IdAccountGroup = 10
AND b.IdAccount IN(SELECT IdAccount FROM Cache_ParentAccounts WHERE IdWebsite = 561)
AND email like '%@ggsir.com%'
AND b.RecordType = 2