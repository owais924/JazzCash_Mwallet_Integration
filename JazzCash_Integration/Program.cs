using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;

public class JazzCash
{
    static async Task Main(string[] args)  //JazzCash MWALLET INTEGRATION
    {

        string merchantId = "YOUR_MERCHANT_ID";
        string password = "YOUR_PASSWORD";
        string integritySalt = "YOUR_INTEGRITY_SALT";
        string txnRefNo = "T" + DateTime.Now.Ticks;
        string txnDateTime = DateTime.Now.ToString("yyyyMMddHHmmss");
        string txnExpiryDateTime = DateTime.Now.AddDays(1).ToString("yyyyMMddHHmmss");

        var requestParams = new Dictionary<string, string>
    {
        { "pp_Amount", "100" },
        { "pp_BillReference", "123456" },
        { "pp_CNIC", "345678" },
        { "pp_Description", "test description." },
        { "pp_Language", "EN" },
        { "pp_MerchantID", merchantId },
        { "pp_MobileNumber", "03123456789" },
        { "pp_Password", password },
        { "pp_TxnCurrency", "PKR" },
        { "pp_TxnDateTime", txnDateTime },
        { "pp_TxnExpiryDateTime", txnExpiryDateTime },
        { "pp_TxnRefNo", txnRefNo },
        { "ppmpf_1", "" },
        { "ppmpf_2", "" },
        { "ppmpf_3", "" },
        { "ppmpf_4", "" },
        { "ppmpf_5", "" }
    };

        var jazz = new JazzCash();
        string secureHash = jazz.GenerateSecureHash(integritySalt, requestParams);
        requestParams["pp_SecureHash"] = secureHash;
        string endpoint = "https://sandbox.jazzcash.com.pk/ApplicationAPI/API/2.0/Purchase/DoMWalletTransaction";//MWallet
      

        using var client = new HttpClient();
        var content = new StringContent(JsonSerializer.Serialize(requestParams), Encoding.UTF8, "application/json");

        Console.WriteLine("Sending request...");
        var response = await client.PostAsync(endpoint, content);
        string responseString = await response.Content.ReadAsStringAsync();

        Console.WriteLine("Response:");
        Console.WriteLine(responseString);

    }
    //static async Task Main(string[] args) //JazzCash Payment Inquiry
    //{
    //    string merchantId = "YOUR_MERCHANT_ID";
    //    string password = "YOUR_PASSWORD";
    //    string integritySalt = "YOUR_INTEGRITY_SALT";

    //    string txnRefNo = "T638926839582480263"; 

    //    var requestParams = new Dictionary<string, string>
    //    {
    //        { "pp_MerchantID", merchantId },
    //        { "pp_Password", password },
    //        { "pp_TxnRefNo", txnRefNo }
    //    };
    //    var jazz = new JazzCash();
    //    string secureHash = jazz.GenerateSecureHash(integritySalt, requestParams);
    //    requestParams["pp_SecureHash"] = secureHash;

    //    string endpoint = "https://sandbox.jazzcash.com.pk/ApplicationAPI/API/PaymentInquiry/Inquire";

    //    using var client = new HttpClient();
    //    var content = new StringContent(JsonSerializer.Serialize(requestParams), Encoding.UTF8, "application/json");

    //    Console.WriteLine("DATA TO HASH:");
    //    Console.WriteLine($"{integritySalt}&{string.Join("&", requestParams.Where(x => x.Key != "pp_SecureHash").OrderBy(x => x.Key).Select(x => x.Value))}");
    //    Console.WriteLine("Secure Hash: " + secureHash);

    //    Console.WriteLine("Sending inquiry request...");
    //    var response = await client.PostAsync(endpoint, content);
    //    string responseString = await response.Content.ReadAsStringAsync();

    //    Console.WriteLine("Inquiry Response:");
    //    Console.WriteLine(responseString);
    //}
    public string GenerateSecureHash(string integritySalt, Dictionary<string, string> requestParams)
    {
        
        var sorted = requestParams
            .Where(kvp => kvp.Key.StartsWith("pp_", StringComparison.OrdinalIgnoreCase)
                          && !kvp.Key.Equals("pp_SecureHash", StringComparison.OrdinalIgnoreCase))
            .OrderBy(kvp => kvp.Key, StringComparer.Ordinal);
        var parts = new List<string>();
        foreach (var kvp in sorted)
        {
            var v = kvp.Value ?? string.Empty;
            if (v.Length > 0)
                parts.Add(v);
        }

        string dataToHash = parts.Count > 0
            ? integritySalt + "&" + string.Join("&", parts)
            : integritySalt;
        Console.WriteLine("DATA TO HASH:");
        Console.WriteLine(dataToHash);
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(integritySalt));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(dataToHash));
        return BitConverter.ToString(hash).Replace("-", "").ToUpperInvariant();
    }

}
