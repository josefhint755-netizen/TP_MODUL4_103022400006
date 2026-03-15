using System;

namespace TP_MODUL4_103022400006
{
    class Program
    {
        static void Main(string[] args)
        {
            KodePos kode = new KodePos();

            Console.WriteLine("Kode Pos Batununggal : " + kode.getKodePos("Batununggal"));
            Console.WriteLine("Kode Pos Kujangsari : " + kode.getKodePos("Kujangsari"));
            Console.WriteLine("Kode Pos Mengger : " + kode.getKodePos("Mengger"));

            Console.ReadLine();
        }
    }
}