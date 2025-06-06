# Copter 🚁

Copter is a project management tool for XYZ Tech Solutions to help streamline
communication, enhance transparency, and provide accurate real-time insights into
project progress.

## Requirements

- Everyone can see the status of the projects (Not Started, In-Progress or Completed).
- The system _must_ show members working on the project, the tasks assigned to
  them, and percentage completion of the entire project.
- When a project is created, members _must_ be assigned to the project and have
  tasks allocated to them.
- The owner _must_ be able to update the percentage completion and add a comment/remark to the tasks.
- Each user _must_ log in to access the system.
- Tasks assigned to individuals _must_ only be editable to them or the super admin.
- The system _should_ show the sub-tasks within each project and the
  progression messages posted by the project team members (in the form of
  short comments) displayed on a timeline.
- The log in _should_ be an authorisation feature with at least two roles (admins,superadmins and teamMembers).
- There _could_ be two levels of admins, one for admin and then one for super admin and the super admin should be above the admin and be the one to add on new members of staff to the thing
- Users _could_ receive emails when they are assigned to projects and when a task is complete
- Once a project is completed, the _admin_ _should_ be able to mark the project as closed.
- Members working on a project _could_ be able to communicate on the project timeline
- The communication logs between members _should_ be saved. All the data _must_
  be saved to persistent storage.
- The members _could_ receive email notifications of the assignment of a task or
  project.
- Once a task is marked as completed, the team _could_ get an email notification of the project completion.
<!-- - There _could_ be integration with a github repository that closes an issue once a task is marked as complete -->

## Project Deliverables

- [x] A single Use case diagram
- [ ] The Class diagram. This must reflect your chosen design pattern.
  - [ ] Include all attributes, operations and associations derived from the above design.
- [ ] A Sequence diagram for ONE use case/scenario of interest, or a State diagram for ONE class.
  - [ ] Transitions should be consistent with the related sequence diagram.
- [ ] Component Diagram
- [ ] Deployment Diagram
- [ ] Description and justification of chosen Design pattern.
- [ ] List of functional requirements implemented in the system.

## TODO

- [x] Create Use Case Diagram
- [x] Create Class Diagram
- [x] Create Database Diagram
- [x] Set up database in supabase
- [x] Create tables on Supabase
- [x] Figure out how to connect project to supabase and add the keys
- [x] Write queries that would be needed for supabase tables
- [x] Write tests for the services that you've written so far
- [x] Write the rest of the services and write tests for them
- [x] Write unit tests and add data annotation for validation to models
- [x] Start planning the UI of the application
- [x] Add fontsFlow
- [x] Create Login Screen
- [ ] Create Admin Section
  - [x] Route from login flow to admin page based on user role
  - [x] Create left side pane Control
    - [x] Create the control without the projects section
    - [x] Add a Projets section on the left side pane control
  - [ ] Create main pages for the admin page based on controls
    - [x] Create the dashboard page
      - [x] Create Ui for the page
      - [x] Write services for all actions that will take place on the page
      - [x] Tie services into viewmodel for the page the display actual stats
      - [ ] Add a section for showing all employees in the company
    - [x] Create the settings page
      - [x] Add the random photo generator thing to everyones profile when creation is happening
      - [x] Create the settings page with the editable things
    - [x] Create the user profile
    - [x] Create the projects page
      - [x] Create the initial page
      - [x] Create the addition of tasks page
      - [x] Create the addition of employees page
      - [x] Create the page for viewing Tasks
- [x] Send email on task creation and assignment, completion and updating and deletion
- [ ] Create ProjectManager Section
  - [x] Route from login flow to ProjectManager section based on user role
  - [ ] Create left side pane Control
  - [ ] Create main pages for the projectmanager page
- [ ] Create Employee Section
  - [x] Route from login flow to Employee section based on user role
  - [ ] Create left side pane Control
  - [ ] Create main pages for the projectmanager page
- [ ] Create a delete button for projects

## Questions

- Who signs the SuperAdmin in?: I am the super admin
