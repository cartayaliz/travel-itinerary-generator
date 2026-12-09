using Turist.Domain.Enums;
using Turist.Services.DTOs.Modificacion;

namespace Turist.Services.Interfaces;

public interface IModificacionService : ICrudService<ModificacionResponseDto, ModificacionCreateDto>
{

    Task<IEnumerable<ModificacionResponseDto>> GetByTuristaIdAsync(int turistaId);

    Task<IEnumerable<ModificacionResponseDto>> GetByGuiaIdAsync(int guiaId);

    Task ResponderModificacionGuiaAsync(
        int modificacionID,
        int guiaID,
        EstadoModificacion estado
    );

    Task SolicitarModificacionAsync(SolicitarModificacionDto dto, int turistaId);
}