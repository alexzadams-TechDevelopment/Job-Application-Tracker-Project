# JobApplicationTracker

**Purpose**

The purpose of the project is to allows users to register, log in and manage their job applications through an individual account.

The application uses a CRUD (Create, Read, Update and Delete) interface to allow users to input, view, edit and delete job application 
records. Data is managed using Entity Framework Core, an Object-Relational Mapper (ORM), to interact with the database.
<br/><br/> 

**Main Dashboard**

The Main Dashboard of the job tracking page provides the interface of the job applications through a structured data table.

The table displays key information for each application which includes:

• Job title

• Company name

• Job description

• Location

• Application status

• Date applied

<br/><br/> 
**Creating and Editing job forms**

Users can create application records through a CRUD form, inputting relevant information for each application opportunity. Additionlly,
existing records can also be edited, viewed or deleted with user confirmation.
<br/><br/>

**Statistics Dashboard**

The statistics dashboard provides an overview of application progress by displaying the number count of applications in each status, (e.g. Unapplied, 
Pending, Interview, Rejected and Success). 

These statistics are presented using an interactive pie chart implemented with Chart.js to make application progress easier to understand through 
visualisation. The statistics and chart update dynamically when search filters are applied, ensuring the displayedinformation reflects the filtered 
results.
<br/><br/>

**Search and Sorting**

The application includes search and sorting functionality to help users manage and locate their job applications. Users can search for applications by
entering text of the job title into the search bar which narrows down the search. 

Additionally Sortable columns allow users to organise their applications 
alphabetically by job title, company name and location. The application date can also be sorted to display newer or older applications first.
<br/><br/>

**User Authentication and Security**

The application uses ASP.NET Core Identity to provide user registration and login functionality. Each job application is connected with its respective user 
account, ensuring users can only access and manage their own application records and data.
<br/><br/>

**Technologies Used**

• C#

• HTML/CSS

• JavaScript

• SQL Servers

• Entity Framework Core

• ASP.NET Core MVC

• ASP.NET Core Identity

• Chart.js

• Visual Studio 2026

