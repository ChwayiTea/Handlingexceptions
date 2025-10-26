using System.IO;

namespace HandlingExceptions
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                //FileStream fs = new FileStream("test.txt", FileMode.Open);
                string content = File.ReadAllText(@"/Users/chwayita/Downloads/text.txt");
                Console.WriteLine(content);
                //File.ReadAllText();
            }

            catch (FileNotFoundException e)
            {
                Console.WriteLine("File not found");
                Console.WriteLine("Make sure you have the file in the correct directory");
                Console.WriteLine(e.Message);
            }

            catch (DirectoryNotFoundException e)
            {
                Console.WriteLine("Directory not found");
                Console.WriteLine("Make sure you have the directory in the correct directory");
                Console.WriteLine(e.Message);
            }

            catch (Exception e)
            {
                Console.WriteLine("There was an error:");
                Console.WriteLine(e.Message);
                //throw;
            }

            finally
            {
                //code to finalize
                //Setting objects to null/
                //closing database connections
                
                
                Console.WriteLine("This is always executed");
            }
            
        }
    }
};

