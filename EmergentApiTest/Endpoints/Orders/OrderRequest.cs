namespace EmergentApiTest.Endpoints.Orders;

public class OrderRequest
{
    public MessageBody MessageBody { get; set; } = null!;
}

public class MessageBody
{
    public string CompanyCode { get; set; } = string.Empty;
    public string CustomerCode { get; set; } = string.Empty;
    public string CustomerReferenceNumber { get; set; } = string.Empty;
    public Shipper Shipper { get; set; } = null!;
    public string LoadTypeCode { get; set; } = string.Empty;
    public Details Details { get; set; } = null!;
}

public class Shipper
{
    public string ShipperCode { get; set; } = string.Empty;
}

public class Details
{
    public List<DetailLine> DetailLine { get; set; } = new();
}

public class DetailLine
{
    public string ItemCode { get; set; } = string.Empty;
    public string Quantity { get; set; } = string.Empty;
}