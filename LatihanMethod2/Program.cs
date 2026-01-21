int jumlahItem, hargaItem;

decimal diskon, totalbayar;

decimal hitungdiskon(int jml_item)
{
    if (jml_item == 5)
        return 50000;
    else if (jml_item == 10)
        return 75000;
    else
        return 0;
}

decimal hitungtotalbayar(int jml_item, int harga_item, decimal diskon)
{
    return jml_item * harga_item - diskon;
}

Console.Write("Masukkan jumlah item: ");
jumlahItem = int.Parse(Console.ReadLine());

Console.Write("Masukkan harga item: Rp ");
hargaItem = int.Parse(Console.ReadLine());

diskon  = hitungdiskon(jumlahItem);

totalbayar = hitungtotalbayar(jumlahItem, hargaItem, diskon);

Console.WriteLine($"Total bayar: Rp {totalbayar}");