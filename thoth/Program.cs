internal class Program {
    static void Main() {
        Console.Write("enter a number\n% ");
        Environment.ExitCode = something(Convert.ToInt32(Console.ReadLine()!));
    }
    static int something(int n) {
        if (n > 10 && n < 20) { Console.WriteLine("\x1b[92mwell done :3\x1b[0m"); return 0; }
        Console.WriteLine("\x1b[91mcreature. meet your end.\x1b[0m");
        return 1;
    }
}
/*
 ╭───────────┬──────────────╮
 │ questions │ answers      │
 ├───────────┼──────────────┤
 │ why?      │ school :p    │
 ├───────────┼──────────────┤
 │ int, not  │ that's a     │
 │ bool?     │ style choice │
 ├───────────┼──────────────┤
 │ cool :3   │ not a        │
 │           │ question     │
 ╰───────────┴──────────────╯
 */
