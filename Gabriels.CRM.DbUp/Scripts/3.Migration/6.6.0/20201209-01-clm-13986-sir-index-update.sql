--rollout
UPDATE Configuration_ElasticSearch
SET 
	Uri_Listings = 'https://vpc-dr-sir-affiliates-vr6u4xjx4k7g37dq3ouxmsjtiq.us-east-1.es.amazonaws.com',
	Uri_Agents = 'https://vpc-dr-sir-affiliates-vr6u4xjx4k7g37dq3ouxmsjtiq.us-east-1.es.amazonaws.com'
WHERE Alias_Listings = 'listings-sir-affiliates'

--rollback
/*
UPDATE Configuration_ElasticSearch
SET 
	Uri_Listings = 'https://vpc-gts-dr-es-stvqbut37fg4biyajsrw7nhlra.us-east-1.es.amazonaws.com',
	Uri_Agents = 'https://vpc-gts-dr-es-stvqbut37fg4biyajsrw7nhlra.us-east-1.es.amazonaws.com'
WHERE Alias_Listings = 'listings-sir-affiliates'
*/