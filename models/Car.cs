public class Car
{
    public string carid { get; set; }
    public string name { get; set; }
    public string type { get; set; }
    public decimal price { get; set; }
    public bool avlbl { get; set; }
    public string ImagePath { get; set; } // New property
    
    

    public Car(string carid, string name, string type, decimal price, string imagePath = "")
    {
        this.carid = carid;
        this.name = name;
        this.type = type;
        this.price = price;
        this.avlbl = true;
        this.ImagePath = imagePath;

    }
         public void available(bool status)
    {
        avlbl = status;
    }
}

