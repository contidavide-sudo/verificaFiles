using System.Diagnostics.Contracts;

namespace verificaFiles
{
    internal class Program
    {
        //Funzione Es c
        static void StampaMess(List<string> mess)
        {
            using (StreamWriter sw = new StreamWriter("messaggi_sospetti.csv"))
            {
                foreach (string s in mess)
                {
                    sw.WriteLine(s);
                }
            }
        }

        //Funzione Es b



        static void Main(string[] args)
        {
            //Es c

            List<string> messaggi = new List<string>();

            using (StreamReader sr = new StreamReader("messaggi.csv"))
            {
                sr.ReadLine();
                string riga = sr.ReadLine();

                while (riga != null)
                {
                    if (riga.Contains("Vinci") == true || riga.Contains("Offerta") == true || riga.Contains("Compra") == true)
                    {
                        messaggi.Add(riga);
                    }

                    riga = sr.ReadLine();
                }
            }

            StampaMess(messaggi);

            //Es A

            Random rnd = new Random();

            string[] ruote = { "Bari", "Cagliari", "Firenze", "Genova", "Milano", "Napoli", "Palermo", "Roma", "Torino", "Venezia", "Nazionale" };


            using (StreamWriter sw = new StreamWriter("estrazione.csv"))
            {
                sw.WriteLine("ruota,n1,n2,n3,n4,n5");


                for (int i = 0; i < ruote.Length; i++)
                {
                    sw.Write(ruote[i] + " ");

                    sw.Write($"{rnd.Next(1, 91)}, {rnd.Next(1, 91)}, {rnd.Next(1, 91)}, {rnd.Next(1, 91), {rnd.Next(1,91)}");

                    sw.WriteLine();
                }
            }

                //Es B


            
        }
    }
}
