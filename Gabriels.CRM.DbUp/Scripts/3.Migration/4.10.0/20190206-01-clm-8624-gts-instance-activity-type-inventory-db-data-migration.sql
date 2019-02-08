UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Email Sent - General'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Email Sent'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Call - General'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Called – Conversation'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Call - Decision Maker'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Called – Conversation with Decision Maker'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Call - General'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Called – Left Message'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Presentation Scheduled - Both'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Presentation Scheduled'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Presentation Follow Up'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Presentation Scheduled – Additional'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Presentation Delivered - Both'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Presentation Delivered'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Presentation Follow Up'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Presentation Delivered – Additional'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Proposal Follow Up'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Proposal Delivered'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Agreements Follow Up'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Agreements Sent'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Agreements Follow Up'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Agreements Sent – Follow Up Call'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Agreements Follow Up'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Agreements Sent – Follow Up Email'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Call - General'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Called – Introduction Delivered'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Email Sent - General'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Drip Email Phase 1 – Why Choose'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Email Sent - General'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Drip Email Phase 2 – Why Choose'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Email Sent - General'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Email Sent – Product'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Email Sent - General'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Email Sent – Why Choose'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Presentation Delivered - Both'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Presentation Delivered – Both Products'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Presentation Scheduled - Both'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Presentation Scheduled – Both Products'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Proposal Follow Up'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Proposal Delivered – Follow Up Call'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Proposal Follow Up'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Proposal Delivered – Follow Up Email'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Call - Partner Check In'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Call – Health Report'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Call - Training'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Call – New Product'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Email Sent - General'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Email – General'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Email Sent - General'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Email – Health Report'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Email - Training'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Email – New Product'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Call - Partner Check In'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Partner Check Up – Call Schedule Email'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Call - Partner Check In'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Partner Check Up – Call Schedule Call Made'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Call - Partner Check In'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Partner Check Up – Call Not Needed'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Call - Partner Check In'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Partner Check Up – Call Scheduled'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Call - Partner Check In'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Partner Check – Call Completed'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Call - Implementation Follow Up'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Kick Off Call Scheduled'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Call - Implementation Follow Up'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Kick Off Call'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Call - Implementation Follow Up'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Kick Off Call Follow Up'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Implementation Review Meeting'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Beta Site Deliverables Received'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Implementation Review Meeting'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Beta Site Review Call Scheduled'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Implementation Review Meeting'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Beta Site Review Call'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Implementation Review Meeting'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Beta Site Follow Up'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Implementation Review Meeting'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Soft Launch Deliverables Received'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Implementation Review Meeting'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Soft Launch Delivered'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Implementation Review Meeting'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Soft Launch Review Call Scheduled'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Call - Implementation Follow Up'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Soft Launch Review Call'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Launch - Xcelerate'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Xcelerate Launch'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Launch - Affinity'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Site Launch'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Launch - Affinity'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'Site Launched (Responsive)'
GO

UPDATE a
SET a.ActivityType = (
		SELECT ActivityType
		FROM ActivityType
		WHERE ActivityType >= 3000
			AND Description = 'Call - Data Review'
		)
FROM LeadActivity a
INNER JOIN Lead b ON a.IdLead = b.IdLead
INNER JOIN Contact c ON b.IdContact = c.IdContact
INNER JOIN ActivityType d ON a.ActivityType = d.ActivityType
WHERE c.IdAccountGroup = 434
	AND d.Description = 'MLS Review'