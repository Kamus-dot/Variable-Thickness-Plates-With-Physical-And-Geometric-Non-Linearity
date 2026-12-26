using CommunityToolkit.Mvvm.ComponentModel;
using WPFPlateModel.Models;

namespace WPFPlateModel
{
    /// <summary>
    /// Хранилище состояний пластины
    /// </summary>
     
    //todo: Продумать логику сохранения состояний пластины
    public partial class PlateStateStorage : ObservableObject
    {
        [ObservableProperty]
        ObservableDictionary<double, InfoPlateModel> dict = [];

        public record State(float Time, InfoPlateModel InfoPlate);
    }
}
