// people who need to be placed in
// 1,Luigi,Twin Brother
// 2,Wario,Archnemesis
// 3,Princess Peach,Romantic Interest

string? choice;
string file = "marioData.txt";
do {
    Console.WriteLine("1) Create file from data.");
    Console.WriteLine("2) Read data from file.");
    Console.WriteLine("Enter any other key to exit.");
    Console.WriteLine("WAHHHHHH");

    // input response
    choice = Console.ReadLine();

    if (choice == "1")
    {
      // create file from data
        StreamWriter sw = new(file, true);
        int id = 1;
        for (int i = 0; i < 7; i++)
        {
            // ask a question
            Console.WriteLine("Enter yourself into list (Y/N)?");
            // input the response
            string? resp = Console.ReadLine()?.ToUpper();
            // if the response is anything other than "Y", stop asking
            if (resp != "Y") { break; }
            
            // prompt for name
            Console.WriteLine("Enter your name.");
            // save  name
            string? name = Console.ReadLine();
            // prompt for relationship
            Console.WriteLine("Enter your relationship with Mario.");
            // save the relationship
            string? relation = Console.ReadLine()?.ToUpper();
            sw.WriteLine($"{id}|{name}|{relation}");
            id++;
        }
        sw.Close();  
    } else if (choice == "2")
    {
        // read data from file
        if (File.Exists(file))
        {
        
            // read data from file
            StreamReader sr = new(file);
            while (!sr.EndOfStream)
            {
                string? line = sr.ReadLine();
                // convert string to array
                string[] arr = String.IsNullOrEmpty(line) ? [] : line.Split('|');
                // display array data
               Console.WriteLine("ID: {0}", arr[0]);
               Console.WriteLine("Name: {0}", arr[1]);
               Console.WriteLine("Relationship: {0}", arr[2]);
               Console.WriteLine("------------------------------");
                
                
            }
            sr.Close();
        }
        else
        {
            Console.WriteLine("File does not exist");
        }
    }

} while (choice == "1" || choice == "2");