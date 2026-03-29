using System;

namespace TP_MODUL5_NIM
{
    // F.1 Membuat class "DataGeneric" dengan tipe generic <T>
    public class DataGeneric<T>
    {
        // Properti "Data" bertipe T 
        private T data;

        // Konstruktor dengan parameter data
        public DataGeneric(T data)
        {
            this.data = data;
        }

        // F.2 Method PrintData untuk mencetak isi data ke console
        public void PrintData()
        {
            Console.WriteLine("Data yang tersimpan adalah: " + data);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // F.3 Panggil method PrintData() setelah mengisi data dengan NIM
            string nimPraktikan = "103022400105";

            // Inisialisasi object DataGeneric dengan tipe String
            DataGeneric<string> dataObj = new DataGeneric<string>(nimPraktikan);

            // Memanggil method
            dataObj.PrintData();

            // Opsional: Menahan console agar tidak langsung tertutup
            Console.ReadLine();
        }
    }
}
