using System.ComponentModel.DataAnnotations;

namespace ChatApp.Client.Contracts.Rooms;

// Las mismas reglas se validan en el cliente y en el servidor
public class CreateRoomRequest
{
    [Required(ErrorMessage = "Escribe un nombre para la sala.")]
    [StringLength(80, ErrorMessage = "El nombre admite como máximo {1} caracteres.")]
    public string Name { get; set; } = "";
}
