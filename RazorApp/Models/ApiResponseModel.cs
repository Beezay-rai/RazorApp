namespace Frontend.Models;

public class ApiResponseModel
{

    public bool status { get; set; }

    public string message { get; set; }
}

public class ApiResponseModel<T>:ApiResponseModel
{

    public T data { get; set; }
}