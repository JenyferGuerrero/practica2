namespace Libreria.Figuras;

public class Rectangulo 
{
    public decimal CalculArarea(decimal b, decimal a)
{
        return b * a;
}

    public decimal CalcularPerimetro(decimal b, decimal a)
    {
        return b * 2 + a * 2;    
}

}