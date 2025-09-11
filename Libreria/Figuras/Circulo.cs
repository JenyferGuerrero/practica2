namespace Libreria.Figuras;


public class Circulo 
{
    public decimal CalculArarea(decimal r)
{
        return 3.14M*r*r;
}

public decimal CalcularPerimetro(decimal r)
{
        decimal d = 2 * r;
    return 3.14M * d;
}

}