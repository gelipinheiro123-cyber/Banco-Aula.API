public class cliente
{
    public int Id{ get; set;}
    public string Nome{ get; set;}  ="";
    public string Cpf{ get; set;}  ="";
    public string Email{ get; set;} 
    public string Cidade{ get; set;} 
    public List <Conta> contas {get; set;} = new();

}