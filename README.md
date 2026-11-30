# Restaurant Order Management System (CLI Edition)
CLI based Restaurant Order Management System

**Group 1 – Introduction to Software Engineering**

The Restaurant Order Management System is a C# (.NET 8) command-line application built using a 3-tier layered architecture (Presentation, Business Logic, and Data Access) to streamline restaurant front-of-house and kitchen operations. It replaces manual order tracking by enabling staff to browse a categorized menu, capture customer table orders, automatically compute subtotals with 7.5% VAT, manage order statuses (`Pending` $\rightarrow$ `Preparing` $\rightarrow$ `Ready` $\rightarrow$ `Completed`), and persist transaction records locally via JSON files (`menu.json` and `orders.json`).

## Project Deliverables
* **Video Demonstration:** [Watch Demo Video](https://panatlanticuniversity-my.sharepoint.com/:v:/r/personal/mobolaji_babajide_pau_edu_ng/_layouts/15/stream.aspx?id=%2Fpersonal%2Fmobolaji_babajide_pau_edu_ng%2FDocuments%2FRestaurantOMS-CLI-Demo_Video%2FRestaurantOMS-CLI-Demo_Video.mp4&nav=eyJyZWZlcnJhbEluZm8iOnsicmVmZXJyYWxBcHAiOiJPbmVEcml2ZUZvckJ1c2luZXNzIiwicmVmZXJyYWxBcHBQbGF0Zm9ybSI6IldlYiIsInJlZmVycmFsTW9kZSI6InZpZXciLCJyZWZlcnJhbFZpZXciOiJNeUZpbGVzTGlua0NvcHkifX0&share=cQqoYnxvdbhvT4yPjQy7Zu5ZEgUDpRpwDJrMoXp8pZ82yI88yg)

* **Project Report (PDF):** [View Full Software Engineering Report](https://panatlanticuniversity-my.sharepoint.com/:w:/g/personal/mobolaji_babajide_pau_edu_ng/cQqGWON9AcPbSKucn4mmcTUBEgUDIFI0JDIOLPtthb2XoPL1EA)

* **Diagrams:** [View system and design diagrams](RestaurantOMS-CLI\docs\diagrams)

## Quick Start
```bash
dotnet run --project src/RestaurantOMS
