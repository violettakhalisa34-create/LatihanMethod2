int JumlahItem;

decimal hargaItem, diskon, totalBayar;

static decimal hitungDiskon(int jml_item)
{
    if (jml_item == 5) return 50000m;
    else if (jml_item == 10) return 75000m;
    else return 0;
}

static decimal hitungtotal(int jml_item, decimal hrg_tem, decimal diskon_item)
{
    return jml_item * hrg_tem - diskon_item;
}

Console.Write("Masukkan Jumlah Item: ");
JumlahItem = int.Parse(Console.ReadLine());

Console.Write("masukkan harga per item: Rp ");
hargaItem = decimal.Parse(Console.ReadLine());

diskon = hitungDiskon(JumlahItem);

totalBayar = hitungtotal(JumlahItem,hargaItem , diskon);

Console.WriteLine($"total yang hrus dibayar adalah Rp {totalBayar}");