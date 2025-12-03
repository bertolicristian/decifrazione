using System.Security;

namespace decifrazione
{
    internal class Program
    {
        static char[] Cesare(string A, string P, int k) 
        {

            int j = 0;

            char[] pChar = P.ToCharArray();

            char[] aChar = A.ToCharArray();

            char[] pFinale = new char[P.Length];

            for (int i = 0; i < P.Length; i++)
            {
               
                while (pChar[i] != aChar[i])
                {
                    
                }

            }
        }

        static void Main(string[] args)
        {
            string alfabeto = "abcdefghijklmnopqrstuwxyz";

            Console.WriteLine("dimmi la parola da cifrare");
            string parola = Console.ReadLine();
            
            Console.WriteLine("di quante posizioni vuoi spostarti nell' alfabeto?");
            int k = Convert.ToInt32(Console.ReadLine());

            char[] parolaSostituita = Cesare(alfabeto, parola, k);

            for (int i = 0;i<parolaSostituita.Length;i++)
            {
                Console.WriteLine(parolaSostituita[i]);
            }
           

           

            
        }
    }
}
