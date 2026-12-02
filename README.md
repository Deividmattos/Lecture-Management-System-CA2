# College Lecture Management System

## C# CA2 – Object-Oriented Programming

A console-based College Lecture Management System developed for the C# CA2 assignment.

The application demonstrates Object-Oriented Programming (OOP) concepts, including inheritance, polymorphism, encapsulation, CRUD operations, JSON data persistence and input validation.

## Features

The system allows users to:

- Add new lecture subjects.
- View a lecture subject by its subject code.
- List all registered lecture subjects.
- Edit existing lecture subject details.
- Delete lecture subjects.
- Save and load data automatically using JSON.
- Validate user input and prevent duplicate subject codes.

## Object-Oriented Programming Concepts

The project demonstrates the following concepts:

- Inheritance: `ProgrammingLecture`, `DatabaseLecture` and `NetworkingLecture` inherit from the base class `LectureSubject`.
- Polymorphism: Virtual methods in the base class are overridden in the derived classes.
- Encapsulation: Properties and methods manage lecture subject information.
- Constructors: Initialise lecture subject objects.
- Static members: `SubjectCount` maintains the total number of registered subjects.

## Technologies Used

- C#
- .NET 10
- Visual Studio Code
- System.Text.Json
- JSON file storage

## Project Structure

- `Program.cs` – Contains the application classes, business logic and main menu.
- `CA2_College_Lecture_Management_System.csproj` – Project configuration file.
- `lecture_subjects.json` – Stores lecture subject data.
- `README.md` – Project documentation.

## How to Run the Application

1. Install the .NET 10 SDK.
2. Open the project folder in Visual Studio Code.
3. Open the integrated terminal.
4. Build the project:

   `dotnet build`

5. Run the application:

   `dotnet run`

## Data Persistence

The application uses JSON serialisation and deserialisation to store lecture subject information.

Data is saved in `lecture_subjects.json` and loaded automatically when the application starts. This allows information to be retained between executions.

## Input Validation and Error Handling

The application includes validation to handle:

- Empty required fields.
- Duplicate subject codes.
- Invalid menu selections.
- Non-numeric or non-positive lecture hours.
- Attempts to view, edit or delete non-existent subjects.
- File access and JSON errors.

## Assignment

C# CA2 – College Lecture Management System.
