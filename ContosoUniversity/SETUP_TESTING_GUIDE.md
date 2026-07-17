# Setup and Testing Guide for Notification System

## Prerequisites

1. **Azure Service Bus Setup**:
   - Provision an Azure Service Bus namespace in the Azure portal
   - Create a queue named `contoso-notifications` in the namespace
   - Assign the `Azure Service Bus Data Owner` role to your application's Managed Identity

2. **Configure the Application**:
   - Update `Web.config` with your Service Bus namespace:
     ```xml
     <add key="ServiceBusNamespace" value="your-servicebus-namespace.servicebus.windows.net"/>
     <add key="ServiceBusQueueName" value="contoso-notifications"/>
     ```

## Building the Project

1. Open the solution in Visual Studio
2. Restore NuGet packages if prompted
3. Build the solution (Ctrl+Shift+B)

## Testing the Notification System

### Step 1: Run the Application
1. Press F5 to start debugging
2. The application will launch in your default browser

### Step 2: Login as Administrator
1. The application uses Windows Authentication
2. Ensure your Windows user is in the administrator role
3. You should see "Administrator" label next to your username

### Step 3: Access Notification Dashboard
1. Click "Notifications" in the main navigation menu
2. This page explains the notification system and provides test links

### Step 4: Test Notifications
1. **Create a Student**:
   - Click "Students" → "Create New"
   - Fill in the form and submit
   - Watch for a green notification in the top-right corner

2. **Edit a Student**:
   - Go to Students list, click "Edit" on any student
   - Make changes and save
   - Watch for a blue notification

3. **Delete a Student**:
   - Go to Students list, click "Delete" on any student
   - Confirm deletion
   - Watch for an orange notification

4. **Test Other Entities**:
   - Repeat the same process for Courses, Instructors, and Departments
   - Each operation should trigger appropriate notifications

### Step 5: Verify Azure Service Bus Queue
1. Open the Azure portal and navigate to your Service Bus namespace
2. Select the `contoso-notifications` queue
3. Check the queue metrics to see active message counts

## Troubleshooting

### No Notifications Appearing
1. **Check Browser Console**: Press F12 and look for JavaScript errors
2. **Check Network Tab**: Verify calls to `/Notifications/GetNotifications` are happening
3. **Check Azure Service Bus**: Verify the queue exists and has active messages in the Azure portal

### Azure Service Bus Errors
1. **Authentication Failed**:
   - Verify the Managed Identity has the `Azure Service Bus Data Owner` role
   - Check that `ServiceBusNamespace` in Web.config points to the correct namespace

2. **Queue Not Found**:
   - Ensure the queue `contoso-notifications` is created in your Service Bus namespace
   - Verify `ServiceBusQueueName` in Web.config matches the actual queue name

3. **Namespace Not Reachable**:
   - Verify network connectivity to the Azure Service Bus endpoint
   - Check firewall rules allow outbound AMQP (port 5671) or HTTPS (port 443)

### JavaScript Not Loading
1. **Admin Role Check**: Ensure you're logged in as administrator
2. **File Paths**: Verify `notifications.js` and `notifications.css` files exist
3. **Browser Cache**: Clear cache and refresh

## Configuration Notes

- **Queue Name**: Configured in Web.config as `contoso-notifications`
- **Service Bus Namespace**: Configured in Web.config as `ServiceBusNamespace`
- **Polling Interval**: JavaScript checks for new notifications every 5 seconds
- **Auto-dismiss**: Notifications automatically disappear after 1 minute (60 seconds)
- **Max Notifications**: Maximum of 5 notifications shown simultaneously

## Production Considerations

For production deployment:

1. **Azure Service Bus**: Ensure the Service Bus namespace and queue are provisioned
2. **Managed Identity**: Configure the Managed Identity with `Azure Service Bus Data Owner` role
3. **Monitoring**: Monitor queue length and message processing via Azure portal
4. **Scalability**: Azure Service Bus natively supports multiple consumers and high availability
5. **Geo-redundancy**: Consider Azure Service Bus Premium tier for geo-disaster recovery

## Development Tips

- Notifications are designed to be non-blocking - Azure Service Bus failures won't break main operations
- Debug output shows notification send/receive operations
- Use notification dashboard to understand system behavior
- Test with multiple admin users to verify isolation
