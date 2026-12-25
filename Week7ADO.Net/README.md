# ADO.NET – Contact Management Practice

## Overview
This material is based on the supplied **Chapter 7: ADO.NET** presentation. It introduces how a C# application communicates with a database and demonstrates a Contact Management practice using SQL Server and Windows Forms.

## Main topics
- ADO.NET and CRUD operations (Create, Read, Update, Delete)
- Connected mode and disconnected mode
- .NET Framework Data Providers
- `SqlConnection`, `SqlCommand`, `SqlDataAdapter`, and `SqlDataReader`
- `DataSet` and `DataTable`
- ADO.NET namespaces
- `ExecuteNonQuery()`, `ExecuteScalar()`, and `ExecuteReader()`

## Practice database
The presentation's practice creates a database named `ContactDB` and a table named `contact`.

```sql
CREATE DATABASE ContactDB;
GO

USE ContactDB;
GO

CREATE TABLE contact (
    ID INT PRIMARY KEY,
    NAME VARCHAR(100),
    MOBILE VARCHAR(100)
);
```

## Windows Forms design
The Contact Form shown in the presentation includes:
- `textBoxId` – contact ID
- `textBoxName` – contact name
- `textBoxMobile` – mobile number
- `buttonInsert` – insert a contact
- `buttonUpdate` – update a contact
- `buttonDelete` – delete a contact
- `dataGridViewContact` – display contact records

## Expected functionality
1. Connect the C# Windows Forms application to SQL Server.
2. Display saved contacts in the DataGridView.
3. Insert a new contact.
4. Select and update an existing contact.
5. Delete a contact after confirmation.
6. Practice both connected access (such as `SqlDataReader`) and disconnected access (such as `SqlDataAdapter` with `DataTable` or `DataSet`).

## Important ADO.NET objects
| Object | Purpose |
|---|---|
| `SqlConnection` | Establishes a connection to SQL Server. |
| `SqlCommand` | Sends SQL statements or stored-procedure commands. |
| `SqlDataReader` | Reads records forward-only and read-only while connected. |
| `SqlDataAdapter` | Transfers data between a data source and a DataSet/DataTable. |
| `DataSet` | Holds an in-memory, disconnected collection of data. |
| `DataTable` | Holds an in-memory table of data. |

## Command execution methods
- `ExecuteNonQuery()` – runs commands such as INSERT, UPDATE, and DELETE.
- `ExecuteScalar()` – returns one value, such as a count.
- `ExecuteReader()` – returns rows through a DataReader.

## Requirements
- Visual Studio with C# Windows Forms support
- Microsoft SQL Server (or SQL Server Express)
- A database connection string configured for the local SQL Server instance

## How to use
1. Create the `ContactDB` database and `contact` table using the SQL script above.
2. Create a Windows Forms project in Visual Studio.
3. Add the controls using the names listed in the Windows Forms design section.
4. Configure the SQL Server connection string for your own server and authentication method.
5. Implement and test the CRUD operations.

## Screenshots
See **ADO_NET_Screenshots_Document.docx** for screenshots of all 38 slides in the source presentation, in slide order.

## Source
Uploaded course presentation: `Chapter_16_Ado.NET.pptx`.
