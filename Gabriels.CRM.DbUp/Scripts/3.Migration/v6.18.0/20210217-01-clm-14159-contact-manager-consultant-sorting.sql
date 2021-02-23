CREATE TABLE #selectedSO (IdContact INT, IdAppUser INT)

INSERT INTO #selectedSO (IdContact, IdAppUser)
SELECT IdContact, null
FROM Contact C
WHERE C.Active = 1 AND EXISTS(SELECT * FROM dbo.ContactSecondaryOwners WHERE IdContact = C.IdContact)


UPDATE #selectedSO
SET IdAppUser = SO.IdAppUser 
FROM #selectedSO t
INNER JOIN ContactSecondaryOwners SO on t.IdContact = SO.IdContact
where t.IdAppUser is null and SO.AssignmentType = 'city-realty' and isnull(SO.IdAgent,'') <> ''

UPDATE #selectedSO
SET IdAppUser = SO.IdAppUser 
FROM #selectedSO t
INNER JOIN ContactSecondaryOwners SO on t.IdContact = SO.IdContact
where t.IdAppUser is null and SO.AssignmentType = 'city-realty' and isnull(SO.IdAgent,'') = ''

UPDATE #selectedSO
SET IdAppUser = SO.IdAppUser 
FROM #selectedSO t
INNER JOIN ContactSecondaryOwners SO on t.IdContact = SO.IdContact
where t.IdAppUser is null and SO.AssignmentType = 'clearing-center' and isnull(SO.IdAgent,'') <> ''

UPDATE #selectedSO
SET IdAppUser = SO.IdAppUser 
FROM #selectedSO t
INNER JOIN ContactSecondaryOwners SO on t.IdContact = SO.IdContact
where t.IdAppUser is null and SO.AssignmentType = 'clearing-center' and isnull(SO.IdAgent,'') = ''

UPDATE Contact
SET Consultant = TRIM(a.FirstName + ' ' + a.LastName)
FROM Contact c
INNER JOIN #selectedSO s on c.IdContact = s.IdContact
INNER JOIN dbo.vw_AppUser_AppUserContexts a on a.IdAppUser = s.IdAppUser and a.DefaultContext = 1

INSERT INTO [dbo].[ContactChangeLogs]
           ([IdContact]
           ,[Action]
           ,[IsProcessed]
           ,[Source]
           ,[DateCreated])
SELECT IdContact
	,'Update'
	,0
	,'Manual'
	,GETDATE()
FROM #selectedSO
WHERE IdAppUser is not null
