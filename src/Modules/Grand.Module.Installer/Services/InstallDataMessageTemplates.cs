using Grand.Domain.Messages;

namespace Grand.Module.Installer.Services;

public partial class InstallationService
{
    protected virtual Task InstallMessageTemplates()
    {
        var eaGeneral = _emailAccountRepository.Table.FirstOrDefault();
        if (eaGeneral == null)
            throw new Exception("Default email account cannot be loaded");

        var OrderProducts = @"
                <table style='width: 100%;' border='0'>
                <tr style='background-color: #b9babe; text-align: center;'><th>Name</th><th>Price</th><th>Quantity</th><th>Total</th></tr>
                {% for item in Order.OrderItems -%}
                <tr style='background-color: #ebecee; text-align: center;'>
                <td style='padding: 0.6em 0.4em; text-align: left;'>{{item.ProductName}}
                {% if item.IsDownloadAllowed -%}
                <br />
                <a class='link' href='{{item.DownloadUrl}}'>Download</a>
                {% endif %}

                {% if item.IsLicenseDownloadAllowed -%}
                <br />
                <a class='link' href='{{item.LicenseUrl}}'>Download license</a>
                {% endif %}

                {% if item.AttributeDescription != null and item.AttributeDescription != '' %}
                <br />
                {{item.AttributeDescription}}
                {% endif %}

                {% if item.ProductSku != null and item.ProductSku != '' %}
                <br />
                Sku: {{item.ProductSku}}
                {% endif %}

                </td>
                <td style='padding: 0.6em 0.4em; text-align: right;'>{{item.UnitPrice}}</td>
                <td style='padding: 0.6em 0.4em; text-align: center;'>{{item.Quantity}}</td>
                <td style='padding: 0.6em 0.4em; text-align: right;'>{{item.TotalPrice}}</td>
                </tr>
                {% endfor -%}

                {% if Order.CheckoutAttributeDescription != null and Order.CheckoutAttributeDescription != '' %}
                <tr><td style='text-align:right;' colspan='1'>&nbsp;</td><td colspan='3' style='text-align:right'>
                {{Order.CheckoutAttributeDescription}}
                </td></tr>
                {% endif %}

                <tr style='text-align:right;'><td>&nbsp;</td><td colspan='2' style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>Sub-Total:</strong></td> <td style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>{{Order.SubTotal}}</strong></td></tr>

                {% if Order.DisplaySubTotalDiscount %}
                <tr style='text-align:right;'><td>&nbsp;</td><td colspan='2' style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>Discount:</strong></td> <td style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>{{Order.SubTotalDiscount}}</strong></td></tr>
                {% endif %}

                {% if Order.DisplayShipping %}
                <tr style='text-align:right;'><td>&nbsp;</td><td colspan='2' style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>Shipping:</strong></td> <td style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>{{Order.Shipping}}</strong></td></tr>
                {% endif %}

                {% if Order.DisplayPaymentMethodFee %}
                <tr style='text-align:right;'><td>&nbsp;</td><td colspan='2' style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>Payment method additional fee:</strong></td> <td style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>{{Order.PaymentMethodAdditionalFee}}</strong></td></tr>
                {% endif %}

                {% if Order.DisplayTax %}
                <tr style='text-align:right;'><td>&nbsp;</td><td colspan='2' style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>Tax:</strong></td> <td style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>{{Order.Tax}}</strong></td></tr>
                {% endif %}

                {% if Order.DisplayTaxRates %}
                {% for item in Order.TaxRates -%}
                <tr style='text-align:right;'><td>&nbsp;</td><td colspan='2' style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>{{item.Key}}</strong></td> <td style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>{{item.Value}}</strong></td></tr>
                {% endfor -%}
                {% endif %}

                {% if Order.DisplayDiscount %}
                <tr style='text-align:right;'><td>&nbsp;</td><td colspan='2' style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>Discount:</strong></td> <td style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>{{Order.Discount}}</strong></td></tr>
                {% endif %}

                {% for item in Order.GiftVouchers -%}
                <tr style='text-align:right;'><td>&nbsp;</td><td colspan='2' style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>{{item.Key}}</strong></td> <td style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>{{item.Value}}</strong></td></tr>
                {% endfor -%}

                {% if Order.RedeemedLoyaltyPointsEntryExists %}
                <tr style='text-align:right;'><td>&nbsp;</td><td colspan='2' style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>{{Order.RPTitle}}</strong></td> <td style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>{{Order.RPAmount}}</strong></td></tr>
                {% endif %}

                <tr style='text-align:right;'><td>&nbsp;</td><td colspan='2' style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>Order Total:</strong></td> <td style='background-color: #dde2e6;padding:0.6em 0.4 em;'><strong>{{Order.Total}}</strong></td></tr>
                </table>";

        var OrderVendorProducts = @"
                <table style='width: 100%;' border='0'>
                <tr style='background-color: #b9babe; text-align: center;'><th>Name</th><th>Price</th><th>Quantity</th><th>Total</th></tr>
                {% for item in Order.OrderItems -%}
                <tr style='background-color: #ebecee; text-align: center;'>
                <td style='padding: 0.6em 0.4em; text-align: left;'>{{item.ProductName}}
                {% if item.IsDownloadAllowed -%}
                <br />
                <a class='link' href='{{item.DownloadUrl}}'>Download</a>
                {% endif %}

                {% if item.IsLicenseDownloadAllowed -%}
                <br />
                <a class='link' href='{{item.LicenseUrl}}'>Download license</a>
                {% endif %}

                {% if item.AttributeDescription != null and item.AttributeDescription != '' %}
                <br />
                {{item.AttributeDescription}}
                {% endif %}

                {% if item.ProductSku != null and item.ProductSku != '' %}
                <br />
                Sku: {{item.ProductSku}}
                {% endif %}

                </td>
                <td style='padding: 0.6em 0.4em; text-align: right;'>{{item.UnitPrice}}</td>
                <td style='padding: 0.6em 0.4em; text-align: center;'>{{item.Quantity}}</td>
                <td style='padding: 0.6em 0.4em; text-align: right;'>{{item.TotalPrice}}</td>
                </tr>
                {% endfor -%}

                {% if Order.CheckoutAttributeDescription != null and Order.CheckoutAttributeDescription != '' %}
                <tr><td style='text-align:right;' colspan='1'>&nbsp;</td><td colspan='3' style='text-align:right'>
                {{Order.CheckoutAttributeDescription}}
                </td></tr>
                {% endif %}
                </table>
                ";

        var ShipmentProducts = @"
                <table border='0' style='width:100%;'>
                <tr style='background-color:#b9babe; text-align:center;'>
                <th>Name</th>
                <th>Quantity</th>
                </tr>

                {% for item in Shipment.ShipmentItems -%}
                <tr style='background-color: #ebecee; text-align: center;'>
                <td style='padding: 0.6em 0.4em;text-align: left;'>{{item.ProductName}}
                {% if item.AttributeDescription != null and item.AttributeDescription != '' %}
                <br />
                {{item.AttributeDescription}}
                {% endif %}

                {% if item.ProductSku != null and item.ProductSku != '' %}
                <br />
                Sku: {{item.ProductSku}}
                {% endif %}

                </td>
                <td style='padding: 0.6em 0.4em; text-align: center;'>{{item.Quantity}}</td>
                </tr>
                {% endfor -%}
                </table>
                ";

        var messageTemplates = new List<MessageTemplate> {
            new() {
                Name = "AuctionEnded.CustomerNotificationWin",
                Subject = "{{Store.Name}}. Aukció véget ért.",
                Body =
                    "<p>Szia, {{Customer.FullName}}!</p><p></p><p>{{Auctions.EndTime}} időpontban megnyerted a <a href=\"{{Store.URL}}{{Auctions.ProductSeName}}\">{{Auctions.ProductName}}</a> terméket {{Auctions.Price}} áron. Látogass el a <a href=\"{{Store.URL}}/cart\">kosár</a> oldalra a vásárlás befejezéséhez. </p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "AuctionEnded.CustomerNotificationLost",
                Subject = "{{Store.Name}}. Aukció véget ért.",
                Body =
                    "<p>Szia, {{Customer.FullName}}!</p><p></p><p>Sajnos nem nyerted meg a licitet: {{Auctions.ProductName}}</p> <p>Záró ár:  {{Auctions.Price}} </p> <p>Az aukció zárásának időpontja: {{Auctions.EndTime}} </p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "AuctionEnded.CustomerNotificationBin",
                Subject = "{{Store.Name}}. Aukció véget ért.",
                Body =
                    "<p>Szia, {{Customer.FullName}}!</p><p></p><p>Sajnos nem nyerted meg a licitet: {{Product.Name}}</p> <p>A terméket a 'Vedd meg most' opcióval vásárolták meg, ár: {{Product.Price}} </p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "AuctionEnded.StoreOwnerNotification",
                Subject = "{{Store.Name}}. Aukció véget ért.",
                Body =
                    "<p>{{Auctions.EndTime}} időpontban {{Customer.FullName}} megnyerte a <a href=\"{{Store.URL}}{{Auctions.ProductSeName}}\">{{Auctions.ProductName}}</a> terméket {{Auctions.Price}} áron.</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "AuctionExpired.StoreOwnerNotification",
                Subject = "Az aukció a(z) {{Product.Name}} termékre lejárt.",
                Body = "Szia! <br> Az aukció a(z) {{Product.Name}} termékre licit nélkül lejárt.",
                IsActive = false,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "BidUp.CustomerNotification",
                Subject = "{{Store.Name}}. Az ajánlatodat túllicitálták.",
                Body =
                    "<p>Szia {{Customer.FullName}}!</p><p>A(z) <a href=\"{{Store.URL}}{{Auctions.ProductSeName}}\">{{Auctions.ProductName}}</a> termékre tett ajánlatodat túllicitálták. Az ajánlatod: {{Auctions.Price}}.<br />\r\nEmeld meg az ajánlatodat! Az aukció vége: {{Auctions.EndTime}}</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "Blog.BlogComment",
                Subject = "{{Store.Name}}. Új blog komment.",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nA(z) \"{{BlogComment.BlogPostTitle}}\" blogbejegyzéshez új komment érkezett.</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "Knowledgebase.ArticleComment",
                Subject = "{{Store.Name}}. Új cikk komment.",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nA(z) \"{{Knowledgebase.ArticleCommentTitle}}\" cikkhez új komment érkezett.</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "Customer.OutOfStock",
                Subject = "{{Store.Name}}. Termék újra raktáron",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nKedves {{Customer.FullName}}, <br />\r\nA(z) <a target=\"_blank\" href=\"{{OutOfStockSubscription.ProductUrl}}\">{{OutOfStockSubscription.ProductName}}</a> termék újra raktáron van.</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "CustomerDelete.StoreOwnerNotification",
                Subject = "{{Store.Name}}. Ügyfél törölve.",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> ,<br />\r\n{{Customer.FullName}} ({{Customer.Email}}) éppen most törölve lett az adatbázisból. </p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "Customer.EmailTokenValidationMessage",
                Subject = "{{Store.Name}} - Email ellenőrző kód",
                Body =
                    "Helló {{Customer.FullName}}, <br /><br />\r\n Írd be ezt a 6 számjegyből álló kódot a bejelentkezési oldalon, hogy megerősítsd az adataidat:<br /><br /> \r\n <b>{{Customer.Token}}</b><br /><br />\r\n Üdvözlettel, <br /> \r\n Csapat",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "Customer.EmailValidationMessage",
                Subject = "{{Store.Name}}. Email ellenőrzés",
                Body =
                    "<a href=\"{{Store.URL}}\">{{Store.Name}}</a>  <br />\r\n  <br />\r\n  Az fiókod aktiválásához <a href=\"{{Customer.AccountActivationURL}}\">kattints ide</a>.     <br />\r\n  <br />\r\n  {{Store.Name}}",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "Customer.NewPM",
                Subject = "{{Store.Name}}. Új privát üzenet érkezett",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nÚj privát üzeneted érkezett.</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "Customer.PasswordRecovery",
                Subject = "{{Store.Name}}. Jelszó helyreállítás",
                Body =
                    "<a href=\"{{Store.URL}}\">{{Store.Name}}</a>  <br />\r\n  <br />\r\n  A jelszavad megváltoztatásához <a href=\"{{Customer.PasswordRecoveryURL}}\">kattints ide</a>.     <br />\r\n  <br />\r\n  {{Store.Name}}",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "Customer.WelcomeMessage",
                Subject = "Üdvözlünk a(z) {{Store.Name}} oldalán",
                Body =
                    "Üdvözlünk a(z) <a href=\"{{Store.URL}}\"> {{Store.Name}}</a> oldalán.<br />\r\n<br />\r\nMostantól részt vehetsz a különböző szolgáltatásokban, amelyeket kínálunk számodra. Ezek közül néhány:<br />\r\n<br />\r\nÁllandó kosár - Bármely termék, amelyet az online kosaradba teszel, ott marad, amíg el nem távolítod, vagy ki nem fizeted.<br />\r\nCímjegyzék - Mostantól a termékeid más címre is kérheted! Tökéletes születésnapi ajándékok közvetlenül az ünnepeltnek való kiszállításra.<br />\r\nRendelési előzmények - Nézd meg a múltbeli vásárlásaid történetét.<br />\r\nTermékértékelések - Oszd meg véleményed más vásárlókkal.<br />\r\n<br />\r\nBármilyen online szolgáltatásunkkal kapcsolatos segítségért kérlek írj az üzlet tulajdonosának: <a href=\"mailto:{{Store.Email}}\">{{Store.Email}}</a>.<br />\r\n<br />\r\nMegjegyzés: Ez az email cím a regisztrációs oldalon lett megadva. Ha te vagy az email cím tulajdonosa, és nem regisztráltál az oldalunkon, kérlek küldj egy emailt a <a href=\"mailto:{{Store.Email}}\">{{Store.Email}}</a> címre.",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "GiftVoucher.Notification",
                Subject = "{{GiftVoucher.SenderName}} ajándékutalványt küldött a(z) {{Store.Name}} számára",
                Body =
                    "<p>Ajándékutalványt kaptál a(z) {{Store.Name}}-tól</p><p>Kedves {{GiftVoucher.RecipientName}}, <br />\r\n<br />\r\n{{GiftVoucher.SenderName}} ({{GiftVoucher.SenderEmail}}) ajándékba küldött egy {{GiftVoucher.Amount}} értékű ajándékutalványt a <a href=\"{{Store.URL}}\"> {{Store.Name}}</a> számára</p><p>Az ajándékutalványod kódja: {{GiftVoucher.CouponCode}}</p><p>Üzenet: {{GiftVoucher.Message}}</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "NewCustomer.Notification",
                Subject = "{{Store.Name}}. Új vásárlói regisztráció",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nÚj vásárló regisztrált az üzletedben. Az alábbiakban találhatók a vásárló adatai:<br />\r\nTeljes név: {{Customer.FullName}}<br />\r\nEmail: {{Customer.Email}}</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "NewMerchandiseReturn.CustomerNotification",
                Subject = "{{Store.Name}}. Új árúvisszaviteli kérés érkezett.",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nHelló {{Customer.FullName}}!<br />\r\n Éppen most egy új árúvisszaviteli kérelmet nyújtottál be. Az alábbiakban találhatók a részletek:<br />\r\nKérés ID: {{MerchandiseReturn.ReturnNumber}}<br />\r\nVásárlói megjegyzések: {{MerchandiseReturn.CustomerComment}}<br />\r\n<br />\r\nFeltüntetett cím:<br />\r\n{{MerchandiseReturn.PickupAddressFirstName}} {{MerchandiseReturn.PickupAddressLastName}}<br />\r\n{{MerchandiseReturn.PickupAddressAddress1}}<br />\r\n{{MerchandiseReturn.PickupAddressCity}} {{MerchandiseReturn.PickupAddressZipPostalCode}}<br />\r\n{{MerchandiseReturn.PickupAddressStateProvince}} {{MerchandiseReturn.PickupAddressCountry}}<br />\r\n</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "NewMerchandiseReturn.StoreOwnerNotification",
                Subject = "{{Store.Name}}. Új árúvisszaviteli kérés érkezett.",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nÚj árúvisszaviteli kérés érkezett. Az alábbiakban találhatók a részletek:<br />\r\nKérés ID: {{MerchandiseReturn.ReturnNumber}}<br />\r\nVásárlói megjegyzések: {{MerchandiseReturn.CustomerComment}}<br />\r\n<br />\r\nFeltüntetett cím:<br />\r\n{{MerchandiseReturn.PickupAddressFirstName}} {{MerchandiseReturn.PickupAddressLastName}}<br />\r\n{{MerchandiseReturn.PickupAddressAddress1}}<br />\r\n{{MerchandiseReturn.PickupAddressCity}} {{MerchandiseReturn.PickupAddressZipPostalCode}}<br />\r\n{{MerchandiseReturn.PickupAddressStateProvince}} {{MerchandiseReturn.PickupAddressCountry}}<br />\r\n</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "News.NewsComment",
                Subject = "{{Store.Name}}. Új hír komment.",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nÚj hír komment érkezett a(z) \"{{NewsComment.NewsTitle}}\" hírhez.</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "NewsLetterSubscription.ActivationMessage",
                Subject = "{{Store.Name}}. Feliratkozás aktiválási üzenet.",
                Body =
                    "<p><a href=\"{{NewsLetterSubscription.ActivationUrl}}\">Kattints ide a hírlevelünkre való feliratkozás megerősítéséhez.</a></p><p>Ha tévesen kaptad ezt az emailt, egyszerűen töröld.</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "NewsLetterSubscription.DeactivationMessage",
                Subject = "{{Store.Name}}. Feliratkozás deaktíválási üzenet.",
                Body =
                    "<p><a href=\"{{NewsLetterSubscription.DeactivationUrl}}\">Kattints ide a hírlevelünkről való leiratkozáshoz.</a></p><p>Ha tévesen kaptad ezt az emailt, egyszerűen töröld.</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "OrderCancelled.StoreOwnerNotification",
                Subject = "{{Store.Name}}. Ügyfél törölte a rendelést",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\n<br />\r\nÜgyfél törölte a rendelést. Az alábbiakban megtalálod a rendelés összegzését. <br />\r\n<br />\r\nRendelés száma: {{Order.OrderNumber}}<br />\r\nRendelés részletei: <a target=\"_blank\" href=\"{{Order.OrderURLForCustomer}}\">{{Order.OrderURLForCustomer}}</a><br />\r\nDátum: {{Order.CreatedOn}}<br />\r\n<br />\r\n<br />\r\n<br />\r\nSzámlázási cím<br />\r\n{{Order.BillingFirstName}} {{Order.BillingLastName}}<br />\r\n{{Order.BillingAddress1}}<br />\r\n{{Order.BillingCity}} {{Order.BillingZipPostalCode}}<br />\r\n{{Order.BillingStateProvince}} {{Order.BillingCountry}}<br />\r\n<br />\r\n<br />\r\n<br />\r\nSzállítási cím<br />\r\n{{Order.ShippingFirstName}} {{Order.ShippingLastName}}<br />\r\n{{Order.ShippingAddress1}}<br />\r\n{{Order.ShippingCity}} {{Order.ShippingZipPostalCode}}<br />\r\n{{Order.ShippingStateProvince}} {{Order.ShippingCountry}}<br />\r\n<br />\r\nSzállítási mód: {{Order.ShippingMethod}}<br />\r\n<br />\r\n" +
                    OrderProducts + "</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "OrderCancelled.CustomerNotification",
                Subject = "{{Store.Name}}. A rendelésed törölve",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nHelló {{Order.CustomerFullName}}, <br />\r\nA rendelésed törölve lett. Az alábbiakban megtalálod a rendelés összegzését. <br />\r\n<br />\r\nRendelés száma: {{Order.OrderNumber}}<br />\r\nRendelés részletei: <a target=\"_blank\" href=\"{{Order.OrderURLForCustomer}}\">{{Order.OrderURLForCustomer}}</a><br />\r\nDátum: {{Order.CreatedOn}}<br />\r\n<br />\r\n<br />\r\n<br />\r\nSzámlázási cím<br />\r\n{{Order.BillingFirstName}} {{Order.BillingLastName}}<br />\r\n{{Order.BillingAddress1}}<br />\r\n{{Order.BillingCity}} {{Order.BillingZipPostalCode}}<br />\r\n{{Order.BillingStateProvince}} {{Order.BillingCountry}}<br />\r\n<br />\r\n<br />\r\n<br />\r\nSzállítási cím<br />\r\n{{Order.ShippingFirstName}} {{Order.ShippingLastName}}<br />\r\n{{Order.ShippingAddress1}}<br />\r\n{{Order.ShippingCity}} {{Order.ShippingZipPostalCode}}<br />\r\n{{Order.ShippingStateProvince}} {{Order.ShippingCountry}}<br />\r\n<br />\r\nSzállítási mód: {{Order.ShippingMethod}}<br />\r\n<br />\r\n" +
                    OrderProducts + "</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "OrderCancelled.VendorNotification",
                Subject = "{{Store.Name}}. Rendelés #{{Order.OrderNumber}} törölve",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br /><br />Rendelés #{{Order.OrderNumber}} törölve. <br /><br />Rendelés száma: {{Order.OrderNumber}} <br />   Dátum: {{Order.CreatedOn}} <br /><br /> ",
                IsActive = false,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "OrderCompleted.CustomerNotification",
                Subject = "{{Store.Name}}. A rendelésed teljesítve",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nHelló {{Order.CustomerFullName}}, <br />\r\nA rendelésed teljesítve lett. Az alábbiakban megtalálod a rendelés összegzését. <br />\r\n<br />\r\nRendelés száma: {{Order.OrderNumber}}<br />\r\nRendelés részletei: <a target=\"_blank\" href=\"{{Order.OrderURLForCustomer}}\">{{Order.OrderURLForCustomer}}</a><br />\r\nDátum: {{Order.CreatedOn}}<br />\r\n<br />\r\n<br />\r\n<br />\r\nSzámlázási cím<br />\r\n{{Order.BillingFirstName}} {{Order.BillingLastName}}<br />\r\n{{Order.BillingAddress1}}<br />\r\n{{Order.BillingCity}} {{Order.BillingZipPostalCode}}<br />\r\n{{Order.BillingStateProvince}} {{Order.BillingCountry}}<br />\r\n<br />\r\n<br />\r\n<br />\r\nSzállítási cím<br />\r\n{{Order.ShippingFirstName}} {{Order.ShippingLastName}}<br />\r\n{{Order.ShippingAddress1}}<br />\r\n{{Order.ShippingCity}} {{Order.ShippingZipPostalCode}}<br />\r\n{{Order.ShippingStateProvince}} {{Order.ShippingCountry}}<br />\r\n<br />\r\nSzállítási mód: {{Order.ShippingMethod}}<br />\r\n<br />\r\n" +
                    OrderProducts + "</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "ShipmentDelivered.CustomerNotification",
                Subject = "A rendelésed a(z) {{Store.Name}}-tól megérkezett.",
                Body =
                    "<p><a href=\"{{Store.URL}}\"> {{Store.Name}}</a> <br />\r\n <br />\r\n Hello {{Order.CustomerFullName}}, <br />\r\n Jó hír! A rendelésed megérkezett. <br />\r\n Rendelés száma: {{Order.OrderNumber}}<br />\r\n Rendelés részletei: <a href=\"{{Order.OrderURLForCustomer}}\" target=\"_blank\">{{Order.OrderURLForCustomer}}</a><br />\r\n Dátum: {{Order.CreatedOn}}<br />\r\n <br />\r\n <br />\r\n <br />\r\nSzámlázási cím<br />\r\n {{Order.BillingFirstName}} {{Order.BillingLastName}}<br />\r\n {{Order.BillingAddress1}}<br />\r\n {{Order.BillingCity}} {{Order.BillingZipPostalCode}}<br />\r\n {{Order.BillingStateProvince}} {{Order.BillingCountry}}<br />\r\n <br />\r\n <br />\r\n <br />\r\nSzállítási cím<br />\r\n {{Order.ShippingFirstName}} {{Order.ShippingLastName}}<br />\r\n {{Order.ShippingAddress1}}<br />\r\n {{Order.ShippingCity}} {{Order.ShippingZipPostalCode}}<br />\r\n {{Order.ShippingStateProvince}} {{Order.ShippingCountry}}<br />\r\n <br />\r\nSzállítási mód: {{Order.ShippingMethod}} <br />\r\n <br />\r\n A szállított termékek: <br />\r\n <br />\r\n" +
                    ShipmentProducts + "</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "OrderPlaced.CustomerNotification",
                Subject = "Rendelési visszaigazolás a(z) {{Store.Name}}-tól.",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nHelló {{Order.CustomerFullName}}, <br />\r\nKöszönjük, hogy a(z) <a href=\"{{Store.URL}}\">{{Store.Name}}</a> oldalról vásároltál. Az alábbiakban megtalálod a rendelés összegzését. <br />\r\n<br />\r\nRendelés száma: {{Order.OrderNumber}}<br />\r\nRendelés részletei: <a target=\"_blank\" href=\"{{Order.OrderURLForCustomer}}\">{{Order.OrderURLForCustomer}}</a><br />\r\nDátum: {{Order.CreatedOn}}<br />\r\n<br />\r\n<br />\r\n<br />\r\nSzámlázási cím<br />\r\n{{Order.BillingFirstName}} {{Order.BillingLastName}}<br />\r\n{{Order.BillingAddress1}}<br />\r\n{{Order.BillingCity}} {{Order.BillingZipPostalCode}}<br />\r\n{{Order.BillingStateProvince}} {{Order.BillingCountry}}<br />\r\n<br />\r\n<br />\r\n<br />\r\nSzállítási cím<br />\r\n{{Order.ShippingFirstName}} {{Order.ShippingLastName}}<br />\r\n{{Order.ShippingAddress1}}<br />\r\n{{Order.ShippingCity}} {{Order.ShippingZipPostalCode}}<br />\r\n{{Order.ShippingStateProvince}} {{Order.ShippingCountry}}<br />\r\n<br />\r\nSzállítási mód: {{Order.ShippingMethod}}<br />\r\n<br />\r\n" +
                    OrderProducts + "</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "OrderPlaced.StoreOwnerNotification",
                Subject = "{{Store.Name}}. Vásárlási visszaigazolás rendelés #{{Order.OrderNumber}}",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nÚj rendelés érkezett az üzletedbe. Az alábbiakban megtalálod a rendelés összegzését. <br />\r\n<br />\r\nRendelés száma: {{Order.OrderNumber}}<br />\r\nDátum: {{Order.CreatedOn}}<br />\r\n<br />\r\n<br />\r\n<br />\r\nSzámlázási cím<br />\r\n{{Order.BillingFirstName}} {{Order.BillingLastName}}<br />\r\n{{Order.BillingAddress1}}<br />\r\n{{Order.BillingCity}} {{Order.BillingZipPostalCode}}<br />\r\n{{Order.BillingStateProvince}} {{Order.BillingCountry}}<br />\r\n<br />\r\n<br />\r\n<br />\r\nSzállítási cím<br />\r\n{{Order.ShippingFirstName}} {{Order.ShippingLastName}}<br />\r\n{{Order.ShippingAddress1}}<br />\r\n{{Order.ShippingCity}} {{Order.ShippingZipPostalCode}}<br />\r\n{{Order.ShippingStateProvince}} {{Order.ShippingCountry}}<br />\r\n<br />\r\nSzállítási mód: {{Order.ShippingMethod}}<br />\r\n<br />\r\n" +
                    OrderProducts + "</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "ShipmentSent.CustomerNotification",
                Subject = "A rendelésed a(z) {{Store.Name}}-tól úton van.",
                Body =
                    "<p><a href=\"{{Store.URL}}\"> {{Store.Name}}</a> <br />\r\n<br />\r\nHelló {{Order.CustomerFullName}}!, <br />\r\nJó hír! A rendelésed úton van. <br />\r\nRendelés száma: {{Order.OrderNumber}}<br />\r\nRendelés részletei: <a href=\"{{Order.OrderURLForCustomer}}\" target=\"_blank\">{{Order.OrderURLForCustomer}}</a><br />\r\nDátum: {{Order.CreatedOn}}<br />\r\n<br />\r\n<br />\r\n<br />\r\nSzámlázási cím<br />\r\n{{Order.BillingFirstName}} {{Order.BillingLastName}}<br />\r\n{{Order.BillingAddress1}}<br />\r\n{{Order.BillingCity}} {{Order.BillingZipPostalCode}}<br />\r\n{{Order.BillingStateProvince}} {{Order.BillingCountry}}<br />\r\n<br />\r\n<br />\r\n<br />\r\nSzállítási cím<br />\r\n{{Order.ShippingFirstName}} {{Order.ShippingLastName}}<br />\r\n{{Order.ShippingAddress1}}<br />\r\n{{Order.ShippingCity}} {{Order.ShippingZipPostalCode}}<br />\r\n{{Order.ShippingStateProvince}} {{Order.ShippingCountry}}<br />\r\n<br />\r\nSzállítási mód: {{Order.ShippingMethod}} <br />\r\n <br />\r\n A szállított termékek: <br />\r\n <br />\r\n" +
                    ShipmentProducts + "</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "Product.ProductReview",
                Subject = "{{Store.Name}}. Új termékértékelés.",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nÚj termékértékelés érkezett a(z) \"{{ProductReview.ProductName}}\" termékhez.</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "QuantityBelow.StoreOwnerNotification",
                Subject = "{{Store.Name}}. Alacsony készlet értesítés. {{Product.Name}}",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nAlacsony készlet a(z) {{Product.Name}} (ID: {{Product.Id}}) terméknél. <br />\r\n<br />\r\nKészlet: {{Product.StockQuantity}}<br />\r\n</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "QuantityBelow.AttributeCombination.StoreOwnerNotification",
                Subject = "{{Store.Name}}. Alacsony készlet értesítés. {{Product.Name}}",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nAlacsony készlet a(z) {{Product.Name}} (ID: {{Product.Id}}) terméknél. <br />\r\n{{AttributeCombination.Formatted}}<br />\r\nKészlet: {{AttributeCombination.StockQuantity}}<br />\r\n</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "MerchandiseReturnStatusChanged.CustomerNotification",
                Subject = "{{Store.Name}}. Árucikk visszatérítési állapot megváltozott.",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nHelló {{Customer.FullName}},<br />\r\nA(z) #{{MerchandiseReturn.ReturnNumber}} árucikk visszatérítési állapotát megváltoztatták.</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "Service.EmailAFriend",
                Subject = "{{Store.Name}}. Ajánlott termék",
                Body =
                    "<p><a href=\"{{Store.URL}}\"> {{Store.Name}}</a> <br />\r\n<br />\r\n{{EmailAFriend.Email}} a(z) {{Store.Name}} oldalán böngészett, és meg akarta osztani veled a következő terméket. <br />\r\n<br />\r\n<b><a target=\"_blank\" href=\"{{Product.ProductURLForCustomer}}\">{{Product.Name}}</a></b> <br />\r\n{{Product.ShortDescription}} <br />\r\n<br />\r\nTovábbi információkért kattints <a target=\"_blank\" href=\"{{Product.ProductURLForCustomer}}\">ide</a> <br />\r\n<br />\r\n<br />\r\n{{EmailAFriend.PersonalMessage}}<br />\r\n<br />\r\n{{Store.Name}}</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "Service.AskQuestion",
                Subject = "{{Store.Name}}. Kérdés egy termékről",
                Body =
                    "<p><a href=\"{{Store.URL}}\"> {{Store.Name}}</a> <br />\r\n<br />\r\n{{AskQuestion.Email}} kérdezni szeretne egy termékről: {{Product.Name}}. <br />\r\n<br />\r\n<b><a target=\"_blank\" href=\"{{Product.ProductURLForCustomer}}\">{{Product.Name}}</a></b> <br />\r\n{{Product.ShortDescription}} <br />\r\n{{AskQuestion.Message}}<br />\r\n {{AskQuestion.Email}} <br />\r\n {{AskQuestion.FullName}} <br />\r\n {{AskQuestion.Phone}} <br />\r\n{{Store.Name}}</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "Service.ContactUs",
                Subject = "{{Store.Name}}. Kapcsolatfelvétel",
                Body =
                    "<p>Üzenet érkezett {{ContactUs.SenderName}}-től ({{ContactUs.SenderEmail}})<br /><br />{{ContactUs.Body}}<br />{{ContactUs.AttributeDescription}}</p><br />",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "Service.ContactVendor",
                Subject = "{{Store.Name}}. Kapcsolatfelvétel",
                Body =
                    "<p>Üzenet érkezett {{ContactUs.SenderName}}-től ({{ContactUs.SenderEmail}})<br /><br />{{ContactUs.Body}}</p><br />",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },

            new() {
                Name = "Wishlist.EmailAFriend",
                Subject = "{{Store.Name}}. Wishlist",
                Body =
                    "<p><a href=\"{{Store.URL}}\"> {{Store.Name}}</a> <br />\r\n<br />\r\n{{EmailAFriend.Email}} a(z) {{Store.Name}} oldalán böngészett, és egy kívánságlistát szeretett volna megosztani veled <br />\r\n<br />\r\n<br />\r\nTovábbi információkért kattints <a target=\"_blank\" href=\"{{Customer.WishlistURLForCustomer}}\">ide</a> <br />\r\n<br />\r\n<br />\r\n{{EmailAFriend.PersonalMessage}}<br />\r\n<br />\r\n{{Store.Name}}</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "Customer.NewOrderNote",
                Subject = "{{Store.Name}}. Új rendelési megjegyzés érkezett",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nHelló {{Customer.FullName}}, <br />\r\nÚj rendelési megjegyzés érkezett a fiókodhoz:<br />\r\n\"{{Order.NewNoteText}}\".<br />\r\n<a target=\"_blank\" href=\"{{Order.OrderURLForCustomer}}\">{{Order.OrderURLForCustomer}}</a></p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "Customer.NewCustomerNote",
                Subject = "Új vásárlói megjegyzés érkezett",
                Body =
                    "<p><br />\r\nHelló {{Customer.FullName}}, <br />\r\nÚj vásárlói megjegyzés érkezett a fiókodhoz:<br />\r\n\"{{Customer.NewTitleText}}\".<br />\r\n</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "Customer.NewMerchandiseReturnNote",
                Subject = "{{Store.Name}}. Új árúvisszaviteli megjegyzés érkezett",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nHelló {{Customer.FullName}},<br />\r\nA(z) #{{MerchandiseReturn.ReturnNumber}} árúvisszaviteli kérelmedhez új megjegyzés érkezett.</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "OrderPlaced.VendorNotification",
                Subject = "{{Store.Name}}. Rendelés érkezett",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nÚj rendelés érkezett. Az alábbiakban megtalálod a rendelés összegzését. <br />\r\n<br />\r\nRendelés száma: {{Order.OrderNumber}}<br />\r\nDátum: {{Order.CreatedOn}}<br />\r\n<br />\r\n" +
                    OrderVendorProducts + "</p>",
                //this template is disabled by default
                IsActive = false,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "OrderPaid.StoreOwnerNotification",
                Subject = "{{Store.Name}}. Rendelés #{{Order.OrderNumber}} kifizetve",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nRendelés #{{Order.OrderNumber}} éppen most lett kifizetve<br />\r\nDátum: {{Order.CreatedOn}}</p>",
                //this template is disabled by default
                IsActive = false,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "OrderPaid.CustomerNotification",
                Subject = "{{Store.Name}}. Rendelés #{{Order.OrderNumber}} kifizetve",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nHelló {{Order.CustomerFullName}}, <br />\r\nKöszönjük, hogy a(z) <a href=\"{{Store.URL}}\">{{Store.Name}}</a> oldalról vásároltál. A(z) #{{Order.OrderNumber}} rendelésed éppen most lett kifizetve. Az alábbiakban megtalálod a rendelés összegzését. <br />\r\n<br />\r\nRendelés száma: {{Order.OrderNumber}}<br />\r\nRendelés részletei: <a href=\"{{Order.OrderURLForCustomer}}\" target=\"_blank\">{{Order.OrderURLForCustomer}}</a><br />\r\nDátum: {{Order.CreatedOn}}<br />\r\n<br />\r\n<br />\r\n<br />\r\nSzámlázási cím<br />\r\n{{Order.BillingFirstName}} {{Order.BillingLastName}}<br />\r\n{{Order.BillingAddress1}}<br />\r\n{{Order.BillingCity}} {{Order.BillingZipPostalCode}}<br />\r\n{{Order.BillingStateProvince}} {{Order.BillingCountry}}<br />\r\n<br />\r\n<br />\r\n<br />\r\nSzállítási cím<br />\r\n{{Order.ShippingFirstName}} {{Order.ShippingLastName}}<br />\r\n{{Order.ShippingAddress1}}<br />\r\n{{Order.ShippingCity}} {{Order.ShippingZipPostalCode}}<br />\r\n{{Order.ShippingStateProvince}} {{Order.ShippingCountry}}<br />\r\n<br />\r\nSzállítási mód: {{Order.ShippingMethod}}<br />\r\n<br />\r\n" +
                    OrderProducts + "</p>",
                //this template is disabled by default
                IsActive = false,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "OrderPaid.VendorNotification",
                Subject = "{{Store.Name}}. Rendelés #{{Order.OrderNumber}} kifizetve",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nRendelés #{{Order.OrderNumber}} éppen most lett kifizetve. <br />\r\n<br />\r\nRendelés száma: {{Order.OrderNumber}}<br />\r\nDátum: {{Order.CreatedOn}}<br />\r\n<br />\r\n" +
                    OrderVendorProducts + "</p>",
                //this template is disabled by default
                IsActive = false,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "OrderRefunded.CustomerNotification",
                Subject = "{{Store.Name}}. Rendelés #{{Order.OrderNumber}} visszatérítve",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nHelló {{Order.CustomerFullName}}, <br />\r\nKöszönjük, hogy a(z) <a href=\"{{Store.URL}}\">{{Store.Name}}</a> oldalról vásároltál. A(z) #{{Order.OrderNumber}} rendelésed visszatérítésre került. Kérjük, tartsd szem előtt, hogy a visszatérítés 7-14 napon belül jelenik meg a számládon.<br />\r\n<br />\r\nVisszatérített összeg: {{Order.AmountRefunded}}<br />\r\n<br />\r\nAz alábbiakban megtalálod a rendelés összegzését. <br />\r\n<br />\r\nRendelés száma: {{Order.OrderNumber}}<br />\r\nRendelés részletei: <a href=\"{{Order.OrderURLForCustomer}}\" target=\"_blank\">{{Order.OrderURLForCustomer}}</a><br />\r\nDátum: {{Order.CreatedOn}}<br />\r\n<br />\r\n<br />\r\n<br />\r\nSzámlázási cím<br />\r\n{{Order.BillingFirstName}} {{Order.BillingLastName}}<br />\r\n{{Order.BillingAddress1}}<br />\r\n{{Order.BillingCity}} {{Order.BillingZipPostalCode}}<br />\r\n{{Order.BillingStateProvince}} {{Order.BillingCountry}}<br />\r\n<br />\r\n<br />\r\n<br />\r\nSzállítási cím<br />\r\n{{Order.ShippingFirstName}} {{Order.ShippingLastName}}<br />\r\n{{Order.ShippingAddress1}}<br />\r\n{{Order.ShippingCity}} {{Order.ShippingZipPostalCode}}<br />\r\n{{Order.ShippingStateProvince}} {{Order.ShippingCountry}}<br />\r\n<br />\r\nSzállítási mód: {{Order.ShippingMethod}}<br />\r\n<br />\r\n" +
                    OrderProducts + "</p>",
                //this template is disabled by default
                IsActive = false,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "OrderRefunded.StoreOwnerNotification",
                Subject = "{{Store.Name}}. Rendelés #{{Order.OrderNumber}} visszatérítve",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nRendelés #{{Order.OrderNumber}} éppen most lett visszatérítve<br />\r\n<br />\r\nVisszatérített összeg: {{Order.AmountRefunded}}<br />\r\n<br />\r\nDátum: {{Order.CreatedOn}}</p>",
                //this template is disabled by default
                IsActive = false,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "VendorAccountApply.StoreOwnerNotification",
                Subject = "{{Store.Name}}. Új vendor fiók kérelme.",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nÚj vendor fiók kérelmet nyújtottak be. Az alábbiakban találhatók a részletek:<br />\r\nVendor név: {{Vendor.Name}}<br />\r\nVendor email: {{Vendor.Email}}<br />\r\n<br />\r\nAktiválhatod az admin felületen.</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "Vendor.VendorReview",
                Subject = "{{Store.Name}}. Új vendor értékelés.",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\nÚj vendor értékelés érkezett.</p>",
                IsActive = true,
                EmailAccountId = eaGeneral.Id
            },
            new() {
                Name = "VendorInformationChange.StoreOwnerNotification",
                Subject = "{{Store.Name}}. Vendor {{Vendor.Name}} módosította az adatokat",
                Body =
                    "<p><a href=\"{{Store.URL}}\">{{Store.Name}}</a> <br />\r\n<br />\r\n{{Vendor.Name}} módosította az általad megadott adatokat.</p>",
                IsActive = false,
                EmailAccountId = eaGeneral.Id
            }
        };

        messageTemplates.ForEach(x => _messageTemplateRepository.Insert(x));
        return Task.CompletedTask;
    }
}