using System.Security.Cryptography.X509Certificates;

namespace prvocislaUkol
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.Write("Zadej cislo: ");

            int Cislo = Int32.Parse(Console.ReadLine());
            int DeliciCislo = Cislo - 2;
            int PocetDelitelu = 2;
            bool Bezi = true;
            Console.WriteLine(Cislo);
            //Console.WriteLine(DeliciCislo);

            void KontrolaPrvocisel()
            {
                while (PocetDelitelu == 2 && DeliciCislo > 1)
                {
                    if (Cislo % DeliciCislo == 0)
                    {
                        PocetDelitelu++;
                        //Console.WriteLine($"delim {Cislo} s {DeliciCislo} (26)");
                        Bezi = false;
                        //Console.WriteLine(Bezi);
                    }
                    else
                    {
                        DeliciCislo -= 2;
                        //Console.WriteLine($"delim {Cislo} s {DeliciCislo}(33)");
                        //Console.WriteLine(Bezi);

                    }

                }
                if (PocetDelitelu > 2)
                {
                    //Console.WriteLine($"{Cislo} neni prvocislo (41)");
                    Cislo++;
                    PocetDelitelu = 2;
                    DeliciCislo = Cislo - 2;
                    Console.WriteLine(Cislo);
                    KontrolaPrvocisel();

                }

                else
                { Console.WriteLine($"{Cislo} je prvocislo (50)"); }
            }

            if (Cislo == 0)
            { 
                Console.WriteLine("0 nelze delit 0 (54)");
                Bezi = false;
            }
            else if (Cislo == 1)
            { 
                Console.WriteLine("1 ma pouze jednoho delitele (56)");
                Bezi = false;
            }
            else
            {
                KontrolaPrvocisel();

            }
            if (PocetDelitelu > 2)
            {
                //Console.WriteLine($"{Cislo} neni prvocislo (64)");
                Cislo++;
                //Console.WriteLine(Cislo);
                while (Bezi == true)
                {
                    KontrolaPrvocisel();
                }
            }
            else if(Bezi == true)
            {
                Console.WriteLine($"{Cislo} je prvocislo (75)");
                KontrolaPrvocisel();
            }
            else
            {
                
            }
        }
    }
}

