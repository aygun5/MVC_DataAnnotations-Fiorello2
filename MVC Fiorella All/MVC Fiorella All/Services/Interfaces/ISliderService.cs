using MVC_Fiorella_All.Models;

namespace MVC_Fiorella_All.Services.Interfaces
{
    public interface ISliderService
    {
        Task <IEnumerable<Slider>> GetAllAsync();
    }
}
