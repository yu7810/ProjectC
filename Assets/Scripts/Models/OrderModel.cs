using System;

[Serializable]
public class OrderModel
{
    public string      id;
    public OrderRecord record;
    public bool        isBossOrder;

    public OrderModel(OrderRecord record)
    {
        this.id          = Guid.NewGuid().ToString();
        this.record      = record;
        this.isBossOrder = record != null && record.isBossOrder;
    }
}
