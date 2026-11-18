public class Agencia
{
    public int Id{ get; set;}
    public string Nome{ get; set;}  ="";
    public string?cidade{ get; set;}
    public List <Conta> contas {get; set;} = new();
    
}