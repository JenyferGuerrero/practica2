namespace Libreria.Figuras;


public class Triangulo
{
    public decimal CalcularPerimetro(decimal lado)
    {
        return lado + lado + lado;
    }

    public decimal CalculArarea(decimal b, decimal a)
    {
        return b*a/2;
        
    }

}