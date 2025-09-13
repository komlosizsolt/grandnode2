using Grand.Domain.Shipping;

namespace Grand.Module.Installer.Services;

public partial class InstallationService
{
    protected virtual Task InstallDeliveryDates()
    {
        var deliveryDates = new List<DeliveryDate> {
            new() {
                Name = "1-2 nap",
                DisplayOrder = 1
            },
            new() {
                Name = "3-5 nap",
                DisplayOrder = 5
            },
            new() {
                Name = "1 hét",
                DisplayOrder = 10
            }
        };
        deliveryDates.ForEach(x => _deliveryDateRepository.Insert(x));
        return Task.CompletedTask;
    }
}