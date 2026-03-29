using System;

namespace TP_MODUL5_103022400105
{
    // D.1 Buatlah sebuah class bernama "HaloGeneric"
    public class HaloGeneric
    {
        // D.2 Tambahkan method "SapaUser" dengan generic parameter <T>
        public void SapaUser<T>(T user)
        {
            Console.WriteLine("Halo user " + user);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Instansiasi object dari class HaloGeneric
            HaloGeneric sapaan = new HaloGeneric();

            // D.3 Panggil method SapaUser dengan input String nama panggilan
            string namaPanggilan = "Farrel"; 
            sapaan.SapaUser(namaPanggilan);

            // Tambahan opsional agar console tidak langsung menutup saat di-run
            Console.ReadLine();
        }
    }
}