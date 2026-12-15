
namespace POS_Supermarket
{
    // Menyimpan hasil perhitungan diskon
    public class HasilDiskon
    {
        public decimal Subtotal { get; set; }
        public decimal PersentaseDiskon { get; set; }
        public decimal NominalDiskon { get; set; }
        public decimal GrandTotal { get; set; }
    }

    public static class KalkulasiDiskon
    {
        public static HasilDiskon Hitung(decimal subtotal)
        {
            if (subtotal < 0)
            {
                throw new System.ArgumentException(
                    "Subtotal tidak boleh negatif."
                );
            }

            decimal persentaseDiskon = 0;

            // Diskon bertingkat
            if (subtotal > 200000m)
            {
                persentaseDiskon = 10m;
            }
            else if (subtotal > 100000m)
            {
                persentaseDiskon = 5m;
            }

            // Menghitung nominal diskon
            decimal nominalDiskon = decimal.Round(
                subtotal * persentaseDiskon / 100m,
                2,
                System.MidpointRounding.AwayFromZero
            );

            // Menghitung total setelah diskon
            decimal grandTotal = subtotal - nominalDiskon;

            return new HasilDiskon
            {
                Subtotal = subtotal,
                PersentaseDiskon = persentaseDiskon,
                NominalDiskon = nominalDiskon,
                GrandTotal = grandTotal
            };
        }
    }
}
