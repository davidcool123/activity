using System;
using System.Collections.Generic;
using System.Linq; // For LINQ methods like FirstOrDefault (optional)
class TaskManager
{

    class Task
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public int Priority { get; set; }
        public bool IsComplete { get; set; }
        
        // Auto-increment ID
        private static int nextId = 1;
        
        public Task(string description, int priority)
        {
            Id = nextId++;
            Description = description;
            Priority = priority;
            IsComplete = false;
        }
    }
    
    
    // ============================================
    // TODO #1: Initialize your collections here
    // ============================================
    static List<Task> tasks = new List<Task>();
    static Dictionary<int, string> priorities = new Dictionary<int, string>
    {
        { 1, "Low" },
        { 2, "Medium" },
        { 3, "High" }
    };


    static void Main(string[] args)
    {
        bool running = true;
        
        while (running)
        {
            DisplayMenu();
            

            try
            {
                Console.Write("Enter choice (1-6): ");
                string input = Console.ReadLine();
                
                int choice = int.Parse(input);
                
                switch (choice)
                {
                    case 1:
                        AddTask();
                        break;
                    case 2:
                        ViewAllTasks();
                        break;
                    case 3:
                        MarkTaskComplete();
                        break;
                    case 4:
                        DeleteTask();
                        break;
                    case 5:
                        ViewByPriority();
                        break;
                    case 6:
                        running = false;
                        Console.WriteLine("\n👋 Goodbye! Stay organized!");
                        break;
                    default:
                        Console.WriteLine("\n❌ Invalid choice. Please enter 1-6.");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("\n❌ Invalid input! Please enter a number between 1-6.");
            }
            
            if (running)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
    }
    
    
    // ============================================
    // Display Menu (complete - don't modify)
    // ============================================
    static void DisplayMenu()
    {
        Console.Clear();
        Console.WriteLine("═══════════════════════════════════════════");
        Console.WriteLine("          📋 TASK MANAGER");
        Console.WriteLine("═══════════════════════════════════════════");
        Console.WriteLine();
        Console.WriteLine("What would you like to do?");
        Console.WriteLine("  1. Add a new task");
        Console.WriteLine("  2. View all tasks");
        Console.WriteLine("  3. Mark task as complete");
        Console.WriteLine("  4. Delete a task");
        Console.WriteLine("  5. View tasks by priority");
        Console.WriteLine("  6. Exit");
        Console.WriteLine();
    }
    
    
    // ============================================
    // TODO #2: Add Task Method
    // ============================================
    static void AddTask()
    {
        Console.WriteLine("\n--- Add New Task ---");
        
        Console.Write("Enter task description: ");
        string description = Console.ReadLine();
        
        if (string.IsNullOrWhiteSpace(description))
        {
            Console.WriteLine("❌ Description cannot be empty!");
            return;
        }
        
        Console.Write("Enter priority (1=Low, 2=Medium, 3=High): ");
        string priorityInput = Console.ReadLine();
        
        if (!int.TryParse(priorityInput, out int priority) || priority < 1 || priority > 3)
        {
            Console.WriteLine("❌ Invalid priority! Please enter 1, 2, or 3.");
            return;
        }
        
        Task newTask = new Task(description, priority);
        tasks.Add(newTask);
        
        // Print success message
        Console.WriteLine($"✅ Task added: \"{description}\" (Priority: {priorities[priority]})");
    }
    
    
    // ============================================
    // TODO #3: View All Tasks
    // ============================================
    static void ViewAllTasks()
    {
        Console.WriteLine("\n--- All Tasks ---");
        
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks yet! Add some tasks to get started.");
            return;
        }
        
        foreach (var task in tasks)
        {
            string status = task.IsComplete ? "✅" : "⬜";
            string priorityName = priorities[task.Priority];
            Console.WriteLine($"[{task.Id}] {status} {task.Description} ({priorityName})");
        }
    }
    
    
    // ============================================
    // TODO #4: Mark Task Complete
    // ============================================
    static void MarkTaskComplete()
    {
        Console.WriteLine("\n--- Mark Task Complete ---");
        
        ViewAllTasks();
        
        if (tasks.Count == 0)
            return;
        
        try
        {
            Console.Write("\nEnter task ID to mark complete: ");
            string input = Console.ReadLine();
            int id = int.Parse(input);
            
            Task found = tasks.FirstOrDefault(t => t.Id == id);
            
            if (found == null)
            {
                Console.WriteLine("❌ Task not found!");
                return;
            }
            
            found.IsComplete = true;
            Console.WriteLine($"✅ Task \"{found.Description}\" marked as complete!");
        }
        catch (FormatException)
        {
            Console.WriteLine("❌ Invalid input! Please enter a valid task ID.");
        }
    }
    
    
    // ============================================
    // TODO #5: Delete Task
    // ============================================
    static void DeleteTask()
    {
        Console.WriteLine("\n--- Delete Task ---");
        
        ViewAllTasks();
        
        if (tasks.Count == 0)
            return;
        
        try
        {
            Console.Write("\nEnter task ID to delete: ");
            string input = Console.ReadLine();
            int id = int.Parse(input);
            
            // Remove the task using RemoveAll (returns number of items removed)
            int removed = tasks.RemoveAll(t => t.Id == id);
            
            if (removed == 0)
            {
                Console.WriteLine("❌ Task not found!");
            }
            else
            {
                Console.WriteLine("✅ Task deleted!");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("❌ Invalid input! Please enter a valid task ID.");
        }
    }
    
    static void ViewByPriority()
    {
        Console.WriteLine("\n--- View by Priority ---");
        Console.Write("Enter priority to filter (1=Low, 2=Medium, 3=High): ");
        string input = Console.ReadLine();
        
        try
        {
            if (!int.TryParse(input, out int priority) || priority < 1 || priority > 3)
            {
                Console.WriteLine("❌ Invalid priority! Please enter 1, 2, or 3.");
                return;
            }
            
            var filtered = tasks.Where(t => t.Priority == priority);
            
            if (filtered.Count() == 0)
            {
                Console.WriteLine($"No tasks with priority '{priorities[priority]}'.");
                return;
            }
            
            Console.WriteLine($"\n--- Tasks with priority: {priorities[priority]} ---");
            foreach (var task in filtered)
            {
                string status = task.IsComplete ? "✅" : "⬜";
                Console.WriteLine($"[{task.Id}] {status} {task.Description}");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("❌ Invalid input! Please enter a valid number.");
        }
    }
} 