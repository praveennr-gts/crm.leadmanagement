SELECT * FROM Lead WHERE IdContact NOT IN (SELECT IdContact FROM ContactTypes)

IF EXISTS(SELECT * FROM Lead WHERE IdContact NOT IN (SELECT IdContact FROM ContactTypes))
BEGIN 
	INSERT INTO ContactTypes(IdContact, IdContactType)
	SELECT DISTINCT IdContact, (SELECT IdContactType FROM  Contact_ContactTypes WHERE LeadType = 'Residential')  FROM Lead 
	WHERE IdContact NOT IN (SELECT IdContact FROM ContactTypes)
END

SELECT * FROM Lead WHERE IdContact NOT IN (SELECT IdContact FROM ContactTypes)
