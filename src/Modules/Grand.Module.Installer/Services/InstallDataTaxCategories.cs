using Grand.Domain.Tax;

namespace Grand.Module.Installer.Services;

public partial class InstallationService
{
    protected virtual Task InstallTaxCategories()
    {
        var taxCategories = new List<TaxCategory> {
            new() {
                Name = "Normál 27%",
                DisplayOrder = 1
            },
            new() {
                Name = "Kedvezményes 18%",
                DisplayOrder = 2
            },
            new() {
                Name = "Kedvezményes 5%",
                DisplayOrder = 3
            },
            new() {
                Name = "Zero / EU B2B / export",
                DisplayOrder = 4
            }
        };
        taxCategories.ForEach(x => _taxCategoryRepository.Insert(x));
        return Task.CompletedTask;
    }
}