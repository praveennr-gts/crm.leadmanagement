
Update Configuration_Website_Settings SET LeadNotificationForNonRegisteredAgents = 0 where IdWebsite IN(170,600,607)

Update Configuration_Website_Settings SET LeadNotificationForNonRegisteredAgents = 1 where IdWebsite NOT IN(170,600,607)

