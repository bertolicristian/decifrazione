using System.Security;
using System.Security.Cryptography;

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

            for (int i = 0; i < pChar.Length; i++)
            {
                j = 0;
                int diff = 0;

                while (pChar[i] != aChar[j])
                {                 
                    j++;
                }

                if (pChar[i] == aChar[j])
                {
                    if (j+k > aChar.Length - 1)
                    {
                        diff = (j + k) - aChar.Length;

                        pChar[i] = aChar[diff]; 
                    }

                    else
                    {
                        pChar[i] = aChar[j+k];
                    }

                   
                }

            }

            return pChar;
        }

        static char[] Trasposizione(char[] pChar, int k)
        {

            
            for (int i = 0; i < pChar.Length; i++)
            {
                pChar[i] = pChar[(k+i) % pChar.Length];
            }   

            return pChar;
        }
        static void Main(string[] args)
        {
            string alfabeto = "abcdefghijklmnopqrstuwxyz";

            Console.WriteLine("dimmi la parola da cifrare");
            string parola = Console.ReadLine();
            
            Console.WriteLine("di quante posizioni vuoi spostarti nell' alfabeto?");
            int k = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("di quanti posti vuoi spostare le lettere?");
            int x = Convert.ToInt32(Console.ReadLine());

            char[] parolaSostituita = Cesare(alfabeto, parola, k);

            for (int i = 0;i<parolaSostituita.Length;i++)
            {
                Console.Write(parolaSostituita[i]);
            }
            
            char[] trasposizioneParola = Trasposizione(parolaSostituita, x);

            for (int i = 0; i<parolaSostituita.Length;i++)
            {
                Console.Write(trasposizioneParola[i]);
            }

                    

           

            
        }
    }
}
