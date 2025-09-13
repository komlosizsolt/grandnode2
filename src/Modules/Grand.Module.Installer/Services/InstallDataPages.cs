using Grand.Domain.Pages;
using Grand.Domain.Seo;

namespace Grand.Module.Installer.Services;

public partial class InstallationService
{
    protected virtual async Task InstallPages()
    {
        var defaultPageLayout =
            _pageLayoutRepository.Table.FirstOrDefault(tt => tt.Name == "Default layout");
        if (defaultPageLayout == null)
            throw new Exception("Page layout cannot be loaded");

        var pages = new List<Page> {
            new() {
                SystemName = "AboutUs",
                IncludeInSitemap = false,
                IsPasswordProtected = false,
                IncludeInFooterRow1 = true,
                DisplayOrder = 20,
                Title = "Rólunk",
                Body = "<p>Itt adhatja meg a 'Rólunk' információkat. Ezt szerkesztheti az admin felületen.</p>",
                PageLayoutId = defaultPageLayout.Id,
                Published = true
            },
            new() {
                SystemName = "CheckoutAsGuestOrRegister",
                IncludeInSitemap = false,
                IsPasswordProtected = false,
                DisplayOrder = 1,
                Title = "",
                Body = "<p><strong>Regisztráljon és spóroljon időt!</strong><br />Regisztráljon nálunk a jövőbeni kényelem érdekében:</p><ul><li>Gyors és egyszerű fizetés</li><li>Könnyű hozzáférés a rendelési előzményekhez és státuszhoz</li></ul>",
                PageLayoutId = defaultPageLayout.Id,
                Published = true
            },
            new() {
                SystemName = "ConditionsOfUse",
                IncludeInSitemap = false,
                IsPasswordProtected = false,
                IncludeInFooterRow1 = true,
                DisplayOrder = 15,
                Title = "Felhasználási feltételek",
                Body = "<p>Itt adhatja meg a felhasználási feltételeket. Ezt szerkesztheti az admin felületen.</p>",
                PageLayoutId = defaultPageLayout.Id,
                Published = true
            },
            new() {
                SystemName = "ContactUs",
                IncludeInSitemap = false,
                IsPasswordProtected = false,
                DisplayOrder = 1,
                Title = "",
                Body = "<p>Itt adhatja meg az elérhetőségi információkat. Ezt szerkesztheti az admin felületen.</p>",
                PageLayoutId = defaultPageLayout.Id,
                Published = true
            },
            new() {
                SystemName = "HomePageText",
                IncludeInSitemap = false,
                IsPasswordProtected = false,
                DisplayOrder = 1,
                Title = "Üdvözöljük áruházunkban",
                Body = "<p>Az online vásárlás az a folyamat, amely során a fogyasztók termékeket vagy szolgáltatásokat vásárolnak az interneten keresztül. Ezt szerkesztheti az admin felületen.</p><p>Ha kérdése van, nézze meg a <a href=\"https://grandnode.com/\">dokumentációt</a>, vagy írjon a <a href=\"http://www.grandnode.com/boards/\">fórumon</a> a <a href=\"http://www.grandnode.com\">grandnode.com</a> oldalon.</p>",
                PageLayoutId = defaultPageLayout.Id,
                Published = true
            },
            new() {
                SystemName = "LoginRegistrationInfo",
                IncludeInSitemap = false,
                IsPasswordProtected = false,
                DisplayOrder = 1,
                Title = "Bejelentkezés / regisztráció információk",
                Body = "<p>Itt adhatja meg a bejelentkezés / regisztráció információkat. Ezt szerkesztheti az admin felületen.</p>",
                PageLayoutId = defaultPageLayout.Id,
                Published = true
            },
            new() {
                SystemName = "PrivacyInfo",
                IncludeInSitemap = false,
                IsPasswordProtected = false,
                IncludeInFooterRow1 = true,
                DisplayOrder = 10,
                Title = "Adatvédelmi tájékoztató",
                Body = "<p>Itt adhatja meg az adatvédelmi tájékoztató információkat. Ezt szerkesztheti az admin felületen.</p>",
                PageLayoutId = defaultPageLayout.Id,
                Published = true
            },
            new() {
                SystemName = "AccessDenied",
                IncludeInSitemap = false,
                IsPasswordProtected = false,
                DisplayOrder = 1,
                Title = "",
                Body = "<p><strong>A hozzáférés megtagadva ehhez az oldalhoz.</strong></p>",
                PageLayoutId = defaultPageLayout.Id,
                Published = true
            },
            new() {
                SystemName = "PageNotFound",
                IncludeInSitemap = false,
                IsPasswordProtected = false,
                DisplayOrder = 1,
                Title = "",
                Body = "<p><strong>A kért oldal nem található, és van egy jó tippünk, miért.</strong></p><ul><li>Ha közvetlenül írta be az URL-t, ellenőrizze, hogy helyes-e a helyesírás.</li><li>Az oldal már nem létezik. Ebben az esetben elnézést kérünk a kellemetlenségért és az esetleges károkért.</li></ul>",
                PageLayoutId = defaultPageLayout.Id,
                Published = true
            },
            new() {
                SystemName = "ShippingInfo",
                IncludeInSitemap = false,
                IsPasswordProtected = false,
                IncludeInFooterRow1 = true,
                DisplayOrder = 5,
                Title = "Szállítás és visszaküldés",
                Body = "<p>Itt adhatja meg a szállítási és visszaküldési információkat. Ezt szerkesztheti az admin felületen.</p>",
                PageLayoutId = defaultPageLayout.Id,
                Published = true
            },
            new() {
                SystemName = "ApplyVendor",
                IncludeInSitemap = false,
                IsPasswordProtected = false,
                DisplayOrder = 1,
                Title = "",
                Body = "<p>Adja meg az eladó (vendor) fiók létrehozásának jelentkezési folyamatát. Ezt szerkesztheti az admin felületen.</p>",
                PageLayoutId = defaultPageLayout.Id,
                Published = true
            },
            new() {
                SystemName = "VendorTermsOfService",
                IncludeInSitemap = false,
                IsPasswordProtected = false,
                DisplayOrder = 1,
                Title = "",
                Body = "<p>Itt adhatja meg a szolgáltatási feltételeket. Ezt szerkesztheti az admin felületen.</p>",
                PageLayoutId = defaultPageLayout.Id,
                Published = true
            },
            new() {
                SystemName = "KnowledgebaseHomePage",
                IncludeInSitemap = false,
                IsPasswordProtected = false,
                DisplayOrder = 1,
                Title = "",
                Body = "<p>Tudásbázis kezdőlapja. Ezt szerkesztheti az admin felületen.</p>",
                PageLayoutId = defaultPageLayout.Id,
                Published = true
            },
            new() {
                SystemName = "VendorPortalInfo",
                IncludeInSitemap = false,
                IsPasswordProtected = false,
                DisplayOrder = 1,
                Title = "Üdvözöljük a Partnerkezelő Központban!",
                Body = "<p>Kezelje termékkatalógusát, felügyelje a vásárlói rendeléseket, és egyszerűsítse szállítási folyamatait. A partner irányítópult az Ön sikereinek központja. Maradjon szervezett, szolgálja ki hatékonyan ügyfeleit, és figyelje, ahogy vállalkozása virágzik.</p>",
                PageLayoutId = defaultPageLayout.Id,
                Published = true
            }
        };
        pages.ForEach(x => _pageRepository.Insert(x));

        var lpages = from p in _pageRepository.Table
            select p;
        //search engine names
        foreach (var page in lpages)
        {
            var seName = page.SystemName.ToLowerInvariant();
            await _entityUrlRepository.InsertAsync(new EntityUrl {
                EntityId = page.Id,
                EntityName = "Page",
                LanguageId = "",
                IsActive = true,
                Slug = seName
            });
            page.SeName = seName;
            await _pageRepository.UpdateAsync(page);
        }
    }
}