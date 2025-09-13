using Grand.Domain.Catalog;

namespace Grand.Module.Installer.Services;

public partial class InstallationService
{
    protected virtual Task InstallProductLayouts()
    {
        var productLayouts = new List<ProductLayout> {
            new() {
                Name = "Egyszerű termék",
                ViewPath = "ProductLayout.Simple",
                DisplayOrder = 10
            },
            new() {
                Name = "Csoportosított termék (változatokkal)",
                ViewPath = "ProductLayout.Grouped",
                DisplayOrder = 100
            }
        };
        productLayouts.ForEach(x => _productLayoutRepository.Insert(x));
        return Task.CompletedTask;
    }
}