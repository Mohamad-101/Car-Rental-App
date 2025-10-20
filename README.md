🚗Car Rental Desktop Application (WPF)

1. Project Overview

This is a robust Car Rental application built as a standalone Desktop Application using C# and Windows Presentation Foundation (WPF). The primary goal is to provide a smooth, fast, and feature-rich experience for both customers reserving vehicles and administrators managing the fleet.

The application leverages WPF’s rich UI capabilities, including an animated background, to deliver a professional and engaging user experience.

2. Core Features & Functionality

The application is structured around three main views:

2.1 Login and Registration

Authentication: Users authenticate against a local database file (simulated using JSON files).

New User Registration: Prompts new users to register an account, which is stored securely in the local data file.

Role-Based Access: Supports two distinct user roles:

Regular User

Administrator (Admin)

2.2 Regular User View

After logging in, the user has access to the primary rental functionality:

Fleet Display: Views a comprehensive list of available cars.

Details Displayed: Car Type (Sedan, Electric, HOV, etc.), Plate ID, and Daily Rental Rate (in USD).

Reservation Form: Users can reserve a vehicle by submitting the following information:

Full Name

Phone Number

Nationality

Desired Rental Duration (in days/hours)

2.3 Administrator (Admin) View

The Admin view provides full control over the fleet and its parameters:

Full CRUD Access: Ability to Add new cars to the fleet and Remove existing cars.

Data Management: Functionality to update key car information:

Change the daily rental rate of any vehicle.

Add or replace images associated with car records.

3. Application Architecture (How It Works)

This is a single-tier desktop application built on the .NET framework, designed for high performance on Windows environments.

A. Technology Stack

Framework: C# / .NET Framework

Presentation Layer: Windows Presentation Foundation (WPF)

Data Persistence: Data is managed locally using structured JSON files (acting as a lightweight, file-based database) for storing user credentials, car inventory, and reservation details.

B. Key Architectural Components

User Interface (WPF/XAML): The UI is defined using XAML, utilizing data binding and MVVM (Model-View-ViewModel) patterns for clean separation of concerns. The animated background feature is implemented within this layer.

Business Logic (C#): The C# backend handles all login validation, reservation logic, and file manipulation.

Data Service (JSON Files): Dedicated classes manage the reading and writing operations to the .json files, ensuring data integrity and consistency between application sessions.

4. Getting Started

4.1 Prerequisites

To build and run this application, you will need:

Visual Studio (2019 or later): With the .NET Desktop Development workload installed.

.NET Framework / .NET Core: Ensure the correct version of the .NET framework is installed on your machine (specified in the project file).

4.2 Installation and Setup

Clone the repository:

git clone [https://github.com/Mohamad-101/Car-Rental-App.git](https://github.com/Mohamad-101/Car-Rental-App.git)
cd Car-Rental-App


Open in Visual Studio:

Open the solution file (.sln) within the Visual Studio IDE.

Restore Dependencies:

Visual Studio should automatically restore all necessary NuGet packages. If not, right-click the solution and select Restore NuGet Packages.

4.3 Running the Application

Build the Solution:

In Visual Studio, select Build > Build Solution (or press Ctrl+Shift+B).

Run the Application:

Select Debug > Start Debugging (or press F5).

The application's main login window will appear.

5. Testing the Application

5.1 Manual Testing Guide (Key Scenarios)

Follow these steps to manually verify all core features:

Test 1: New User Registration & Login

Launch the app and click the "Register" or "New User" option.

Create a new user account.

Log in using the newly created credentials.

Verification: Confirm you are directed to the Regular User View.

Test 2: User Reservation Flow

In the User View, observe the list of cars (ensure plate IDs and rates are visible).

Select a car and fill out all required reservation fields (Name, Phone, Nationality, Duration).

Submit the reservation.

Verification: Check the relevant JSON file to ensure the reservation record has been successfully appended or updated.

Test 3: Admin Management (CRUD)

Log out and log back in using the Admin credentials.

In the Admin View, locate the option to Add Car. Input new car details and save.

Locate an existing car and change its Daily Rental Rate.

Locate the newly added car and use the Remove Car function.

Verification: Confirm changes are reflected in the car list and persisted in the inventory JSON file after restarting the application.

5.2 Automated Testing

(If Unit/Integration tests are included in the Visual Studio solution using frameworks like MSTest or NUnit)

Access Test Explorer:

In Visual Studio, navigate to Test > Test Explorer.

Run Tests:

Click Run All Tests to execute unit tests validating data services, business logic, and view models.
