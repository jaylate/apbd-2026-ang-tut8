#!/bin/bash
# Start the DB
docker compose up -d

# Populate the DB with tables and records
cat Misc/create.sql | docker compose exec -T db /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P NotForPr0duction! -No
