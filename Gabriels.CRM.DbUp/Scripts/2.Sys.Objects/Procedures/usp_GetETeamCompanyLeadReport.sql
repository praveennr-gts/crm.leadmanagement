SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_GetETeamCompanyLeadReport] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT = 0
	,@IdOffice VARCHAR(20) = NULL
	,@IdAgent NVARCharTVP ReadOnly
	,@IdAppUserETeamMember INT = NULL
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@IdAppUserCityRealtyMember INT = NULL
	,@IdRegion INT = NULL
	,@IsDownload BIT = 0
AS
BEGIN
	DECLARE @TotalCounts INT
	DECLARE @AccountHierarchy NVARCHAR(200)
		,@IdAccountGroup1 INT = NULL
		,@IdAccount1 INT = NULL
	DECLARE @RegionAccountHierarchy TABLE (
		AccountHierarchy NVARCHAR(300)
		,IdAccountGroup INT
		)

	INSERT INTO @RegionAccountHierarchy (
		AccountHierarchy
		,IdAccountGroup
		)
	SELECT A.AccountHierarchy
		,A.IdAccountGroup
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN RegionAccountsLink B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND B.IdRegion = @IdRegion

	SELECT @AccountHierarchy = AccountHierarchy
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	CREATE TABLE #AccountValues (
		IdNo INT IDENTITY(1, 1)
		,Value VARCHAR(50)
		)

	INSERT INTO #AccountValues (Value)
	SELECT Value
	FROM dbo.Split(@IdOffice, '^')

	SELECT @IdAccountGroup1 = Value
	FROM #AccountValues
	WHERE IdNo = 1

	SELECT @IdAccount1 = Value
	FROM #AccountValues
	WHERE IdNo = 2

	SELECT ActivityType AS IdActivityType
		,Description AS ActivityName
	INTO #ActivityTypes
	FROM ActivityType
	WHERE Description IN (
			'Unresponsive'
			,'Closed'
			,'Under Contract'
			,'Exclusive Agreement Signed'
			,'Offer Accepted'
			,'Submitting Offers'
			,'Actively Searching'
			,'Met with Lead'
			,'Appointment Set'
			,'In Communication'
			,'Attempted Contact'
			)

	SELECT a.IdContact
		,FirstName + ' ' + LastName AS 'ContactName'
		,d.ActivityName
		,d.IdActivityType
		,Max(c.DateCreated) AS LastAdded
		,Count(*) AS 'TotalCount'
	INTO #ReportData
	FROM Contact a WITH (NOLOCK)
	INNER JOIN Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
		AND b.LeadFlag = 'Company Lead'
	INNER JOIN LeadActivity c WITH (NOLOCK) ON b.IdLead = c.IdLead
	INNER JOIN #ActivityTypes d ON c.ActivityType = d.IdActivityType
	LEFT JOIN @RegionAccountHierarchy AH ON AH.IdAccountGroup = a.IdAccountGroup
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			ISNULL(@IdRegion, '') = ''
			OR (
				ISNULL(@IdRegion, '') <> ''
				AND a.AccountHierarchy LIKE AH.AccountHierarchy + '%'
				)
			)
		AND a.IdAccount = ISNULL(@IdAccount1, a.IdAccount)
		AND (
			a.IdAgent IN (
				SELECT Value
				FROM @IdAgent
				)
			OR NOT EXISTS (
				SELECT 1
				FROM @IdAgent
				)
			)
		AND CONVERT(varchar,c.DateCreated,101) >= @StartDate
		AND CONVERT(varchar,c.DateCreated,101) <= @EndDate
		AND ISNULL(c.IdAppUser, '') = ISNULL(@IdAppUserETeamMember, ISNULL(c.IdAppUser, ''))
		AND ISNULL(c.IdAppUser, '') = ISNULL(@IdAppUserCityRealtyMember, ISNULL(c.IdAppUser, ''))
	GROUP BY a.IdContact
		,FirstName + ' ' + LastName
		,d.ActivityName
		,d.IdActivityType

	CREATE TABLE #FinalData (
		IdContact INT
		,ContactName VARCHAR(200)
		,AttemptedToContact DATETIME
		,AttemptedToContactTotal INT
		,InCommunication DATETIME
		,InCommunicationTotal INT
		,AppointmentSet DATETIME
		,AppointmentSetTotal INT
		,MetWithLead DATETIME
		,MetWithLeadTotal INT
		,ActivelySearching DATETIME
		,ActivelySearchingTotal INT
		,SubmittingOffers DATETIME
		,SubmittingOffersTotal INT
		,OfferAccepted DATETIME
		,OfferAcceptedTotal INT
		,ExclusiveAgreementSigned DATETIME
		,ExclusiveAgreementSignedTotal INT
		,UnderContract DATETIME
		,UnderContractTotal INT
		,Closed DATETIME
		,ClosedTotal INT
		,Unresponsive DATETIME
		,UnresponsiveTotal INT
		,Consultant VARCHAR(400)
		)

	INSERT INTO #FinalData (
		IdContact
		,ContactName
		)
	SELECT DISTINCT IdContact
		,ContactName
	FROM #ReportData

	UPDATE a
	SET a.Unresponsive = b.LastAdded
		,a.UnresponsiveTotal = b.TotalCount
	FROM #FinalData a
	INNER JOIN #ReportData b ON a.IdContact = b.IdContact
		AND b.ActivityName = 'Unresponsive'

	UPDATE a
	SET a.Closed = b.LastAdded
		,a.ClosedTotal = b.TotalCount
	FROM #FinalData a
	INNER JOIN #ReportData b ON a.IdContact = b.IdContact
		AND b.ActivityName = 'Closed'

	UPDATE a
	SET a.UnderContract = b.LastAdded
		,a.UnderContractTotal = b.TotalCount
	FROM #FinalData a
	INNER JOIN #ReportData b ON a.IdContact = b.IdContact
		AND b.ActivityName = 'Under Contract'

	UPDATE a
	SET a.ExclusiveAgreementSigned = b.LastAdded
		,a.ExclusiveAgreementSignedTotal = b.TotalCount
	FROM #FinalData a
	INNER JOIN #ReportData b ON a.IdContact = b.IdContact
		AND b.ActivityName = 'Exclusive Agreement Signed'

	UPDATE a
	SET a.OfferAccepted = b.LastAdded
		,a.OfferAcceptedTotal = b.TotalCount
	FROM #FinalData a
	INNER JOIN #ReportData b ON a.IdContact = b.IdContact
		AND b.ActivityName = 'Offer Accepted'

	UPDATE a
	SET a.SubmittingOffers = b.LastAdded
		,a.SubmittingOffersTotal = b.TotalCount
	FROM #FinalData a
	INNER JOIN #ReportData b ON a.IdContact = b.IdContact
		AND b.ActivityName = 'Submitting Offers'

	UPDATE a
	SET a.ActivelySearching = b.LastAdded
		,a.ActivelySearchingTotal = b.TotalCount
	FROM #FinalData a
	INNER JOIN #ReportData b ON a.IdContact = b.IdContact
		AND b.ActivityName = 'Actively Searching'

	UPDATE a
	SET a.MetWithLead = b.LastAdded
		,a.MetWithLeadTotal = b.TotalCount
	FROM #FinalData a
	INNER JOIN #ReportData b ON a.IdContact = b.IdContact
		AND b.ActivityName = 'Met with Lead'

	UPDATE a
	SET a.AppointmentSet = b.LastAdded
		,a.AppointmentSetTotal = b.TotalCount
	FROM #FinalData a
	INNER JOIN #ReportData b ON a.IdContact = b.IdContact
		AND b.ActivityName = 'Appointment Set'

	UPDATE a
	SET a.InCommunication = b.LastAdded
		,a.InCommunicationTotal = b.TotalCount
	FROM #FinalData a
	INNER JOIN #ReportData b ON a.IdContact = b.IdContact
		AND b.ActivityName = 'In Communication'

	UPDATE a
	SET a.AttemptedToContact = b.LastAdded
		,a.AttemptedToContactTotal = b.TotalCount
	FROM #FinalData a
	INNER JOIN #ReportData b ON a.IdContact = b.IdContact
		AND b.ActivityName = 'Attempted Contact'

		SET @TotalCounts = (
					SELECT COUNT(*)
					FROM #FinalData
					)
	IF(@IsDownload = 0)
	BEGIN

		IF (
				ISNULL(@IdAppUserCityRealtyMember, '') = ''
				AND ISNULL(@IdAppUserETeamMember, '') = ''
				)
		BEGIN
			UPDATE a
			SET a.Consultant = AU.FirstName + ISNULL(' ' + AU.LastName, '')
			FROM #FinalData a
			INNER JOIN ContactSecondaryOwners C WITH (NOLOCK) ON a.IdContact = c.IdContact
			INNER JOIN AppUser AU WITH (NOLOCK) ON AU.IdAppUser = C.IdAppUser
			WHERE C.AssignmentType = 'city-realty'
				AND C.IdAgent <> ''

			UPDATE a
			SET a.Consultant = AU.FirstName + ISNULL(' ' + AU.LastName, '')
			FROM #FinalData a
			INNER JOIN ContactSecondaryOwners C WITH (NOLOCK) ON a.IdContact = c.IdContact
			INNER JOIN AppUser AU WITH (NOLOCK) ON AU.IdAppUser = C.IdAppUser
			WHERE C.AssignmentType = 'clearing-center'
				AND C.IdAgent <> ''
				AND ISNULL(a.Consultant, '') = ''

			UPDATE a
			SET a.Consultant = AU.FirstName + ISNULL(' ' + AU.LastName, '')
			FROM #FinalData a
			INNER JOIN ContactSecondaryOwners C WITH (NOLOCK) ON a.IdContact = c.IdContact
			INNER JOIN AppUser AU WITH (NOLOCK) ON AU.IdAppUser = C.IdAppUser
			WHERE C.AssignmentType = 'city-realty'
				AND C.IdAgent = ''
				AND ISNULL(a.Consultant, '') = ''

			UPDATE a
			SET a.Consultant = AU.FirstName + ISNULL(' ' + AU.LastName, '')
			FROM #FinalData a
			INNER JOIN ContactSecondaryOwners C WITH (NOLOCK) ON a.IdContact = c.IdContact
			INNER JOIN AppUser AU WITH (NOLOCK) ON AU.IdAppUser = C.IdAppUser
			WHERE C.AssignmentType = 'clearing-center'
				AND C.IdAgent = ''
				AND ISNULL(a.Consultant, '') = ''

			SELECT TOP 500 '<a href="https://studio.elliman.com/ContactDetail/' + convert(VARCHAR, IdContact) + '" target="_blank">' + [ContactName] + '</a>' AS [Contact Name]
				,Consultant
				,convert(VARCHAR, AttemptedToContact) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, AttemptedToContactTotal) + '<b></td></tr></table>' AS 'Attempted To Contact'
				,convert(VARCHAR, InCommunication) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, InCommunicationTotal) + '<b></td></tr></table>' AS 'In Communication'
				,convert(VARCHAR, AppointmentSet) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, AppointmentSetTotal) + '<b></td></tr></table>' AS 'Appointment Set'
				,convert(VARCHAR, MetWithLead) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, MetWithLeadTotal) + '<b></td></tr></table>' AS 'Met With Lead'
				,convert(VARCHAR, ActivelySearching) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, ActivelySearchingTotal) + '<b></td></tr></table>' AS 'Actively Searching'
				,convert(VARCHAR, SubmittingOffers) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, SubmittingOffersTotal) + '<b></td></tr></table>' AS 'Submitting Offers'
				,convert(VARCHAR, OfferAccepted) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, OfferAcceptedTotal) + '<b></td></tr></table>' AS 'Offer Accepted'
				,convert(VARCHAR, ExclusiveAgreementSigned) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, ExclusiveAgreementSignedTotal) + '<b></td></tr></table>' AS 'Exclusive Agreement Signed'
				,convert(VARCHAR, UnderContract) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, UnderContractTotal) + '<b></td></tr></table>' AS 'Under Contract'
				,convert(VARCHAR, Closed) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, ClosedTotal) + '<b></td></tr></table>' AS 'Closed'
				,convert(VARCHAR, Unresponsive) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, UnresponsiveTotal) + '<b></td></tr></table>' AS 'Unresponsive'
			FROM #FinalData
		END
		ELSE
		BEGIN
			SELECT TOP 500 '<a href="https://studio.elliman.com/ContactDetail/' + convert(VARCHAR, IdContact) + '" target="_blank">' + [ContactName] + '</a>' AS [Contact Name]
				,convert(VARCHAR, AttemptedToContact) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, AttemptedToContactTotal) + '<b></td></tr></table>' AS 'Attempted To Contact'
				,convert(VARCHAR, InCommunication) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, InCommunicationTotal) + '<b></td></tr></table>' AS 'In Communication'
				,convert(VARCHAR, AppointmentSet) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, AppointmentSetTotal) + '<b></td></tr></table>' AS 'Appointment Set'
				,convert(VARCHAR, MetWithLead) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, MetWithLeadTotal) + '<b></td></tr></table>' AS 'Met With Lead'
				,convert(VARCHAR, ActivelySearching) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, ActivelySearchingTotal) + '<b></td></tr></table>' AS 'Actively Searching'
				,convert(VARCHAR, SubmittingOffers) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, SubmittingOffersTotal) + '<b></td></tr></table>' AS 'Submitting Offers'
				,convert(VARCHAR, OfferAccepted) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, OfferAcceptedTotal) + '<b></td></tr></table>' AS 'Offer Accepted'
				,convert(VARCHAR, ExclusiveAgreementSigned) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, ExclusiveAgreementSignedTotal) + '<b></td></tr></table>' AS 'Exclusive Agreement Signed'
				,convert(VARCHAR, UnderContract) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, UnderContractTotal) + '<b></td></tr></table>' AS 'Under Contract'
				,convert(VARCHAR, Closed) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, ClosedTotal) + '<b></td></tr></table>' AS 'Closed'
				,convert(VARCHAR, Unresponsive) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, UnresponsiveTotal) + '<b></td></tr></table>' AS 'Unresponsive'
			FROM #FinalData
		END
	END
	ELSE
	BEGIN
		IF (
				ISNULL(@IdAppUserCityRealtyMember, '') = ''
				AND ISNULL(@IdAppUserETeamMember, '') = ''
				)
		BEGIN
			UPDATE a
			SET a.Consultant = AU.FirstName + ISNULL(' ' + AU.LastName, '')
			FROM #FinalData a
			INNER JOIN ContactSecondaryOwners C WITH (NOLOCK) ON a.IdContact = c.IdContact
			INNER JOIN AppUser AU WITH (NOLOCK) ON AU.IdAppUser = C.IdAppUser
			WHERE C.AssignmentType = 'city-realty'
				AND C.IdAgent <> ''

			UPDATE a
			SET a.Consultant = AU.FirstName + ISNULL(' ' + AU.LastName, '')
			FROM #FinalData a
			INNER JOIN ContactSecondaryOwners C WITH (NOLOCK) ON a.IdContact = c.IdContact
			INNER JOIN AppUser AU WITH (NOLOCK) ON AU.IdAppUser = C.IdAppUser
			WHERE C.AssignmentType = 'clearing-center'
				AND C.IdAgent <> ''
				AND ISNULL(a.Consultant, '') = ''

			UPDATE a
			SET a.Consultant = AU.FirstName + ISNULL(' ' + AU.LastName, '')
			FROM #FinalData a
			INNER JOIN ContactSecondaryOwners C WITH (NOLOCK) ON a.IdContact = c.IdContact
			INNER JOIN AppUser AU WITH (NOLOCK) ON AU.IdAppUser = C.IdAppUser
			WHERE C.AssignmentType = 'city-realty'
				AND C.IdAgent = ''
				AND ISNULL(a.Consultant, '') = ''

			UPDATE a
			SET a.Consultant = AU.FirstName + ISNULL(' ' + AU.LastName, '')
			FROM #FinalData a
			INNER JOIN ContactSecondaryOwners C WITH (NOLOCK) ON a.IdContact = c.IdContact
			INNER JOIN AppUser AU WITH (NOLOCK) ON AU.IdAppUser = C.IdAppUser
			WHERE C.AssignmentType = 'clearing-center'
				AND C.IdAgent = ''
				AND ISNULL(a.Consultant, '') = ''

			SELECT '<a href="https://studio.elliman.com/ContactDetail/' + convert(VARCHAR, IdContact) + '" target="_blank">' + [ContactName] + '</a>' AS [Contact Name]
				,Consultant
				,convert(VARCHAR, AttemptedToContact) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, AttemptedToContactTotal) + '<b></td></tr></table>' AS 'Attempted To Contact'
				,convert(VARCHAR, InCommunication) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, InCommunicationTotal) + '<b></td></tr></table>' AS 'In Communication'
				,convert(VARCHAR, AppointmentSet) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, AppointmentSetTotal) + '<b></td></tr></table>' AS 'Appointment Set'
				,convert(VARCHAR, MetWithLead) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, MetWithLeadTotal) + '<b></td></tr></table>' AS 'Met With Lead'
				,convert(VARCHAR, ActivelySearching) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, ActivelySearchingTotal) + '<b></td></tr></table>' AS 'Actively Searching'
				,convert(VARCHAR, SubmittingOffers) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, SubmittingOffersTotal) + '<b></td></tr></table>' AS 'Submitting Offers'
				,convert(VARCHAR, OfferAccepted) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, OfferAcceptedTotal) + '<b></td></tr></table>' AS 'Offer Accepted'
				,convert(VARCHAR, ExclusiveAgreementSigned) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, ExclusiveAgreementSignedTotal) + '<b></td></tr></table>' AS 'Exclusive Agreement Signed'
				,convert(VARCHAR, UnderContract) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, UnderContractTotal) + '<b></td></tr></table>' AS 'Under Contract'
				,convert(VARCHAR, Closed) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, ClosedTotal) + '<b></td></tr></table>' AS 'Closed'
				,convert(VARCHAR, Unresponsive) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, UnresponsiveTotal) + '<b></td></tr></table>' AS 'Unresponsive'
			FROM #FinalData
		END
		ELSE
		BEGIN
			SELECT '<a href="https://studio.elliman.com/ContactDetail/' + convert(VARCHAR, IdContact) + '" target="_blank">' + [ContactName] + '</a>' AS [Contact Name]
				,convert(VARCHAR, AttemptedToContact) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, AttemptedToContactTotal) + '<b></td></tr></table>' AS 'Attempted To Contact'
				,convert(VARCHAR, InCommunication) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, InCommunicationTotal) + '<b></td></tr></table>' AS 'In Communication'
				,convert(VARCHAR, AppointmentSet) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, AppointmentSetTotal) + '<b></td></tr></table>' AS 'Appointment Set'
				,convert(VARCHAR, MetWithLead) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, MetWithLeadTotal) + '<b></td></tr></table>' AS 'Met With Lead'
				,convert(VARCHAR, ActivelySearching) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, ActivelySearchingTotal) + '<b></td></tr></table>' AS 'Actively Searching'
				,convert(VARCHAR, SubmittingOffers) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, SubmittingOffersTotal) + '<b></td></tr></table>' AS 'Submitting Offers'
				,convert(VARCHAR, OfferAccepted) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, OfferAcceptedTotal) + '<b></td></tr></table>' AS 'Offer Accepted'
				,convert(VARCHAR, ExclusiveAgreementSigned) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, ExclusiveAgreementSignedTotal) + '<b></td></tr></table>' AS 'Exclusive Agreement Signed'
				,convert(VARCHAR, UnderContract) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, UnderContractTotal) + '<b></td></tr></table>' AS 'Under Contract'
				,convert(VARCHAR, Closed) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, ClosedTotal) + '<b></td></tr></table>' AS 'Closed'
				,convert(VARCHAR, Unresponsive) + '<br><br> <table><tr><td style="color:#337ca1;" ><b>Total#  ' + convert(VARCHAR, UnresponsiveTotal) + '<b></td></tr></table>' AS 'Unresponsive'
			FROM #FinalData
		END
	END
	
	SELECT @TotalCounts AS TotalCounts
END
GO

GRANT EXECUTE
	ON [dbo].[usp_GetETeamCompanyLeadReport]
	TO [crm]