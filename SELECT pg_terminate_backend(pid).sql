SELECT pg_terminate_backend(pid)
FROM pg_stat_activity
WHERE datname IN ('document_staging', 'document_prod') AND pid <> pg_backend_pid();

ALTER DATABASE document_staging RENAME TO documents_staging;
ALTER DATABASE document_prod RENAME TO documents_prod;