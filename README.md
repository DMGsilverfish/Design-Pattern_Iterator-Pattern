# 🏫 Iterator Pattern Example (C#)

<p align="center">
  <a href="https://learn.microsoft.com/en-us/dotnet/csharp/">
    <img src="https://upload.wikimedia.org/wikipedia/commons/4/4f/Csharp_Logo.png" alt="C# Logo" width="150"/>
  </a>
</p>

---

This project demonstrates the **Iterator Design Pattern** using a **school example** in C#.  
We iterate through **students (from a text file)** and **teachers (from a JSON file)** using a common interface — without exposing how each collection is stored.

---

## 🧩 How It Works

1. **IIterator\<T\>** – Defines the interface for iteration (`HasNext()`, `Next()`).  
2. **IAggregate\<T\>** – Defines the interface for creating iterators.  
3. **StudentCollection** – Reads student names from a `.txt` file and provides an iterator.  
4. **TeacherCollection** – Reads teacher names from a `.json` file and provides an iterator.  
5. **StudentIterator / TeacherIterator** – Implement the logic to traverse through each list.  
6. **Program (Client)** – Uses the iterators to loop through data from both sources uniformly.

=== Iterator Pattern Example (School) ===

🎓 Students:
- Alice
- Bob
- Charlie
- Diana

🍎 Teachers:
- Mr. Smith
- Ms. Johnson
- Mr. Brown

✅ Data iteration complete!

---

## ⚙️ Key Concepts

| Concept | Description |
|----------|--------------|
| **Iterator** | Provides a way to access elements of a collection sequentially without exposing its internal representation. |
| **Aggregate** | Defines an interface for creating an iterator that allows traversal of its elements. |
| **Encapsulation** | The client code can iterate through collections (text, JSON, database, etc.) without knowing how data is stored or structured. |
| **Uniform Access** | Allows multiple types of collections (students, teachers, etc.) to be accessed in the same way using a shared interface. |

---

## 💡 When to Use the Iterator Pattern

Use this pattern when:
- You need to **traverse collections** without exposing their internal structure.  
- You want **consistent access methods** for different types of collections.  
- You plan to **iterate over complex or mixed data sources** (files, APIs, databases) using the same logic.  
- You want to provide **multiple iteration styles** or traversal orders without changing the collection itself.  

---

## 🏗️ Pattern Type
**Behavioral Pattern** – focuses on defining clear communication and control flow between objects.


