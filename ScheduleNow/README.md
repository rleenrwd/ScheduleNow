# ScheduleNow - Application Instructions

## Running the App
1. Open `ScheduleNow.sln` in Visual Studio.
2. Ensure the provided MySQL database is running.
3. Build and run the app.

### Login Credentials
- **Username:** test
- **Password:** test

## Business Hours
Appointments must be scheduled Monday - Friday, between 9:00am and 5:00pm Eastern Time.

Appointment timestamps are stored in UTC and automatically converted to the user's local time zone.

## Calendar (A4)
Select a date on the calendar to display appointments scheduled for that day. 

Sample appointments are available for December 7-10, 2026. 

## Appointment Alerts (A6)
to test the upcoming appointment alert:

1. Create an appointment beginning within the next 15 minutes during business hours.
2. Close the application.
3. Relaunch the app and log in.
4. An upcoming appointment alert will appear.

## Reports (A7) 
Three reports are available from the reports menu:

- Appointment Types by Month
- Consultant Schedule
- Appointments by Customer

All three reports use collections and lambda expressions.

## Login History (A8)

Successful logins are recorded in `Login_History.txt`. To view the file directly in Visual Studio:

1. Run the application and log in successfully.
2. Select the ScheduleNow Project in the Solution Explorer.
3. Click **Show All Files** which is the **three-file icon** to the left of the wrench icon, in the toolbar directly above the **Search Solution Explorer** search bar. 
4. Expand `bin`, then `Debug`.
5. Open `Login_History.txt`.

Each successful login appends the username and UTC timestamp without overwriting previous entries.