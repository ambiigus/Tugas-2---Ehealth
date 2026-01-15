using System;

class EHealthSystem
{
    // ===== PROCEDURE =====
    static void TampilkanData(string[] namaPasien, int[,] tekananDarah)
    {
        Console.WriteLine("\nDATA PASIEN E-HEALTH");
        Console.WriteLine("----------------------------");

        for (int i = 0; i < namaPasien.Length; i++)
        {
            Console.WriteLine("Nama Pasien : " + namaPasien[i]);
            Console.WriteLine("Sistolik    : " + tekananDarah[i, 0]);
            Console.WriteLine("Diastolik   : " + tekananDarah[i, 1]);
            Console.WriteLine();
        }
    }

    // ===== FUNCTION =====
    static double HitungRataRataSistolik(int[,] tekananDarah)
    {
        int total = 0;

        for (int i = 0; i < tekananDarah.GetLength(0); i++)
        {
            total += tekananDarah[i, 0];
        }

        return (double)total / tekananDarah.GetLength(0);
    }

    // ===== SORTING (BUBBLE SORT) =====
    static void SortingPasien(string[] namaPasien, int[,] tekananDarah)
    {
        for (int i = 0; i < namaPasien.Length - 1; i++)
        {
            for (int j = 0; j < namaPasien.Length - 1; j++)
            {
                if (tekananDarah[j, 0] > tekananDarah[j + 1, 0])
                {
                    // Tukar nama pasien
                    string tempNama = namaPasien[j];
                    namaPasien[j] = namaPasien[j + 1];
                    namaPasien[j + 1] = tempNama;

                    // Tukar tekanan darah
                    for (int k = 0; k < 2; k++)
                    {
                        int temp = tekananDarah[j, k];
                        tekananDarah[j, k] = tekananDarah[j + 1, k];
                        tekananDarah[j + 1, k] = temp;
                    }
                }
            }
        }
    }

    // ===== MAIN =====
    static void Main()
    {
        Console.Write("Masukkan jumlah pasien: ");
        int jumlahPasien = int.Parse(Console.ReadLine()!);

        // Array 1 Dimensi
        string[] namaPasien = new string[jumlahPasien];

        // Array Multidimensi
        int[,] tekananDarah = new int[jumlahPasien, 2];

        // INPUT DATA
        for (int i = 0; i < jumlahPasien; i++)
        {
            Console.WriteLine("\nPasien ke-" + (i + 1));
            Console.Write("Nama Pasien      : ");
            namaPasien[i] = Console.ReadLine()!;

            Console.Write("Tekanan Sistolik : ");
            tekananDarah[i, 0] = int.Parse(Console.ReadLine()!);

            Console.Write("Tekanan Diastolik: ");
            tekananDarah[i, 1] = int.Parse(Console.ReadLine()!);
        }

        // Tampilkan sebelum sorting
        TampilkanData(namaPasien, tekananDarah);

        // Sorting data
        SortingPasien(namaPasien, tekananDarah);

        Console.WriteLine("DATA SETELAH DIURUTKAN (SISTOLIK TERENDAH)");
        TampilkanData(namaPasien, tekananDarah);

        // Hitung rata-rata
        double rataRata = HitungRataRataSistolik(tekananDarah);
        Console.WriteLine("Rata-rata Tekanan Sistolik: " + rataRata);
    }

}
