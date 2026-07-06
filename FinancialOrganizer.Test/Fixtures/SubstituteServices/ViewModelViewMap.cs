using FinancialOrganizer.Application.Abstractions.ViewModels;

namespace FinancialOrganizer.Test.Fixtures.SubstituteServices
{
    public class ViewModelViewMap : IViewModelViewMap
    {
        public Dictionary<Type, Type> ViewsMap => throw new NotImplementedException();
    }
}