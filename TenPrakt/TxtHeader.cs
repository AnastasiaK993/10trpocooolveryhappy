namespace TenPrakt
{
    public class TxtHeader : IHeader
    {
        public string Build(Receipt r)
        {
            return "счет: " + r.NumberScoreC + " дата: " + r.SelectedDateRC + "\nпокупатель: " + r.FIO + "\n";
        }
    }
}