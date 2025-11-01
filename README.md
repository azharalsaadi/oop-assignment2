# OOP-2 Assignments — Description Only

### Rules:
- Searching is allowed
- Copy + Paste code is not allowed
- ChatGPT usage is NOT allowed
- Solve in code yourself and upload to GitHub
- Think & plan before coding

---

## Assignment 1 — Book Class System (Easy)
Create a class `Book` with:
- Title
- Author
- Year
- ISBN

Methods:
- PrintBookInfo()
- Check if the book is older than a specific year (returns bool)

Create 3 different Book objects using constructors and demonstrate the methods.

---

## Assignment 2 — Student Grade Tracker (Easy–Medium)
Create a class `Student` with:
- Name
- ID
- List of grades

Methods:
- AddGrade(int grade)
- CalculateAverage()
- PrintStudentReport()

Create multiple students, add grades, and print reports.

---

## Assignment 3 — Vehicle Hierarchy System (Medium)
Create a base class `Vehicle` with:
- Make
- Model
- Year

Create two child classes:
- Car (extra: number of doors)
- Truck (extra: load capacity)

Override DisplayInfo() to show details based on type.

---

## Assignment 4 — E-Commerce Order System (Medium)
Create a `Product` class:
- Name
- Price
- Quantity

Overload constructors:
- Default constructor
- Constructor with all properties

Overload CalculateTotal():
- No parameters → uses class values
- Parameters price + quantity

Create `Order` class that holds Products and returns total cost.

---

## Assignment 5 — Animal Sound Simulation (Medium-Hard)
Create abstract class `Animal` with:
- Name
- Abstract MakeSound()

Derived classes:
- Dog → “Woof!”
- Cat → “Meow!”
- Cow → “Moo!”

Have a method that receives a list of Animals and calls MakeSound() (polymorphism).

---

## Assignment 6 — Bank Account Management System (Hard)
Create a class `BankAccount` with:
- Static totalAccounts
- AccountNumber
- Balance
- Owner

Methods:
- Deposit
- Withdraw
- Static ShowTotalAccounts()

Use private fields + public properties + validation (no negative balance).

Create multiple accounts and show total.

---

## Assignment 7 — Smart Home Device Control (Hard)
Create interface `IDevice`:
- TurnOn()
- TurnOff()
- ShowStatus()

Create classes implementing the interface:
- Light (state + brightness)
- Thermostat (state + temperature)

Create Controller class that controls any IDevice.

---

## Assignment 8 — Employee Management with Polymorphism (Advanced)
Create base class `Employee`:
- Name
- Salary
- CalculateBonus() — returns 10%

Create derived:
- Manager → 20% bonus
- Developer → 15% bonus

Create HR class that receives list of employees and prints bonuses (polymorphism)

Extra:
- Use constructor chaining (base keyword)
- Validate salary is not negative
