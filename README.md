# CetTodoApp

This is a simple cross-platform todo application built with .NET MAUI as part of the CET301 course.

The main goal of the app is to practice basic MAUI controls (Entry, DatePicker, ListView, CheckBox) and simple data handling with C#.

---

## Features

- Add a todo item with **title** and **due date**
- **Validation**
  - Title cannot be empty
  - Due date cannot be in the past
- **Completed items**
  - When an item is marked as completed, its text is shown with a strikethrough
- **Overdue items**
  - Items whose due date is before today are shown in **red**
  - When an overdue item is completed, it is removed from the list
- **Scrollable list**
  - Todo items are shown in a ListView with scroll support

---

## Technologies

- .NET 9
- .NET MAUI
- C#

---

## How to run

1. Clone the repository:

   ```bash
   git clone https://github.com/mervka/TodoApp---Merve.git
   cd TodoApp---Merve
   
2. Open the solution in Rider (or Visual Studio) and restore NuGet packages if needed.
3. Select a startup project/target:
  - For Android: choose an Android emulator or a connected device
  - For iOS: choose an iOS simulator or device (with the required Xcode version installed)
4. Build and run the project from the IDE (Run / Play button).
