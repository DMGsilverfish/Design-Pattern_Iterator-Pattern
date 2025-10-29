using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

// Step 1: Iterator Interface
public interface IIterator<T>
{
    bool HasNext();
    T Next();
}

// Step 2: Aggregate Interface
public interface IAggregate<T>
{
    IIterator<T> CreateIterator();
}

// Step 3: Concrete Aggregate for Students (reads from text file)
public class StudentCollection : IAggregate<string>
{
    private readonly List<string> _students;

    public StudentCollection(string filePath)
    {
        _students = new List<string>();

        if (File.Exists(filePath))
        {
            _students.AddRange(File.ReadAllLines(filePath));
        }
        else
        {
            Console.WriteLine($"⚠️ Student file not found at {filePath}");
        }
    }

    public IIterator<string> CreateIterator()
    {
        return new StudentIterator(_students);
    }
}

// Step 4: Concrete Iterator for Students
public class StudentIterator : IIterator<string>
{
    private readonly List<string> _students;
    private int _position = 0;

    public StudentIterator(List<string> students)
    {
        _students = students;
    }

    public bool HasNext()
    {
        return _position < _students.Count;
    }

    public string Next()
    {
        return _students[_position++];
    }
}

// Step 5: Concrete Aggregate for Teachers (reads from JSON)
public class TeacherCollection : IAggregate<string>
{
    private readonly List<string> _teachers;

    public TeacherCollection(string filePath)
    {
        _teachers = new List<string>();

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            var data = JsonSerializer.Deserialize<List<string>>(json);
            if (data != null)
                _teachers.AddRange(data);
        }
        else
        {
            Console.WriteLine($"⚠️ Teacher file not found at {filePath}");
        }
    }

    public IIterator<string> CreateIterator()
    {
        return new TeacherIterator(_teachers);
    }
}

// Step 6: Concrete Iterator for Teachers
public class TeacherIterator : IIterator<string>
{
    private readonly List<string> _teachers;
    private int _position = 0;

    public TeacherIterator(List<string> teachers)
    {
        _teachers = teachers;
    }

    public bool HasNext()
    {
        return _position < _teachers.Count;
    }

    public string Next()
    {
        return _teachers[_position++];
    }
}

// Step 7: Client code
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Iterator Pattern Example (School) ===\n");

        // Ensure example files exist
        File.WriteAllLines("students.txt", new[] { "Alice", "Bob", "Charlie", "Diana" });
        File.WriteAllText("teachers.json", JsonSerializer.Serialize(new List<string> { "Mr. Smith", "Ms. Johnson", "Mr. Brown" }));

        // Create collections
        var studentCollection = new StudentCollection("students.txt");
        var teacherCollection = new TeacherCollection("teachers.json");

        // Create iterators
        var studentIterator = studentCollection.CreateIterator();
        var teacherIterator = teacherCollection.CreateIterator();

        Console.WriteLine("🎓 Students:");
        while (studentIterator.HasNext())
        {
            Console.WriteLine($"- {studentIterator.Next()}");
        }

        Console.WriteLine("\n🍎 Teachers:");
        while (teacherIterator.HasNext())
        {
            Console.WriteLine($"- {teacherIterator.Next()}");
        }

        Console.WriteLine("\n✅ Data iteration complete!");
    }
}
