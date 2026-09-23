namespace Blog_API.Exceptions;

public class NotFoundException(object obj) : Exception($"{obj} Not Found")
{
    
}
    