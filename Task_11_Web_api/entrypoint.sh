#!/bin/bash

#export PATH="$PATH:/root/.dotnet/tools"
sleep 45

echo "Applying database migrations..."
./migrate

if [ $? -ne 0 ]; then
  echo "Migrations failed! Check database connection."
  exit 1
fi

exec dotnet Task_11_Web_api.dll