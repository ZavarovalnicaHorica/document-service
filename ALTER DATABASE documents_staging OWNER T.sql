ALTER DATABASE documents_staging OWNER TO app_shared_user;
ALTER DATABASE documents_prod OWNER TO app_shared_user;

GRANT ALL PRIVILEGES ON DATABASE documents_staging TO app_shared_user;
GRANT ALL PRIVILEGES ON DATABASE documents_prod TO app_shared_user;