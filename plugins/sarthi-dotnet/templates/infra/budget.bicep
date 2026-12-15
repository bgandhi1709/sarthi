targetScope = 'resourceGroup'

@description('Monthly budget for this resource group, in the billing currency.')
param amount int

@description('Who gets the alerts. Passed by bootstrap.sh at a prompt, never stored in the repo.')
param email string

@description('First day of the current month, as yyyy-MM-01.')
param startDate string

param name string

resource budget 'Microsoft.Consumption/budgets@2023-11-01' = {
  name: name
  properties: {
    category: 'Cost'
    amount: amount
    timeGrain: 'Monthly'
    timePeriod: { startDate: startDate }
    notifications: {
      halfSpent: {
        enabled: true
        operator: 'GreaterThanOrEqualTo'
        threshold: 50
        thresholdType: 'Actual'
        contactEmails: [email]
      }
      forecastOver: {
        enabled: true
        operator: 'GreaterThan'
        threshold: 100
        thresholdType: 'Forecasted'
        contactEmails: [email]
      }
    }
  }
}
