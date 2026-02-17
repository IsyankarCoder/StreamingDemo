using System.Text;

public class Program
{

    /// <summary>
    /// Eski Field
    /// </summary>
    private decimal _price;
    public decimal Price
    {
        get=>_price;
        set=>_price = Math.Round(value);
    }

     /// <summary>
     /// New Field Price
     /// </summary>
    private decimal _newPrice;
    public decimal NewPrice
    {
        get;
        set=>field=Math.Round(value);
    }
     public void Deneme()
    {
        this.NewPrice=10;
        this.Price=10;
    }

    private static void Main(string[] args)
    {



        var realNetworkStream = new MemoryStream(); //Bunu network gibi düşün
        var responseBody = realNetworkStream;

        //originali sakla
        var originalBody =responseBody;

        // Yeni memory buffer oluştur
        var tempMemory = new MemoryStream();


        // Yazma hedefini değiştir
       // responseBody = tempMemory;

        //Controller yazıyor
        var data = Encoding.UTF8.GetBytes("Hello Client");
        originalBody.Write(data,0,data.Length);
        //responseBody.Write(data,0,data.Length);

        responseBody.Position=0;
        Console.WriteLine("Original Body İçeriği : ");
        Console.WriteLine(new StreamReader(responseBody).ReadToEnd());

        //Şu an network boş

        realNetworkStream.Position=0;
        var d = new StreamReader(realNetworkStream).ReadToEnd();
        
        Console.WriteLine("Network İçeriği : ");
        Console.WriteLine(d.ToString());


        // Temp memory de ne var
        tempMemory.Position=0;
        Console.WriteLine("Temp memory içeriği : ");
        var c =new StreamReader(tempMemory).ReadToEnd();
        Console.WriteLine(c);
        
        

    }


}