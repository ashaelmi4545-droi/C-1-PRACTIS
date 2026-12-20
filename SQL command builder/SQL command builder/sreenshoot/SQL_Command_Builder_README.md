# SQL Command Builder

## Project Overview

This C# project demonstrates how `SqlCommandBuilder` works with `SqlDataAdapter` and `DataTable` to manage student records in a SQL database.

## Features

- Add student records.
- Update student information.
- Delete student records.
- Save changes to the database through the data adapter.

## Requirements

- .NET development environment with the SQL client library used by the project.
- SQL Server and a database containing the Students table.
- A configured SQL connection.
- A primary key on the Students table for generated update and delete commands.

## Project Structure

The C# source contains the database connection and the logic for adding, updating, and deleting records. The data adapter loads records into a `DataTable`, and the command builder generates the commands needed to save changes.

## Running the Project

Open the project in Visual Studio, configure the SQL connection for your database, and build and run the application. Ensure the Students table contains the columns used by the source code.

## Expected Result

The application reports the completion of each database operation in the console.
