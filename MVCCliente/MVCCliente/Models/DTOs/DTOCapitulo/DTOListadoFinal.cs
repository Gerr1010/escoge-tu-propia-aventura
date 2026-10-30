namespace MVCCliente.Models.DTOs.DTOCapitulo
{
    public class DTOListadoFinal
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public int CantVecesAlcanzado { get; set; }
        public bool EsMasAlcanzado { get; set; }
    }
}