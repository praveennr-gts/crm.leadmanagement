INSERT INTO ContactChangeLogs(Idcontact,[Action],[IsProcessed],[Source],Datecreated)
SELECT Idcontact,'update',0,'contact update',GETDATE()
FROM contact a with(nolock)
INNER JOIN Cache_Agent cag WITH (NOLOCK) ON a.IdAgent = cag.IdAgent
WHERE a.active = 1
AND (ISNULL(cag.Agentnamefirst,'') = ''
OR ISNULL(cag.AgentnameLast,'') = '')