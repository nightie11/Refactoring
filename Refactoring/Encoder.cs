namespace Program;

public class Encoder
{
    public void LoadData(string itemName, int quantity)
    {
        File.WriteAllText("order.txt", $"Товар: {itemName}, Количество: {quantity}");
        Notyfier.Notify("Заказ сохранен в файл.");
    }
}