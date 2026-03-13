using AddViewNote.Services;

namespace AddViewNote;

class Program
{
    static void Main()
    {
        NoteService service = new NoteService();

        while (true)
        {
            Console.WriteLine("\n1 Add Note");
            Console.WriteLine("2 View Notes");
            Console.WriteLine("3 Exit");

            Console.Write("Choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
            {
                Console.Write("Enter Note: ");
                string text = Console.ReadLine() ?? "";

                service.AddNote(text);
            }

            else if (choice == 2)
            {
                service.ViewNotes();
            }

            else if (choice == 3)
            {
                break;
            }
        }
    }
}