CREATE TABLE #EMAIL (
	Id INT Identity
	,Email VARCHAR(50)
	)

INSERT INTO #EMAIL (Email)
SELECT 'mcoutts@chantre.com'

UNION ALL

SELECT 'jmiller@chantre.com'

UNION ALL

SELECT 'apittenger@chantre.com'

UNION ALL

SELECT 'mskidmore@chantre.com'

UNION ALL

SELECT 'hemlock@chantre.com'

UNION ALL

SELECT 'kbodine@chantre.com'

UNION ALL

SELECT 'mrussen@chantre.com'

UNION ALL

SELECT 'cdunn@chantre.com'

UNION ALL

SELECT 'jguest@chantre.com'

UNION ALL

SELECT 'kbennett@chantre.com'

UNION ALL

SELECT 'clonghenry@chantre.com'

DECLARE @IdAppuser INT
	,@MinId INT
	,@MaxId INT
	,@Email VARCHAR(100)

SET @MinId = 1
SET @MaxId = (
		SELECT MAX(Id)
		FROM #EMAIL
		)

WHILE (@MinId <= @MaxId)
BEGIN
	SET @Email = (
			SELECT Email
			FROM #EMAIL
			WHERE Id = @MinId
			)

	IF EXISTS (
			SELECT *
			FROM Appuser
			WHERE Email = @Email
				AND IdAccountgroup = 581
			)
	BEGIN
		SET @IdAppuser = (
				SELECT IdAppuser
				FROM Appuser
				WHERE Email = @Email
				)

		UPDATE Appuser
		SET IdAccount = 0
			,Idrecord = '0-virtual'
			,RecordType = 4
		WHERE Idappuser = @IdAppuser

		UPDATE AppUser_Contexts
		SET IdAccount = 0
		WHERE Idappuser = @IdAppuser
	END

	SET @MinId = @MinId + 1
END