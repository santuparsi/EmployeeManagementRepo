# Azure Boards continuity (Session 2)

Use the existing EmployeeManagement Azure DevOps project. Do not create a second project or duplicate existing work items. Map the previously created items to the following implementation and adjust the labels to match the approved backlog. IDs are assigned by Azure Boards; do not invent IDs.

Epic: Employee Management
- Feature: Employee Registration
  - User story: Register an employee — POST /api/employees
  - Acceptance: Valid name, email and department produce 201, generated ID and Location; invalid input produces 400.
- Feature: Employee Management
  - User story: Retrieve employees — GET /api/employees and GET /api/employees/{id}
  - Acceptance: List returns 200; existing ID returns 200; unknown ID returns 404.
  - User story: Update employee — PUT /api/employees/{id}
  - Acceptance: Existing ID returns 200 with updated details and unchanged ID; unknown ID returns 404; invalid input returns 400.
  - User story: Delete employee — DELETE /api/employees/{id}
  - Acceptance: Existing ID returns 204; subsequent retrieval returns 404; unknown ID returns 404.

Suggested tasks per story: API implementation, unit testing, API verification, code review. The starter is already implemented so use the tasks to review, verify and subsequently improve the application; do not falsely mark work as done.

When using Azure Repos, associate commits and pull requests with actual work item IDs (e.g. AB#123 is an illustrative placeholder; replace 123). Use the pull request work-item link UI to verify traceability. Remote linking is covered in Session 4.
Employee list is sorted by name, then by ID.
