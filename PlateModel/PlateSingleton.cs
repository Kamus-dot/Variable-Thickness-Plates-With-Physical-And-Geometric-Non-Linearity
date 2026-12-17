using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CorrosionModel;
using WPFPlateModel.Models;

namespace WPFPlateModel
{
    /// <summary>
    /// Хранилище состояний пластины
    /// </summary>
    public partial class PlateStateStorage : ObservableObject
    {
        [ObservableProperty]
        public IAsyncEnumerable<State>? plateShifts;

        public record State(double Time, InfoPlateModel InfoPlate);
    }
}
