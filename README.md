# Smart Scheduler – C# Windows Forms

### A desktop reminder application built with Windows Forms controls, timer-based event handling, and notification support.

## Overview

Smart Scheduler is a C# Windows Forms application that allows users to schedule reminders by selecting a date and time.

It combines several Windows Forms controls to provide a simple scheduling interface and uses a Timer to monitor the scheduled date and time.

When the scheduled time arrives, the application displays a notification through the Windows notification area and updates the reminder status.

<img width="379" height="430" alt="Screenshot 2026-12-23 104519" src="https://github.com/user-attachments/assets/98d37c92-c1fa-4f64-9426-62a8cc040e87" />

<img width="379" height="430" alt="Screenshot 2026-12-23 104639" src="https://github.com/user-attachments/assets/fddac9f4-6172-45a6-b67e-300bf46d583d" />

## Features

### 1. Date Selection

- Select a reminder date using `MonthCalendar`.
- Restrict selection to a single date.
- Retrieve the selected calendar date.

### 2. Time Selection

- Select a specific time using `DateTimePicker`.
- Use time-only formatting.
- Enable the up-down control for convenient time selection.

### 3. Reminder Scheduling

- Combine the selected date and time into a single `DateTime` value.
- Validate the selected date and time.
- Prevent scheduling reminders for past or current times.
- Display the next scheduled reminder.
- Monitor the scheduled time using a Timer.

### 4. Desktop Notifications

- Display a notification when the scheduled time arrives.
- Use `NotifyIcon` to show notifications in the Windows notification area.
- Update the interface when a reminder is triggered.
- Stop the Timer after the reminder is triggered.

### 5. User Interface

- Simple and clean interface.
- Custom fonts and colors.
- Rounded button and GroupBox styling.
- Button hover effects.
- Clear labels for date, time, and reminder status.

## Windows Forms Controls

| Control | Purpose |
|---|---|
| `MonthCalendar` | Select the reminder date. |
| `DateTimePicker` | Select the reminder time. |
| `Timer` | Periodically check whether the scheduled time has arrived. |
| `NotifyIcon` | Display desktop notifications. |
| `Button` | Schedule a reminder. |
| `Label` | Display instructions and reminder status. |
| `GroupBox` | Organize scheduling controls. |

## Technical Implementation

### BuildUI()

Responsible for creating and configuring the application's interface.

It handles:
- Form dimensions and appearance.
- Control initialization and positioning.
- Fonts, colors, and styling.
- Button hover effects.
- Event subscriptions.

### GetTargetDateTime()

Combines the selected calendar date with the selected time to produce the target `DateTime` value.

### BtnSetReminder_Click()

Handles the reminder scheduling operation:

- Retrieves the selected date and time.
- Validates that the target is in the future.
- Starts the reminder monitoring process.

### Timer1_Tick()

Executes periodically while the Timer is running.

It checks whether the target date and time have arrived. When the condition is satisfied, it stops the Timer, displays a notification, and updates the reminder status.

## Key Programming Concepts

- Windows Forms application development.
- Working with `MonthCalendar` and `DateTimePicker`.
- Date and time manipulation using `DateTime`.
- Combining `Date` and `TimeOfDay`.
- Date-time validation.
- Timer-based event handling.
- Event-driven programming.
- Desktop notifications using `NotifyIcon`.
- Dynamic UI creation and customization.
- Separating UI construction from application logic.

## Dependencies

**Language:** C#

**Framework:** Windows Forms

**Development Environment:** Visual Studio

**Main Namespaces:**
- `System`
- `System.Drawing`
- `System.Windows.Forms`

## What This Is Not

This project is not a complete calendar or task scheduling platform.

It is a focused Windows Forms implementation demonstrating date and time selection, timer operations, event handling, and desktop notifications.

---

**Application Type:** Desktop Application

**Platform:** Windows

**Framework:** Windows Forms
