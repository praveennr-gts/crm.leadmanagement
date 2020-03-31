IF NOT EXISTS(SELECT 1 FROM Configuration_EmailSubjectInvalidTerms 
	WHERE IdAccountGroup = 526 AND IdAccount=12 AND Term='Off the Market')
BEGIN
 INSERT INTO Configuration_EmailSubjectInvalidTerms(IdAccountGroup, IdAccount, IdAccountHierarchy, Term) 
 VALUES (526, 12 , '526/526/1/777/12', 'Off the Market')
END

GO

IF NOT EXISTS(SELECT 1 FROM Configuration_EmailSubjectInvalidTerms 
	WHERE IdAccountGroup = 526 AND IdAccount=12 AND Term='Off Market')
BEGIN
 INSERT INTO Configuration_EmailSubjectInvalidTerms(IdAccountGroup, IdAccount, IdAccountHierarchy, Term) 
 VALUES (526, 12, '526/526/1/777/12', 'Off Market')
END

GO

IF NOT EXISTS(SELECT 1 FROM Configuration_EmailSubjectInvalidTerms 
	WHERE IdAccountGroup = 526 AND IdAccount=12 AND Term='Coming on Market')
BEGIN
 INSERT INTO Configuration_EmailSubjectInvalidTerms(IdAccountGroup, IdAccount, IdAccountHierarchy, Term) 
 VALUES (526, 12, '526/526/1/777/12', 'Coming on Market')
END

GO

IF NOT EXISTS(SELECT 1 FROM Configuration_EmailSubjectInvalidTerms 
	WHERE IdAccountGroup = 526 AND IdAccount=12 AND Term='Coming on the Market')
BEGIN
 INSERT INTO Configuration_EmailSubjectInvalidTerms(IdAccountGroup, IdAccount, IdAccountHierarchy, Term) 
 VALUES (526, 12, '526/526/1/777/12', 'Coming on the Market')
END


GO

IF NOT EXISTS(SELECT 1 FROM Configuration_EmailSubjectInvalidTerms 
	WHERE IdAccountGroup = 526 AND IdAccount=12 AND Term='Whisper Listings')
BEGIN
 INSERT INTO Configuration_EmailSubjectInvalidTerms(IdAccountGroup, IdAccount, IdAccountHierarchy, Term) 
 VALUES (526, 12, '526/526/1/777/12', 'Whisper Listings')
END

GO

IF NOT EXISTS(SELECT 1 FROM Configuration_EmailSubjectInvalidTerms 
	WHERE IdAccountGroup = 526 AND IdAccount=12 AND Term='Whisper Listing')
BEGIN
 INSERT INTO Configuration_EmailSubjectInvalidTerms(IdAccountGroup, IdAccount, IdAccountHierarchy, Term) 
 VALUES (526, 12, '526/526/1/777/12', 'Whisper Listing')
END

GO

IF NOT EXISTS(SELECT 1 FROM Configuration_EmailSubjectInvalidTerms 
	WHERE IdAccountGroup = 526 AND IdAccount=12 AND Term='Coming soon')
BEGIN
 INSERT INTO Configuration_EmailSubjectInvalidTerms(IdAccountGroup, IdAccount, IdAccountHierarchy, Term) 
 VALUES (526, 12, '526/526/1/777/12', 'Coming soon')
END

GO

IF NOT EXISTS(SELECT 1 FROM Configuration_EmailSubjectInvalidTerms 
	WHERE IdAccountGroup = 526 AND IdAccount=12 AND Term='Pocket Listings')
BEGIN
 INSERT INTO Configuration_EmailSubjectInvalidTerms(IdAccountGroup, IdAccount, IdAccountHierarchy, Term) 
 VALUES (526, 12, '526/526/1/777/12', 'Pocket Listings')
END

GO

IF NOT EXISTS(SELECT 1 FROM Configuration_EmailSubjectInvalidTerms 
	WHERE IdAccountGroup = 526 AND IdAccount=12 AND Term='Pocket Listing')
BEGIN
 INSERT INTO Configuration_EmailSubjectInvalidTerms(IdAccountGroup, IdAccount, IdAccountHierarchy, Term) 
 VALUES (526, 12, '526/526/1/777/12', 'Pocket Listing')
END

GO

IF NOT EXISTS(SELECT 1 FROM Configuration_EmailSubjectInvalidTerms 
	WHERE IdAccountGroup = 526 AND IdAccount=12 AND Term='Coming to Market')
BEGIN
 INSERT INTO Configuration_EmailSubjectInvalidTerms(IdAccountGroup, IdAccount, IdAccountHierarchy, Term) 
 VALUES (526, 12, '526/526/1/777/12', 'Coming to Market')
END

GO

IF NOT EXISTS(SELECT 1 FROM Configuration_EmailSubjectInvalidTerms 
	WHERE IdAccountGroup = 526 AND IdAccount=12 AND Term='Coming to the Market')
BEGIN
 INSERT INTO Configuration_EmailSubjectInvalidTerms(IdAccountGroup, IdAccount, IdAccountHierarchy, Term) 
 VALUES (526, 12, '526/526/1/777/12', 'Coming to the Market')
END