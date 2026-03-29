using System;

namespace TP_MODUL5_103022400105
{
    // Bagian D: HaloGeneric
    public class HaloGeneric
    {
        public void SapaUser<T>(T user)
        {
            Console.WriteLine("Halo user " + user);
        }
    }

    // Bagian F: DataGeneric
    public class DataGeneric<T>
    {
        private T data;

        public DataGeneric(T data)
        {
            this.data = data;
        }

        public void PrintData()
        {
            Console.WriteLine("Data yang tersimpan adalah: " + data);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Panggil Bagian D
            HaloGeneric sapaan = new HaloGeneric();
            string namaPanggilan = "Farrel";
            sapaan.SapaUser(namaPanggilan);

            // Panggil Bagian F
            string nimPraktikan = "103022400105";
            DataGeneric<string> dataObj = new DataGeneric<string>(nimPraktikan);
            dataObj.PrintData();

            // Agar console tidak langsung tertutup
            Console.ReadLine();
        }
    }
}