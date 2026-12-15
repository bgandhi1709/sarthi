using '../main.bicep'

param appName = '{{app}}'
param environmentName = '{{env}}'
param location = '{{LOCATION}}'
param appIdentityName = '{{app}}-{{env}}-app-id'
param deployIdentityName = '{{app}}-{{env}}-deploy-id'
param containerImage = readEnvironmentVariable('CONTAINER_IMAGE', 'mcr.microsoft.com/dotnet/samples:aspnetapp')
param logRetentionDays = 30
param logDailyCapGb = '0.1'
param minReplicas = 0
param maxReplicas = 1
