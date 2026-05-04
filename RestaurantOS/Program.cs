using RestaurantOS.Data;


namespace RestaurantOS;

internal static class Program
{
    static void Main()
    {
        // Resturant DB
        var rs = new RestaurantDbContext();
        rs.Database.EnsureCreated();
        //rs.SaveChanges();
    }
}
