# Ride booking desktop app

An Uber-style ride booking app built as a Software Engineering course team project at Ain Shams University (FCIS).

**Stack:** C# Windows Forms, Oracle Database (ODP.NET), Crystal Reports.

## Features
Passenger and admin screens: request a ride, cancel a ride, view past rides, show a profile, ride fare and payment status, vehicle editing, and a Crystal Reports view.

## Run
1. Create the Oracle tables (`docs/schema_from_report.sql`, taken from the project report) and a sequence named `seq1`.
2. Replace `YOUR_USER` / `YOUR_PASSWORD` in the connection strings.
3. Open `swe project.sln` in Visual Studio with ODP.NET and SAP Crystal Reports installed, then run.

## Known limitations
- Distance and fare are placeholder values when a ride is inserted from the request form.
- Connection strings are repeated in each form instead of being read from configuration.
- No automated tests. Not built or run again since the course.
