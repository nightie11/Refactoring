namespace Program
{
    public class Program 
    {
        public static void Main()
        {
            ProcessOrder("Арбуз", 20);
        }
    
        public static void ProcessOrder(string itemName, int quantity)
        {
            Validator validator = new Validator();
            Encoder encoder = new Encoder();
            validator.Validate(itemName, quantity);
            encoder.LoadData(itemName, quantity);
        } 
    } 
}