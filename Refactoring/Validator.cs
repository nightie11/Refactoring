namespace Program;

public class Validator
{
    public void Validate(string itemName, int quantity)
    {
        if (string.IsNullOrEmpty(itemName)) 
        { 
            Console.WriteLine("Ошибка: Название товара не может быть пустым."); 
            return; 
        } 
        if (quantity <= 0) 
        { 
            Console.WriteLine("Ошибка: Количество должно быть больше нуля."); 
            return; 
        } 
        Notyfier.Notify("Заказ прошел валидацию");
    }
}