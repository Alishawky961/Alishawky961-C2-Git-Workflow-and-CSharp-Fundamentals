namespace SalesCommission
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string employeeName = "Mona Adel";
            decimal basicSalary = 8000m;
            decimal totalSales = 210000m;
            decimal returnedProducts = 6000m;
            decimal monthlyTarget = 120000m;

            decimal NetSales = totalSales - returnedProducts;
            decimal targetAchievement = (NetSales / monthlyTarget) * 100m;
            decimal commissionRate = 0m;

            if (targetAchievement < 50)
            {
                commissionRate = 0m;
            }
            else if (targetAchievement < 100)
            {
                commissionRate = 0.02m;
            }
            else if (targetAchievement < 150)
            {
                commissionRate = 0.05m;
            }
            else
            {
                commissionRate = 0.08m;
            }
            decimal originalCommission = NetSales * commissionRate;


        }
    }
}
