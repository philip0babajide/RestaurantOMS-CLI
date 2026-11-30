# Software Verification & Validation: Test Plan and Execution Log

**Project:** Group 1 – Restaurant Order Management System (CLI)  
**Environment:** .NET 8.0 SDK (C# Console Application)  
**Persistence Storage:** Local JSON Files (`menu.json`, `orders.json`)

---

## 1. Test Plan Overview

### 1.1 Testing Objectives
To verify and validate that the Restaurant Order Management System satisfies all Functional Requirements (FR-01 through FR-05) and Non-Functional Requirements (NFR-01 through NFR-04), handles invalid user inputs gracefully without crashing, and accurately persists order data across sessions.

### 1.2 Testing Levels & Scope
1. **Unit Testing:** Isolated verification of domain entity properties and business calculations (`OrderItem.Subtotal`, `Order.Subtotal`, `Order.Tax` at 7.5% VAT, and `Order.TotalAmount`).
2. **Integration Testing:** Verification of interactions between the Business Logic Layer (`OrderService`) and Data Access Layer (`FileRepository`), ensuring JSON serialization and deserialization work reliably.
3. **System Testing:** End-to-end execution through the Command-Line Interface (`ConsoleUI`) covering normal workflows (menu display, order placement, status transitions, completed order history) and negative edge cases.
4. **Acceptance Testing:** Validation against stakeholder scenarios to confirm the application is ready for operational use.

### 1.3 Entry & Exit Criteria
* **Entry Criteria:** All 3 architectural layers (`Models`/`Data`, `Services`, `UI`) compile cleanly with zero errors via `dotnet build`.
* **Exit Criteria:** 100% of planned test cases pass, zero unhandled runtime exceptions occur on invalid input, and `orders.json` accurately reflects completed transactions.

---

## 2. Test Case Execution Table

| Test ID | Test Level | Requirement Ref | Test Scenario & Description | Input Data | Expected Output | Actual Output | Status |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-01** | Integration / System | FR-01 | **First-Launch Menu Seeding & Display:** Start the app when `menu.json` does not exist and select Option 1. | Select Menu Option `1` | `FileRepository` auto-creates `menu.json` with 6 seeded items and displays IDs, names, categories, and prices cleanly. | `menu.json` was generated automatically and all 6 menu items displayed in formatted columns. | **PASS** |
| **TC-02** | Unit / Integration | FR-02, FR-03 | **Valid Order Placement & 7.5% VAT Calculation:** Create a new order with multiple items and verify financial totals. | Option `2` $\rightarrow$ Customer: `"Chidi"`, Table: `4`, Item `1` (Qty `2` @ `4,500`), Item `5` (Qty `1` @ `1,500`), Finish: `0` | Order `#1001` created as `Pending`; Subtotal = `10,500.00`, VAT (7.5%) = `787.50`, Grand Total = `11,287.50`; formatted receipt printed and saved to `orders.json`. | Receipt printed exact figures (`10,500.00`, `787.50`, `11,287.50`) and persisted Order `#1001` in `orders.json`. | **PASS** |
| **TC-03** | System | FR-02 | **Duplicate Item Aggregation in Same Order:** Add the same menu item twice during one order session. | Item `4` (Qty `1`), then Item `4` (Qty `2`), Finish: `0` | System consolidates into a single line item (`3x Plantain (Dodo) Portion`) totaling `3,000.00`. | Consolidated into one line item (`3x`) with accurate subtotal. | **PASS** |
| **TC-04** | System (Validation) | NFR-01 | **Reject Empty Customer Name:** Attempt to place an order with blank whitespace as the customer name. | Option `2` $\rightarrow$ Customer: `"   "` | System rejects input with `[Error] Customer name cannot be empty.` and returns safely to main menu. | Error message displayed; application remained stable in main menu loop. | **PASS** |
| **TC-05** | System (Validation) | NFR-01 | **Reject Non-Numeric & Negative Quantities:** Enter letters or negative integers for table number and item quantity. | Table: `"abc"`, then Table: `2`, Item ID: `1`, Qty: `-3` | System catches invalid inputs via `int.TryParse` and range checks without throwing an unhandled exception. | Displayed `[Error] Invalid table number` and `[Error] Quantity must be greater than zero.` | **PASS** |
| **TC-06** | System (Validation) | NFR-01 | **Reject Nonexistent Menu Item ID:** Enter a menu item ID that does not exist in `menu.json`. | Item ID: `99`, Qty: `1`, Finish: `0` | `OrderService` throws `KeyNotFoundException` caught by `ConsoleUI`, displaying `[Error] Menu item ID 99 not found or unavailable.` | Displayed expected error message cleanly; no corrupted order saved. | **PASS** |
| **TC-07** | Integration / System | FR-04 | **Active Order Status Transitions:** Progress an active order through `Preparing` $\rightarrow$ `Ready` $\rightarrow$ `Completed`. | Option `4` $\rightarrow$ Order ID: `1001`, Choice `1` (`Preparing`), then `2` (`Ready`), then `3` (`Completed`) | Order status updates in memory and `orders.json` at each step; once `Completed`, it leaves the Active Orders list (Option `3`). | Status transitioned cleanly across all stages and persisted in `orders.json`. | **PASS** |
| **TC-08** | System | FR-05 | **View Completed Orders & Cumulative Revenue:** Audit completed orders after marking Order `#1001` as `Completed`. | Select Menu Option `5` | Displays Order `#1001` timestamp, customer name, table number, total (`11,287.50`), and cumulative shift revenue. | Displayed Order `#1001` and accurate cumulative revenue summary. | **PASS** |
| **TC-09** | Integration | FR-05, NFR-02 | **Cross-Session Data Persistence:** Exit the CLI (`0`), restart the application, and view Completed Orders (`5`). | Option `0`, re-run `dotnet run`, then Option `5` | Application reloads existing records from `orders.json` in under 1 second without losing prior history. | Reloaded Order `#1001` immediately upon restart. | **PASS** |

---

## 3. Defect & Resolution Summary
* **Total Test Cases Executed:** 9
* **Passed:** 9
* **Failed:** 0
* **Defect Notes:** During initial integration checks, adding the same menu item twice in one order risked creating duplicate receipt lines; resolved in `OrderService.CreateOrder()` by checking for existing `MenuItemId` entries and incrementing quantity prior to saving.