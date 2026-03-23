using HotelDBConsole;
using Microsoft.Data.SqlClient;
using System.Text;

SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
builder.DataSource = "(localdb)\\MSSQLLocalDB";
builder.InitialCatalog = "HotelDB";


// 2) Læs alle Hoteler fra DB
List<Hotel> hoteller = new List<Hotel>();
try
{
    // 2a) Etablér DB-forbindelse (med brug af using-syntaksen)
    using SqlConnection connection = new SqlConnection(builder.ConnectionString);
    connection.Open();

    // 2b) Definér og udfør SQL-statement
    SqlCommand cmd = new SqlCommand("SELECT * FROM DemoHotel", connection);
    SqlDataReader reader = cmd.ExecuteReader();

    // 2c) Processér de læste data
    while (reader.Read())
    {
        int id = reader.GetInt32(reader.GetOrdinal("Hotel_No"));
        string navn = reader.GetString(reader.GetOrdinal("Name"));
        string adresse = reader.GetString(reader.GetOrdinal("Address"));      

        hoteller.Add(new Hotel(id, navn, adresse));
    }
}
catch (SqlException sqlEx)
{
    Console.WriteLine($"SqlException under læsning fra DB : {sqlEx.Message}");
}

// 3) Udskriv alle Hoteller (7 hoteller bør blive udskrevet)
Console.WriteLine($"Alle Hoteller ({hoteller.Count} ialt)");
Console.WriteLine("----------------------------------");
foreach (Hotel hotel in hoteller)
{
    Console.WriteLine(hotel);
}
Console.WriteLine();


